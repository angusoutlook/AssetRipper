# WaterReflection 倒影与跟随玩家的黑色方块

- 记录日期：2026-12-13
- 适用：AssetRipper 导出 Unity 工程中的玩家/角色 `WaterReflection` 对象

## 现象

- 玩家角色下方出现一团黑色方块，跟随玩家移动。
- 禁用主角对象后，主角消失但黑色方块仍在，变成静态。
- 原本主角有 idle 动画时，倒影也跟随 idle。
- 倒影曾覆盖阴影。

## 根因

- 游戏 prefab（如 `PinkRabbit.prefab`）自带独立 `WaterReflection` GameObject，组件为 Transform + SpriteRenderer + `SyncLocalPosition(flipY: 1)`。
- `PlayerAvatar` 在 Equip 时把该对象挂到 bodyWrapper 外层，并把 `syncTarget` 指向主角 body。
- 因此倒影不是主角本体的子渲染器；禁用主角逻辑不会销毁它，只会让 `SyncLocalPosition` 停止更新，变成静态。
- 原设计用 `Water-Write` 写 stencil 20、`Water-Read` 用 stencil 20 + Comp Equal，把倒影限制在水面区域。
- 前一次 shader 材质重映射把水面材质改为普通 URP `Sprite-Unlit-Default`，stencil 条件丢失，倒影覆盖阴影。
- 恢复材质时又把 `Shadow`/`StencilSprite-*`/`Addtive`/`Overlay` 一起恢复为本地 stencil shader，导致描边/遮罩层被画成黑色，主角和树木变黑。
- 最终黑色方块来自 `WaterReflection` 的 SpriteRenderer：sprite 为空且本地 stencil shader 的 fallback 不可靠，深灰顶点色乘白色 fallback 后变成黑色矩形。

## 处理

- 水面 stencil _ONLY 恢复 3 个材质：
  - `Water-Read.mat`
  - `Water-Read_Reverse.mat`
  - `Water-Write.mat`
- `Shadow`/`StencilSprite-*`/`Addtive`/`Overlay` 回退到 URP `Sprite-Unlit-Default`，避免黑块。
- 源码 `ShaderMaterialRedirect` 收紧为水面专用跳过：非空 `_UVTex` + `_FlowY`/`_OverlapRatio`。
- 当前 demo4 禁用 151 个文件中的 231 个 `WaterReflection` 对象，active 残留为 0。

## 验证

- WaterReflection active 数量：0。
- 玩家与树木显示正常。
- 水面材质保留 stencil 配置；普通 stencil/shadow 材质不再画成黑色。

## 注意

- 当前禁用倒影是产物级选择，不是 AssetRipper 通用行为。
- 若要恢复倒影，必须先修复 `Water-Read`/StencilUV 的实际渲染 Pass，并给倒影对象正确 sprite，再逐个启用。
