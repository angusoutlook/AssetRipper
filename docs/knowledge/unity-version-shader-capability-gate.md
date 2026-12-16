# Unity 版本 profile 的 shader 能力门控：2022.3 与 6000.3 的差异及排障经验

- 记录日期：2026-12-16
- 适用范围：AssetRipper 导出 Unity 6.3（6000.x）工程时，TMP/UI/全屏 shader 显示异常；以及所有依赖 `UnityVersionProfile.ShaderCapabilities` 的导出决策
- 规则归属：源码通用修复（R-00 §1），判断依据是 Unity 版本 + 渲染管线 + shader 资产结构，不含项目名/GUID；fixture 验证后按版本门控生效
- 关联：`R-00-source-fix-vs-export-product-patch.md`、`generated-ui-shader-colormask-zero.md`、`generated-urp-renderer-fullscreen-black-world.md`、`tmp-bitmap-font-and-atlas.md`、`sephiria-export-product-patches.md`

## 为什么同样按 docs 修补，2022.3 工程一次通过而 6000.3 工程问题不断

这是本知识点的核心。代码事实如下（行号来自当前源码）：

1. `Source/AssetRipper.Export.UnityProjects/Shaders/UnityVersionProfile.cs:145-153`：`2022.3 + URP` 的 profile 使用 `BaselineShaderCapabilities`（`:20`，含 `TMPBitmapRGBA`、`UGUIStencil`、`MaterialPropertyBlockFog`、`RenderTextureDistortion`）。
2. `UnityVersionProfile.cs:156-163`：`6000.3 + URP` 的 profile 在本次修复前使用 `Array.Empty<string>()` 作为 `ShaderCapabilities`（本次修复后改为 `Unity63ShaderCapabilities`，见 `:70`）。
3. 三处源码修复都依赖这些能力，能力为空时修复不生效：
   - `ShaderCompatibilityClassifier.cs:117-131`：TMPBitmap→`TMPBitmapRGBA`、UGUI→`UGUIStencil`、Fog→`MaterialPropertyBlockFog`、Water/Distortion→`RenderTextureDistortion`；能力缺失时 `:130` 把分类降级为 `Textured`（有纹理属性）或 `Unknown`。
   - `SemanticPassStateRewriter.cs:50-58`：`UGUIStencil` 能力缺失时 `RequiresRewrite` 返回 false，`ColorMask 0`/Stencil 不被改写。
   - `SemanticShaderTemplates.cs:63-89`：`Textured`/`Unknown` 落到 `WriteTextured`（通用纹理公式），只有 `TMPBitmap` 才走 `WriteTmpBitmap`（位图字体逐通道公式）。
4. docs 中标注"源码已修复"的 shader 项，验证 fixture 都是 2022.3：
   - `generated-ui-shader-colormask-zero.md:13`：demo5（2022.3）。
   - `generated-urp-renderer-fullscreen-black-world.md:26,57-58`：demo4/demo5 diff 基准，402/402 通过。
   - `tmp-bitmap-font-and-atlas.md`：2022.3 的 demo3/demo4；6000.3 只验证了动态图集占位（`:63`），不涉及 shader 公式。

结论：docs 的产物级修补清单默认"源码规则已按版本门控生效"。2022.3 工程满足该前提，照做即可；修复前的 6000.3 工程因 profile 能力为空，源码规则被门控挡住，shader 全部降级为通用 Textured——产物级修补等于要手工补回源码本应生成的内容，因此出现连串问题。这不是"两个版本 shader 公式不同"，而是"同一套规则在 6.3 未启用"。

## 两个版本的其他已知差异（排除项，避免误判）

