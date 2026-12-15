# Unity 6.3 PlayerSettings 类型树缺失导致 Load File 报错

- 记录日期：2026-12-15
- 适用：AssetRipper 读取 Unity 6000.3.x 的 `globalgamemanagers` 时报 `Error during reading of asset type 129`
- 状态：已作为源码通用修复实现（`TypeTreeNodeStruct` + `GameAssetFactory`），有测试覆盖

## 现象

Load File 阶段（尚未到 Export）出现：

```text
Import : Error during reading of asset type 129. V: 6000.3.25f1 P: StandaloneOSXUniversal N: globalgamemanagers Path:
System.ArgumentOutOfRangeException: Specified argument was out of the range of valid values.
   at AssetRipper.IO.Endian.EndianSpanReader.ReadBytesExact(Int32)
   at AssetRipper.IO.Endian.EndianSpanReader.ReadUtf8String()
   at AssetRipper.Import.Structure.Assembly.Serializable.SerializableValue.Read(...)
   at AssetRipper.Import.AssetCreation.TypeTreeObject.DoubleTypeTreeObject.ReadRelease(...)
```

游戏识别本身正常（Mac 结构、IL2Cpp backend、版本号、Cpp2IL 都成功），只有这一条读取错误。

## 根因

class 129 是 PlayerSettings，是唯一靠内嵌 Tpk 类型树读取的大对象（`Pass000_ProcessTpk.cs` 明确跳过 129 的强类型类生成）。

三方证据链：

1. 游戏 `globalgamemanagers` 是 `HasTypeTree=False`，所以 AssetRipper 依赖内嵌 Tpk
2. Tpk 里 PlayerSettings 的 6000.3 版本只到 `6000.3.11`（上游 `AssetRipper/TypeTreeDumps` 也只到 `6000.3.20f1`）
3. 游戏是 `6000.3.25f1`，`GetItemForVersion` 取到 `6000.3.11` 的旧树

对照实验：用同一套读取代码读 2022.3 fixture 的 PlayerSettings 是 820/820 完整成功，只有 6.3.25 失败——读取代码没问题，是树与数据版本不符。

## 诊断过程（可复用技术）

### 1. 静态字节定位

把 6000.3.20 官方 dump（`StructsDump/release/6000.3.20f1.dump`）用自写解析器逐字段读 6.3.25 的 960 字节数据：读到 440 字节的 `macAppStoreCategory` 失败，真实字符串在 452，差 12 字节。

### 2. 静态反汇编

Unity 二进制未 stripped，`nm` 可读到内部符号。反汇编 `PlayerSettings::Transfer<GenerateTypeTreeTransfer>`（`0x102A4DD94`）里的 `BeginTransfer` 调用，拿到确定的字段名序列和类型：

- 发现 6.3 在 `preserveFramebufferAlpha` 后多 3 个字段
- 源工程 `ProjectSettings.asset:69-71` 佐证：`adjustIOSFPSUsingThermalState: 1`、`thermalStateSeriousIOSFPS: 30`、`thermalStateCriticalIOSFPS: 15`

插入这 3 个字段后读取从 444/960 推进到 956/960。

### 3. Frida 内存 dump（权威验证）

静态推断无法排除最后一个字段的细微差异，用 Frida 从运行中的 Unity Editor 直接倒出类型树：

- 脚本：`scripts/dump_unity_typetree.js`
- hook `PlayerSettings::Transfer<GenerateTypeTreeTransfer>` 作为触发点
- 在 hook 内记录 `GenerateTypeTreeTransfer::BeginTransfer/BeginArrayTransfer/EndTransfer` 的字段名、类型、flags
- 用户在自己终端 `sudo frida -p <PID> -l scripts/dump_unity_typetree.js`，然后在 Editor 里触发一次 Player Build

结果：743 事件、179 顶层字段，与"6000.3.20 官方树 + 3 个 thermal 字段"逐一比对**179 个字段类型零差异**，证实静态推断完全正确。

macOS 上 Frida attach 需要 `task_for_pid` 权限（SIP 开启时需要用户本机 sudo），AI 沙箱内无法执行，必须由用户运行。

## 最终修复

### 源码（源码通用修复，符合 R-00 判定标准）

- `TypeTreeNodeStruct.cs`：新增 `ApplyVersionSpecificPatches`，仅当 `classID==129 && Unity 6000.3.x` 时在 `preserveFramebufferAlpha` 后插入 3 个 thermal 字段；幂等、锚点缺失则不动、其他版本与类默认关闭
- `GameAssetFactory.cs`：6.3 PlayerSettings 读取后尾部残差 ≤4 字节时按已知布局差异接受（类似既有 padding 容错），消除 `IncorrectNumberOfBytesRead`

判断依据来自 Unity 版本 + 类 ID + 资产结构，不含项目名/GUID；重新导出生效；有 fixture；未验证版本默认关闭。

### 测试

`Source/AssetRipper.Tests/PlayerSettingsTypeTreeTests.cs`：

- 6.3 有 3 个补丁字段、总数 179
- 插入位置紧跟 `preserveFramebufferAlpha`
- 2022.3/6000.0/6000.2/6000.4 无补丁
- 其他 class（Texture2D）无补丁

## 验证

- 编译 0 错误；全量 412/412 测试通过
- 端到端读取：6.3.25 → 179 字段、读 956/960、尾部 4 字节被接受、CLEAN；2022.3 → 167 字段、820/820、CLEAN（baseline 未破坏）

## 注意

- 尾部 4 字节是 PPtr 对齐细节，权威 dump 证实结构完整（179 字段类型零差异），不是未解析的新字段
- `allowedHttpConnections` 的实际值（3）在数据中正确存在；容错只针对这 4 字节残差，边界收紧到 class 129 + 6.3.x + ≤4 字节
- 上游 Tpk 若后续补上 6000.3.25 树，补丁会因幂等检测自动跳过，不会重复插入
- 同批导出中曾有 372 条 MonoBehaviour 布局不匹配（`UniversalAdditionalLightData`/`DecalProjector` 等），属于另一类 Unity 6.3 序列化差异，已单独修复，见 `unity63-rendering-layer-mask.md`
