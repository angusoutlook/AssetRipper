# AssetRipper 导出工程完善总 Plan

- 记录日期：2026-12-12
- 最近整理：2026-12-15
- 文档定位：**计划与状态总表**。只说明目标、优先级、当前状态和下一步；单个问题的证据与处理细节放在 `docs/knowledge/`，项目级通用规则放在 `docs/rule/`。
- 当前源码状态：P0–P4 的源码能力已落地；`dotnet build AssetRipper.slnx --no-restore` 成功，`dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj` 当前为 **418/418 通过**。
- 当前验收状态：Unity 6.3 `universal3dsample` 导出工程经源码修复与产物级修补后已可打开，重开后未再出现功能性错误；P1–P4 的完整 fixture、截图与 baseline 对照仍未完成，不得标记为全部完成。详见 §6。

---

## 1. 三条不可回退的判断

1. **官方 DLL 不能一概删除后重新导入。**
   - 可迁移的 Unity Player DLL：`Assets/Plugins` 不写出，manifest 加入正式 Package，script GUID 迁到包源码。
   - 官方白名单：`Unity.2D.Tilemap.Extras`、`Unity.Services.*` 保留并记录原因。
   - 第三方 DLL：Mirror、UniTask、FMOD、AstarPathfinding、Heathen/Steamworks 等必须保留。
   - 详见 `docs/rule/R-00-source-fix-vs-export-product-patch.md` 与 `docs/knowledge/unity-package-dll-migration.md`。

2. **Shader 可编译不等于语义正确。**
   - 反编译 listing 只能作为注释保留。
   - 活动程序必须按 shader 类别、属性、tags、材质用途和版本 profile 生成可编译语义模板。
   - 白色/Dummy fallback 只能用于无法还原的兜底，不是最终效果。
   - 详见 `docs/knowledge/decompiled-shader-compilability.md`。

3. **通用规则不能带项目名或项目专属 GUID。**
   - 判断依据只能是 Unity 版本、渲染管线、package 集合、程序集身份、shader 名称类别、serialized properties、ShaderGraph tags、脚本模式或资产结构。
   - 未验证版本与未知管线默认关闭。
   - 当前 demo3/demo4 的具体修补只属于导出产物操作，见 `docs/rule/R-00-source-fix-vs-export-product-patch.md`。

---

## 2. 优先级与当前状态

| 阶段 | 目标 | 当前源码状态 | 当前验收状态 | 主要知识/规则 |
|---|---|---|---|---|
| P0 文档与决策固化 | 现象有 knowledge，决策有 plan，项目规则有 rule | 完成 | 持续执行：每次发现后更新文档 | `docs/rule/R-00-source-fix-vs-export-product-patch.md` |
| P1 Shader Decompile v2 | shader 分类、语义模板、活动程序、材质语义 | 已实现：profile/classifier/templates/migration/atlas import | 未完成：最终重导出稳定性、Unity Shader error=0、关键材质可见性 | `docs/knowledge/decompiled-shader-compilability.md`、`docs/knowledge/custom-shader-fallback-restoration.md` |
| P2 官方 DLL / Package 自动迁移 | 官方 Player DLL → Package；白名单/第三方分类；GUID 迁移 | 已实现：manifest、1991 项 script GUID 映射、官方 DLL 写出过滤、报告 | 未完成：最终重导出 Plugins/GUID/asmdef 残留和 Player-only warning 检查 | `docs/knowledge/unity-package-dll-migration.md`、`docs/knowledge/urp-fullscreen-pass-destroy-edit-mode.md`、`docs/knowledge/input-system-player-dll-editor-update-type.md` |
| P3 运行时兼容与 patch 管理 | native/StreamingAssets 报告、Resources/bank 诊断、IL patch 注册表、模式扫描 | 已实现：registry/scanner/report，只扫描不自动改写 | 未完成：Unity 内 patch 前后行为与 Console diff | `docs/knowledge/native-plugins-and-streaming-assets.md`、`docs/knowledge/mirror-weaver-cs0507.md`、`docs/knowledge/readonly-struct-object-initializer-cs0191.md`、`docs/knowledge/unitask-onparticleupdatejobscheduled.md`、`docs/knowledge/steam-relaunch-dialog-in-editor.md` |
| P4 回归 fixture 与自动验收 | 导出后静态检查和版本矩阵 fixture | 已实现：`ExportValidator`、`ConsoleErrorClassifier`、`ExportFixtureRegistry`、报告 | 未完成：真实 fixture 导出、Console、截图、视觉对照 | `premium-features-implementation-plan.md` §1–10 与状态表 |

