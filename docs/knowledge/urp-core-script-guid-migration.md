# 移除 URP Core Player DLL 后的脚本断链

- 记录日期：2026-12-12
- 适用 Unity 版本：`6000.3.25f1`（URP/Core 17.3.0，`universal3dsample`）；正文原始记录对应 `2022.3.62f1` + URP 14.0.12（demo3）
- 适用：导出工程删除 `Unity.RenderPipelines.Core.Runtime.dll` 并恢复 URP Package 后

## 现象

场景/预制体出现：

```text
The referenced script (Unknown) on this Behaviour is missing!
```

旧 GUID：

```text
57c9a3e5193e26c4b968cc86e528416d
```

仍有 34 种脚本 fileID 引用，常见类型：

- `UnityEngine.Rendering.Volume`
- `UnityEngine.Rendering.VolumeProfile`
- `UnityEngine.Rendering.UI.DebugUIHandler*`

## 根因

这些脚本原本来自 Player DLL。删除 DLL 并恢复 URP Package 后，资产 YAML 仍引用旧 DLL GUID，需要改到 `com.unity.render-pipelines.core@14.0.12` 包源码 GUID。

## 处理

使用 Unity MD4 script fileID 算法按类型名反算旧 fileID，再映射到包源码 GUID：

```text
34 种脚本
95 处引用
32 个文件
```

## 验证

- 旧 URP Core DLL GUID 残留：0
- missing script signatures：0

## 注意

script GUID、fileID、asset fileID 是运行时引用身份，不能随意清空或全局替换。源码中的通用迁移必须按程序集身份 + namespace + 类名 + profile 包缓存 GUID 匹配。

## Universal 3D sample 重导出的残留（2026-12-15）

新导出的 `exports/universal3dsample/1` 仍残留 7 处旧 DLL GUID；按 fileID 反算类名后逐项映射到当前 URP/Core 包源码 GUID，不能按旧 GUID 全局替换：

| 旧 GUID | 旧 fileID | 类 | 新 GUID | 新 fileID |
|---|---:|---|---|---:|
| `c88ab7b37c4f350242674d2efd621c19` | `-1963386888` | `UnityEngine.Rendering.Universal.RenderObjects` | `6b3d386ba5cd94485973aee1479b272e` | `11500000` |
| `c88ab7b37c4f350242674d2efd621c19` | `421016351` | `UnityEngine.Rendering.Universal.ScreenSpaceLensFlare` | `06437c1ff663d574d9447842ba0a72e4` | `11500000` |
| `57c9a3e5193e26c4b968cc86e528416d` | `-312380539` | `UnityEngine.Rendering.ProbeVolumesOptions` | `6bd486065ce11414fa40e631affc4900` | `11500000` |
| `57c9a3e5193e26c4b968cc86e528416d` | `1395669578` | `UnityEngine.Rendering.UI.DebugUIHandlerRenderingLayerField` | `ea44ef5968bb44a48b7855c36dae02c4` | `11500000` |

**关键坑**：只换 GUID、保留 DLL 时代的 MD4 fileID 会导致脚本依然解析不到。包源码 `.cs.meta` 的 MonoScript 统一使用 `fileID: 11500000`；首次修补只换了 GUID，结果 `PC_Low_Renderer` / `PC_Low_ScreenRenderer` 持续报 `is missing RendererFeatures`——因为 `RenderObjects` / `ScreenStencil` 的 feature 脚本引用仍是旧 fileID。补齐 fileID 后才真正修复。

- `ScreenStencil.asset`、`ScreenStencil_0.asset`、`FullscreenMask.asset` 的 `m_Name` 与脚本不符，但 fileID 均为 `RenderObjects`，应按脚本 fileID 而不是资产名判断。
- 修补后：旧 GUID 残留 0；`DefaultVolumeProfile` 引用的所有 VolumeComponent 脚本 GUID 都能解析到包源码或工程脚本。这解决的是“缺失脚本/引用断链”，但它不是 `VolumeComponent.OnEnable` NRE 的根因。
- `VolumeComponent.OnEnable` / `get_parameters()` 的 NullReferenceException / ArgumentNullException 真正根因：`VolumeManager.EvaluateVolumeDefaultState()` 会用 `ScriptableObject.CreateInstance(Type)` 反射创建 VolumeComponent 默认实例，而反编译出的 `OutlineVolumeComponent.Enabled`、`OasisFogVolumeComponent` 的 5 个字段只有声明、没有 `= new XxxParameter(...)` 初始化器。新建实例的这些字段为 null，`FindParameters` 把 null 传给 `VolumeDebugData.AddVolumeParameterDebugId` 即抛 NRE；随后 `parameterList` 未赋值又触发 `get_parameters()` 的 ArgumentNullException。
- 产物级处理：给这两个反编译脚本补上字段初始化器（`new BoolParameter(false)`、`new ClampedFloatParameter(0f,0f,1f)`、`new MinFloatParameter(0f,0f)`、`new Vector2Parameter(new Vector2(0,1))`、`new ColorParameter(Color.white)`、`new MinFloatParameter(1f,0f)`）。这是当前导出的手工修补；AssetRipper 源码是否应为所有反编译 VolumeParameter 字段生成初始化器，需另开 R-00 规则与 fixture，不能据此直接推广。
- `PC_High_Renderer.asset` 与 `PC_High_ScreenRenderer.asset` 的 `m_RendererFeatures` 各有一个 `{fileID: 0}` 空元素，触发 `is missing RendererFeatures`。已删除空元素，并同步删除 `m_RendererFeatureMap` 中同索引的一项（`List<long>` 按 16 位十六进制分组），保持两个列表长度都为 2。
- 成片的 `Blitter is already initialized` 已由 Unity Editor.log 证实是连锁报错：第一次 `UniversalRenderPipeline` 构造先执行 `Blitter.Initialize`（17.3.0 的 ctor 第 244 行），随后在 `VolumeManager.Initialize`（第 268 行）因上面的 NRE 中断，半构造的管线没有走到 `Dispose` → `Blitter.Cleanup`；之后每次重试都在第 244 行二次初始化处抛异常，覆盖原始 NRE。因此先修 VolumeComponent 初始化器，不要把 Blitter 当独立根因去改包源码。
