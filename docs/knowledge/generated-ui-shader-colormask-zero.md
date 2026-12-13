# 生成的 UI/TMP shader 写入 ColorMask 0 导致黑屏

- 记录日期：2026-12-13
- 适用：AssetRipper 新源码生成的 UI / TMP 语义模板 shader
- 关联：`uigui-white-stencil.md`、`tmp-bitmap-font-and-atlas.md`

## 现象

Unity 从 Intro 进入 Title 后整屏黑色；Console 没有 `Shader error`，也没有场景加载失败。日志中 `TitleSceneUIControlnitializer` 已启动、本地化已加载，说明流程已经进入 Title。

## 证据

demo5 的下列活动 Pass 中出现 `ColorMask 0`：

- `UI_White.shader`
- `UI_Grayscale.shader`
- `UI_LUT.shader`
- `UI_Rain.shader`
- `UI_Additive.shader`
- `UI_ColorShift.shader`
- `UI_Unlit-Premult.shader`
- `UI_Unlit-PremultHDR.shader`
- `Solutena_UI_HandPainted.shader`
- `TextMeshPro_Solutena_Bitmap.shader`
- `TextMeshPro_Sprite.shader`

同时这些 Pass 的 stencil 块为 `Comp [Disabled]` 且 `ReadMask/WriteMask 0`；9 个 UI shader 还把 `_ClipRect` 写成常量 `float4(0,0,0,0)`。

`Hidden_Shadow*` shader 中也有 `ColorMask 0`，那是合法的 stencil-only shadow Pass，不能一起改。

## 根因

语义模板把反编译 listing 中的序列化 Pass 状态直接带入活动 Pass。`ColorMask 0` 禁止所有颜色写入，所以 UI 与 TMP 文字虽然完成顶点/片元计算，却不会写进帧缓冲，表现为黑屏；`Comp [Disabled]` 也会让 UGUI Mask/RectMask2D 失效。

## 产物级处理

对上列 11 个文件：

- `ColorMask 0` → `ColorMask [_ColorMask]`；
- `Stencil { ReadMask 0; WriteMask 0; Comp [Disabled]; ... }` → `Ref/Comp/Pass/ReadMask/WriteMask` 全部改为 `[_Stencil*]` 引用；
- `float4 rect = float4(0, 0, 0, 0);` → `float4 rect = _ClipRect;`；
- 为使用 `_ClipRect` 的 9 个 UI shader 在 HLSL 中补 `float4 _ClipRect;` 声明。

TMP 两个 shader 本来已声明 `_ClipRect`，不需要补声明。

## 验证

- 11 个目标 shader：`ColorMask [_ColorMask]` 各 1 处，活动 `ColorMask 0` 为 0，`Comp [Disabled]` 为 0，`Ref [_Stencil]` 各 1 处。
- 剩余活动 `ColorMask 0` 只在 `Hidden_Shadow*` 的合法 shadow Pass 中。
- 9 个 UI shader 的 `_ClipRect` 声明与使用均已存在。

## 源码修复状态

已按 R-00 源码化：

- `SemanticShaderTemplates` 已能通过 `_ClipRect` 属性声明并使用真实裁剪矩形，HLSL 不再把裁剪矩形写成常量 0。
- `SemanticPassStateRewriter` 只在 UI/TMP 语义类别、且 profile 具备 `UGUIStencil` 能力、且 shader 暴露对应属性时，把 `ColorMask 0` / `Comp [Disabled]` / 常量 stencil 掩码改写为 `[_ColorMask]` / `[_Stencil*]` 引用。
- hidden shadow 等合法 stencil-only Pass 不在 UI/TMP 类别内，保持原样。
- 回归测试覆盖 UI/TMP 改写与非 UI Pass 保持不变。

当前源码验证：`dotnet build AssetRipper.slnx --no-restore` 成功；`AssetRipper.Tests` 402/402 通过。

## 注意

已有产物的手工改写是为了让当前工程立即正确；重新导出后，上述源码规则应自动覆盖同等类别。若未来出现新的 UI 模板形态，应先按 R-00 评估为通用类别规则，不要继续按项目名或文件清单维护。
