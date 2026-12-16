# Unity 6.3 URP MonoBehaviours 布局不匹配（RenderingLayerMask）

- 记录日期：2026-12-15
- 适用：导出 Unity 6000.3.x URP 游戏时批量的 `Unable to read MonoBehaviour Structure ... layout mismatched binary content`
- 状态：已作为源码通用修复实现（`EngineTypePredicates`），有测试与端到端导出验证

## 现象

Export 阶段（不是 Load File）大量报错：

```text
Import : Unable to read MonoBehaviour Structure, because script UnityEngine.Rendering.Universal.DecalProjector layout mismatched binary content (read 84 bytes, expected 88 bytes).
Import : Unable to read MonoBehaviour Structure, because script UnityEngine.Rendering.Universal.UniversalAdditionalLightData layout mismatched binary content (read 52 bytes, expected 60 bytes).
```

一次导出中出现 372 条（DecalProjector 约 230、UniversalAdditionalLightData 约 135）。结构读取失败后 `MonoBehaviour.Structure = null`，**整个组件的所有字段都会丢失**。

## 根因

Unity 2022.2+ 引入 `UnityEngine.RenderingLayerMask` 值类型（序列化单个 `private uint m_Bits`，无 `[SerializeField]`），作为旧 `LayerMask` 在 URP 中的替代。

AssetRipper 的 `EngineTypePredicates` 有两个相关列表：

- `TypesThatShouldHaveHadSerializableAttribute`：决定引擎值类型的 private 字段是否视为应被序列化（`ShouldHaveHadAllFieldsPublic` → `IsUnityEngineValueType`）
- `serializableStructs`：决定一个引擎 struct 是否视为可序列化结构

原来的列表只有旧 `LayerMask`，**没有 `RenderingLayerMask`**。后果：

1. `m_Bits` 是 private 且无 `[SerializeField]`，被 `FieldSerializer.Logic.cs` 的字段过滤规则剔除
2. `RenderingLayerMask` 类型本身被反推成 `Complex fields=0`（空结构）
3. 于是 DecalProjector 的 `m_RenderingLayerMask` 少读 4 字节（84 vs 88）
4. UniversalAdditionalLightData 有两个此类字段（`m_RenderingLayersMask`、`m_ShadowRenderingLayersMask`），少读 8 字节（52 vs 60）

## 定位过程（可复用）

1. 用 Cpp2IL（`LibCpp2IlMain.LoadFromFileAsContext` + `ReflectionCache.GetTypeByFullName`）从 `global-metadata.dat` 读出权威字段列表，确认 `RenderingLayerMask` 有实例字段 `m_Bits: uint`（4 字节）
2. 用导出工程加载游戏后 `AssemblyManager.TryGetSerializableType` dump 出 DecalProjector 的 14 个字段，发现 `m_RenderingLayerMask` 是 `Complex fields=0`
3. 检查 `FieldSerializer.Logic.cs` 的字段过滤（private 字段需 `[SerializeField]` 或 `ShouldHaveHadAllFieldsPublic`），确认 `m_Bits` 被剔除
4. 检查 `EngineTypePredicates` 两个列表都缺 `RenderingLayerMask`

## 最终修复

`Source/AssetRipper.SerializationLogic/EngineTypePredicates.cs` 两个列表各加入一项：

- `TypesThatShouldHaveHadSerializableAttribute` 加 `"RenderingLayerMask"`
- `serializableStructs` 加 `"UnityEngine.RenderingLayerMask"`

这是源码通用修复：判断依据是引擎类型身份（UnityEngine 命名空间 + 类型名）和结构（private uint 字段），不含项目名/GUID；重新导出生效；有测试；对其他版本无副作用。

### 曾尝试并撤销的方案

一度在 `SerializableStructure.TryRead` 加"6.3 尾部残差 ≤8 字节则接受"的容错——那只是保住已读字段、丢掉新字段，属于治标。找到真正根因后**完全撤销**该容错（`SerializableStructure.cs` 无 diff），避免掩盖未来的真实布局错误。

## 验证

- 编译 0 错误；全量 413/413 测试通过
- `RenderingLayerMask` 的 SerializableType 从 `fields=0` 变为 `fields=1 (UInt m_Bits)`
- DecalProjector 的 `m_RenderingLayerMask` 从 `subfields=0` 变为 `subfields=1 (UInt m_Bits)`
- 端到端重导出（Load + Export）后：
  - `Unable to read MonoBehaviour Structure` 错误从 372 降为 **0**
  - 导出场景 OasisScene 中 DecalProjector 的 `m_FadeFactor` 字段从 **0**（组件被丢弃）变为 **43**（完整导出），字段值合理（`m_RenderingLayerMask: {m_Bits: 1}`、`m_Offset: {x:0,y:0,z:0.5}`、`m_Size: {x:4,y:4,z:1}` 等）

## 注意

- 这类结构来自 IL2CPP 反编译的类型定义（`FieldSerializer`），与 PlayerSettings 的 Tpk 类型树是两套机制；不能用 Tpk 补丁修
- `CinemachineSplineCart` 的 `InvalidDataException` 是另一类问题（嵌套 managed 引用类型无法解析），已单独修复，见下文；本修复针对数量最多的 DecalProjector / UniversalAdditionalLightData
- 若上游 AssetRipper 后续自带 `RenderingLayerMask` 支持，本补丁与新逻辑不冲突（列表项重复不影响判定）

