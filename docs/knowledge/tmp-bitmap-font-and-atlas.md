# TMP 位图字体与 atlas 通道显示异常

- 记录日期：2026-12-13
- 适用 Unity 版本：`2022.3.x`（demo3/demo4，TMP 3.0.9）与 `6000.3.25f1`（`universal3dsample`，TMP 3.x）；其他版本需先核对 TMP 版本与 Font Asset 字段
- 适用：AssetRipper 导出 Unity 工程中的 `TextMeshPro/Solutena/Bitmap` 字体材质和 `* Atlas.png`
- 关联：`decompiled-shader-compilability.md`

## 现象

- TMP 中文/英文字体出现红绿蓝彩边、标题按钮不可见、字形重影或笔画错位。
- 原游戏截图正常；demo3 和 demo4 的导出工程都曾出现显示错误。
- 日志中出现 `The character used for Underline is not available in font asset [Fusion_Pixel_10_Simple]`，但该提示只影响下划线特殊字符，不是 shader 编译错误。

## 根因

1. 位图字体 atlas 是通道打包：
   - `R` = face coverage；
   - `G` = outline coverage；
   - `B` = shadow coverage；
   - `A` = atlas rect，不是独立的 face coverage。
2. 通用 fallback 使用 `tex2D(_MainTex).rgb * _Color`，把 G/B 遮罩当颜色，产生彩边。
3. 反编译 listing 验证过的原始 fragment 为：
   - face rgb = `atlas.r * _Color.rgb`；
   - face alpha = `atlas.r * atlas.a * _Color.a`；
   - outline/shadow 按 G/B 通道分别叠加，并乘各自颜色 alpha；
   - 最终乘 vertex color。
4. demo4 还出现 atlas 被作为 Sprite + sRGB + `alphaIsTransparency` + 压缩纹理导入的问题，污染 RGB channel mask。
5. `Fusion_Pixel_10_Simple.asset` 缺少 Unicode 95（下划线）映射，导致下划线特殊字符警告。

## 处理

- 重写 `TextMeshPro_Solutena_Bitmap.shader`，恢复 `_Color`、`_OutLine`、`_Shadow`、`_ClipRect`、`_Stencil` 等属性和逐通道公式。
- 21 个字体材质从 fallback 指回该 shader。
- 源码 `SemanticShaderTemplates.WriteTmpBitmap` 按同一公式生成模板，并加入 UI clip/alpha clip。
- demo4 的 8 个 `* Atlas.png.meta` 改为：
  ```text
  sRGBTexture: 0
  alphaIsTransparency: 0
  textureType: 0
  textureCompression: 0
  ```
- 源码新增 `FontAtlasImportPostExporter`，从 TMP Font Asset 的 `m_AtlasTextures` 找到 atlas 并自动规范化导入设置。
- `Fusion_Pixel_10_Simple.asset` 的 `m_CharacterTable` 增加 Unicode 95，映射到已有横线字形 `m_GlyphIndex: 283`。

## 验证

- 21 个字体材质指向重建 shader，fallback 引用为 0。
- 8 个 atlas 已改为线性未压缩 Default 数据纹理。
- 源码构建和单元测试通过，当前测试总数见 `docs/plan/00-assetripper-improvement-plan.md`。

## 注意

- 字形重影先查 atlas 导入设置和 RGB 通道公式，不要只调 SpriteRenderer 颜色。
- TMP 字体材质数和 atlas 文件数是两个不同统计口径，不能互相替代。
- 源码诊断会扫描 TMP Font Asset 是否缺少标准下划线字符映射并输出报告；具体字形索引属于游戏内容，不会自动写回。

## 动态字体图集的空纹理（2026-12-15）

- 现象：`Unable to convert 'LiberationSans SDF Atlas' to bitmap` / `Failed to export ... (TextureExportCollection)`，导出工程中 `m_AtlasTextures` 的 GUID 没有对应 `.meta`。
- 判定：该 Font Asset 的 `m_AtlasPopulationMode: 1`（Dynamic）、`m_GlyphTable: []`、`m_FreeGlyphRects` 为整张空矩形。TMP 动态图集本来就不打包字形，运行时由 `TryAddCharacters` / `ResetAtlasTexture` 填充，原纹理没有内嵌像素数据是可预期的；真正的缺陷是 AssetRipper 没导出占位纹理，导致 Unity 中引用悬空（TMP 直接用 `m_AtlasTextures[m_AtlasTextureIndex]`，空引用会在填充时失败）。
- 源码修复：扩展 `FontAtlasImportPostExporter`，只在 `m_AtlasPopulationMode: 1`、有合法 `m_AtlasWidth/Height` 且引用 GUID 缺少 `.meta` 时，在 Font Asset 同目录生成 512×512 级别的空白 RGBA PNG 与同名 `.meta`（`guid` 对齐原引用、`isReadable: 1`、`textureFormat: 1`、`sRGBTexture: 0`、`alphaIsTransparency: 0`、`textureType: 0`、`textureCompression: 0`）。判断依据只有 TMP 资产结构与尺寸，不含项目名/GUID，重导出生效；报告和日志会记录占位图数量。
- 测试：`PremiumFeatureTests` 新增动态/静态判定、占位 PNG 的 GUID 与 512×512 尺寸、已有 atlas 不重复生成三项；全量 416/416 通过。
- 验证：用 `universal3dsample-macos-arm64-il2cpp` 重新完整导出，post-exporter 自动创建 `TMP Dynamic Atlas 4f3648ac.png`（512×512）且报告显示 `Dynamic TMP atlas placeholders created: 1`；原 1024×1024 静态 SDF 图集不受影响。注意每次导出的 GUID 可能不同，占位图必须按当次 Font Asset 的引用生成，不能跨导出复制固定 GUID。
- 当前 `exports/universal3dsample/1` 已用修复后的源码重新导出，占位图由 post-exporter 自动生成，不再手工补文件。
- 2026-12-15 补充：Unity 打开工程时报 `YAML Parsing error ... Expect ':' between key and value within mapping` 指向占位图 `.meta` 最后一行。原因是 C# raw string literal 默认去掉结束分隔符前的换行，生成的 `.meta` 没有文件末尾换行。源码已在 `BuildPlaceholderMeta` 末尾显式加 `\n`，测试断言 `meta.EndsWith('\n')`；当前产物也已补上末尾换行。生成 `.meta` 时必须以换行结尾，否则 Unity YAML 解析器会报最后一行格式错误并忽略该资产。
