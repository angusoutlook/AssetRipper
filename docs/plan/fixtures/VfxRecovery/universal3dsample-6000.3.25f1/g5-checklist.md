# G5 Checklist：运行时等价验证

- 结论：**未通过；部分证据已取得，视觉/buffer/dispatch 项目被明确阻塞**。
- 重要因果结论：验证副本全黑不是 P4 HLSL 写回造成；未写回 HLSL 的 2 号基线副本也全黑。
- 2026-12-16 补充：把 9 个目标 ComputeShader 改成 `.compute + ComputeShaderImporter.meta` 后，目标 shader import failure 归零，但截图仍与旧验证副本逐字节一致且全黑。详见 `compute-format-validation.md`。

## 已取得的证据

| 检查项 | 状态 | 证据 |
|---|---|---|
| 原工程 Oasis Play 截图 | 通过 | `p5/original/capture_*.png`，5 个时间点，画面为完整 Oasis 场景 |
| 验证副本 Oasis Play 截图 | 已取得但失败 | `p5/validation/capture_*.png`，5 个时间点，全黑 |
| 未写回基线 Oasis Play 截图 | 已取得 | `p5/baseline2/capture_*.png`，5 个时间点，全黑 |
| 黑屏因果 | 通过 | `baseline2` 与 `validation` 同时间点截图 SHA-256 完全相同 |
| VFX property | 通过 | 两侧 `state_*.json` 中 `VFXG_TerrainSand` 的 Alpha、windStrengh、SandColor、Wind_Dir_* 全部一致 |
| 相机一致性 | 通过 | 两侧使用 `Cinematic Physical Camera A`，position/rotation/FOV/depth/cullingMask 一致 |
| Shader/compute/C# 运行时错误 | 失败 | Play 日志出现 `Compute shader ... was not imported correctly`；validation 8,874 条，baseline2 3,266 条，原工程 0 条 |

## 未通过 / 阻塞项

| 检查项 | 状态 | 原因 |
|---|---|---|
| 视觉等价 | 失败 | 原工程 SSIM 对照基线约 0.001；验证副本画面全黑 |
| Buffer diff | 阻塞 | `VisualEffect.GetGraphicsBuffer` 反射调用返回 null；没有取得真实 buffer 内容 |
| Dispatch/threadgroup | 阻塞 | Frida 未捕获 Metal selector；本轮 xctrace 只覆盖启动阶段，未覆盖直接打开的 Oasis Play 采集 |
| G5 总体 | 未通过 | 视觉与 buffer/dispatch 三项都不满足验收门 |

## 截图数据

| 时间点 | baseline2 == validation | SSIM(original, validation) | original mean | validation mean |
|---|---|---:|---:|---:|
| 0s | true | 0.0012 | 116.27 | 0.0 |
| 0.5s | true | 0.0011 | 116.19 | 0.0 |
| 1.0s | true | 0.0012 | 116.29 | 0.0 |
| 2.0s | true | 0.0011 | 116.21 | 0.0 |
| 4.0s | true | 0.0012 | 116.25 | 0.0 |

## 解释

1. 验证副本和未写回基线的截图逐字节一致，说明黑屏与 VFX HLSL 写回无关。
2. property 完全一致，说明场景中的 VFX 参数在导出工程里保留正确。
3. Play 阶段存在大量 compute shader import failure；这既存在于未写回基线，也存在于写回验证副本，说明它是导出工程的既有问题，同时当前写回候选没有消除它。
4. 导出脚本还存在大范围方法体为空：`Assets/Scripts` 61 个文件中 53 个含空方法，约 239/275 个方法体为空；`SceneTransitionManager.cs` 25 个方法为空，原工程这些方法负责 culling mask、场景启用、光照和 RenderSettings 切换。这是 Game View 无法按原工程方式工作的更上层原因。
5. 隐藏 `Screens` 的 fixture-only 对照实验没有恢复画面（基线仍全黑），因此该对象不是根因。
6. 因此不能把 G4 或 G5 标为通过，也不能据此宣称 VFX 运行时效果已经恢复。

## 下一步候选

1. 在用户可交互的 Unity Editor 中直接打开 validation copy 的 OasisScene 并 Play，确认 Game View 是否也全黑；若正常，则 black 是 batchmode 采集问题。
2. 若 Game View 也全黑，先修导出工程通用渲染问题，再重跑 P5。
3. 若要继续 shader 等价验证，需要换用能进入 Oasis 的 xctrace/Frida 捕获路径，取得 dispatch/threadgroup 与 buffer 内容。
