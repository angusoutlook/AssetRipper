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

## 2026-12-16 补充：VFX recovery fixture 的端到端结果

关联 fixture：`docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/`。

- 从原 IL2CPP 构建的 `sharedassets1.assets` 中提取出 9 个 `VFXG_TerrainSand` compute shader 的内嵌 MSL；不是 AIR 反编译，源码置信度高。
- 已把 MSL 转成 HLSL 候选并写回 validation copy 的 `.asset.source`，但未取得运行时等价。
- Unity batchmode 打开/退出正常，不能替代 Play 阶段 shader import 验收：P5 Play 日志出现大量 `Compute shader ... was not imported correctly`。
  - 原工程：0 条；
  - 未写回 HLSL 的 2 号基线副本：3,266 条，其中 `VFXG_TerrainSand` 16 条；
  - 写回后的 validation copy：8,874 条，其中 `VFXG_TerrainSand` 24 条。
- 用户确认交互式 Unity Game View 也全黑。未写回基线和写回副本的采集截图逐字节一致，因此黑屏不是本轮 VFX HLSL 写回造成。
- 隐藏 `Screens` 对象的 fixture-only 对照实验未恢复画面，故该对象不是根因。
- 更上层缺陷：导出工程 `Assets/Scripts` 61 个 C# 文件中 53 个含空方法体，约 239/275 方法为空；`SceneTransitionManager.cs` 有 25 个空方法。原工程对应方法负责 culling mask、场景启用、主光和 RenderSettings 切换。该缺陷可解释导出工程无法按原工程方式进入 Oasis 的完整渲染状态。
- 结论：当前不能宣称 VFX shader 恢复成功，也不能宣称运行时等价；G4/G5 均未通过。后续应先解决通用导出问题（IL2CPP 脚本方法体、ComputeShader 导入格式），再把 sample 只作为验证。

## 2026-12-16 补充：ComputeShader 源码导出的通用能力

- 源码新增 `ComputeShaderSourceExporter` 与 `ComputeShaderExportCollection`：仅当 `IComputeShader.CompilationContext.Source` 非空且含 `#pragma kernel` 时，导出 `.compute` 文本并生成 `ComputeShaderImporter`；无源码继续走 YAML 行为。
- 判断依据仅为资产结构和源码形态，不含项目名、GUID、样本文件名或样本数值。新增单元测试覆盖有效源码、序列化 listing、空值和 null。
- `dotnet build` 成功，`AssetRipper.Tests` 419/419 通过。
- 用修改后的 headless AssetRipper 重导原始 6.3 sample 到独立目录：35 个 ComputeShader 的 `source:` 全为空，未生成 `.compute`。这说明原始 build 没有可导出的源码文本，新能力在本 fixture 上不触发，不能解决 27 个 VFX Graph shader 的源码缺失，也不能让 Game View 脱离全黑。
- 详见 `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/compute-shader-source-fix.md`。

## 2026-12-16 补充：IL2CPP 空方法体的边界

