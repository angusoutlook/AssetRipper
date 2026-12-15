# Unity 6 导出 manifest 缺少新增内置模块

- 记录日期：2026-12-15
- 适用 Unity 版本：`6000.3.25f1`（版本门控为 `>= 6000.0`；2022.3 不套用）
- 关联：`docs/rule/R-00-source-fix-vs-export-product-patch.md`

## 现象

原始工程 `Packages/manifest.json` 含 `com.unity.modules.accessibility`、`adaptiveperformance`、`vectorgraphics` 等内置模块；AssetRipper 导出工程缺这些条目。若同时删除了对应的 Player dummy DLL（如 `UnityEngine.AdaptivePerformanceModule.dll`），Editor 里相关引擎类型可能不可见。

## 根因

`Source/AssetRipper.Export.UnityProjects/Project/PackageManifest.cs` 的 `AddDefaultDependencies` 内置模块清单注释写着 “accurate to at least 2023”，没有 Unity 6 随编辑器分发的 9 个模块。判定依据是 Unity 版本与编辑器 `PackageManager/BuiltInPackages` 目录的实际包集合，不含项目名或 GUID，可泛化。

## 源码修复

在 `version >= 6000.0` 时追加：accessibility、adaptiveperformance、amd、hierarchy、hierarchycore、nvidia、subsystems、uielementsnative、vectorgraphics，版本均为 `1.0.0`。旧版本保持原 manifest 不变。

测试：`PremiumFeatureTests.PackageManifestIncludesUnity6BuiltInModulesOnlyForUnity6` 验证 Unity 6 有这 9 项、2022.3 没有。全量 418/418 通过。

## 对比结论（原始 vs 导出修复工程）

- 场景列表、Layers、URP `m_RenderPipelineGlobalSettingsMap` 指向的全局设置资产均正确。
- QualitySettings 从原工程 4 级变成导出工程 2 级：用 AssetRipper 加载游戏数据核实，构建产物 `QualitySettings.QualitySettings` 本身就是 2 项、`CurrentQuality=1`。Unity 在打包时裁掉了未使用的 Mobile 级别，不是导出器丢失，不做源码修改。
- `apiCompatibilityLevel` 原工程全局 6、导出 3：原工程 `apiCompatibilityLevelPerPlatform.Standalone = 3`，对 Standalone 有效值一致；源码按 `HasMscorlib2` 设置的 3 符合该平台，不改。
- `allowUnsafeCode` 由源码强制为真，是为反编译/Burst 代码可编译，属于既有设计。

## 当前产物

已把 9 个 Unity 6 内置模块补入 `exports/universal3dsample/1/ExportedProject/Packages/manifest.json`。本轮不重新导出整个工程，以免覆盖此前其他产物级修补。
