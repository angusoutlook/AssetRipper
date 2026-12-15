# 导出工程中 Unity 官方 Package DLL 的迁移

- 记录日期：2026-12-12
- 适用：AssetRipper 导出的 Unity 工程（demo3）
- 原则：游戏包里的 Unity 官方 DLL 是 Player 构建，缺少 Editor 分支；应在 Editor 工程中恢复正式 Package，并把资产脚本引用从 DLL GUID 改到包源码 GUID

## 已完成的迁移

### 包依赖

`Packages/manifest.json` 已加入：

```json
"com.unity.render-pipelines.universal": "14.0.12",
"com.unity.inputsystem": "1.7.0",
"com.unity.textmeshpro": "3.0.9",
"com.unity.timeline": "1.7.7",
"com.unity.visualeffectgraph": "14.0.12",
"com.unity.2d.animation": "9.2.0",
"com.unity.2d.common": "8.1.0",
"com.unity.2d.spriteshape": "9.1.0",
"com.unity.ai.navigation": "1.1.6",
"com.unity.collections": "2.6.8",
"com.unity.memoryprofiler": "1.1.6",
"com.unity.profiling.core": "1.0.2",
"com.unity.visualscripting": "1.9.4"
```

### 已移除的导出 DLL

- URP / ShaderGraph / Recorder / Burst / Mathematics / UnityEngine.UI（详见 `urp-fullscreen-pass-destroy-edit-mode.md`）
- `Unity.InputSystem.dll`、`Unity.InputSystem.ForUI.dll`（详见 `input-system-player-dll-editor-update-type.md`）
- `Unity.TextMeshPro.dll`
- `Unity.Timeline.dll`
- `Unity.VisualEffectGraph.Runtime.dll`
- `Unity.2D.Animation.Runtime.dll`
- `Unity.2D.Common.Runtime.dll`
- `Unity.2D.IK.Runtime.dll`
- `Unity.2D.SpriteShape.Runtime.dll`
- `Unity.AI.Navigation.dll`
- `Unity.Collections.dll`
- `Unity.Collections.LowLevel.ILSupport.dll`
- `Unity.MemoryProfiler.dll`
- `Unity.Profiling.Core.dll`
- `Unity.VisualScripting.Antlr3.Runtime.dll`
- `Unity.VisualScripting.Core.dll`
- `Unity.VisualScripting.Flow.dll`
- `Unity.VisualScripting.State.dll`
- `Unity.InternalAPIEngineBridge.001.dll`（与 `com.unity.2d.common` 包的 `InternalBridgeDef.asmdef` 同名）
- demo4 于 2026-12-13 按同类清单手工删除 33 种可迁移官方 Player DLL 及 `.meta`（共 66 个文件）；删除后剩余 DLL 52 个，可迁移残留 0，`Unity.2D.Tilemap.Extras` 与 15 个 `Unity.Services.*` 白名单 DLL 保留。`AuxiliaryFiles/GameAssemblies` 未改，可作为回滚来源。

### 脚本引用迁移

使用 Unity 的 MD4 script fileID 算法从 DLL 类型名反算旧 fileID，再映射到包源码 GUID（`fileID: 11500000`）。

| 类别 | 类型数 | 影响文件/替换数 |
|---|---:|---:|
| URP | 8 | 7 个设置资产 + 148 个场景/预制体 |
| UGUI | 21 | 334 个场景/预制体/资产 + 6 个动画文件 |
| Input System | 5 | 47 个文件 |
| TextMeshPro | 6 | 174 个文件，1436 处替换 |
| Timeline | 2 | 4 个文件，8 处替换 |
| Visual Effect Graph | 1 | 1 个文件 |

校验：这些旧 DLL GUID 残留均为 0。

## 暂缓项

### Unity.2D.Tilemap.Extras.dll

- 核心 Tilemap 已由 `com.unity.modules.tilemap` 提供。
- `Unity.2D.Tilemap.Extras.dll` 对应 `com.unity.2d.tilemap.extras`，其中：
  - `RuleTile` 29 处引用，可映射到包源码；
  - `WeightedRandomTile` 3 处引用，但本机 `com.unity.2d.tilemap.extras@3.1.3` 包源码里没有 `WeightedRandomTile.cs`。
- 为避免 3 个 Tile 资产丢脚本，暂时保留该 DLL，不强行包化。

### Unity.Services.*

`Assets/Scripts` 中有 5 个脚本直接引用 `Unity.Services.Analytics` / `Unity.Services.Core`。当前仍保留导出的 Unity Services DLL，未贸然换成高版本 UGS 包（API 变化较大）。若要迁移，需要确认游戏原始 UGS 版本后逐个验证。

## 保留的第三方 DLL

Mirror、UniTask、FMOD、Heathen/Steamworks、AstarPathfinding、Febucci、XNode、SingularityGroup.HotReload、OpenAI.Runtime、Telepathy、kcp2k 等第三方 DLL 暂保留。

## 下一步

1. 完全关闭 Unity。
2. 删除 `Library`。
3. 重新打开工程，让 Package Manager 解析全部依赖。
4. 若 Tilemap Extras 或 Services 引发 Editor 错误，再按对应包版本单独处理。

## Cinemachine 3.1.6：dummy DLL 导致 Timeline track 无效 Playable（2026-12-15）

- 适用 Unity 版本：`6000.3.25f1`；包版本：Cinemachine 3.1.6、Splines 2.9.1。
- 现象：打开 Timeline 时 `Track Cinemachine Track of type Unity.Cinemachine.CinemachineTrack has no notifications and returns an invalid mixer Playable`。
- 根因：导出的 `Unity.Cinemachine.dll` 与 `Unity.Splines.dll` 是 Player 版 dummy DLL，保留类型/方法签名但方法体为空；`CinemachineTrack.CreateTrackMixer` 返回默认 `Playable`，因此无效。不是场景或 Timeline 资产损坏。
- 产物级处理（按 R-00，只用于当前导出）：
  - 从本机缓存的 Cinemachine 3.1.6 / Splines 2.9.1 包取得 13 个脚本的 `.cs.meta` GUID。
  - 把 148 处 Cinemachine script 引用和 9 处 Splines 引用从旧 DLL GUID + MD4 fileID 改为包源码 GUID + `fileID: 11500000`。M 脚本映射按 `namespace + class` 的 MD4 fileID 反算类名，不能按资产名猜。
  - `Packages/manifest.json` 增加 `com.unity.cinemachine: 3.1.6` 与 `com.unity.splines: 2.9.1`；删除 `Assets/Plugins/Unity.Cinemachine.dll/.meta` 与 `Unity.Splines.dll/.meta`，避免与包类型冲突。
- 验证：旧 DLL GUID 残留 0；Plugins 仅剩 `System.Runtime.CompilerServices.Unsafe.dll` 与 `__Generated.dll`；包源码 `CinemachineTrack.CreateTrackMixer` 确认返回 `ScriptPlayable<CinemachinePlayableMixer>`。
- 这是当前产物的手工迁移，未在 AssetRipper 源码中按“第三方包 DLL → 对应包源码”做通用规则；若要源码化需新 fixture 与 R-00 评估。
