# Unity 6.3 sample 导出工程恢复会话记录（2026-12-15）

- 记录日期：2026-12-15
- 适用 Unity 版本：`6000.3.25f1`（URP/Core 17.3.0、TMP 3.x、Cinemachine 3.1.6、Splines 2.9.1）
- 适用工程：`sample/builds/universal3dsample-macos-arm64-il2cpp.app` 对应导出工程
- 关联：`docs/rule/R-00-source-fix-vs-export-product-patch.md`、`docs/plan/00-assetripper-improvement-plan.md`

## 会话目标

把 AssetRipper 导出的 Unity 6.3 sample 工程恢复到可打开状态，并把能泛化的能力写回源码；只适用于当前导出的修补单独标记为产物级，不冒充源码完成。

## 源码通用修复（已落地并有测试）

| 问题 | 根因 | 源码修复 | 证据 |
|---|---|---|---|
| 动态 TMP 字体图集引用悬空 | `m_AtlasPopulationMode=1` 的 atlas 无内嵌像素，转换器返回 false，未生成占位纹理 | `FontAtlasImportPostExporter` 按 Font Asset 结构与尺寸生成空白 PNG + 同 GUID `.meta` | `docs/knowledge/tmp-bitmap-font-and-atlas.md` |
| 生成的 `.meta` 末尾缺换行 | C# raw string literal 去掉结束分隔符前的换行，Unity YAML 解析失败 | `BuildPlaceholderMeta` 显式追加 `\n`，测试断言末尾换行 | 同上 |
| URP RenderingLayerMask 之外仍有 MonoBehaviour 丢字段 | 嵌套 managed reference 类型 `Outer/Inner` 无法被只查顶层类型的 `ModuleExtensions.GetType` 找到 | 解析 `/` 与 `+` 嵌套路径，统一映射到包源码 `fileID: 11500000` 的问题另见下 | `docs/knowledge/unity63-rendering-layer-mask.md`、`docs/knowledge/urp-core-script-guid-migration.md` |
| MonoBehaviour 错误只显示异常类型 | 日志仅输出 `ex.GetType().Name`，无法区分根因 | 错误日志带上 `ex.Message` | `Source/AssetRipper.Import/Structure/Assembly/Serializable/SerializableStructure.cs` |
| Unity 6 内置模块缺失 | `PackageManifest.AddDefaultDependencies` 清单停在 2023 年 | 版本门控 `>=6000.0` 追加 9 个 Unity 6 内置模块；测试覆盖 6000.3 有、2022.3 无 | `docs/knowledge/unity6-built-in-module-manifest.md` |

源码验证：`dotnet build AssetRipper.slnx --no-restore` 成功；`dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj` **418/418** 通过。

## 产物级一次性修补（当前导出工程）

- 脚本引用迁移：旧 DLL GUID + MD4 fileID → 包源码 GUID + `fileID: 11500000`。涉及 URP/Core 残留引用、Cinemachine 12 类、Splines `SplineContainer`；只换 GUID 不换 fileID 会导致脚本仍解析不到。
- 删除与 package asmdef 同名的 DLL 和 Player dummy 引擎模块：`Unity.RenderPipelines.*`、`Unity.InternalAPIEngineBridge.004`、`Unity.UnifiedRayTracing.Runtime`、`UnityEngine.RenderAs2DModule`、`UnityEngine.AdaptivePerformanceModule`、`UnityEngine.UnityConsentModule`、`Unity.Cinemachine.dll`、`Unity.Splines.dll` 及对应 `.meta`。
- `Packages/manifest.json`：补 URP/Core 内置模块、Cinemachine 3.1.6、Splines 2.9.1；重开后 `packages-lock.json` 已解析全部条目。
- Renderer features：删除 `m_RendererFeatures` 中的 `{fileID: 0}` 并同步删 `m_RendererFeatureMap` 同索引项；修好脚本 fileID 后 `is missing RendererFeatures` 才真正消失。
- Volume：`OutlineVolumeComponent` / `OasisFogVolumeComponent` 的反编译字段补构造初始化器，解决 `VolumeManager` 反射创建默认组件时的 NRE 和后续 Blitter 连锁报错。
- Shader：117 个 shader 曾被错误地以 `ShaderExportMode=Dummy` 重导成单 Pass 占位符；用 `Decompile` 重导到临时目录后仅拷回 `.shader`，**保留当前 `.meta`**。
- Compute shader：8 个包自带 shader 从 `PackageCache` 恢复源码到 `.asset` 的 `source:` 字段；必须写成双引号转义字符串，不能用 YAML 块标量 `|`。
- 补丁均只改当前 `exports/universal3dsample/1`，没有整体重导覆盖，以免抹掉其他产物修补。

## 配置对比结论（原始工程 vs 导出修复工程）

- 场景列表、Layers、`GraphicsSettings.m_RenderPipelineGlobalSettingsMap` 指向的全局设置资产均正确。
- QualitySettings 从 4 级变成 2 级：用 AssetRipper 加载游戏数据核实，构建产物自身 `QualitySettings.QualitySettings` 就是 2 项、当前 1；Unity 打包时裁掉未用 Mobile 级别，不是导出缺陷。
- `apiCompatibilityLevel` 全局 6→3：原工程 `apiCompatibilityLevelPerPlatform.Standalone=3`，对 Standalone 有效值一致；源码按 `HasMscorlib2` 推导为 3，不改。
- `allowUnsafeCode` 源码强制为真，是反编译/Burst 可编译的既有设计。
- 重开后检查：9 个 Unity 6 模块均为 builtin/1.0.0；Cinemachine/Splines 从 registry 正常解析；Editor.log 无包解析错误，当前会话未再出现功能性错误。

## 操作失误与避免方式（重要）

1. 用源码版 GUI 重导出时若不显式设置 `ShaderExportMode=Decompile`，默认 `Dummy` 会把所有 shader 覆盖成单 Pass。重导前必须核对配置；修补后的工程不要整体重导。
2. 每次导出的资产 GUID 都不同：从临时导出拷回文件时只拷内容，保留当前 `.meta`。
3. script GUID 从 DLL 迁到包源码时，必须同时把 MD4 fileID 改成 `11500000`。
4. Unity YAML 的字符串字段使用双引号 + `\n` 转义；不要用 `|` 块标量写 HLSL。
5. 错误日志只显示异常类型会掩盖根因；诊断信息必须带 message，先看第一个异常再看连锁报错。

## 剩余已知限制

- 27 个 VFX Graph 生成的 compute shader 没有源码资产，无法从导出产物恢复；需原工程 VFX Graph 重新编译或原始 HLSL。
- `CS0169` / `CS0649`、`Main Object Name does not match filename`、阴影图集容量提示、adb/代理问题均为噪声或非导出缺陷。
- P1–P4 的完整 Unity 端到端 fixture、截图和 baseline 对照仍未完成，不能因本工程可打开就标记阶段完成。
