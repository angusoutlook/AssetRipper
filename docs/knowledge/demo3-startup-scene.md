# demo3 启动场景与游戏启动流程

- 记录日期：2026-12-12
- 适用：AssetRipper 导出的 `exports/sephiliria-demo3/ExportedProject`

## 启动场景

`ProjectSettings/EditorBuildSettings.asset:7-16` 中的 Build Settings 顺序：

1. `Assets/Scenes/Intro.unity`
2. `Assets/Scenes/Title.unity`
3. `Assets/Scenes/MainWorld.unity`

正式 Build 时第一个启动的是 **`Intro.unity`**。

注意：Unity Editor 按 Play 默认播放“当前打开的场景”，不是 Build Settings 第一个场景。要复现原游戏启动，需要打开 `Intro.unity` 再按 Play。

## 各场景作用

| 场景 | 作用 |
|---|---|
| `Intro.unity` | Steam/Workshop 初始化、存档判断、决定进入标题还是直接新游戏 |
| `Title.unity` | 标题菜单、角色创建、开始游戏 |
| `MainWorld.unity` | 游戏本体场景 |

## Intro 的启动逻辑

`Intro.unity` 的 `Camera` 对象挂了 `IntroScene`：

- 对象：`Assets/Scenes/Intro.unity:166-183`
- 脚本引用：`Assets/Scenes/Intro.unity:1123`
- 场景里配置 `nextSceneTimer.time = 5`

`Assets/Scripts/Assembly-CSharp/IntroScene.cs:12-99` 的流程：

1. 等待 `NetworkManager.singleton` 出现。
2. 等 5 秒计时器。
3. 检查 Steam 初始化和 Workshop loader 状态。
4. 根据默认存档决定下一步：
   - 有存档：打印 `Go To Title`，执行 `SceneManager.LoadScene("Title")`（`IntroScene.cs:80`、`:90`）。
   - 无存档：创建默认存档和 TMP 存档，设置 `FakeTitle = true`，然后直接调用 `NetworkManager.singleton.StartHost()`（`IntroScene.cs:93-97`）。

如果 Steam 没有初始化，代码会打印：

```text
Steam 초기화 안됨
```

然后继续走后续流程，不会卡死在 Intro。

## 直接打开其他场景的风险

- 直接打开 `Title.unity`：可以看标题界面和 UI，适合调试 UI。
- 直接打开 `MainWorld.unity`：不推荐。MainWorld 依赖 Intro/Title 阶段创建的 `Managers`、`NetworkManager`、存档状态等，直接播放可能出现 missing singleton 或空引用。

## 推荐验证方式

1. 打开 `Assets/Scenes/Intro.unity`。
2. 按 Play。
3. 等约 5 秒。
4. 观察是否正确进入 `Title`，或在无存档时直接 StartHost。
