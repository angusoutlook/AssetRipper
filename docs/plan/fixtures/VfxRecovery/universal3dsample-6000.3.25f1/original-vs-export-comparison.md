# 原工程与当前导出结果对照

比较对象：

- 原工程：`sample/universal3dsample/`
- 当前导出结果：`exports/universal3dsample/2-vfx-compute-format/ExportedProject/`
  - 这是 validation copy 的独立克隆；
  - 9 个目标 ComputeShader 已从 `.asset.source` 改为 `.compute + ComputeShaderImporter.meta`。

比较原则：

- 不按 GUID 直接比较，因为每次导出的 GUID 不同；
- 按 Unity 版本、包版本、资源类型、场景结构、脚本结构、VFX 参数与运行时证据比较。

## 1. 总体结论

导出的资源形态和运行时代码形态与原工程存在巨大差异：

- 静态资源大体保留，但被展开/转成 AssetRipper 的导出格式；
- VFX 参数在场景层保留正确；
- 目标 9 个 compute shader 的导入格式问题已在产物级解决；
- 但导出脚本方法体大量为空，且 OasisScene 展开成完全不同的对象规模与 active 状态。

因此当前导出工程**不是**原工程的可运行等价物。

## 2. 项目级设置

| 项目 | 原工程 | 导出结果 | 判断 |
|---|---|---|---|
| Unity 版本 | `6000.3.25f1 (e1dba0a9aba4)` | 同左 | 一致 |
| GraphicsSettings.m_CustomRenderPipeline | `fileID: 0` | `fileID: 0` | 一致，均由 QualitySettings 指定 URP |
| Build Settings 场景 | Terminal / Oasis / Garden / Cockpit | 同左 | 一致 |
| Quality levels | Mobile Low / Mobile High / PC Low / PC High，当前 `3` | PC Low / PC High，当前 `1` | 构建裁剪，当前为 PC High |
| Layers | MainLight / CinemachineTarget / ScreenCamera / Terminal / Location 等 | 同名 layer 保留 | 一致 |
| URP / VFX / Cinemachine / Input System / Splines | `17.3.0` / `3.1.6` / `1.20.0` / `2.9.1` | 同左 | 一致 |
| ProjectSettings 文件数 | 36 | 25 | 导出裁剪；缺失多项编辑器/平台/XR/Burst 设置 |

包差异：

- 原工程独有：Rider/VS IDE、Learn、Multiplayer Center、Pipeline、Recorder、Test Framework 等编辑器/开发包；
- 导出独有：Unity 6 内置模块及本轮已落的 profiling / collections 支持；
- 这些差异不足以解释 VFX 运行时失败。

## 3. 资源形态

| 类型 | 原工程 | 导出结果 |
|---|---:|---:|
| Assets 文件总数 | 3398 | 4568 |
| `.meta` | 1793 | 2302 |
| `.png` | 403 | 424 |
| `.prefab` | 285 | 31 |
| `.fbx` | 255 | 0 |
| `.mat` | 206 | 228 |
| `.asset` | 121 | 1318（compute-format 中 9 个已换为 `.compute`） |
| `.shadergraph` | 86 | 0 |
| `.shadersubgraph` | 40 | 0 |
| `.shader` | 16 | 117 |
| `.cs` | 66 | 63 |
| `.vfx` | 1 个目标 VFXG_TerrainSand | 0 |
| `.compute` | 0 | 9 |
| VisualEffectAsset `.asset` | 0 | 1 个 `VFXG_TerrainSand.asset` |

解释：

- 原工程保留 `.vfx`、ShaderGraph、prefab、FBX；
- 导出工程把这些资源展开/转换为 `.asset`、`.shader`、`.mat`、`.png`；
- 这不是简单复制差异，而是导出管线对不同资产类型的重新序列化。

## 4. OasisScene 结构

| 项目 | 原工程 | 导出结果 |
|---|---:|---:|
| Scene 文件大小 | 10,382,809 bytes | 8,416,435 bytes |
| YAML documents | 562 | 14,905 |
| GameObject | 51 | 4141 |
| active GameObject | 47 | 4121 |
| inactive GameObject | 4 | 20 |
| Camera 组件 | 1 | 2 |
| MeshRenderer / SkinnedMeshRenderer 等 | 6 | 4364 |
| active renderer | 2 | 4355 |

原工程 OasisScene：

- 一个 `Cinematic Physical Camera A`；
- FOV 8.5；
- depth 33.13；
- GameObject 标记为 inactive，但原游戏通过场景切换逻辑控制启用与 culling。

导出结果 OasisScene：

- 额外的 active `MainCamera`，layer 11，FOV 40，depth 2；
- `Cinematic Physical Camera A` 仍存在；
- 大量 prefab/场景对象被展开为独立 GameObject，导致 renderer 数量从 6 增至 4364。

这是 Game View 黑屏的重要结构背景：导出场景不再是原场景的等价对象集合与 active 状态。

## 5. 脚本代码

