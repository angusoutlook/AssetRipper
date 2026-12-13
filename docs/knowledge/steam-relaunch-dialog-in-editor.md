# Editor 中 Steam 弹出 Launch Game with custom arguments

- 记录日期：2026-12-12
- 适用：AssetRipper 导出工程在 Unity Editor 中运行 `Intro.unity`
- 状态：已通过移除 Steamworks 的 Restart 调用修复

## 现象

点击 Play 后，Steam 客户端弹出：

```text
Launch Game with custom arguments
Sephiria Demo is attempting to launch with optional parameters shown below:
'-projectpath' '.../ExportedProject' '-acceptSoftwareTermsForThisRunOnly' ... '-accessToken' ...
```

弹窗里包含 Unity Editor 的 `-projectpath`、Steam 会话 ID、access token 等参数。

**必须点 Cancel，不要点 Continue。** 这是 Steam 认为游戏需要通过客户端以这些参数重新启动；access token 也不应被复制或分享。

## 根因

`Intro.unity` 的 `SteamManager` GameObject 上挂了 Heathen Steamworks 的：

```text
SteamworksBehaviour
```

其初始化链路是：

```text
SteamworksBehaviour.OnEnable()
  → SteamSettings.Initialize()
  → API.App.Client.Initialize(...)
  → SteamAPI.RestartAppIfNecessary(appId)
```

在真实游戏 Player 中，`RestartAppIfNecessary` 用来确保游戏是通过 Steam 客户端启动的。
但在 Unity Editor 中，当前进程其实是 Unity，不是最终游戏 Player，所以 Steam 会把它理解成：

> Sephiria Demo 请求用这些自定义参数启动

于是弹出“Launch Game with custom arguments”。

`SteamManager.cs` 里也有一处：

```csharp
SteamAPI.RestartAppIfNecessary(AppId_t.Invalid)
```

它可能在 UI 访问 `SteamManager.Initialized` 时lazy创建 `SteamManager` 并再次触发。

## 修复

不能简单禁用 `SteamworksBehaviour`，因为 `IntroScene` 会等待 `App.Initialized` / `App.HasInitializationError` 状态；直接禁用组件会让 Intro 卡在等待阶段。

最终处理：

1. 对 `Heathen.Steamworks.dll` 做 IL 补丁，把 `API.App.Client.Initialize` 中的：

   ```il
   call bool SteamAPI::RestartAppIfNecessary(AppId_t)
   ```

   改为：

   ```il
   pop
   ldc.i4.0
   ```

   让“是否需要重启”永远返回 false，后续的 `SteamAPI.Init()` 和初始化状态逻辑继续正常执行。**必须先弹掉原调用参数**：新版程序集在 `call` 前压入了 `AppId_t`，只写 `ldc.i4.0` 会让参数残留在求值栈，并在方法 `ret` 处触发 `InvalidProgramException`。旧版调用点若本来没有压栈，才可以直接写 `ldc.i4.0`；必须按实际 IL 栈状态判断，不能固定套用。

2. 对反编译出的 `SteamManager.cs` 加 Editor 保护：
   ```csharp
#if !UNITY_EDITOR
   if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
   {
       Application.Quit();
       return;
   }
#endif
   ```

3. 保持 Intro 场景中的 `SteamworksBehaviour` 启用，不改变 `IntroScene` 的状态机。

## 已应用

- `exports/sephiliria-demo3/ExportedProject/Assets/Plugins/Heathen.Steamworks.dll`
- `exports/sephiliria-demo3/AuxiliaryFiles/GameAssemblies/Heathen.Steamworks.dll`
- `exports/sephiliria-demo3/ExportedProject/Assets/Scripts/Assembly-CSharp/SteamManager.cs`
- `exports/sephiliria-demo4/ExportedProject/Assets/Plugins/Heathen.Steamworks.dll`（2026-12-13，使用 demo3 已验证补丁版本恢复并同步）
- `exports/sephiliria-demo4/AuxiliaryFiles/GameAssemblies/Heathen.Steamworks.dll`
- `exports/sephiliria-demo4/ExportedProject/Assets/Scripts/Assembly-CSharp/SteamManager.cs`（`RestartAppIfNecessary` 已包在 `#if !UNITY_EDITOR` 内）
- `exports/sephiliria-demo5/ExportedProject/Assets/Plugins/Heathen.Steamworks.dll`（2026-12-13，新版程序集使用 `pop; ldc.i4.0`，修复 `IL_0302: ret` 的 `InvalidProgramException`）
- `exports/sephiliria-demo5/AuxiliaryFiles/GameAssemblies/Heathen.Steamworks.dll`
- `exports/sephiliria-demo5/ExportedProject/Assets/Scripts/Assembly-CSharp/SteamManager.cs`

校验：

```text
ikdasm Heathen.Steamworks.dll | grep RestartAppIfNecessary
```

结果为 0。

## 仍然需要注意

- Steam 客户端仍需要运行，否则 `SteamAPI.Init()` 会失败，但这不会再通过弹窗重启 Unity。
- 弹窗中的 access token 是敏感信息，不要复制到日志或分享。
