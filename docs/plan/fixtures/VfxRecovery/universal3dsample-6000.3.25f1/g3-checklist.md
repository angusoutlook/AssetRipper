# G3 Checklist：变量与绑定对齐（静态部分）

- 结论：**静态部分通过；运行时项待用户授权验证**。

| 检查项 | 状态 | 证据 |
|---|---|---|
| 变量覆盖 | 静态通过 | `vfx-binding-alignment.json`：9 个 compute task，VFX buffer → MSL 参数按名称对齐 |
| property | 静态通过 | graph default、prefab override、export scene override 已分列；未发现静态脚本覆盖 |
| buffer slot | 静态通过 | 匹配项 `vfx_index` 与 `msl_slot` 已区分坐标系，未混用 |
| dispatch | 待授权 | threadgroup/grid 需 Xcode/Frida capture，未伪造 |
| 真实 buffer 内容 | 待授权 | 需运行时 dump，未伪造 |
| 未知项 | 静态通过 | generated/value bindings 单独列出，未强行映射到 VFX buffer |
| 证据 | 通过 | `vfx-binding-alignment.json`、`vfx-binding-alignment.md` |

## 备注

- P1 的 task 子表在本阶段按缩进重新解析并修正；`vfx-metadata-report.json` 已更新。
- 本阶段没有写回、没有运行 Unity、没有 GPU capture。

