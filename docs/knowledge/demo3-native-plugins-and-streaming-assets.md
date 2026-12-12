# demo3 运行 Intro 缺少原生插件与 StreamingAssets

- 记录日期：2026-12-12
- 适用：AssetRipper 导出的 Unity 工程运行场景时报 `DllNotFoundException`
- 状态：已通过从原游戏复制原生插件和 StreamingAssets 修复

## 现象

打开 `Intro.unity` 并运行后，Console 报：

```text
DllNotFoundException: steam_api
Steamworks.SteamAPI.RestartAppIfNecessary
HeathenEngineering.SteamworksIntegration...
```

```text
DllNotFoundException: fmodstudio
FMOD.Studio.System.create
SoundManager.Awake
FMODUnity.StudioListener.OnEnable
```

```text
[ServicesCore]: An error occured while trying to get the project configuration for services.
Could not find a part of the path ".../Assets/StreamingAssets/UnityServicesProjectConfiguration.json".
```

以及：

```text
Failed to initialize relay network access: steam_api ...
Mirror.FizzySteam.FizzySteamworks:InitRelayNetworkAccess()
```

## 根因

AssetRipper 导出了托管 DLL 和资源对象，但**不会自动复制游戏包里的原生插件目录和 StreamingAssets**。

原游戏中实际存在：

```text
Sephiria.app/Contents/PlugIns/steam_api.bundle
Sephiria.app/Contents/PlugIns/fmodstudio.bundle
Sephiria.app/Contents/PlugIns/resonanceaudio.bundle
Sephiria.app/Contents/PlugIns/AppleEventIntegration.bundle
Sephiria.app/Contents/PlugIns/HotReloadNativeHelper.dylib
Sephiria.app/Contents/PlugIns/lib_burst_generated.bundle
```

以及：

```text
Sephiria.app/Contents/Resources/Data/StreamingAssets/
```

导出的工程里缺少这些，导致托管 DLL 找不到 native 实现，Unity Services 找不到配置文件。

## 已做修复

从原游戏复制：

1. 原生插件到 `Assets/Plugins/`
   - `steam_api.bundle`
   - `fmodstudio.bundle`
   - `resonanceaudio.bundle`
   - `AppleEventIntegration.bundle`
   - `HotReloadNativeHelper.dylib`
   - `lib_burst_generated.bundle`（导出工程已有，保留）

2. 完整 StreamingAssets 到：
   ```text
   exports/sephiliria-demo3/ExportedProject/Assets/StreamingAssets/
   ```
   包括：
   - `UnityServicesProjectConfiguration.json`
   - `Master.bank`
   - `Master.strings.bank`
   - `Localization/*.json`

原生库是 universal binary，包含 `x86_64` 和 `arm64`，可在 Apple Silicon Unity Editor 中使用。

## 仍然可能存在的外部依赖

- Steamworks 仍需要 Steam 客户端运行，并且游戏 App ID 可用；没有 Steam 时 `steam_api` 相关初始化仍可能报错。
- FizzySteamworks / Mirror relay 初始化也依赖 Steam 客户端。
- FMOD bank 文件已复制到 StreamingAssets，但音频能否正常播放还取决于 FMOD Studio 设置与 bank 加载路径是否一致。

## FMOD 设置资产文件名问题

补齐原生库后，日志又出现大量：

```text
[FMOD] Cannot find integration settings, creating default settings
NullReferenceException in FMODUnity.RuntimeManager.Initialize()
Rethrow as SystemNotInitializedException: [FMOD] Initialization failed
```

原因不是 `fmodstudio.bundle`，而是 FMODUnity 用：

```csharp
Resources.Load("FMODStudioSettings")
```

按**文件名**查找主设置资产。

导出工程里：

- `Resources/fmodstudiosettings.asset` 实际是 `PlatformWebGL`
- 真正的主设置是 `Resources/FMODStudioSettings_3.asset`，类型 `FMODUnity.Settings`
- 因为文件名多了 `_3`，`Resources.Load("FMODStudioSettings")` 找不到主设置，于是创建了默认空设置，随后 `RuntimeManager.Initialize()` 空引用刷屏

修复：

- `FMODStudioSettings_3.asset` / `.meta` → `FMODStudioSettings.asset` / `.meta`
- 原 `fmodstudiosettings.asset` / `.meta` → `fmodstudiosettings_webgl.asset` / `.meta`
- GUID 保持不变，主设置里对 11 个 Platform 子资产的引用不受影响
- 旧路径引用检查为 0

