# G0 Checklist：P0 Baseline Completed

- 记录日期：2026-12-15
- 结论：**P0 静态基线完成；G0 运行时参照项待用户授权验证**
- 对应计划：`docs/plan/unity6-vfx-compute-shader-recovery-plan.md`

| 检查项 | 状态 | 证据 / 说明 |
|---|---|---|
| 输入哈希 | 通过 | `input-hashes.tsv`：159544 files / 18.35 GiB；`input-hashes.sha256` = `920ea7e2110f6bc8d9e601ba5f32fc70bcf963f8b6eaa49a53a09c90e8fbfeea` |
| 验证副本 | 通过 | `exports/universal3dsample/2-vfx-validation/ExportedProject`；APFS clone；关键文件 inode 不同且 SHA-256 相同 |
| 基线只读策略 | 通过 | `validation-copy.txt` 规定只在验证副本写回 |
| 试点目标 | 通过 | `VFXG_TerrainSand`，kernel `_VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset` |
| 原图 / 导出资产映射 | 通过 | 原 GUID `f0162a0d...`；导出 GUID `c96fa1bb...`；明确不作为同一身份 |
| VFX 组件固定值 | 通过 | `OnPlay`、seed `0`、`ResetSeedOnPlay=1`；property 值见 `p0-baseline.md` |
| 观察协议 | 通过 | `observation-protocol.md`：Oasis 场景、Game View `1280×720`、时间点 `0.5/1/2/4s` |
| 阈值 | 通过 | dispatch/threadgroup 精确；整数 buffer 精确；浮点 buffer `1e-3`；SSIM `>=0.90` 参考；结构性视觉错误 0 |
| 参照可用性 | 待验证 | 原 Unity 工程和原 IL2CPP player 的 Play/GPU capture 尚未执行，需用户授权 |
| Externalize generated shader | 待验证 | 当前 ShaderCache 无按名命中；是否可在原工程 Externalize 需用户授权执行 |
| G0 结论 | 条件通过 | 所有静态准备完成；进入 P1 不依赖运行时授权，进入 P5/G5 前必须补齐参照可用性 |

## 本阶段未做的事

- 未打开 Unity；
- 未进入 Play；
- 未使用 Xcode GPU Frame Capture；
- 未使用 Frida / LLDB；
- 未修改 AssetRipper 源码；
- 未写回任何 `ComputeShader.asset.source`；
- 未修改 `exports/universal3dsample/2/ExportedProject`。

## 下一步

可直接进入 P1 静态部分：

1. 解析 `VFXG_TerrainSand.vfx`；
2. 解析导出 `VFXG_TerrainSand.asset`；
3. 建立 opcode / buffer / system / context 报告。

P1 中 Externalize generated shader 属于可选项，需用户授权后执行。
