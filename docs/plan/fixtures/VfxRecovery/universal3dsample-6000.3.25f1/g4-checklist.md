# G4 Checklist：MSL→HLSL、写回与静态校验

- 结论：**目标 9 个 shader 的导入格式问题已通过产物级 `.compute` 方案消除；完整 G4 仍未通过**。静态写回/meta 保护和 batchmode 正常；旧方案在 Play 中出现目标 shader import failure。独立克隆中把 9 个目标改为 `.compute + ComputeShaderImporter.meta` 后，目标 `VFXG_TerrainSand` import failure 从 24 降到 0，但其他 ComputeShader 仍失败。详见 `compute-format-validation.md`。
- 写回范围：`exports/universal3dsample/2-vfx-validation/ExportedProject`，原始 2 号基线未修改。
- 非阻断提示：Unity Console 出现 URP shadow atlas warning：`Reduced additional punctual light shadows resolution by 4 to make 34 shadow maps fit in the 2048x2048 shadow atlas...`。该提示来自 URP 阴影图集容量调整；`UnityEngine.GUIUtility:ProcessEvent` 是 Editor UI 调用栈，不是根因。
- Play 阶段新证据：`p5/validation/unity-capture.log` 中有 8,874 条 `was not imported correctly`，其中 24 条含 `VFXG_TerrainSand`；未写回基线 `p5/baseline2/unity-capture.log` 也有 3,266 条，其中 16 条含 `VFXG_TerrainSand`。原工程为 0。说明写回没有消除 Unity 的 compute shader import failure。

| 检查项 | 状态 | 证据 |
|---|---|---|
| 候选生成 | 通过 | `hlsl-candidates.json` / `hlsl-candidates.md`：9/9 kernel 生成 HLSL 候选 |
| MSL 残留 | 通过 | 9/9 candidate 中 `as_type<`、`fma(`、`fract(`、`.sample(`、`.read(`、`metal_stdlib`、`kernel void` 均为 0 |
| Kernel | 静态通过 | 9/9 entry = `CSMain`，`numthreads(64,1,1)` |
| 资源声明 | 静态通过 | cbuffer / StructuredBuffer / RWStructuredBuffer / Texture2D / SamplerState 已按 Metal slot 生成 |
| 写回范围 | 通过 | `writeback-report.json`：9/9 写入 validation copy |
| 写回一致性 | 通过 | 9/9 `source_matches=true`，写回内容 SHA-256 与候选一致 |
| `.meta` 保护 | 通过 | 9/9 `meta_identical=true`，未改 GUID / import settings |
| 回滚 | 通过 | `pre-writeback-assets/` 保存 9 个写回前 `.asset` |
| Unity batchmode 导入 | 静态通过 | batchmode exit code 0；日志 0 `Shader error` / `error CS`；`Exiting batchmode successfully now!` |
| Unity Play 导入：目标 shader | 产物级通过 | `.compute` 格式副本中目标 `VFXG_TerrainSand` failure 为 0；旧 `.asset.source` 方案为 24 |
| Unity Play 导入：整体工程 | 失败 | `.compute` 格式副本仍有 11,472 条其他 ComputeShader import failure |
| 非阻断 warning | 已记录 | URP shadow atlas 容量提示；batchmode 退出阶段 adb kill-server 失败与 shader 无关 |
| 运行时等价 | 阻塞 | G4 Play 导入失败，P5 不能作为通过证据 |

## 已写入文件

写回目标均为 validation copy 下：

```text
Assets/ComputeShader/_VFXG_TerrainSand_*.asset
```

仅改这些 `.asset` 的 `source:` 字段，不改：

- `.meta`
- `ProjectSettings`
- `Packages`
- 原 2 号导出工程

## 下一步

1. 不能宣称 G4 通过：需先解释并消除 Play 阶段的 `ComputeShader was not imported correctly`。
2. HLSL 候选和写回保留为可复核产物，但不是已验证修复。
3. 下一步应优先确认 Unity 的 `.asset` `source:` 写法是否需要配套 importer/layout 修改，或是否必须输出 `.compute` 文件；不得为当前 sample 写项目专属绕过分支。
