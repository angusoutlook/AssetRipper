# FMOD 主设置、平台列表与 bank 路径问题

- 记录日期：2026-12-12
- 适用：AssetRipper 导出 Unity 工程运行 Intro / 播放 FMOD 音频时

## 四个独立问题

### 1. 主设置文件名

FMODUnity 通过 `Resources.Load("FMODStudioSettings")` 按文件名查找主设置。导出工程中：

- `Resources/fmodstudiosettings.asset` 实际是 `PlatformWebGL`；
- 真正的主设置是 `Resources/FMODStudioSettings_3.asset`。

因此运行时找不到主设置，创建默认空设置，随后 `RuntimeManager.Initialize()` 空引用。

处理：

- `FMODStudioSettings_3.asset` / `.meta` → `FMODStudioSettings.asset` / `.meta`；
- 原小写文件 → `fmodstudiosettings_webgl.asset`；
- GUID 保持不变，11 个 Platform 子资产引用不受影响。

macOS 大小写不敏感时必须先移走小写平台资产，再改名主设置，否则会互相覆盖。

### 2. 平台列表被清空

主设置文件名修好后仍报：

```text
NullReferenceException at FMODUnity.RuntimeManager.Initialize() [0x00016]
```

IL 显示 `FindCurrentPlatform()` 返回 null。原因是 `Settings.OnEnable()` 调用 `PopulatePlatformsFromAsset()`：先清空 `Platforms`，再用 `Resources.LoadAll<Platform>("FMODStudioSettings")` 重填；AssetRipper 拆成独立文件后 LoadAll 取不到平台。

处理：对 `FMODUnity.dll` 做 IL patch，把 `PopulatePlatformsFromAsset()` 改成直接 `ret`，保留主设置 YAML 中已序列化的 11 个 Platform 引用。

### 3. bank 嵌套路径

平台列表修好后出现：

```text
BankLoadException: ... AnimalFarmFMOD/Build/Desktop/Master.strings.bank not found
```

FMOD PlayInEditor 路径来自 `Settings.sourceBankPath + Platform.BuildDirectory`，而原游戏只在 StreamingAssets 根目录带 bank。

处理：把 `Master.bank` / `Master.strings.bank` 同时复制到：

```text
ExportedProject/AnimalFarmFMOD/Build/Desktop/
ExportedProject/Assets/StreamingAssets/AnimalFarmFMOD/Build/Desktop/
```

### 4. 新版 DLL 的平台父级链接空引用

新版 `FMODUnity.dll` 的 `Settings.OnEnable()` 在 `PopulatePlatformsFromAsset()` 之后仍会遍历 `Platforms` 并调用 `Settings::LinkPlatform(FMODUnity.Platform)`。导出的主设置可能带空平台条目，`LinkPlatformToParent()` 对 null 调用 `get_ParentIdentifier()` 会抛：

```text
NullReferenceException
FMODUnity.Settings.LinkPlatformToParent (FMODUnity.Platform platform)
FMODUnity.Settings.LinkPlatform (FMODUnity.Platform platform)
System.Collections.Generic.List`1[T].ForEach (System.Action`1[T] action)
FMODUnity.Settings.OnEnable ()
```

处理：在 `Settings::LinkPlatform(FMODUnity.Platform)` 方法体前加空值保护，原方法体保留：

```il
ldarg.1
brfalse.s <method ret>
```

非空平台仍执行 `LinkPlatformToParent` 与 `DeclareRuntimePlatforms`；空条目直接跳过。demo5 的新版程序集需要该补丁，旧的 `PopulatePlatformsFromAsset() -> ret` 补丁不足以覆盖这条新增调用链。

如果 `Platforms` 列表里仍有空条目，父平台查找还会进入 `Settings::FindPlatform(System.String)` 并对 null 调用 `get_Identifier()`。因此同一批导出还要在 `FindPlatform` 循环读取 `Current` 后加入：

```il
ldloc.1
brfalse.s <MoveNext>
```

非空条目的匹配逻辑保持不变。

## 验证

- `Cannot find integration settings` 消失。
- `RuntimeManager.Initialize()` 空引用消失。
- bank 嵌套路径可找到。
- 新版 `LinkPlatform` 的静态 IL 顺序为 `ldarg.1 → brfalse.s → 原方法体`。
- 新版 `FindPlatform` 在 `get_Identifier()` 前有 `ldloc.1 → brfalse.s → MoveNext` 空值跳过。

## 注意

文件名交换、IL patch 和 bank 文件放置是导出产物级修补，重新导出需要重新应用。源码侧做 `Resources.Load` 字符串扫描与 bank 路径诊断：从序列化字段读取路径值，报告工程根和 StreamingAssets 下是否存在，不自动改写 game-specific 路径。

demo5 应用记录（2026-12-13）：主设置文件名已交换，`FMODUnity.dll` 同时应用 `PopulatePlatformsFromAsset() -> ret`、`LinkPlatform` 空值保护与 `FindPlatform` 空条目跳过；`Assets/Plugins` 和 `AuxiliaryFiles/GameAssemblies` 两份副本一致。运行中如仍出现平台相关日志，应以 Unity Console 的新堆栈为准，不再复用旧版 demo3/demo4 的结论。