- `ImportSettings.ScriptContentLevel` 默认是 `Level2`；枚举注释和本地化说明明确写道：Mono 游戏导出完整方法，IL2CPP 游戏导出空方法（dummy methods）。因此当前 sample 的 239/275 个空方法体不是 exporter 配置错误，而是 free/default 行为的预期结果。
- `Level3`（安全恢复 IL2CPP 方法）在 free GUI 中标记为不可用；但 headless `/Settings/Update` 实测可以写入 Level3，UI gate 不是后端硬校验。
- `IL2CppManager` 为 `Level3` 预留 `RecoveryProcessingLayers` / `RecoveryOutputFormat` 注入点；原始开源树中这两个静态属性没有默认赋值。仅把设置改成 Level3 会得到与 Level2 相同的 processing/output，241/277 个方法仍为空。
- 已安装 `AssetRipper.Cpp2IL.Core 1.0.9` 中存在 `AsmResolverDllOutputFormatIlRecovery` 以及 `NativeMethodDetectionProcessingLayer` / `CallAnalysisProcessingLayer` / `StableRenamingProcessingLayer` 等类型；因此“必须用付费 Premium”的说法不成立。
- 实验性把这些 free 包类型接到 Level3 注入点后，日志出现 `Running entire .text section through Arm64 disassembler`，但 `SceneTransitionManager` 的 26 个方法仍为空；总空方法数从 241/277 增至 309/345，并多出 `[CallAnalysisNotSupported]` 等属性，没有恢复出可用方法体。实验接线已撤销。
- 结论：当前 sample 需要的不是“付费授权”本身，而是一个对此 Unity 6.3 macOS ARM64 build 确实有效的 IL2CPP 方法体恢复实现。free Cpp2IL 包里的现成 recovery 路径在本 sample 上无效；新的 instruction set/analysis 实现、其他恢复来源或原始工程源码仍可能有效。不能把原工程脚本复制进导出工程来冒充源码修复，也不能针对当前 sample 写特殊逻辑。
- 对本轮 VFX 验证的影响：即使 compute shader 能导入，导出工程也无法执行 `SceneTransitionManager` 等原游戏的场景/渲染状态逻辑，因此 Game View 全黑不能用于判定 VFX shader 等价；G4/G5 仍不通过。
- 实验产物保留在 `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/`：`level3-settings-before.html`、`level3-settings-after.html`、`level3-server.log`、`level3-reexport/`、`level3-recovery-server.log`、`level3-recovery/`。

## 2026-12-16 补充：ComputeShader `.compute` 格式产物级验证

- 在 validation copy 的独立克隆中，把 9 个目标 ComputeShader 从 `.asset.source` 改为 `.compute + ComputeShaderImporter.meta`，保留原 GUID。
- batchmode 导入日志：0 个 `was not imported correctly`、0 个 shader error。
- Play 日志：目标 `VFXG_TerrainSand` 的 `was not imported correctly` 从 24 降到 0。
- 但整体工程仍有 11,472 条其他 ComputeShader import failure；P5 截图仍与旧 validation 逐字节一致且全黑。
- 结论：`.compute` 格式解决了目标 shader 的导入失败，是当前前置条件中已验证通过的一项；它不等于 G4/G5 通过，也不依赖 Level3/Premium。详见 `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/compute-format-validation.md`。
- 原工程与当前 compute-format 导出结果的结构化对照见 `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/original-vs-export-comparison.md`：资源形态、场景对象规模、脚本方法体、VFX 参数与运行时证据均已分列。关键结论是 VFX property 保留正确，但导出场景对象规模与 active renderer 数完全不同，且脚本逻辑大量为空。

## 2026-12-16 补充：git 历史与其他分支检查

- 当前 `angus` 比 `master` 多 15 个提交，比 `cnb/angus` 多 2 个提交；已检查本地、origin、upstream、全部 tags 与 unreachable objects。
- ComputeShader 方向：历史没有 `ComputeShaderSourceExporter`、`ComputeShaderExportCollection`、`.compute` exporter 或任意 ComputeShader 源码导出的完整实现。`8476df09d` 的 “Properly export engine compute shaders” 属于 engine/predefined assets，不适用于 VFX Graph 生成 shader。当前工作树新增的 exporter 是唯一候选，但当前 sample 的原始 build 没有源码，故不触发。
- IL2CPP 方法体方向：`89bdb81b9 Script Content Level 3` 只引入 `RecoveryProcessingLayers` / `RecoveryOutputFormat` 注入点，两个属性没有默认赋值；所有历史提交都没有给它们赋过值。全 refs 无 `PremiumExportHandler`。`b6fdf8844` 的 “clean up empty method bodies” 是 AssemblyDumper 保存生成 assembly 时移除非法空 CIL body，不是 native IL2CPP 方法体恢复。
- ARM64：`987df8f50` 使用 `useNewArm64 = false`；`b3d503e81` 曾改为 true 后被 `ddb5e47c0` 回退。当前为 false，历史没有恢复成功的 fixture 或测试。
- 唯一 unreachable commit `c30917cc1` 是 LFS 归档说明，与两个问题无关。
- 结论：不能通过切分支或 cherry-pick 已有提交直接解决当前 G4/G5 阻塞。详见 `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/git-history-findings.md`。
