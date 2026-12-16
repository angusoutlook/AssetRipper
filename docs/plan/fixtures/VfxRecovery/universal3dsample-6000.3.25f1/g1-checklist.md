# G1 Checklist：VFX metadata decoder

- 结论：**通过（静态结构层）**。generated shader 未取得，语义等价留待 P2–P5。

| 检查项 | 状态 | 证据 |
|---|---|---|
| 原图解析 | 通过 | `vfx-graph-report.json`：797 objects，12 contexts，6 exposed parameters |
| 字段覆盖 | 通过 | `vfx-metadata-report.json`：152 expressions、73 values、6 exposed、27 buffers、2 events、6 systems |
| opcode | 通过 | 155 enum values；152 expressions；unknown=0 |
| buffer | 通过 | `vfx-buffer-table.md`：27 buffers，name/type/offset/capacity/stride/debugName |
| system/event | 通过 | OnPlay/OnStop 与 systems 已输出；导出系统名与原图 context 数量可做结构对账 |
| 交叉对账 | 通过（结构层） | 原图 12 contexts；导出 6 systems；按名称和 flow 结构对齐，GUID 不作为身份匹配 |
| DAG | 通过 | `vfx-expression-dag.dot`；152 nodes，143 operands，cycles=0；`data[3]` 作为 VFXValueType 排除 |
| 证据 | 通过 | 原始 YAML 与报告均保存在 fixture 目录；sample 专属值未进入源码 |

## 明确未覆盖

- 未取得 generated shader / externalized source；当前 ShaderCache 无按名命中。
- 未提取 Unity serialized shader blob 或 Metal MSL；属于 P2。
- expression DAG 已包含 opcode 与 value 摘要；完整人类可读公式转换留待后续阶段。

## 输出文件

- `vfx-graph-report.json`
- `vfx-metadata-report.json`
- `vfx-expression-op-map.json`
- `vfx-expression-dag.dot`
- `vfx-buffer-table.md`