| 项目 | 原工程 | 导出结果 |
|---|---:|---:|
| C# 文件数 | 66 | 63 |
| 空方法数（启发式统计） | 1 | 239 |
| 方法声明近似总数 | 396 | 292 |

`SceneTransitionManager.cs`：

| 项目 | 原工程 | 导出结果 |
|---|---:|---:|
| 文件大小 | 19,561 bytes | 3,474 bytes |
| 行数 | 625 | 218 |
| 方法声明近似数 | 33 | 33 |
| 空方法数 | 0 | 25 |

原工程中存在完整逻辑：

- `OnBeginCameraRendering`
- `EnableScene`
- `UpdateCullingMasks`
- `SetupInitialState`
- 主光、fog、skybox、RenderSettings 切换

导出结果中这些方法全部为空方法体。这直接导致导出工程无法按原工程方式进入 Oasis 的渲染状态。

## 6. VFXG_TerrainSand 资产

| 项目 | 原工程 | 导出结果 |
|---|---|---|
| 表示形式 | `VFXG_TerrainSand.vfx` | `VFXG_TerrainSand.asset` |
| 文件大小 | 785,832 bytes | 50,517 bytes |
| compute shader 来源 | VFX Graph 运行时编译产物 | 9 个独立 ComputeShader asset / `.compute` |
| 本轮目标 shader 源码 | 内嵌 MSL 于 IL2CPP build | HLSL 候选写入 `.compute` |

VFX Graph 的完整 graph 数据在导出 `.asset` 中被压缩为运行时 VisualEffectAsset 表示；不能按字节或字段数量做等价比较。

### 参数保留情况

P3/P5 证据显示 6 个 exposed property 在场景层保留：

| property | graph default | original prefab | exported scene | Play 状态 |
|---|---|---|---|---|
| Alpha | 0.503 | 0.824 | 0.824 | 0.824 |
| windStrengh | 0.15 | 0.15 | 未显式覆盖 | 0.15 |
| SandColor | 1.7207952, 1.3259043, 1.0811279, 1 | 1.6621785, 1.2807391, 1.0443007, 1 | 同 prefab | 同 prefab |
| Wind_Dir_angles | 0,0,0 | 355.4527, 307.54663, -4.28e-7 | 同 prefab | 同 prefab |
| Wind_Dir_position | 0,0,0 | 0,0,-157.44 | 同 prefab | 同 prefab |
| Wind_Dir_scale | 1,1,1 | 1,1,1 | 同 prefab | 同 prefab |

结论：**VFX 参数保留正确，不能把黑屏归因于 property 丢失。**

## 7. ComputeShader 形态与导入

- 原工程 `Assets/` 下没有 `.compute`，因为 VFX Graph shader 是运行时生成的；
- 原始 IL2CPP build 的 `sharedassets1.assets` 中有内嵌 MSL；
- 导出工程原本有 35 个 ComputeShader `.asset`，`source:` 全空；
- 当前 compute-format 结果中：
  - 9 个目标 VFXG_TerrainSand shader 已替换为 `.compute`；
  - 26 个其他 ComputeShader 仍是 `.asset`；
  - 目标 shader 的 `was not imported correctly` 从 24 降到 0；
  - 其他 26 个仍产生大量 import failure。

因此目标 shader 的导入格式问题已解决，但整体工程的 ComputeShader 导入问题仍未解决。

## 8. 运行时证据对照

| 项目 | 原工程 | 导出结果 |
|---|---|---|
| Oasis Play 截图 | 正常场景 | 全黑 |
| 目标 VFX property | 正确 | 正确 |
| 目标 compute shader import failure | 0 | 9 个目标已降到 0，但其他 shader 仍失败 |
| Game View 根因 | 不适用 | 空方法体 + 场景状态展开/active 差异 |
| buffer / dispatch | 尚未取得 | 尚未取得 |

## 9. 最终判断

当前导出结果与原工程的差异分为三类：

### 可解释的格式/裁剪差异

- prefab / FBX / ShaderGraph / `.vfx` 被展开或转换；
- QualitySettings 从 4 级裁剪为 2 级；
- IDE / XR / test framework 等编辑器包缺失；
- 这些差异本身不是当前黑屏的直接证据。

### 已修复的问题

- 目标 9 个 VFXG_TerrainSand compute shader：
  - 从 `.asset.source` 改为 `.compute + ComputeShaderImporter.meta`；
  - Play 阶段目标 import failure 降为 0。

### 仍未解决的运行时阻塞

- 约 239/292 个导出方法为空；
- `SceneTransitionManager` 25 个方法为空；
- 导出 OasisScene 有 4141 个 GameObject、4355 个 active renderer；
- 与原工程的 51 个 GameObject、2 个 active renderer 完全不同；
- Game View 仍全黑；
- buffer / dispatch 仍未取得。

因此当前不能宣称导出工程与原工程运行时等价，也不能据此宣称 VFX shader 恢复成功。
