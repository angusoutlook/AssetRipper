# ComputeShader `.compute` 格式产物级验证

## 操作

在 validation copy 的独立 APFS 克隆上完成：

- 输入：9 个 `hlsl-candidates/*.compute.hlsl`；
- 输出：`exports/universal3dsample/2-vfx-compute-format/ExportedProject/Assets/ComputeShader/*.compute`；
- 每个 `.compute` 保留原 ComputeShader GUID；
- 每个 `.meta` 使用 `ComputeShaderImporter`，`currentAPIMask: 4`；
- 原 `.asset` 与 `.asset.meta` 已删除；
- 原 validation copy 未修改。

转换清单：`compute-format-conversion.json`。

## 导入结果

### batchmode import

日志：`p5/compute-format/import.log`

```text
Shader error: 0
was not imported correctly: 0
error CS: 0
Parser Failure: 0
Exiting batchmode successfully now!: 1
```

### Play capture

日志：`p5/compute-format/capture.log`

目标 shader import failure：

```text
validation copy:  24 条 VFXG_TerrainSand was not imported correctly
compute-format:    0 条 VFXG_TerrainSand was not imported correctly
```

完整日志统计：

```text
validation copy:  8,874 条 was not imported correctly
compute-format:  11,472 条 was not imported correctly
```

剩余失败项来自未转换的其他 ComputeShader：

```text
VFXFillIndirectArgs
[VFXG_Dune_Sand] [Sand Tongue ] Update Particle
VFXCopyBuffer
[VFXG_Dune_Sand] [Sand Tongue ] Initialize Particle
[VFXG_LocalizedSand] ...
```

因此：

- **目标 9 个 `VFXG_TerrainSand` 的导入格式问题已通过产物级修复消除；**
- 整个导出工程仍有其他 ComputeShader 导入失败，不能宣称整体 G4 通过。

## P5 状态对比

`state_1.0s.json`：

- validation 与 compute-format 均识别到 1 个 `VFXG_TerrainSand`；
- property 完全一致：
  - Alpha `0.824`
  - windStrengh `0.15`
  - SandColor `(1.662179, 1.280739, 1.044301, 1.000000)`
  - Wind_Dir_angles `(355.452700, 307.546600, 0.000000)`
  - Wind_Dir_position `(0.000000, 0.000000, -157.440000)`
  - Wind_Dir_scale `(1,1,1)`
- buffer probe 仍全部 missing。

## 截图结果

validation 与 compute-format 的 5 个时间点截图 SHA-256 完全一致：

```text
capture_0s.png     5caaf573ffc29482
capture_0.5s.png   5caaf573ffc29482
capture_1.0s.png   5caaf573ffc29482
capture_2.0s.png   5caaf573ffc29482
capture_4.0s.png   5caaf573ffc29482
```

画面仍全黑。因此 `.compute` 格式修复解决了目标 shader 的导入失败，但没有解决 Game View 黑屏。

## 结论

1. ComputeShader 可导入格式这一前置条件已经得到产物级验证：目标 9 个 shader 的 `was not imported correctly` 从 24 降到 0。
2. 该修复与 Level3 / Premium 无关。
3. G4 只能记录为“目标 shader 导入通过”，不能整体通过，因为其他 ComputeShader 仍失败。
4. G5 仍未通过：画面全黑、buffer/dispatch 未取得。
5. 当前黑屏更可能来自导出脚本方法体为空导致的场景/渲染状态失效，而不是目标 compute shader 格式。