## FMOD 平台列表被清空的问题

主设置文件名修正后，日志不再出现 `Cannot find integration settings`，但仍报：

```text
NullReferenceException at FMODUnity.RuntimeManager.Initialize() [0x00016]
SystemNotInitializedException: [FMOD] Initialization failed
```

IL 显示 `0x00016` 处是：

```il
currentPlatform = Settings.Instance.FindCurrentPlatform();
currentPlatform.get_SampleRate();
```

也就是 `FindCurrentPlatform()` 返回了 null。

原因：`FMODUnity.Settings.OnEnable()` 会调用 `PopulatePlatformsFromAsset()`：

1. 先 `Platforms.Clear()`
2. 再 `Resources.LoadAll<Platform>("FMODStudioSettings")`

在原 Unity 项目里，平台对象是同一资源文件里的子资产，`LoadAll` 能取回。
但 AssetRipper 把它们拆成独立文件后，`LoadAll("FMODStudioSettings")` 取不到平台对象，导致平台列表被清空。

主设置 YAML 里其实已经序列化了 11 个 Platform 引用，并且这 11 个 GUID 都能解析到对应 `.asset`。所以修复方式是：

- 对 `FMODUnity.dll` 做 IL 补丁，把 `Settings.PopulatePlatformsFromAsset()` 改成直接 `ret`
- 这样不再清空/重填平台列表，直接使用主设置里已反序列化的平台引用
- 已同步到：
  - `ExportedProject/Assets/Plugins/FMODUnity.dll`
  - `AuxiliaryFiles/GameAssemblies/FMODUnity.dll`
- 两份 DLL MD5 一致
- `ikdasm` 验证方法体只剩 `IL_0000: ret`

## 验证状态

用于观察 `PopulatePlatformsFromAsset()` 修复效果的日志生成于 `2026-12-12 21:26:42`，而 `FMODUnity.dll` 补丁写入时间是 `2026-12-12 21:28:37`。因此该日志仍然是补丁前状态，不能用于判断补丁是否生效。

该补丁前日志中的错误统计：

```text
NullReferenceException:          2429
SystemNotInitializedException:   2428
FMODUnity.RuntimeManager.Initialize: 2428
Steam initialization error lines: 2
```

所有异常都是 FMOD 初始化失败链，`NullReferenceException` 由 `SystemNotInitializedException` 包装；没有看到其他新的异常类型。

下一步需要完全关闭并重开 Unity，让新的 `FMODUnity.dll` 被加载，再提供新日志验证。

## FMOD bank 路径问题

平台列表修复后的日志不再出现 FMOD 初始化空引用，但出现：

```text
BankLoadException: [FMOD] Could not load bank 'AnimalFarmFMOD/Build/Desktop/Master.strings.bank' : ERR_FILE_NOTFOUND
```

FMOD PlayInEditor 的 bank 路径来自：

```text
Settings.sourceBankPath + Platform.BuildDirectory
```

主设置里：

```yaml
sourceBankPath: AnimalFarmFMOD/Build
```

运行时拼接出：

```text
AnimalFarmFMOD/Build/Desktop/Master.strings.bank
```

但导出的原游戏只在 StreamingAssets 根目录带：

```text
Master.bank
Master.strings.bank
```

因此 Editor 找不到 nested 路径。

修复：同时复制到两个可能被查找的位置：

```text
ExportedProject/AnimalFarmFMOD/Build/Desktop/
ExportedProject/Assets/StreamingAssets/AnimalFarmFMOD/Build/Desktop/
```

每个目录包含：

```text
Master.bank
Master.strings.bank
```

## URP Core 脚本断链

移除导出的 `Unity.RenderPipelines.Core.Runtime.dll` 后，日志出现：

```text
The referenced script (Unknown) on this Behaviour is missing!
```

扫描发现旧 GUID：

```text
57c9a3e5193e26c4b968cc86e528416d
```

仍有 34 种脚本 fileID 引用，主要是：

- `UnityEngine.Rendering.Volume`
- `UnityEngine.Rendering.VolumeProfile`
- `UnityEngine.Rendering.UI.DebugUIHandler*`

这些应该改指向 `com.unity.render-pipelines.core@14.0.12` 包源码。使用 Unity MD4 script fileID 算法批量迁移：

```text
95 replacements in 32 files
```

校验：

```text
旧 URP Core DLL GUID 残留：0
missing script signatures: 0
```

