# R-01：导出产物一次性修补手册（Mono / URP / Unity 6.3 类项目）

- 记录日期：2026-12-17
- 文档定位：**项目级规则**——同类项目重新导出后必须按本手册的顺序一次执行产物级修补，而不是逐轮等 Unity 报错再修。本规则与 R-00 配套：R-00 判定修复归属，R-01 规定产物级修补的执行顺序与验证标准。
- 目的：同类项目**重新导出后按本手册一次执行全部产物级修补**，避免逐轮试错。来源是把 `sephiria-export-product-patches.md` 十九轮记录中最终有效的操作按执行顺序重组；被推翻的中间尝试不列入。
- 适用范围：AssetRipper 导出的 Unity 6000.3 + URP 17.3 + Mono 后端 + Mirror/FMOD/Heathen Steamworks/XNode 类工程。其他版本/管线先按 R-00 §4 检查源码规则覆盖情况，不要盲套。
- 规则归属：全部为**产物级一次性修补**（R-00 §3）；源码规则（facade 类型转发、6.3 shader 能力/重定向）已随重导自动生效，本手册不再包含它们。

## 0. 执行前必做

1. **确认导出设置**：`ShaderExportMode=Decompile`、`ScriptContentLevel=Level2`、`BundledAssetsExportMode=DirectExport`、`EnableStaticMeshSeparation=True`、`EnableAssetDeduplication=True`。设置错会导致 dummy shader 覆盖，须重导而非修补。
2. **不要打开 Unity**：新导出无 `Library/`，本手册的 GUID 迁移用**已知固定值**（见 §4），不依赖 `Library/PackageCache`。先打完补丁再打开。
3. **做备份**：复制一份 `ExportedProject` 到临时目录；脚本/IL/DLL 修改不可逆。
4. **固定 GUID 表**（URP 14.0.12 与 17.3.0 相同，跨导出恒定）：
   - `UniversalRendererData` = `de640fe3d0db1804a85f9fc8f5cadab6`
   - `FullScreenPassRendererFeature` = `b00045f12942b46c698459096c89274e`
   - `ScreenSpaceLensFlare` = `06437c1ff663d574d9447842ba0a72e4`
   - `Light2D` = `073797afb82c5a1438f328866b10b3f0`
   - `Sprite-Lit-Default`(package) = `e260cfa7296ee7642b167f1eb5be5023`
   - `Sprite-Unlit-Default`(package) = `13c02b14c4d048fa9653293d54f6e0e1`
   - `ParticlesUnlit`(package) = `0406db5a14f94604a8c57ccfbc9f3b46`

## 1. 先检查源码规则是否已自动覆盖（不要重复手工改）

| 检查项 | 期望值（源码修复已生效） | 若不符 |
|---|---|---|
| Tile 资产行数 | `m_Sprite/m_Color` 存在，约 36 行（非 14 行空壳） | 源码 facade 修复未生效，检查 `BaseManager.FindType` |
| `TextMeshPro_*Bitmap.shader` 标记 | `Semantic template: TMPBitmap`（非 Textured） | 6.3 shader 能力未生效，检查 `UnityVersionProfile` |
| `Shader Graphs_Fog.shader` 标记 | `Semantic template: PropertyDrivenFog` | 同上，`MaterialPropertyBlockFog` 能力 |
| `Sprite-Lit-Default.mat` 的 m_Shader | package GUID `e260cfa7...` | shader 重定向未生效 |

满足则**跳过所有 shader 手工改写**——这是本次十八轮最大的教训。

## 2. 脚本类修补（Assets/Scripts，用 Python 批量）

按顺序执行，每项都有 grep 验证：

| # | 目标 | 判定条件（grep） | 操作 | 验证 |
|---|---|---|---|---|
| 1 | Mirror CS0507 | `public override void (Serialize\|Deserialize)SyncVars` | `public` → `protected`（保留缩进） | 残留 0 |
| 2 | 无用 using | `using Unity.VisualScripting;` 且全文无其他 `VisualScripting` | 删除该行 | 残留 0 |
| 3 | enum 可见性 | `private enum Request` | → `public enum Request` | 残留 0 |
| 4 | ToHexString | `.ToHexString()` | → `"<color=#" + ColorUtility.ToHtmlStringRGB(x) + ">"` | 残留 0 |
| 5 | 多行 switch-in-插值 | `ToHtmlStringRGB(\w+ switch` | 改三元表达式内联 | 残留 0 |
| 6 | iterator ref | `ref int reference` | 改直接索引交换 | 残留 0 |
| 7 | DamageKey CS0191 | `new DamageKey\n\s*\{`（**不要**依赖 `readonly struct` 同文件） | → `new DamageKey(reader.ReadString(), _Read_EDamageElementalType(reader))` | 对象初始化器残留 0 |

