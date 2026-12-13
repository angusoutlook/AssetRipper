# 新导出 URP renderer 与全屏 pass 退化导致世界层黑屏

- 记录日期：2026-12-13
- 适用：AssetRipper 新源码导出的 URP 工程，现象为 UI/TMP 可见但场景 Sprite 层全黑
- 关联：`generated-ui-shader-colormask-zero.md`、`custom-shader-fallback-restoration.md`、`urp-core-script-guid-migration.md`

## 现象

进入主世界后：

- UI、字体、按钮可见；
- 场景中的 Sprite/角色/地图通常为黑色或不可见；
- Console 没有 `Shader error`，没有 missing script，也不存在场景加载失败。

## 日志判读

日志中常见的错误都不是该黑屏根因：

- Steam client 未运行：`InvalidOperationException: Steamworks is not initialized`。
- A* `The Grid Graph is not scanned`。
- Burst `not a known Burst entry point` 警告。
- `PlayerAvatar ... Stencil Solid Color is null` 只影响描边。

日志中没有 shader 编译错误，说明世界黑屏不是 shader 编译失败，而是配置或 pass 语义错误。

## demo4 / demo5 关键差异

归一化 GUID 后，以下内容一致：

- `MainWorld.unity`
- `Shader Graphs_Fog.mat`
- `GraphicsSettings.asset`
- `QualitySettings.asset`
- 18896 张 PNG 内容与导入设置

存在两个语义级差异：

1. `Assets/MonoBehaviour/UniversalRenderPipelineAsset_Renderer.asset`
   - demo4：`UniversalRendererData`，脚本 GUID `de640fe3d0db1804a85f9fc8f5cadab6`
   - demo5：`Renderer2DData`，脚本 GUID `11145981673336645838492a2d98e247`
   - QualitySettings 指向的 URP Asset 正确，但 renderer 类型从已验证的 Universal 配置变成了 2D 配置。

2. 两个启用的 `FullScreenPassRendererFeature` 使用的 shader
   - `Shader Graphs_FS-Glitch.shader`
   - `Shader Graphs_FS-Distortion.shader`
   - demo4 的活动 Pass 采样 `_GlitchTex` / `_DistTex` / `_MaskTex`；
   - demo5 模板生成的第一 Pass 只返回常量颜色 × 顶点色，丢失了纹理采样。`passIndex=0`，这些 feature 会覆盖世界层，而 Screen Space Overlay UI 不受影响。

## 产物级处理

1. 用目标 Unity 版本的官方 URP 包中 `UniversalRendererData.asset` 作为 renderer 模板，保留当前导出工程的 `.meta` GUID；把当前工程自己的 `FullScreenPassRendererFeature` 引用填入 `m_RendererFeatures`，并保留当前 feature map 值。不要从其他导出工程复制 renderer 成品。
2. 全屏 shader 由源码语义模板自动恢复；若在未包含该源码修复的旧工具上导出，应按 shader 名称类别、纹理属性用途和 serialized properties 重建纹理采样，不从其他导出工程复制 shader 成品。

验证：

- renderer `m_Script` 为 `de640fe3...`，含 `m_OpaqueLayerMask`，不含 2D renderer 字段。
- renderer asset 与 demo4 的 GUID 归一化 diff 为 0。
- 两个 shader 与 demo4 的 GUID 归一化 diff 为 0。
- 活动代码中 `tex2D` 采样恢复，活动 `ColorMask 0` 为 0。
- renderer `m_Script` 为当前 Unity 版本的 `UniversalRendererData` 官方脚本 GUID，且不含 Renderer2DData 专有字段。
- `m_RendererFeatures` 使用当前导出工程自己的 feature 引用，feature map 值保持不变。

## 源码修复状态

按 R-00 拆分后，两项结论不同：

1. **全屏 shader 退化已经源码化。**
   - `ShaderCompatibilityClassifier` 不再用固定纹理名白名单判断“是否有纹理”，而是按 `SerializedPropertyType.Texture` 判断。
   - `distortion` / `glitch` / `warp` / `imageeffect` 等全屏效果类别与任意纹理属性组合即可进入 `FullscreenDistortion`。
   - `SemanticShaderTemplates` 会按通用角色选择源纹理与扰动/遮罩纹理；即使类别落到 `Unknown`，只要存在纹理属性也不会退化成常量颜色。
   - 回归测试覆盖：非标准纹理名分类、全屏模板双纹理采样、未知类别仍有纹理采样。
   - 当前源码验证：`dotnet build AssetRipper.slnx --no-restore` 成功；`AssetRipper.Tests` 402/402 通过。

2. **renderer 类型不自动改源码。大白话版：**
   - URP 里有两种“ renderer 配方”：Universal renderer 和 2D renderer。它们的字段不一样，就像“燃油车说明书”和“电动车说明书”不一样。
   - demo5 原始资产里写的是 2D renderer 的字段，`m_Script` 也确实指向 2D renderer 类。也就是说，AssetRipper 不是把名字看错了，而是照着原始说明书导出了 2D renderer。
   - 但项目已验证画面需要 Universal renderer。若源码自动把 2D 说明书的封面换成 Universal 封面，里面的字段仍然是 2D 的内容，Unity 就会拿到“封面和正文不匹配”的资产，可能更难排查。
   - 因此这不是简单的 GUID 修错；没有新的、可泛化的 fixture 证据前，源码不应自动猜。当前按 R-00 保留为产物级已知修补：新导出后若确认需要 Universal renderer，按本节用已验证配置整体替换并 remap GUID。

   - 技术表述：原始资产带 Renderer2DData 的序列化字段，`m_Script` 也按原始 MonoScript 类名映射为 `Renderer2DData`；自动改为 `UniversalRendererData` 会造成字段与脚本类型不匹配。

## 注意

重新导出后：

- 全屏 shader 部分应由源码自动修复，不再需要手工恢复；
- renderer 类型部分仍需按本节产物级修补；
- 若新 fixture 能证明某类 2D renderer 字段必须由 Universal renderer 反序列化，再按 R-00 另开源码规则和测试，不能在本知识点里直接推广。
