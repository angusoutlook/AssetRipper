# P0 Observation Protocol

- 状态：已定义，等待用户授权执行运行时步骤
- 目标：让参照与导出工程在同一条件下可重复捕获，避免粒子随机性和 Editor/Player 差异污染结论

## 1. 运行环境

| 项目 | 固定值 |
|---|---|
| Unity 版本 | `6000.3.25f1` |
| 场景 | `Assets/Scenes/Oasis/OasisScene.unity` |
| 目标 VFX | `VFXG_Terrain_Sand` |
| 触发事件 | `OnPlay` |
| 起始 seed | `0` |
| Reset seed on play | `1` |
| Game View 分辨率 | `1280 × 720` |
| 时间基准 | 从 `OnPlay` 触发成功开始计时 |
| 观察时间点 | `0.5s`、`1.0s`、`2.0s`、`4.0s` |
| 每点记录 | 实际帧号、截图、compute dispatch 列表、buffer dump 摘要 |
| 相机 | 运行时实际渲染 Game View 的相机；必须记录名称和 transform/FOV |

## 2. 参照 A：原 Unity 工程

路径：

```text
sample/universal3dsample/
```

步骤：

1. 用 Unity `6000.3.25f1` 打开原工程。
2. 打开 `sample/universal3dsample/Assets/Scenes/Oasis/OasisScene.unity`。
3. 进入 Play。
4. 确认实际激活的 Game View 相机，记录名称、位置、旋转、FOV。
5. 在 `0.5s / 1.0s / 2.0s / 4.0s` 捕获 Game View 截图。
6. 若用户允许，使用 Unity Frame Debugger 或 Xcode GPU Capture 记录 compute dispatch / buffer。
7. 若用户允许且原工程可重新编译，尝试 Externalize `VFXG_TerrainSand.vfx` generated shader，保存到 fixture 目录。

## 3. 参照 B：原 IL2CPP player

路径：

```text
sample/builds/universal3dsample-macos-arm64-il2cpp.app
```

用途：最终平台行为参照。若无法启动或无法进入 Oasis 场景，则只保留参照 A，并在 G5 中标注证据不足。

## 4. 目标：导出工程验证副本

路径：

```text
exports/universal3dsample/2-vfx-validation/ExportedProject
```

步骤：

1. 用 Unity `6000.3.25f1` 打开验证副本。
2. 打开 `Assets/Scenes/Oasis/OasisScene.unity`。
3. 进入 Play。
4. 确认 `VFXG_Terrain_Sand` 的 VisualEffect 组件存在且启用。
5. 使用与参照 A 相同的相机视角、分辨率、seed 和事件。
6. 在相同时间点捕获截图、dispatch、buffer dump。
7. P4 前不得修改该副本；P4 时只修改 `#pragma kernel` 对应 `.asset` 的 `source:`。

## 5. P0 冻结阈值

这些阈值用于后续 G5；在 P1 开始前冻结，执行中如需修改必须记录原因。

| 类别 | 硬阈值 | 说明 |
|---|---|---|
| Shader import | 目标 kernel 相关 error = 0 | 其他已知噪声不计入 |
| Dispatch function | 完全一致 | 同一帧中目标 kernel 的 function name 必须与参照一致 |
| Threadgroup / grid | 完全一致，或差异有明确 capture 证据解释 | 不接受“看起来差不多” |
| Integer / uint buffer | 完全一致 | 包括 count、index、flags |
| Float buffer | `abs diff <= 1e-3` 或 `relative <= 1e-3` | 两者满足其一即可；NaN/Inf 状态必须一致 |
| Active particle count | 相对差 <= 1% | seed 固定后应稳定 |
| Screenshot | SSIM >= 0.90 为参考指标 | 最终以人工结构检查为准 |
| 结构性视觉错误 | 0 | 不允许缺失 VFX、黑色方块、整片白屏、明显位置/尺度错误 |
| 稳定性 | 同条件连续 3 次结果一致 | 允许日志时间差，不允许行为差 |

## 6. 用户授权边界

以下操作必须得到用户明确同意后执行：

- 打开 Unity 工程并进入 Play；
- 使用 Xcode GPU Frame Capture；
- 使用 Frida / LLDB attach；
- 在原工程触发 VFX shader externalization；
- 任何对验证副本的写回。

P0 当前只完成静态冻结，不执行上述运行时操作。