## 画面白块 / UI 不可见

FMOD、脚本断链和启动流程修好后，游戏可以进入 Title 并有音乐，但画面仍有大块白色/黑色、UI 文字不明显。原因不是灯光或相机，而是前面为了可编译而采用的 shader fallback：

- 所有 71 个导出 shader 的活动程序都输出 `fixed4(1,1,1,1)`
- 材质仍引用这些导出 shader GUID
- 因此 Sprite/UI/TMP 材质全部变成白色或丢失原效果

修复方式：新增一个可采样贴图的 fallback shader：

```text
Assets/Shader/AssetRipper/TexturedUnlitFallback.shader
guid: 9b0d4a8f0e4b4b0b9c6a2d9d5f1e7a33
```

然后按 shader 名称重映射材质引用：

- 包内同名 URP shader：34 个，直接改为对应包 shader GUID
- `Shader Graphs/Sprite*` / `Solutena/URP/Sprite*`：18 个，改为 `Universal Render Pipeline/2D/Sprite-Unlit-Default`
- `UI/*` / `TextMeshPro/*` / `Solutena/UI/*`：11 个，改为内置 `UI/Default`
- 其他特殊/隐藏 shader：8 个，改为新的 `AssetRipper/Textured Unlit Fallback`

结果：

```text
changed files: 197
remaining refs to exported white shaders: 0
```

注意：这不是原始 shader 语义恢复，只是让贴图和 UI 尽量可见；自定义 Shader Graph 特效仍可能和原游戏不同。

### 8 个特殊 shader 明细

被归为“特殊/隐藏 shader → 新贴图 fallback”的共 8 个：

```text
Hidden/Shader Graph/FallbackError
Hidden/VFX/DarkCloudRange/System/Output Particle Quad
Hidden/VFX/Empty
Hidden/VoxelizeShader
Shader Graphs/FS-Distortion
Shader Graphs/FS-Glitch
Shader Graphs/Fog
Shader Graphs/TitleWaterReflection
```

当时对应 8 处引用：

```text
Assets/Material/Distortion.mat
Assets/Material/Glitch.mat
Assets/Material/Hidden_VFX_DarkCloudRange_System_Output Particle Quad.mat
Assets/Material/ReverseDistortion.mat
Assets/Material/Shader Graphs_Fog.mat
Assets/Material/TitleWater.mat
Assets/MonoBehaviour/RuntimeResources.asset
ProjectSettings/VFXManager.asset
```

分类：

```text
Shader Graph 特效：4
VFX / 内部 shader：3
FallbackError：1
```

### 内置 UI/Default 的 PPtr 类型错误

第一次重映射时把 `UI/*`、`TextMeshPro/*`、`Solutena/UI/*` 指向了内置 shader：

```yaml
m_Shader: {fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}
```

重新打开 Unity 后出现大量：

```text
PPtr cast failed when dereferencing! Casting from Material to Shader at FileID 10754!
UnityEditor.EditorApplication:Internal_RestoreLastOpenedScenes ()
```

原因：`fileID: 10754` 在这个内置资源环境里被解析成 Material，不是 Shader；把它放进 `m_Shader` 字段会导致 PPtr 类型强制转换失败。

修复：

- 仅替换 `m_Shader` 字段中的该引用
- 全部改为工程内的：
  ```yaml
  m_Shader: {fileID: 4800000, guid: 9b0d4a8f0e4b4b0b9c6a2d9d5f1e7a33, type: 3}
  ```
- 共替换 35 个文件的 35 处引用
- 保留 `ProjectSettings/GraphicsSettings.asset` 里的：
  ```yaml
  m_SpritesDefaultMaterial: {fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}
  ```
  因为那里需要的是默认 Sprite Material，不是 Shader。

校验：

```text
m_Shader 使用内置 fileID 10754：0
工程内 fallback shader 总引用：43
```

## 结论

这次的错误不是脚本编译问题，而是导出工程缺少原生插件、数据文件，以及 FMOD 主设置资产文件名/子资产结构不符合运行时查找规则。已按原游戏内容补齐、修正主设置文件名，禁用会导致平台列表被清空的 `PopulatePlatformsFromAsset()`，补齐 FMOD bank 的嵌套查找路径，把 URP Core 脚本引用迁移到 Package 源码，把白色 shader fallback 改为可显示贴图/UI 的 shader 引用，并修复内置 `fileID 10754` 的 PPtr 类型错误。运行前请确认 Steam 客户端已启动。