## CinemachineSplineCart 嵌套 managed 引用（2026-12-15）

- 现象：每次导出 `CockpitScene` 时 6 条 `Unable to read MonoBehaviour Structure, because script Unity.Cinemachine.CinemachineSplineCart layout mismatched binary content (InvalidDataException)`，组件只剩基础字段。
- 根因：错误信息实际是 `Could not resolve the referenced type [Unity.Cinemachine]Unity.Cinemachine.SplineAutoDolly/FixedSpeed. Reason: Can't find type: ...`。`Unity.Cinemachine.SplineAutoDolly.FixedSpeed` 是嵌套类型，managed reference 记录用 `Outer/Inner` 表示；`ModuleExtensions.GetType` 原来只遍历 `TopLevelTypes` 并比较 `Namespace` + `Name`，而生成程序集里嵌套类型的 `Namespace` 为空、`Name` 为 `FixedSpeed`，因此永远查不到。这不是 RenderingLayerMask 类型列表问题。
- 源码修复：扩展 `Source/AssetRipper.Import/Structure/Assembly/Managers/ModuleExtensions.cs`，在常规查找失败后解析 `/` 与 `+` 嵌套路径，并兼容空 namespace 中带完整类型名的形式；仅做查找回退，不改变顶层类型解析。属于源码通用修复：判断依据只有程序集里嵌套类型的结构与 Unity managed reference 命名，不含项目名/GUID，重导出生效。
- 诊断改进：`SerializableStructure.LogMonoBehaviorReadException` 现在输出异常 message，不能再只看 `InvalidDataException` 猜根因。
- 测试：`PremiumFeatureTests.NestedManagedReferenceTypeIsResolvedBySlashOrPlusName` 覆盖 `Outer/Inner`、`Outer+Inner` 和空 namespace 全名三种形式；全量 417/417 通过。
- 端到端验证：`universal3dsample` 重导出后 `CinemachineSplineCart` 错误从 6 降为 0，CockpitScene 6 个组件全部带完整字段，包括 `Method: {rid: ...}` 与 references 中的 `SplineAutoDolly/FixedSpeed` / `Speed`。当前 `exports/universal3dsample/1` 已用修复后的源码重新导出，两项修复（动态 TMP 图集占位 + 嵌套 managed 引用）都自动生效。注意重新导出会重新生成 GUID，旧产物里手工补的占位图会被新 GUID 版本替换，不要跨导出复制固定 GUID 文件。

## 引擎 facade 类型转发导致 MonoBehaviour 字段丢失（2026-12-16）

- 适用：导出带 Unity 内置脚本（如 `UnityEngine.Tilemaps.Tile`）的 MonoBehaviour 时，`Import : Could not read MonoBehaviour structure for ... Reason: Script ID is invalid`，整个组件字段丢失，只剩 14 行基础字段。Sephiria（`6000.3.21f1`）140 条、Sephiria Demo（`2022.3.62f1`）95 条，两个版本都复现。
- 根因（已用 UnityPy 与 monodis 确认）：`unity default resources` 中 pathID 13312 的 MonoScript 身份为 `assembly=UnityEngine, namespace=UnityEngine.Tilemaps, class=Tile`。`UnityEngine.dll` 只是 facade，该类型以 `.class extern forwarder UnityEngine.Tilemaps.Tile → UnityEngine.TilemapModule` 形式转发；`BaseManager.FindType` 原来只在指定程序集里 `module.GetType`，不跟随 `ExportedType`，因此返回 null → `GetScriptID` 返回 default → `IsValid` 判为 invalid → `UnloadedStructure` 丢弃全部字段。类型定义本身在已加载的 `UnityEngine.TilemapModule.dll` 中，材料齐全，不是 GUID 或 DLL 缺失问题。
- 源码修复：`Source/AssetRipper.Import/Structure/Assembly/Managers/BaseManager.cs` 的 `FindType` 增加转发跟随——指定程序集找不到类型时，遍历该程序集的 `ExportedTypes`，对 `Implementation` 为 `AssemblyReference` 的项递归到目标程序集查找，用 `visitedAssemblies` 防循环。判断依据只有程序集转发记录和类型全名，不含项目名/GUID，重导出生效。写侧对照 `Source/AssetRipper.Processing/Assemblies/ForwardingAssemblyGenerator.cs`。
- 测试：`Source/AssetRipper.Tests/ForwardedTypeLookupTests.cs` 覆盖 facade 转发命中、缺失类型不误判两种情形；`dotnet build AssetRipper.slnx` 0 错误，`AssetRipper.Tests` 421/421、Assets/SerializationLogic/IO.Files/Numerics 四套测试全通过。
- 端到端重导验证（2026-12-16 用户执行）：`builds/macos-arm64/AssetRipper_20261216_212910.log` 中 `UnityEngine.Tilemaps.Tile` 的 `Script ID is invalid` 从 140 降为 0（仅剩 1 条空类型名的无关警告，伴随 `Resource file '.dll' hasn't been found` / `Assembly '' hasn't been found`）；141 个 `fileID: 13312` 资产全部从 14 行空壳变为 36 行，含 `m_Sprite`、`m_Color`、`m_Transform`、`m_Flags`、`m_ColliderType` 等完整字段。此项端到端通过。
- 同批日志中 364 条 `No package source GUID mapping ... falling back to assembly GUID` 是既有现象：修复前的 `AssetRipper_20261215_141326.log` 有 333 条同类警告，文本相同，与本次修复无关，不归因于本项。