**坑**：CS0191 扫描必须直接搜对象初始化器 `new <Type>{`，因为类型声明与初始化器常在不同文件（`DamageKey.cs` vs `Mirror/GeneratedNetworkCode.cs`）。第十六轮因此漏检。

## 3. IL 补丁（两份 DLL 副本：Assets/Plugins 与 AuxiliaryFiles/GameAssemblies）

用 Mono.Cecil（临时Console项目，补丁后删除），三个模式：

| DLL | 补丁 | 验证 |
|---|---|---|
| `Heathen.Steamworks.dll` | `API.App.Client.Initialize` 中 `call RestartAppIfNecessary` → 前插 `Pop` + 替换为 `Ldc_I4_0` | ikdasm 调用数 0 |
| `FMODUnity.dll` | ① `PopulatePlatformsFromAsset()` 清空指令加 `Ret`；② `LinkPlatform` 加 `Ldarg_1; Brfalse_S(ret)`；③ `FindPlatform` 在 `stloc.1` 后加 `Ldloc_1; Brfalse_S(MoveNext)` | code size=1 / IL 形态匹配 |
| `UniTask.dll` | `OnParticleUpdateJobScheduled(param)` 重命名 `_Internal`，新增无参方法传 `default` 调用之 | 两方法并存 |

**坑**：`RestartAppIfNecessary` 前必须 `Pop` 弹掉 `AppId_t` 参数，否则 `ret` 处 InvalidProgramException。Cecil 写入要用 `InMemory=true` + `AssemblyResolver` 指向 Plugins 目录（否则解析依赖失败）。

## 4. 资产引用与渲染修补

| # | 目标 | 操作 | 验证 |
|---|---|---|---|
| 1 | broken DLL | 删 `Unity.VisualScripting.DocCodeExamples.dll` + `.meta`（GUID `0f1b6d0d...` 引用数应为 0） | Plugins 无 VisualScripting；打开后 caseNodes 消失 |
| 2 | RendererFeature 断链 | `Glitch.asset`/`FullScreenPassRendererFeature.asset`/`ScreenSpaceLensFlare.asset` 的 m_Script → package 固定 GUID + fileID 11500000 | 断链 GUID 残留 0 |
| 3 | renderer 类型 | `UniversalRenderPipelineAsset_Renderer.asset` 整体换 `UniversalRendererData` 模板正文，保留 `.meta` GUID、m_Name、当前导出的 feature 引用与 map | m_Script=`de640fe3...`、含 m_OpaqueLayerMask |
| 4 | Light2D 引用 | 所有 `fileID: 796348501, guid: <URP2D旧GUID>` → `fileID: 11500000, guid: 073797af...` | 旧 GUID 残留 0 |
| 5 | 可迁移 DLL | 删 11 个引用数为 0 的 DLL + `.meta`（`UnityEngine.*Module` 6 个、`Unity.RenderPipelines.Core.Runtime.Shared/GPUDriven.Runtime`、`Unity.UnifiedRayTracing.Runtime`、`Unity.InternalAPIEngineBridge.004`、`Unity.RenderPipelines.Universal.2D.Runtime`）；删前逐个核对 GUID 引用数 | DLL 数减少、旧 GUID 残留 0 |
| 6 | FMOD bank | 复制 `Master.bank`/`Master.strings.bank`/`BGM.bank` 到 `AnimalFarmFMOD/Build/Desktop/` 与 `Assets/StreamingAssets/AnimalFarmFMOD/Build/Desktop/` | 两路径各 3 bank |
| 7 | EnemySpawner/BossSpawner.parent 未赋值 | 在 `FloorGenerator.cs` 的 `Awake()` 里补扫描：对 `GetComponentsInChildren<BossSpawner>(true)` 与 `<EnemySpawner>(true)` 逐个 `parent = this`。**不要**逐 prefab 硬编码 fileID（见 §8 #6） | 过场 `GoToFuture` 后 `Stage could not be found` 消失 |