---

## 3. 各阶段出口条件

### P1

- 同输入导出两次结果稳定。
- 关键材质不需要手工重映射即可正确显示。
- Unity Console 无 `Shader error`。
- 无 `Material ... doesn't have _Stencil property`。
- 所有活动 Program/GpuProgramID 均只在注释中保留。

### P2

- `Assets/Plugins` 中可迁移官方 Player DLL 残留为 0。
- 可迁移官方 DLL 的旧 script GUID 残留为 0。
- asmdef 与 DLL 同名冲突为 0。
- 白名单与第三方 DLL 保留，并在报告中有明确分类。
- Player-only Editor 分支警告不再出现。

### P3

- native plugin / StreamingAssets 风险有报告。
- `Resources.Load`、FMOD bank 路径可读。
- 已知第三方 patch 可重放、可撤销，并标明重新导出后是否丢失。
- Unity 内 patch 前后行为与 Console 日志 diff 完成。

### P4

- 版本矩阵 fixture 至少覆盖 Unity 2022.3 + URP baseline。
- P1–P3 的自动报告全部生成。
- Console 错误按白名单分类，外部噪声不误判为导出缺陷。
- 关键画面截图与 baseline 对照保存。

---

## 4. 下一步

1. 在**不覆盖当前修补产物**的前提下做一次干净重导出，确认 P1/P2/P3/P4 的源码规则自动生效；重导前必须核对 `ShaderExportMode`、`ScriptContentLevel` 等设置，见 `docs/knowledge/decompiled-shader-compilability.md`。
2. 按 P4 保存导出目录、Console 日志、静态检查报告、截图；配置差异先区分构建裁剪/平台有效值与导出器错误，见 `docs/knowledge/unity63-sample-export-recovery-session.md`。
3. 对最终产物只执行 R-00 允许的产物级修补；script DLL → 包源码迁移必须同时迁 GUID 与 fileID。
4. 若在最终产物验证中发现新的通用规则，先写 knowledge，再判断是否抽象到 `docs/rule/`，最后才进源码；新增源码规则必须有版本门控和测试。
5. 在 P1–P4 的 Unity 端到端验收全部完成前，不把这些阶段标记为完成。

---

## 5. 文档导航

- 计划：
  - `docs/plan/00-assetripper-improvement-plan.md`：本文件，总 Plan 与状态。
  - `docs/plan/premium-features-implementation-plan.md`：三项功能的具体实施方案与唯一状态表。
- 规则：
  - `docs/rule/R-00-source-fix-vs-export-product-patch.md`：源码通用修复 vs 产物手工修补的判定规则。
- 知识点：
  - `docs/knowledge/`：每个文件对应一个具体问题、根因、处理或验证记录。

---

## 6. 2026-12-15 Unity 6.3 端到端恢复记录

- 适用 Unity 版本：`6000.3.25f1`（URP/Core 17.3.0）。完整证据见 `docs/knowledge/unity63-sample-export-recovery-session.md`。
- 源码通用修复（均已落地并有测试）：动态 TMP 图集占位纹理与 `.meta` 末尾换行、嵌套 managed reference 类型解析、MonoBehaviour 错误 message 诊断、Unity 6 内置模块 manifest。测试从 402/402 增至 418/418。
- 产物级修补：script GUID + fileID 迁移、同名/asmdef 冲突 DLL 删除、renderer feature 空元素与 map 同步、VolumeComponent 字段初始化器、shader/compute shader 源码恢复、Cinemachine/Splines 包迁移、错误重导后 117 个 dummy shader 的恢复。
- 配置对比结论：场景、Layers、URP Global Settings 映射正确；QualitySettings 4→2 是构建产物裁剪，不是导出缺陷；`apiCompatibilityLevel` 对 Standalone 的有效值与原工程一致。
- 当前状态：重开后 Package Manager 解析全部新增模块，Editor.log 当前会话无功能性错误；27 个 VFX Graph compute shader 无源码、CS0169/CS0649、文件名不匹配和阴影图集提示仍为已知限制或噪声。
- 本轮没有把 P1–P4 标记为完成：缺少完整 fixture 矩阵、截图与 baseline 对照；当前工程可打开只是一个 Unity 6.3 sample 的端到端证据。
