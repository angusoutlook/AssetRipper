# Shader 材质重映射的阶段差异与 PPtr 类型错误

- 记录日期：2026-12-13
- 适用：AssetRipper 导出 Unity 工程中的材质 shader 引用

## 现象

不同阶段的 shader 重映射数量不同：demo3 初次恢复为 197 个文件，demo4 为 152 个材质，另有 18 个材质指回原自定义 shader。若不看阶段，很容易把这些数字当成互相矛盾的当前状态。

## 阶段对照

| 阶段 | 操作 | 数量 | 当前状态 |
|---|---|---:|---|
| demo3 初次恢复 | 包内同名 URP shader → 对应包 shader | 34 | 历史阶段 |
| demo3 初次恢复 | `Shader Graphs/Sprite*` / `Solutena/URP/Sprite*` → URP Sprite-Unlit | 18 | 历史阶段；后续源码规则覆盖 |
| demo3 初次恢复 | UI/TMP → 内置 `UI/Default` | 11 | **错误中间态**；已回退 |
| demo3 初次恢复 | 特殊/隐藏 shader → Textured fallback | 8 | 历史阶段；后续按语义模板重写 |
| demo3 修正 | 内置 `fileID: 10754` 的 PPtr 类型错误 → 工程内 fallback shader | 35 处 | 已修 |
| demo4 重映射 | Sprite-Unlit / Sprite-Lit / ParticlesUnlit 包 shader | 152 材质 | 后续又按水面/普通 stencil 细分 |
| demo4 水面 stencil | `Water-Read` / `Water-Read_Reverse` / `Water-Write` → StencilUV | 3 材质 | 当前保留 |
| demo4 普通 stencil | `Shadow` / `StencilSprite-*` / `Addtive` / `Overlay` → Sprite-Unlit | 8 材质 | 当前策略 |

## PPtr 类型错误

第一次把 UI/TMP 指向内置 shader 时使用了：

```yaml
m_Shader: {fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}
```

Unity 打开后报：

```text
PPtr cast failed when dereferencing! Casting from Material to Shader at FileID 10754!
```

原因是 `fileID: 10754` 在该环境被解析为 Material 而不是 Shader，不能放进 `m_Shader`。修复方式是只替换 `m_Shader` 字段为工程内 fallback shader 的 `fileID: 4800000`。`ProjectSettings/GraphicsSettings.asset` 的 `m_SpritesDefaultMaterial` 仍保留 10754，因为那里需要的是默认 Sprite Material。

## 当前源码规则

- 普通 Sprite/ShaderGraph sprite 材质按 shader 名称类别重定向到 URP 包 shader。
- 水面材质（非空 `_UVTex` + `_FlowY`/`_OverlapRatio`）跳过包 shader 重定向，保留 stencil。
- 普通 stencil/shadow 材质仍走包 shader，避免画成黑块。
- 未验证版本或未知管线不套用 2022.3 的映射。

## 注意

不要再把“197 / 152 / 18 / 34 / 35”当成同一时刻的计数；它们分别对应不同阶段和不同对象（文件、材质、引用处）。
