# UIWhite 丢失 UGUI stencil 语义

- 记录日期：2026-12-12
- 适用：AssetRipper 导出工程中的 `Assets/Material/UIWhite.mat`

## 现象

Unity Console 出现：

```text
Material UIWhite doesn't have _Stencil property
```

UGUI Mask / RectMask2D 修改材质时持续警告，UI 遮罩行为异常。

## 根因

`UIWhite.mat` 指向通用 fallback shader，fallback 没有 `_Stencil`、`_StencilComp` 等 UGUI stencil 属性，也没有 clip rect / alpha clip 支持。

## 处理

- 重写 `Assets/Shader/UI_White.shader`：
  - vertex color × texture alpha；
  - 恢复 `_Stencil` 系列属性；
  - 支持 `UNITY_UI_CLIP_RECT` / `UNITY_UI_ALPHACLIP`；
  - `ColorMask [_ColorMask]`。
- `UIWhite.mat` 改回 `UI/White` shader GUID。

## 验证

新日志中 `UIWhite doesn't have _Stencil property` 消失。

## 注意

不要把 UIWhite 改成普通 Sprite-Unlit。普通 sprite shader 没有完整 stencil 语义，会让遮罩失效。

新版生成模板还会整批写出 `ColorMask 0` / `Comp [Disabled]`，导致 UI 与 TMP 整屏不可见；这是另一个独立知识点，见 `generated-ui-shader-colormask-zero.md`。
