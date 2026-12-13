# Title Water 未显示 RenderTexture 内容

- 记录日期：2026-12-13
- 适用：AssetRipper 导出 Unity 工程中的 `Title.unity` / `TitleWaterReflection`

## 现象

Title 的 Water / WaterBG 不显示水面反射，表现为白色、纯色或错误背景。

## 证据

相关对象：

```text
Title.unity: Water
Sprite: WhiteBG
Material: Assets/Material/TitleWater.mat
Shader: Shader Graphs/TitleWaterReflection
Texture2D: Assets/RenderTexture/TitleWaterCamera.renderTexture
WaterMap: Assets/Texture2D/WaterMap.png
```

`WaterCamera.targetTexture` 正确指向 `TitleWaterCamera.renderTexture`，资源与 Dummy 基线文件大小一致，因此问题不在相机 target 或贴图丢失。

## 根因

通用 fallback 不消费 `_Texture2D`、`_WaterTexture` 和 `_WaterColor`，只输出白色或普通颜色，RenderTexture 内容没有被采样。

## 原 shader 行为

- 用 `_WaterTexture` / 程序化噪声生成波纹偏移；
- 以偏移后的 UV 采样 `_Texture2D`；
- alpha 使用 `_WaterColor.a`；
- 输出乘 vertex color。

## 处理

- 重写 `Shader Graphs_TitleWaterReflection.shader`，两个 Pass 均恢复。
- 显式声明 `_RendererColor`，避免 pink shader。
- 源码语义模板 `FullscreenDistortion` / Water 分支按同一思路采样 `_Texture2D` 并用 `_WaterTexture` 做 UV 偏移。

## 验证

- shader 使用 `reflectedUv` 采样 `_Texture2D`。
- 旧颜色混合公式移除，白块消失。
- `CGPROGRAM` / `ENDCG` 成对存在。
