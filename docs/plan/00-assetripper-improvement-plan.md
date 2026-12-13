# AssetRipper 导出工程完善总 Plan

- 记录日期：2026-12-12
- 最近整理：2026-12-13
- 文档定位：**计划与状态总表**。只说明目标、优先级、当前状态和下一步；单个问题的证据与处理细节放在 `docs/knowledge/`，项目级通用规则放在 `docs/rule/`。
- 当前源码状态：P0–P4 的源码能力已落地；`dotnet build AssetRipper.slnx --no-restore` 成功，`dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj` 当前为 **402/402 通过**。
- 当前验收状态：P1–P4 的 Unity 端到端 fixture 验收仍未完成；不得仅凭源码实现和测试数字标记为完成。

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

1. 做最终一次重导出，确认 P1/P2/P3/P4 的源码规则自动生效。
2. 按 P4 保存导出目录、Console 日志、静态检查报告、截图。
3. 对最终产物只执行 R-00 允许的产物级修补。
4. 若在最终产物验证中发现新的通用规则，先写 knowledge，再判断是否抽象到 `docs/rule/`，最后才进源码。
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