**坑**：删 DLL 前必须逐个统计 GUID 在 Assets 全文的引用数；`Unity.RenderPipelines.Universal.2D.Runtime` 有 322 处 Light2D 引用，必须先做 #4 迁移再删。`Ref [_Stencil]` 等 shader 状态不要手工改（源码已保证）。

## 5. 插件、配置与存档

- 复制 native 库到 `Assets/Plugins/`：`fmodstudio.bundle`、`steam_api.bundle`、`libEOSSDK-Mac-Shipping.dylib`、`lib_burst_generated.bundle`，每个生成 `fileFormatVersion: 2` + 唯一 GUID 的 `.meta`。
- `SteamManager.cs` 的 `RestartAppIfNecessary` 块加 `#if !UNITY_EDITOR`。
- 工程根创建 `steam_appid.txt`（Sephiria=2436940，同类项目从 `steamapps/appmanifest_<id>.acf` 读）。
- StreamingAssets：源码通常自动导出 19 个文件；只有为空时才从原游戏 `Data/StreamingAssets` 手工复制。
- 存档冲突：删除本地 `~/Saved Games/<Game>/` 与 Steam Cloud 两边 `.sav`，先备份；Steam Cloud 可能重新同步。

## 6. 验证（必须全部通过才算完成）

```
CS0507 残留 = 0
CS0191 对象初始化器残留 = 0
Steam RestartAppIfNecessary 调用 = 0
UniTask 无参回调 = 1
renderer m_Script = de640fe3...、含 m_OpaqueLayerMask
所有断链 GUID 残留 = 0
native 库齐全（4 个）
bank 两路径齐全（各 3）
打开 Unity 后：caseNodes = 0、编译 error = 0
```

## 7. 已知非致命噪声（不要修，避免浪费轮次）

| 日志 | 依据 |
|---|---|
| `CS0436` ×300+ | `cs0436-generated-network-code-conflict.md`：不影响进 Play |
| `CS0169/CS0649/CS0162/CS0219/CS0414/CS0252/CS0618/CS0675/CS8632` | 反编译产物常见 warning |
| `Steam App List 404` | 废弃 Web API，SDK 失败路径正常回调 |
| `Buff ... overwritten`、`unknownNodes.Count`、`Stencil Solid Color is null` | 原游戏防御性日志 |
| 其他 `Stage could not be found` | 先按 §4 #7 在 `FloorGenerator.Awake` 补 parent 赋值；`EnemySpawner.cs:157-182` 判空 + return，即使未修也不阻断流程 |
| `adb: Unable to list connected devices` | Unity Android 模块后台探测，与游戏无关 |

## 8. 禁止事项（本次踩过的坑）

1. 不要跨版本照搬 shader fragment——先查源码 profile 门控，否则改了也被下次重导覆盖。见 `unity-version-shader-capability-gate.md`。
2. 不要从 listing 照搬完整 shader 公式（本次 clip 逻辑漏 `TEXCOORD2.zw` 导致文字全空白）；产物级用最小充分公式。
3. 不要用空变量写 GUID——本次曾把两个 feature 的 m_Script 写成 `guid: ` 空值。跨脚本参数必须校验非空。
4. 不要把连锁异常当根因修：XNode `caseNodes` 的根因是 broken DLL 导致 `Assembly.GetTypes()` 失败，不是 `SelectorNode_Switch.cs` 本身。
5. 不要漏项：第四轮的 DocCodeExamples 删除在第十六轮漏掉，导致第十八轮返工。本手册 §4 #1 固化了该项。
6. 不要把运行时赋值字段当序列化 PPtr 断链来硬编码：`EnemySpawner.parent`/`BossSpawner.parent` 的序列化值本来就是 0，由 `FloorGenerator.CreateProp` 在**动态实例化**路径赋值（`FloorGenerator.cs:735-738`）；预置在 prefab 里的静态 spawner 不走该路径。正确修法是在 `FloorGenerator.Awake` 里对 `GetComponentsInChildren` 赋 parent（§4 #7），而不是逐 prefab 把 `parent: {fileID: 0}` 改成某个组件 fileID——后者是硬编码，换工程/换 GUID 即失效。判定依据：组件同文件里其他 PPtr（如 `beginSpawnSoundEvent`）能正常导出，说明 PPtr 导出本身没问题。
