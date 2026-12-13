# 自定义 shader fallback 的语义恢复范围

- 记录日期：2026-12-12
- 最近整理：2026-12-13
- 文档定位：单个知识点的“范围与边界”；具体问题的现象、证据和处理已拆分为独立 knowledge

## 结论

Decompile 导出工程曾大量使用可编译但输出白色的 fallback，导致材质语义丢失。随后在当前导出产物上恢复了**有真实材质消费方**的自定义 shader 语义近似；这些恢复是可编译、可见的近似结果，不是原 Shader Graph 的像素级重建，也不是 AssetRipper 源码已通用修复的证据。

源码侧只把能由 shader 名称类别、serialized properties、ShaderGraph tags、材质用途和版本 profile 判断的部分沉淀为语义模板；具体工程的 shader 文件和材质引用仍属于产物级一次性修补，按 `docs/rule/R-00-source-fix-vs-export-product-patch.md` 判定。

## 细分知识点

| 问题 | 知识文件 |
|---|---|
| Decompile listing 不可编译、白色 fallback 与第一阶段的边界 | `decompiled-shader-compilability.md` |
| TMP 位图字体通道、atlas 导入与下划线映射 | `tmp-bitmap-font-and-atlas.md` |
| UIWhite 与 UGUI stencil | `uigui-white-stencil.md` |
| 生成 UI/TMP shader 写入 `ColorMask 0` 导致黑屏 | `generated-ui-shader-colormask-zero.md` |
| 新导出 URP renderer 与全屏 pass 退化导致世界层黑屏 | `generated-urp-renderer-fullscreen-black-world.md` |
| Fog / WhiteBG 全屏遮罩 | `fog-fullscreen-overlay.md` |
| Title Water 与 RenderTexture 采样 | `title-water-rendertexture.md` |
| WaterReflection 倒影与黑色方块 | `water-reflection-stencil-black-square.md` |
| 材质 shader 重映射阶段差异与 PPtr 类型错误 | `shader-material-remap-pptr-type.md` |

## 恢复范围

历史上按“有真实材质消费方”恢复过以下类别的语义近似：

- TMP 位图字体：face/outline/shadow 通道与 clip/stencil。
- UI 特效：Additive、ColorShift、Grayscale、LUT、Rain、Premult、HandPainted 等。
- 全屏/后处理：Fog、FS-Distortion、FS-Glitch、TitleWaterReflection。
- 其他：TextMeshPro/Sprite、VFX Particle Quad、Sprite/Title Water stencil。

明确未处理的类别：

- 官方包/第三方内部 shader，例如 `Hidden/Universal Render Pipeline/*`、`Hidden/Core/FallbackError`、ALINE debug shader。
- 当前没有真实材质引用的 `Shader Graphs/Sprite-*` 导出 shader。

原因：没有消费方时恢复 shader 只会增加编译风险，不产生可见收益。

## 验证口径

历史静态验证包括：

- 指向 `AssetRipper/Textured Unlit Fallback` 的材质数为 0。
- 重点恢复 shader 的活动代码中白色 fallback 返回为 0。
- Fog/Title Water 的 `CGPROGRAM` / `ENDCG` 成对存在。
- TMP 字体材质指向重建 shader，fallback 引用为 0。
- UIWhite 的 `_Stencil` 警告消失。

这些数字对应特定历史阶段和特定导出产物，不是当前仓库的测试数；当前测试总数见 `docs/plan/00-assetripper-improvement-plan.md`。

## 重新导出后的注意

当前产物上的 shader 文件覆盖、材质 GUID 重映射和 atlas `.meta` 修改会在重新导出后丢失。源码语义模板只覆盖通用类别；剩余问题必须重新按 R-00 判定后处理，不能因为历史上手工修好就标记为源码完成。
