# P0 Baseline：Unity 6.3 universal3dsample VFX recovery

- 记录日期：2026-12-15
- 阶段：P0，静态基线冻结
- 状态：静态输入冻结完成；运行时参照可用性仍需用户授权验证
- 适用范围：仅用于 `docs/plan/unity6-vfx-compute-shader-recovery-plan.md` 的验证，不代表任何源码通用能力已完成

## 1. 输入体量

| 输入 | 路径 | 体量 |
|---|---|---:|
| 原 Unity 工程 | `sample/universal3dsample/` | 9.7 GiB |
| 原 IL2CPP 构建 | `sample/builds/universal3dsample-macos-arm64-il2cpp.app` | 1.2 GiB |
| 基础修复后的导出工程 | `exports/universal3dsample/2/ExportedProject` | 6.2 GiB |
| VFX/URP/Core 包缓存 | `sample/universal3dsample/Library/PackageCache/` | 1.7 GiB |

文件级哈希清单：

```text
docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/input-hashes.tsv
```

清单摘要：

```text
159544 files
18.35 GiB
SHA-256: 920ea7e2110f6bc8d9e601ba5f32fc70bcf963f8b6eaa49a53a09c90e8fbfeea
```

摘要文件：

```text
docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/input-hashes.sha256
```

## 2. 验证副本

- 基线工程：`exports/universal3dsample/2/ExportedProject`
- 验证副本：`exports/universal3dsample/2-vfx-validation/ExportedProject`
- 创建方式：APFS clone (`cp -ac`)
- 校验：关键文件 inode 不同，内容 SHA-256 相同

示例校验：

| 文件 | baseline SHA-256 | clone SHA-256 |
|---|---|---|
| `Assets/VisualEffectAsset/VFXG_TerrainSand.asset` | `6a4fc190b9033b435dd52e92a3613c6541fe053c241a28ca6bcd144c0f24e06b` | 同 |
| `Assets/ComputeShader/_VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset` | `c72fe7db69c3c58e9e70b0cecfb9583fb6992b62f57a3b672507418035882b46` | 同 |

约束：所有 P4 写回只在验证副本进行，不修改 `exports/universal3dsample/2/ExportedProject`。

## 3. 最小闭环试点

| 项目 | 选定值 |
|---|---|
| VFX Graph | `VFXG_TerrainSand` |
| 原 `.vfx` | `sample/universal3dsample/Assets/Scenes/Oasis/VFX/VFXGraph/VFXG_TerrainSand.vfx` |
| 原 GUID | `f0162a0d777570a40b3ad5122f90d97f` |
| 原 prefab 对象 | `VFXG_Terrain_Sand`，位于 `sample/universal3dsample/Assets/Scenes/Oasis/VFX/Prefabs/VFX_Oasis.prefab` |
| 导出 VFX asset | `exports/universal3dsample/2/ExportedProject/Assets/VisualEffectAsset/VFXG_TerrainSand.asset` |
| 导出 GUID | `c96fa1bbbdb150846873425d3ec5c21c` |
| 导出场景对象 | `VFXG_Terrain_Sand`，VisualEffect component `m_GameObject: {fileID: 1449}` |
| 最小 kernel | `_VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset` |
| 选择理由 | Initialize context 逻辑边界清晰，适合先验证 kernel 调度、buffer 初始化和 property 绑定 |

注意：以上 GUID、路径和文件名只用于当前 sample 的 fixture wiring，不得进入源码通用判断链。

## 4. VFX 组件固定值

导出场景中的 `VisualEffect` 组件：

```text
m_InitialEventName: OnPlay
m_InitialEventNameOverriden: 0
m_StartSeed: 0
m_ResetSeedOnPlay: 1
m_AllowInstancing: 1
```

Property sheet：

| 类型 | 名称 | 值 |
|---|---|---|
| Float | `Alpha` | `0.824` |
| Vector3 | `Wind_Dir_angles` | `{x: 355.4527, y: 307.54663, z: -4.2823478E-07}` |
| Vector3 | `Wind_Dir_position` | `{x: 0, y: 0, z: -157.44}` |
| Vector3 | `Wind_Dir_scale` | `{x: 1, y: 1, z: 1}` |
| Vector4 | `SandColor` | `{x: 1.6621785, y: 1.2807391, z: 1.0443007, w: 1}` |

原 prefab 额外存在 `windStrengh = 0.15`，`m_Overridden: 0`，即使用 graph 默认值；导出工程里该 property 不再显式出现在 sheet 中。此差异需 P3 核对，不得假设为导出缺陷。

## 5. 相机与参照说明

导出场景静态对象：

| 对象 | 状态 |
|---|---|
| `MainCamera` | `m_IsActive: 1`，`Camera.m_Enabled: 1` |
| `Cinematic Physical Camera A` | `m_IsActive: 0`，`Camera.m_Enabled: 1` |

原工程静态 `OasisScene.unity` 中 `Cinematic Physical Camera A` 为未激活状态；因此原工程参照必须在 Play 后以实际 Game View 正在渲染的相机为准，不能在静态 YAML 层假设相机名。运行时需记录实际相机名、位置、旋转、FOV 和分辨率。

## 6. 当前已知限制

- 当前 `sample/universal3dsample/Library/ShaderCache/` 未发现按 `VFXG_TerrainSand` 文件名命中的缓存。
- 尚未执行 Unity / Xcode / Frida / LLDB 运行时操作。
- 原工程和原 player 的可运行性尚未在本阶段验证。
- 本阶段没有提取 Metal shader blob，也没有解码 VFX opcode。
