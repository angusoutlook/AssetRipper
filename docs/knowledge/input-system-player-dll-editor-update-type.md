# Input System Player DLL 在 Editor 下报 Unrecognized InputUpdateType

- 记录日期：2026-12-12
- 适用：AssetRipper 导出工程，打开场景时 Unity Editor Console 刷 `Unrecognized InputUpdateType: Editor`
- 状态：已知兼容问题；已通过恢复 Input System 包修复

## 现象

打开 `Intro.unity` 或进入 Editor 更新循环后，Console 大量刷：

```text
ArgumentException: Unrecognized InputUpdateType: Editor
Parameter name: updateType
UnityEngine.InputSystem.LowLevel.InputStateBuffers.GetDoubleBuffersFor (UnityEngine.InputSystem.LowLevel.InputUpdateType updateType)
UnityEngine.InputSystem.LowLevel.InputStateBuffers.SwitchTo (...)
UnityEngine.InputSystem.InputManager.OnBeforeUpdate (...)
UnityEngine.InputSystem.InputManager.OnUpdate (...)
ArgumentException during event processing of Editor update; resetting event buffer
```

## 根因

导出工程里原先是游戏包中的 Player 版：

```text
Assets/Plugins/Unity.InputSystem.dll
Assets/Plugins/Unity.InputSystem.ForUI.dll
```

`monodis --assembly` 显示导出 DLL 版本为 `1.7.0.0`。

Unity Editor 会用 `InputUpdateType.Editor` 驱动 Input System，这是 Editor 专用路径；游戏 Player 构建里的 DLL 只包含 Player 可用路径。Unity Editor 加载 Player DLL 后，Input System 无法识别 Editor 更新类型，于是在每帧事件处理中抛异常并重置输入缓冲区。

这和 URP 的 `Destroy` 警告属于同一类问题：Player DLL 缺少 Editor 专用分支/程序集。

## 最终修复

按方案 A 恢复正式包：

1. `Packages/manifest.json` 加入：
   ```json
   "com.unity.inputsystem": "1.7.0"
   ```

2. 从 `Assets/Plugins` 删除：
   - `Unity.InputSystem.dll`
   - `Unity.InputSystem.ForUI.dll`
   - 对应 `.meta`

3. 将旧 DLL 的脚本引用迁移到 Input System 包源码 GUID（`fileID: 11500000`）。共 5 种脚本类型、47 个文件：

   | 类型 | 包脚本 GUID |
   |---|---|
   | `InputActionReference` | `fc1515ab76e54f068e2f2207940fab32` |
   | `InputSystemUIInputModule` | `01614664b831546d2ae94a42149d80ac` |
   | `PlayerInput` | `62899f850307741f2a39c98a8b639597` |
   | `InputActionAsset` | `39fa3d8997a24136984ca6e2c99902bc` |
   | `InputSettings` | `c46f07b5ed07e4e92aa78254188d3d10` |

   旧 DLL GUID `a7c8ed169960a6d09f38393641221f85` 残留为 0。

## 后续

需要完全关闭 Unity，删除 `Library`，重新打开工程，让 Package Manager 解析 `com.unity.inputsystem@1.7.0` 并重新导入资产。

如果本机无法获取 1.7.0，可以临时改成较新的 1.x 包，但要重新验证脚本 GUID 与序列化字段兼容性；当前选择 1.7.0 是为了贴合游戏 DLL 版本。
