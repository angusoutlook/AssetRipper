# Fog / WhiteBG 全屏遮罩覆盖主世界

- 记录日期：2026-12-12
- 适用：AssetRipper 导出 Unity 工程进入主世界后画面空白或粉红

## 现象

- 主世界一片空白；关闭 `Fog` / `WhiteBG` SpriteRenderer 后画面可见。
- 某次恢复后出现 `Shader error in 'Shader Graphs/Fog': undeclared identifier '_RendererColor'`，画面变粉红。

## 证据

相关对象：

```text
MainWorld.unity: Fog
Sprite: WhiteBG
Script: FogControl
Camera field: GameCamera.fogControl
```

- `GameCamera.fogControl` 引用完整，`FogControl` 从自身 `GetComponent<SpriteRenderer>()`，脚本没有丢。
- `FogControl.Update` 通过 MaterialPropertyBlock 设置 `_Alpha`，不修改 `SpriteRenderer.color.a`。
- 原 `Shader Graphs/Fog` 消费 `_Alpha`、`_FogSpeed`、`_CameraPos`、`_FogSize`。

## 根因

通用 fallback 不消费这些属性，导致全屏 `WhiteBG` 以不透明状态直接盖住画面。临时恢复代码又使用了未声明的 `_RendererColor`，造成 shader 编译失败和粉红。

## 处理

- 重写 `Shader Graphs_Fog.shader`：程序化雾，使用 `_Alpha/_FogSpeed/_CameraPos/_FogSize`，恢复两个 Pass。
- `Shader Graphs_Fog.mat` 指回该 shader。
- 未声明的 `_RendererColor` 改为直接使用 `v.color`。
- 源码语义模板 `PropertyDrivenFog` 按同样属性生成活动程序。

## 验证

- 活动代码 `_RendererColor` 引用为 0。
- `CGPROGRAM` / `ENDCG` 成对存在。
- 静态检查中白色 fallback 返回为 0。

## 注意

不要把 `SpriteRenderer.color.a` 永久改成 0 当最终修复；那会让恢复后的雾效果也永远不可见。
