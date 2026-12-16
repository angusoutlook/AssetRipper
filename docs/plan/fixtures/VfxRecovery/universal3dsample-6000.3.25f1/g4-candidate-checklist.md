# G4 Checklist：MSL→HLSL Candidates

- 结论：**候选生成完成；写回与 Unity 编译验收待执行**。

| 检查项 | 状态 | 证据 |
|---|---|---|
| 候选文件 | 通过 | `hlsl-candidates.json` / `hlsl-candidates.md`：9/9 kernel 生成 HLSL 候选 |
| MSL 残留 | 通过 | 9/9 candidate 中 `as_type<`、`fma(`、`fract(`、`.sample(`、`.read(`、`metal_stdlib`、`kernel void` 均为 0 |
| Kernel | 静态通过 | 9/9 entry = `CSMain`，`numthreads(64,1,1)` |
| 资源声明 | 静态通过 | cbuffer / StructuredBuffer / RWStructuredBuffer / Texture2D / SamplerState 已按 Metal slot 生成 |
| 写回范围 | 待执行 | 尚未修改任何 `ComputeShader.asset.source` |
| Unity 编译 | 待授权 | 需用户授权后打开 validation copy 验证；当前不声称编译通过 |
| 运行时等价 | 待执行 | 属于 P5/G5 |

## 下一步

1. 用户授权后，把 9 个 HLSL 候选写回 `exports/universal3dsample/2-vfx-validation/ExportedProject/Assets/ComputeShader/` 对应 `.asset` 的 `source:`。
2. Unity 重新导入 validation copy。
3. 若出现编译错误，按错误逐项修转换规则；不把错误掩盖为产物特例。

