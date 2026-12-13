# TMP 位图字体与 atlas 通道显示异常

- 记录日期：2026-12-13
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