| 维度 | 2022.3（demo6） | 6000.3（saphiria-1） | 影响 |
|---|---|---|---|
| URP 版本 | 14.0.12 | 17.3.0 | package 内 shader/GUID 不同，不可跨工程复制 |
| TMP 版本 | 3.0.9（`com.unity.textmeshpro`） | URP 17.3 体系，`com.unity.textmeshpro` 不在 manifest | 字体材质引用的 shader 名不同（Solutena vs Sol Bitmap），但分类判据同为 shader 名含 `tmp`/`bitmap`（`ShaderCompatibilityClassifier.cs:73,80`） |
| Renderer 类型 | UniversalRendererData | 原资产为 Renderer2DData | 需按 `generated-urp-renderer-fullscreen-black-world.md:50-51` 产物级替换，源码不自动改类别（`:74-80`） |
| 游戏内容 | Demo，规模小 | 完整游戏，188 个 DLL、Mono | 引入 2D Renderer、完整第三方 SDK 等额外产物差异 |
| manifest | 经典包集合 | 增加 `universal-config` 等新包，见 `unity6-built-in-module-manifest.md` | 内置模块补入按版本门控 |

关键判据：shader 名差异**不改变**分类结果。`ShaderCompatibilityClassifier.cs:149-158` 的 `Contains` 用不区分大小写的子串匹配，`TextMeshPro/Sol/Bitmap` 与 `TextMeshPro/Solutena/Bitmap` 都命中 `textmeshpro` + `bitmap`。因此不能把"名称不同"当成"公式应不同"的证据。

## 排障顺序（避免再次走弯路）

1. **先看导出 shader 里的语义模板标记**，而不是直接对比旧工程。导出文件保留 `// Semantic template: <Kind> (<version>)`（产物中的诊断注释，仅作定位线索）。若实测显示异常且标记为 `Textured`，先查版本 profile 能力，不要手工改 fragment。
2. **查 profile 能力**：确认目标版本在 `UnityVersionProfile.Create` 的分支（`:145`、`:156`）实际带哪些能力，再对照 `ShaderCompatibilityClassifier.cs:121-124` 的能力映射，判断分类是否被降级。
3. **区分两类修复**：
   - 能力缺失/分类错误 → 源码通用修复（补 profile 能力 + 测试 + 重导），不要在产品上反复手改 shader。
   - 具体资产状态（如 renderer 是 Renderer2DData、feature 空元素、具体 GUID 断链）→ 产物级修补，按对应 knowledge 处理。
4. **能力补全的边界**：只补有 fixture 验证过的能力。本次 Sephiria（6000.3.21f1）先验证了 `TMPBitmapRGBA`/`UGUIStencil`/`RenderTextureDistortion`，随后在 MainWorld 白屏中实证 `MaterialPropertyBlockFog` 也生效（Fog shader 降级为 Textured 白采样），因此四项均已补入 `Unity63ShaderCapabilities`；树木/角色黑色实证 Sprite shader 需重定向到 URP package，particles 颜色错误实证 Particles/Unlit 同样需要重定向——`BaselinePackageShaderRedirects` 三项全部有 fixture 证据（且 6.3 URP 17.3 的三个 GUID 与 14.0.12 完全相同），不是整表照搬。KnownPatches 仍关闭，符合 R-00 §5。测试在 `PremiumFeatureTests.cs:662`（能力、三项重定向断言）与 `:677`（bitmap 不降级）。
5. **跨工程照搬的风险**：demo 工程的 shader 正文可以临时手工替换来救当前产物（`sephiria-export-product-patches.md` 第十二轮），但只要根因是能力门控，重导后必须回到源码修复；不要把手工替换的 shader 当作长期方案，也不要跨导出复制 `.meta`（R-00 §5）。

## 验证标准

- `dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj` 通过（当前 422/422）。
- 用修复后源码重导 6000.3 fixture，导出 shader 的语义模板标记为 `TMPBitmap`/`UGUI`/`FullscreenDistortion`（而非 `Textured`）；Unity 中字体、按钮文字、全屏效果正常，无需第十二轮的手工 shader 替换。
- 未验证版本（6000.0/6000.1/6000.2/6000.4、BuiltIn、Unknown pipeline）仍不继承 6.3 能力，见 `PremiumFeatureTests.Unity63ProfileIsDisabledForBuiltInAndUnverifiedVersions`（`PremiumFeatureTests.cs:695`）。
