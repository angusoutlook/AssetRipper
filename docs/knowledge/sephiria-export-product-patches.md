# Sephiria 导出产物修补记录

- 记录日期：2026-12-16
- 适用产物：`exports/saphiria-1`（Sephiria，`6000.3.21f1`，Mono 后端）
- 规则归属：以下全部为**产物级一次性修补**（R-00 §3），重导出后必须重新应用，不属于 AssetRipper 源码能力；每一项判断依据均为资产结构、程序集身份或 Unity 版本，不含项目专属 GUID。
- 前置：本次重导前已确认 `ShaderExportMode=Decompile`，`.shader` 中 `DummyShaderTextExporter` 命中为 0，无需 dummy shader 恢复。

## 已执行的修补（2026-12-16）

| 项 | 操作 | 判断依据 | 验证结果 |
|---|---|---|---|
| Mirror CS0507 | 按 `mirror-weaver-cs0507.md:48-67` 脚本，把 `public override void (Serialize\|Deserialize)SyncVars` 改为 `protected` | 程序集身份为 Mirror + 反编译脚本访问修饰符与基类不符 | 271 文件、542 方法；残留模式 0 |
| StreamingAssets | 从原游戏 `Data/StreamingAssets` 复制 19 个文件（FMOD bank、UnityServices 配置、16 个本地化 JSON） | 平台结构中的 StreamingAssets 目录角色；工程侧该目录为空 | 21 个文件（含下述嵌套 bank） |
| native 插件 | 复制 `libEOSSDK-Mac-Shipping.dylib`、`lib_burst_generated.bundle`、`steam_api.bundle`（含内嵌 `libsteam_api.dylib`）到 `Assets/Plugins` | 导出脚本/DLL 引用的 native 库名对照原游戏目录 | Plugins 下三个平台库齐全 |
| Steam relaunch（IL） | `Heathen.Steamworks.dll` 的 `API.App.Client.Initialize` 中 `call SteamAPI::RestartAppIfNecessary` 改为 `pop; ldc.i4.0` | 该调用前 `op_Implicit` 压入了 `AppId_t`，必须先弹栈（新版程序集，见 `steam-relaunch-dialog-in-editor.md:72`） | ikdasm 调用数 0；Plugins 与 GameAssemblies 两份 md5 一致 |
| Steam relaunch（源码） | `SteamManager.cs` 的 `RestartAppIfNecessary(AppId_t.Invalid)` 块加 `#if !UNITY_EDITOR` | 运行环境是 Editor 而非 Player（同文档 `:74-83`） | `#if !UNITY_EDITOR` 命中 1 |
| FMOD 平台（IL） | `FMODUnity.dll` 三处：`PopulatePlatformsFromAsset()` 改 `ret`；`LinkPlatform` 加 `ldarg.1; brfalse.s ret`；`FindPlatform` 在 `get_Current/stloc.1` 后加 `ldloc.1; brfalse.s MoveNext` | 新版程序集含 `LinkPlatformToParent`，需 demo5 全套（`fmod-settings-platform-bank-path.md:54-90`） | 三处 IL 形态逐一 ikdasm 确认；两份 DLL md5 一致 |
| FMOD bank 路径 | bank 复制到 `AnimalFarmFMOD/Build/Desktop/` 与 `Assets/StreamingAssets/AnimalFarmFMOD/Build/Desktop/` | `sourceBankPath` + `Platform.BuildDirectory` 路径规则（同文档 `:37-52`） | 两路径各 2 个 bank |
| 可迁移官方 DLL 删除 | 删除 11 个引用为 0 的 DLL 及 `.meta`：`UnityEngine.RenderAs2DModule/AdaptivePerformanceModule/UnityConsentModule/HierarchyModule/InsightsModule/PhysicsBackendPhysXModule/ShaderRuntimeModule/VectorGraphicsModule`、`Unity.RenderPipelines.Core.Runtime.Shared/GPUDriven.Runtime`、`Unity.UnifiedRayTracing.Runtime`、`Unity.InternalAPIEngineBridge.004` | 逐个 DLL 的 GUID 在全部资产文本中引用数为 0（`urp-fullscreen-pass-destroy-edit-mode.md:141`） | 删除 24 个文件；残留 0 |

## 明确保留 / 不适用

- `Unity.RenderPipelines.Universal.2D.Runtime.dll`：最初按 GUID 引用 323 处判断保留，但 Unity 打开时报与 `com.unity.render-pipelines.universal` 的 `Unity.RenderPipelines.Universal.2D.Runtime.asmdef` 同名冲突。正确解法是迁移后删除，见下方"第二轮 Unity 编译错误"记录。
- `Unity.2D.Tilemap.Extras.dll`、`Unity.Services.*`、Mirror/UniTask/FMOD/Heathen/Steamworks 等：白名单或第三方，保留。
- `FMODStudioSettings.asset`：文件名正确（是主设置，含 12 个 Platform 引用），不存在 demo 系列的主设置错位，故未做文件名交换。
- CS0191：无 `readonly struct` 对象初始化器命中，不修。
- DOTS `DOTSCompilerGeneratedAttribute`：无生成文件，不修。
- UniTask `OnParticleUpdateJobScheduled`：无命中，不修。
- asmdef 同名冲突：工程内 asmdef 数为 0，不适用。
- Dummy shader / renderer feature 空元素：命中 0，不修。
- 364 条 `No package source GUID mapping ... falling back to assembly GUID`：既有现象，不归因于本轮。

## 第二轮 Unity 编译错误修补（2026-12-16，用户打开工程后反馈）

| 错误 | 根因 | 操作 | 验证 |
|---|---|---|---|
| `CS0234: Unity.VisualScripting does not exist`（`CostumeEquipEffect.cs`） | 反编译脚本只有一行无用 `using Unity.VisualScripting;`，全文无该命名空间任何类型使用；manifest 无 visualscripting 依赖 | 删除该 using 行 | 残留 0 |
| `CS0051: Request less accessible than method` + `CS0122: MagicFountain.Request inaccessible`（`MagicFountain.cs`、`GeneratedNetworkCode.cs`） | `private enum Request` 被 protected 的 Weaver 生成方法与 public 的 `GeneratedNetworkCode` 引用，访问级别不足 | `private enum Request` → `public enum Request` | 编译错误对应项消除 |
| `Plugin 'Unity.RenderPipelines.Universal.2D.Runtime.dll' has the same filename as Assembly Definition File` | 该 DLL 与 URP package 的 `.asmdef` 同名；且本工程有 1131 处 `Light2D` + 1 处 `Renderer2DData` 真实 m_Script 引用，不能直接删 | 按 R-00:67 同时迁 GUID 与 fileID：`fileID: 796348501 → 11500000` + GUID 换 `Light2D.cs.meta` 的 `073797afb82c5a1438f328866b10b3f0`；`fileID: 1561790554 → 11500000` + GUID 换 `Renderer2DData.cs.meta` 的 `11145981673336645838492a2d98e247`；再删 DLL 与 `.meta` | 迁移 323 文件/1132 引用，旧 GUID 残留 0，新 Light2D GUID 引用 322，DLL 已删 |

- 与 demo6 的差异：demo6（2022.3）该 DLL 为 0 引用可直接删；Sephiria 用了 2D Renderer，必须先迁移脚本引用。这印证 R-00：不能把单个 fixture 的引用情况当通用结论。
- 源码 GUID 来自当次 `Library/PackageCache/com.unity.render-pipelines.universal@a0dd9d2bd983/Runtime/2D/` 的 `.cs.meta`，不是跨导出复制。

## 第三轮 Unity 编译错误修补（2026-12-16，用户再次打开工程后反馈）

均为反编译产物语法非法，归属产物级修补（R-00 §3"生成代码语法非法"）。

| 错误 | 根因 | 操作 | 验证 |
|---|---|---|---|
| `CS1929: Color has no ToHexString`（`CostumeEquipEffect.cs:95`） | 反编译调用了不存在的扩展方法；工程别处用 `ColorUtility.ToHtmlStringRGB` | 改为 `"<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">"` | `.ToHexString()` 残留 0 |
| `CS0191 ×2`（`GeneratedNetworkCode.cs:1216-1217`） | `readonly struct DamageKey` 用对象初始化器；`DamageKey.cs:8` 已有匹配构造函数 | `_Read_DamageKey` 改为 `new DamageKey(reader.ReadString(), _Read_EDamageElementalType(reader))`，按 `readonly-struct-object-initializer-cs0191.md:62-71` | readonly struct 对象初始化器残留 0 |
| `CS8967 ×2`（`UI_RunResultPanel.cs:1192,1589`） | C# 9.0 不允许非逐字插值字符串中换行；switch 表达式跨行嵌在 `$"..."` 内 | 把 switch 提取到插值前的局部 `Color damageColor/damageColor2`，插值内只调用 `ColorUtility.ToHtmlStringRGB(局部变量)` | 多行 switch-in-插值残留 0 |
| `CS8176 ×2`（`Unit_QQBoss.cs:4048-4049`） | `CreateSealLightChainRoutine` 是 `IEnumerator`（iterator），内部用 `ref int` 局部变量 | 改为直接索引交换 `sectorOrder[num2]=sectorOrder[num3]; sectorOrder[num3]=原num2值`，等价原地 swap 语义 | ref 局部变量残留 0 |

## 第四轮 Unity Console 运行时错误修补（2026-12-16，用户打开工程后反馈）

| 错误 | 根因 | 操作 | 验证 |
|---|---|---|---|
| `Unloading broken assembly Unity.VisualScripting.DocCodeExamples.dll` | 该 DLL 引用缺失的 `Unity.VisualScripting.Core/Flow`，且 GUID 引用数为 0 | 删除 DLL 与 `.meta` | 残留 0 |
| `ReflectionTypeLoadException`（`EventBusExamples`/`VariableExamples` 加载 VS Core/Flow 失败，堆栈 `XNode.NodeDataCache.BuildCache → Assembly.GetTypes`） | 同一个 broken DocCodeExamples DLL 里的示例类型触发 | 随 DLL 删除一并消除 | 待 Unity 重开确认 |
| `KeyNotFoundException: 'caseNodes'` ×大量（`XNode.NodeDataCache.UpdatePorts`） | **连锁异常**：上面 ReflectionTypeLoadException 中断了 `NodeDataCache.BuildCache()`，字典未建完整；`SelectorNode_Switch.cs:17` 的 `caseNodes` dynamicPortList 本身无错 | 不改脚本，按 R-00 §6"连锁异常不能当根因" | 待 Unity 重开确认自愈 |
| `Script error: OnParticleUpdateJobScheduled` ×2 | UniTask 的 `AsyncParticleUpdateJobScheduledTrigger.OnParticleUpdateJobScheduled(ParticleSystemJobData)` 带参，与 Unity 无参消息不匹配 | 按 `unitask-onparticleupdatejobscheduled.md` IL 补丁：原方法重命名 `_Internal`，新增无参方法传 `default` 调用之 | ikdasm 两方法并存；Plugins 与 GameAssemblies 两份 md5 一致 |
| `UniversalRenderPipelineAsset_Renderer is missing RendererFeatures` | `m_RendererFeatureMap` 被导出为单个 hash 字符串，而 URP 17.3 要求是 `List<long>`（`ScriptableRendererData.cs:41`），数量与 features 不等导致 `mapValid=false` | 改为 2 元素列表 `[0, 0]`，让 URP 走 `mapValid` 分支自动重链（`:173-185`） | YAML 列表 2 项，与 2 个 feature 对应 |

- 本轮体现了 R-00 §6 的"先修第一个异常"：XNode 的几十条 KeyNotFound 不是独立问题，根因是 broken VS DLL 导致反射建缓存失败。

## 第五轮：RendererFeatures 警告仍未消除的续修（2026-12-16）

`[0,0]` 的 featureMap 修法无效——警告定位到 `ScriptableRendererData.cs:81`，即 `m_RendererFeatures.Contains(null)`，说明是 feature 引用加载为 null，不是 map 格式问题。

- 真正的根因：`Glitch.asset`、`FullScreenPassRendererFeature.asset`、`ScreenSpaceLensFlare.asset` 三个资产的 `m_Script` 指向 GUID `c88ab7b37c4f350242674d2efd621c19`，工程里无此 GUID 的 `.meta`——脚本断链，Unity 加载为 null。
- 按 R-00:67 同时迁 GUID 与 fileID 到 URP 包源码（GUID 来自当次 `Library/PackageCache/com.unity.render-pipelines.universal@a0dd9d2bd983/` 的 `.cs.meta`）：
  - `FullScreenPassRendererFeature`（`Glitch.asset`、`FullScreenPassRendererFeature.asset`）：`fileID: 972750921 → 11500000`，GUID → `b00045f12942b46c698459096c89274e`
  - `ScreenSpaceLensFlare`（`ScreenSpaceLensFlare.asset`）：`fileID: 421016351 → 11500000`，GUID → `06437c1ff663d574d9447842ba0a72e4`
- 验证：旧 GUID 残留 0，三个资产 `m_Script` 均为 `fileID: 11500000` + 包源码 GUID。
- 教训：RendererFeatures missing 的判定在 `OnValidate` 的 `Contains(null)`，优先查 feature 资产的 `m_Script` 断链，而不是先改 `m_RendererFeatureMap`。上一轮把 map 改成 `[0,0]` 属于误判，保留了该改动（无害，URP 会重映射），但真正修复是脚本 GUID 迁移。
- `caseNodes`/ReflectionTypeLoadException 是否完全自愈需 Unity 重开确认；若仍报，再单独查 XNode dynamicPortList，不应在本轮直接改脚本。

## 第五轮补充：第一次字体修补（fragment 公式 + atlas 设置，2026-12-16）

用户首次反馈启动画面字体不显示，日志无字体相关报错。按 `tmp-bitmap-font-and-atlas.md:16-43` 检查后做了两项修补（这两项本身必要，但不足以让字体显示，见第六轮）：

- `Assets/Shader/TextMeshPro_Sol_Bitmap.shader`：活动 fragment 是通用 Textured fallback（`sampled * color * i.color`），从同文件注释保留的原始反编译 Metal fragment（`:687-706`）逐行还原通道公式：
  - face = `atlas.r * _Color.rgb`，alpha = `atlas.r * atlas.a * _Color.a`
  - outline = `atlas.g * _OutLine`，shadow = `atlas.b * _Shadow`，各自乘对应 alpha
  - 乘 vertex color、clip rect、`discard`
  - 补齐原 fragment 需要的 `TEXCOORD2`（fallback 顶点结构没有该通道）
- `BoutiqueBitmap9x9 Atlas.png.meta` 与 `Atlas_0.png.meta`：`sRGBTexture/alphaIsTransparency/textureType/textureCompression` 改为 `0/0/0/0`（文档 `:37-41`）；其余 13 个 atlas 已合规。
- 5 个动态字体的图集占位图都存在（源码 `FontAtlasImportPostExporter` 修复已生效），不是该问题根因；字体材质均指向 `TextMeshPro_Sol_Bitmap.shader`（非 fallback）。

## 第六轮：字体仍不显示——真正的根因是活动 Pass 的 ColorMask 0（2026-12-16）

上述 fragment/atlas 修补后用户反馈字体仍不显示，且启动日志无任何字体/shader 错误（游戏正常进入 Title）。

- 真正根因：`TextMeshPro_Sol_Bitmap.shader` 的活动 Pass 顶部是 `ColorMask 0`（`:25`）+ Stencil 全 `ReadMask 0/WriteMask 0/Comp [Disabled]`。`ColorMask 0` 禁止颜色写入帧缓冲，fragment 再正确也不显示。这正是 `generated-ui-shader-colormask-zero.md` 描述的根因，日志无 shader error 也符合该文档现象。
- 按该文档产物级规则，用"非 Hidden_ + 活动 `ColorMask 0` + 暴露 `_ColorMask` 属性"判据扫描，命中 13 个 UI/TMP shader（文档列 11 个 + `TextMeshPro_Distance Field`、`TextMeshPro_Mobile_Distance Field`），全部修正：
  - `ColorMask 0` → `ColorMask [_ColorMask]`
  - Stencil 的 ReadMask/WriteMask/Comp/Pass/Fail/ZFail → `[_Stencil*]` 引用
  - `float4 rect = float4(0,0,0,0)` → `_ClipRect`
- 验证：非 Hidden shader 活动 `ColorMask 0` 残留 0；`Hidden_Shadow*` 保持 `ColorMask 0`（合法 stencil-only Pass，未改）。
- 教训：字体不显示且日志无报错时，先查 shader 活动 Pass 的 `ColorMask`/Stencil 状态，再查 fragment 公式和 atlas 设置。三者是递进关系，ColorMask 是最后一帧的开关。
- 本轮同时保留了第五轮的 fragment 逐通道公式重写和 atlas 导入设置修正，二者仍必要（修好 ColorMask 后通道公式才生效）。

## 第七轮：字体恢复与 Steam appID（2026-12-16）

- 字体问题已在第六轮 ColorMask 修复后确认恢复（用户反馈"字体有了"）。
- 启动日志中的 `SteamAPI.InitEx failed: k_ESteamAPIInitResult_FailedGeneric (1). No appID found`：
  - 根因是 Editor 工程根目录缺 `steam_appid.txt`，不是导出缺陷。appID 从本机 `steamapps/appmanifest_2436940.acf` 读得（`name = Sephiria`，`installdir = Sephiria`）。
  - 产物级处理：在 `ExportedProject/steam_appid.txt` 写入 `2436940`（无换行）。
  - 注意 `steam-relaunch-dialog-in-editor.md:109`：Steam 客户端仍需运行，否则 `SteamAPI.Init()` 仍会失败；加了 appID 只是消除"No appID found"并避免弹窗重启，不等于 Steam 功能完全可用。
  - 弹窗中的 access token 是敏感信息，不写入日志或文档。

## 第八轮：存档冲突与存档删除（2026-12-16，用户确认后执行）

- 现象：游戏内出现"存档文件冲突"界面，本地 `SLOT1.sav`（896 字节，2026-12-12 22:15）与云端 `SLOT1.sav`（768 字节，2026-12-12 13:01）不一致，界面显示本地名字 `s·f`、云端名字 `ERROR`。这不是导出缺陷，是游戏 `CloudAndLocalSaveCompare.cs` 的正常冲突提示；名字异常来自存档反序列化/编码显示，不是文件损坏的直接证据。
- 用户明确要求删除本地与云端存档。删除前做了完整备份到 `tmp/save-backup-20261217/`（local/ 与 cloud/ 两个子目录）。
- 删除内容：本地 `~/Saved Games/Sephiria/` 下 7 个 `.sav`（SLOT1/SLOT2 及所有 TMP/backup）；云端 `~/Library/Application Support/Steam/userdata/631180272/2436940/remote/` 下 2 个 `.sav`。`Options.xml`/`DeviceOptions.xml`/`remotecache.vdf` 保留。
- 注意：Steam Cloud 可能在下次启动把云端记录重新同步下来；若冲突界面复现，需通过 Steam 的 RemoteStorage API 或删除 `remotecache.vdf` 彻底清除，不复用本轮结论。

## 会话级操作记录（2026-12-16，非产物修补）

- git：`git pull` 因 `pull.rebase=true` + 工作区未提交改动失败；用户选择"先提交再合并"，提交 `47b32929c`（ComputeShader 源码导出 + VFX 记录）后 `git pull --no-rebase`，`.gitignore` 冲突按保留 `/sample/**` + 新增 `.dotnet/**` + 新增 `docs/plan/fixtures/VfxRecovery/` 解决，merge 提交 `4c192b9aa`。随后用户执行一次 rebase 中途中止（`git rebase --abort`），恢复到 `4c192b9aa`。
- 工作空间：为 Sephiria 建立符号链接 `Sephiria` → Steam 游戏目录，并在 `.gitignore` 增加 `/Sephiria`（与既有 `/Sephiria Demo` 同模式）。
- 源码修复（与产物修补分开归属）：`BaseManager.FindType` 增加 `ExportedType` 转发跟随，解决 Unity facade 程序集导致的 `Script ID is invalid`；测试 `ForwardedTypeLookupTests` 2 项，全量 421/421 通过。详见 `unity63-rendering-layer-mask.md:78-85`。

## 第九轮：fmodstudio native 库缺失与游戏卡住/无声（2026-12-16）

- 现象：游戏可启动到 Title 但"挺住"（卡住）、无声音；Console 大量 `DllNotFoundException: fmodstudio`（`FMOD.Memory.GetStats` → `RuntimeUtils.EnforceLibraryOrder` → `RuntimeManager.get_Instance`），并连锁出 `SystemNotInitializedException: [FMOD] Initialization failed`、`RuntimeManager.Start()` 的 `NullReferenceException`、`SoundManager` 跳过声音实例。
- 根因：原游戏的 native 库在 `Contents/PlugIns/fmodstudio.bundle`（内部可执行文件名为 `fmodstudio`，无 `.dylib` 扩展名），之前只复制了 `*.dylib`/`*.bundle` 外层匹配，漏掉了它；`DllImport("fmodstudio")` 找不到库。
- 产物级处理：复制整个 `fmodstudio.bundle` 到 `Assets/Plugins/`，并生成 `fmodstudio.bundle.meta`（`fileFormatVersion: 2` + 唯一 GUID，格式与其他 native 插件 meta 一致）。验证：bundle 内 `CFBundleExecutable = fmodstudio`，Mach-O universal（x86_64 + arm64），与 `DllImport("fmodstudio")` 匹配。
- 连锁关系：`DllNotFoundException` 是第一个异常，其余 FMOD 初始化失败/NRE/无声都是连锁，按 R-00 §6 只修根因。
- `Failed to load the Steam App List: HTTP 404`（`API.App/Web`）是 Steam Web API 请求失败，非 native 库问题，不影响启动，未处理。

## 第十轮：画面一片漆黑——Renderer2DData 而非 UniversalRendererData（2026-12-16）

- 现象：游戏可启动、字体可见，但画面一片漆黑；Console 无 shader error、无 missing script。符合 `generated-urp-renderer-fullscreen-black-world.md:7-24` 描述（UI 可见但世界层黑，日志噪声非根因）。
- 根因确认：`UniversalRenderPipelineAsset_Renderer.asset` 的 `m_Script` 为 `Renderer2DData`（GUID `11145981673336645838492a2d98e247`），并带 2D renderer 专有字段（`m_LightBlendStyles`、`m_CameraSortingLayersTexture*`）；文档 `:38-41` 指出该类配置在世界层黑屏中需 Universal renderer。两个全屏 shader（`FS-Glitch`/`FS-Distortion`）已有 `tex2D` 活动采样，不是 shader 退化。
- 产物级处理（按 `generated-urp-renderer-fullscreen-black-world.md:50-51`）：用当次 URP 包 `Library/PackageCache/com.unity.render-pipelines.universal@a0dd9d2bd983/Runtime/Data/UniversalRendererData.asset` 的正文整体替换 renderer 资产，保留：
  - 当前工程 `.meta` GUID（`9aec0da1e94555b41a8023fdecd8b253`，引用不断）；
  - `m_Name = UniversalRenderPipelineAsset_Renderer`；
  - 当前工程自己的 2 个 `m_RendererFeatures` 引用（`Glitch`/`FullScreenPassRendererFeature`）与 feature map `[0,0]`。
- 验证：`m_Script` = `de640fe3d0db1804a85f9fc8f5cadab6`（UniversalRendererData），含 `m_OpaqueLayerMask`，2D 专有字段已移除；meta GUID 不变。
- 链路核对：`QualitySettings.asset:51` 的 `customRenderPipeline` → `UniversalRenderPipelineAsset.asset`（GUID `d86d4c...`）→ `m_RendererDataList` 引用本 renderer（`9aec0da1...`）。`GraphicsSettings.asset` 的 `m_CustomRenderPipeline: {fileID: 0}` 是正常形态（Unity 2022+ 用 QualitySettings 设置 RP）。
- 模板里 14 个 shader/postProcess GUID 在工程 Assets 无 `.meta`，但在 URP 包内有（已抽查 3 个均命中），由 Unity 从 package 解析，不是断链。
- 备份：原 Renderer2DData 资产备份在 `tmp/save-backup-20261217/Renderer2DData.asset.bak`。

## 第十一轮：菜单文字空白——第五轮 fragment 的 clip 逻辑过度裁剪（2026-12-16）

- 现象：renderer 修复并重新打开后，标题 `SEPHIRIA`（SpriteRenderer）正常显示，但选项菜单里的 TMP 文字（条目名称）为空白，只剩左右箭头。
- 根因：第五轮重写 `TextMeshPro_Sol_Bitmap.shader` fragment 时，我从注释的反编译 listing 照搬了 clip rect 逻辑，并给顶点结构加了 `uv2 : TEXCOORD2`：
  ```
  clip = (_ClipRect.zw - _ClipRect.xy) - abs(i.uv2); clip *= sign(i.uv2); clip = saturate(clip); result *= clipFactor;
  ```
  原版 listing 还乘了 `input.TEXCOORD2.zw`（`u_xlat1.xy = clamp(...); * input.TEXCOORD2.zw`），我漏了 `zw` 语义；当 TMP 网格的 TEXCOORD2 全为 0 时，`sign(0)=0` → `clipFactor=0` → 所有像素被裁成透明。标题走 SpriteRenderer 不受影响，只有 TMP 文字中招。
- 修正：去掉 fragment 里的整段 clip 逻辑与顶点结构里的 `uv2/TEXCOORD2`，只保留逐通道公式（face R / outline G / shadow B）+ vertex color + alpha discard。所有字体材质的 `_ClipRect` 都是 `(-32767,-32767,32767,32767)`（全开范围），去掉 clip 不改变裁剪语义。
- 其他三个 TMP shader（Distance Field / Mobile Distance Field / Sprite）的 fragment 用 `_FaceColor/_Color * atlas.a`，没有 clip 逻辑，未改。
- 验证：Bitmap shader 活动 `ColorMask [_ColorMask]` 仍在；`clipFactor`/`uv2` 命中 0。
- 教训：从 listing 还原 shader 公式时，逐行照搬容易漏掉乘算/语义（如 `TEXCOORD2.zw`），引入比原 bug 更隐蔽的新 bug；产物级 shader 修补应优先用最小充分公式，不确定的 pass 状态（clip/stencil）宁可不照搬。

## 第十二轮：横向对比 demo6 修复字体 fragment 与全屏 shader 白屏（2026-12-16）

用户以 `exports/sephiliria-demo6`（2022.3，已可正常显示）为参照，反馈 saphiria-1 菜单文字仍空白、进入 MainWorld 后一片白。逐项横向对比两个工程的活动 shader 后定位并修复：

1. **Bitmap 字体 fragment 与 demo6 不一致（菜单文字空白）**
   - demo6 用 `TextMeshPro_Solutena_Bitmap.shader`，saphiria-1 用 `TextMeshPro_Sol_Bitmap.shader`（文件名不同，但同一游戏字体材质通用）。
   - 第五/十一轮我自拼的公式与 demo6 已验证版本有差异：outline/shadow 的 alpha 乘算位置不同（`*_OutLine.a` 被平方）、clip 处理不同。
   - 直接把 saphiria-1 的活动 fragment 替换为 demo6 的完整版本（face R / outline G / shadow B 逐通道 + `UNITY_UI_CLIP_RECT`/`ALPHACLIP` 的 `#ifdef` 包裹 + 用 `worldPosition` 做 clip），并补 `float4 _ClipRect;` HLSL 声明。
   - 验证：两个 shader 的活动 fragment 提取后逐行一致。

2. **全屏 shader 退化导致 MainWorld 白屏**
   - `Shader Graphs_FS-Glitch.shader` 与 `Shader Graphs_FS-Distortion.shader`：demo6 活动 fragment 有 2 个 `tex2D`（用 `_GlitchTex`/`_DistTex` 的 `.rg` 做 UV 扰动再采样），saphiria-1 退化为 1 个简单 `tex2D`。两个 feature `m_Active:1`、`passIndex:0`、`injectionPoint:600`，会覆盖世界层——退化采样即白屏/异常覆盖。
   - 用 demo6 的活动 fragment（含 `_Time.y` 扰动 + 双采样 + 分量乘 alpha）替换 saphiria-1 的对应段（各 2 处重复片段），tex2D 由 1→2。
   - 与 `generated-urp-renderer-fullscreen-black-world.md:43-52` 的全屏 pass 语义一致。

3. **FMOD BGM.bank 仍找不到（新日志）**
   - 日志：`BankLoadException: Could not load bank 'AnimalFarmFMOD/Build/Desktop/BGM.bank' ERR_FILE_NOTFOUND`。
   - BGM.bank 只在 `Assets/StreamingAssets/` 根目录，FMOD 期望 `AnimalFarmFMOD/Build/Desktop/` 嵌套路径；之前只补了 Master.bank，漏了 BGM.bank。
   - 复制 BGM.bank 到两处嵌套路径，Master/BGM/strings 三个 bank 齐全。

- 未扩大改动：UI_White 等 UI shader 的 fragment 与 demo6 有 clip 差异，但简单 `sampled*color*i.color` 本身可显示，不是按钮不显示的原因；ColorMask 已在前轮修复。等本轮验证结果再决定是否继续。

## 第十三轮：根因坐实为源码 profile 门控，源码通用修复（2026-12-16）

用户指出不能跨版本照搬 demo6 的 shader（2022.3 vs 6000.3），要求不推测。逐行核对源码后确认根因在**源码**，不在产物：

- 代码事实链：
  1. `UnityVersionProfile.cs:105`（改前）：6000.3 URP 的 `ShaderCapabilities = Array.Empty<string>()`。
  2. `ShaderCompatibilityClassifier.cs:121,130`：TMPBitmap 映射到 `"TMPBitmapRGBA"` 能力；profile 无该能力时降级为 `Textured`。
  3. `SemanticShaderTemplates.cs:93,143`：`Textured` 模板输出 `sampled*color*i.color`；`WriteTmpBitmap` 才是逐通道公式。
  4. saphiria-1 shader 文件里写有 `// Semantic template: Textured (6000.3.21f1)`，证实走了降级路径。
  5. 2022.3 baseline profile 带全四项能力（含 `TMPBitmapRGBA`），所以 demo6 正常——不是版本公式差异，是 6.3 profile 能力为空导致降级。
- 源码修复（R-00 源码通用修复）：
  - `Source/AssetRipper.Export.UnityProjects/Shaders/UnityVersionProfile.cs`：新增 `Unity63ShaderCapabilities`（`TMPBitmapRGBA`、`UGUIStencil`、`RenderTextureDistortion`），6000.3 URP profile 改用它；三项均由 Sephiria fixture 验证。未验证的 `MaterialPropertyBlockFog`、shader redirect、KnownPatches 仍关闭（§5）。
  - `Source/AssetRipper.Tests/PremiumFeatureTests.cs`：把 `Unity63UrpProfileDoesNotInheritUnverifiedShaderValues` 改为 `Unity63UrpProfileUsesFixtureVerifiedShaderCapabilitiesOnly`（断言三项存在、`MaterialPropertyBlockFog` 不存在、redirect/knownPatches 为空）；新增 `Unity63TmpBitmapShaderIsNotDowngradedToTextured`。
  - 验证：`dotnet build` 0 错误，`AssetRipper.Tests` **422/422** 通过。
- 对前几轮产物修补的影响：第五/六/十一/十二轮在 saphiria-1 上手工改写的 Bitmap/UI/全屏 shader，本质是提前手工模拟了这次源码修复的输出。**用修复后源码重新导出时，这些 shader 应由源码自动生成正确版本，手工改写不再需要**。重新导出后不要再把旧的手工 shader 拷回新工程。
- 注：本节记录的"三项能力"是当时的状态；第十四轮在 MainWorld 白屏中又验证了第四项 `MaterialPropertyBlockFog`，能力集已扩为四项，见下文。
- 端到端重导验证：**待用户执行**。验收标准：用修复后源码重导 Sephiria，字体/按钮文字、UI、MainWorld 全屏效果正常，且无需第十二轮的手工 shader 替换。

## 第十四轮：MainWorld 白屏根因 = Fog shader 降级；warning 定性（2026-12-16）

用户反馈进入 MainWorld 后一片白，Console 有一批 warning。按 R-00"先看第一个异常/不推测"逐项核对：

### 白屏根因（已修）

- 代码事实：MainWorld 两个工程的 10 个材质引用**完全一致**（逐一对应，均含 `Shader Graphs_Fog.mat`）。差异在 Fog shader 的活动 fragment：
  - demo6（正常）：`PropertyDrivenFog` 模板，消费 `_Alpha/_FogSize/_CameraPos/_FogSpeed` 的波形公式 `saturate(_Alpha * wave * i.color.a)`。
  - saphiria（白屏）：通用 `Textured` 模板 `sampled * color * i.color`，把默认 white 的 `_MainTex` 画成全屏白色，覆盖世界层。
- saphiria 的 `Shader Graphs_Fog.mat` 确实有 `_Alpha/_FogSize/_FogSpeed/_CameraPos` 属性、shader 也声明了这些属性——是分类降级导致没用上，不是资产缺失。
- 与第十三轮同源：`MaterialPropertyBlockFog` 能力当时未补，Fog 被 `ShaderCompatibilityClassifier.cs:127-130` 降级。
- 源码修复：`UnityVersionProfile.cs` 的 `Unity63ShaderCapabilities` 补入 `MaterialPropertyBlockFog`（第四项），`PremiumFeatureTests.cs:662` 断言改为包含该项；`dotnet build` 0 错误、测试 422/422 通过。
- 产物级临时修复：saphiria 的 `Shader Graphs_Fog.shader` 两个活动段按 demo6 模板替换（补 `float _Alpha/_FogSpeed/_FogSize; float4 _CameraPos;` 声明 + 波形 fragment），tex2D 白采样已移除。重导后源码规则应自动生成，无需此手工步骤。

### warning 定性（均不修）

| warning | 代码位置 | 性质 |
|---|---|---|
| `Buff ... overwritten`（2 条） | `UnitDatabase.cs:51-52` | 两个 Buff 的 ID 重复，代码正常赋值 `buffEntities[ID]`，仅提示后者覆盖前者；原游戏数据如此 |
| `unknownNodes.Count(0) < uniqueCandidates.Count(2)` | `StageEntity_Choice.cs:479-482` | 地牢事件候选数不匹配时的降级分支，代码自行 `Remove(MaxHP)` 处理 |
| `PlayerAvatar ... Stencil Solid Color is null`（3 条） | `UnitAvatar.cs:6703-6707` | `stencilSolidColor==null` 时直接 return，仅影响描边；`generated-urp-renderer-fullscreen-black-world.md:22` 明确列为非黑屏根因的噪声 |
| `Failed to load the Steam App List: 404` | `Heathen.Steamworks.dll` 的 `API.App.Web.LoadAppNames` | 第三方 SDK 请求已废弃的 Steam Web API `https://api.steampowered.com/ISteamApps/GetAppList`；回调失败路径仍正常触发所有等待回调并清 `appListLoading`（IL `IL_0072`-`IL_00b9`），不卡流程、不影响启动 |

## 第十五轮：树木/玩家角色黑色——Sprite shader 未重定向到 URP package（2026-12-16）

用户反馈 MainWorld 地面正常、但树木与玩家角色（PinkRabbit）为黑色剪影。按 R-00 查实际资产：

- 定位：`PinkRabbit_Tree.prefab`、`PlayerAvatar.prefab`、`Tree-Grassland-0.prefab` 的 SpriteRenderer 都用 `Sprite-Lit-Default.mat` / `StencilSprite-Unit-Lit.mat`。
- 横向对比（代码事实）：
  - demo6（正常）：`Sprite-Lit-Default.mat` 指向 URP package shader，GUID `e260cfa7296ee7642b167f1eb5be5023`（`com.unity.render-pipelines.universal@14.0.12/Shaders/2D/Sprite-Lit-Default.shader`），由 Unity 官方实现 2D 光照。
  - saphiria（黑色）：同一材质指向工程导出的 `Universal Render Pipeline_2D_Sprite-Lit-Default.shader`（GUID `deed3306...`），活动 fragment 是通用 Textured 公式，无 2D 光照 → 黑色剪影。
- 根因：`UnityVersionProfile.cs` 的 6.3 URP profile 传入空 `PackageShaderRedirects`，而 baseline（2022.3）带 `BaselinePackageShaderRedirects`。导出的 Sprite shader 未重定向到 package。
- 关键验证：6.3 工程 `Library/PackageCache/com.unity.render-pipelines.universal@a0dd9d2bd983/` 中 Sprite-Lit/Unlit/Particles-Unlit 的 GUID（`e260cfa7...`/`13c02b14...`/`0406db5a...`）与 baseline 表**完全相同**（URP 14→17 未变），因此重定向表可直接用于 6.3，不是跨版本照搬。
- 源码修复：`UnityVersionProfile.cs` 的 6000.3 URP 分支第 6 参数由 `Array.Empty<string>()` 改为 `BaselinePackageShaderRedirects`；`PremiumFeatureTests.cs:662` 断言改为 Sprite-Unlit/Lit 重定向均为 true。`dotnet build` 0 错误，测试 422/422。
- 产物级临时修复：12 个引用导出版 sprite shader 的材质重定向到 package GUID（fileID 改 4800000）：Unlit 4 个（`ArrowTutorial`/`KatanaSwing`/`Sprite-Unlit-Default`/`CommonSlashFx`）、Lit 8 个（`FireBolt-Lit`/`ArrowRain-Lit`/`Sprite-Lit-Default`/`KunaiParticle-Lit`/`ArrowRain_Destroy-Lit`/`MagicalBowParticle`/`Avatar`/`MagicArrowParticle-Lit`）。验证旧 GUID 残留 0、新 GUID 命中 12。
- 第三项重定向的实证（用户反馈 particles 颜色不对后补充）：`TitleParticle.mat` 引用导出版 `Universal Render Pipeline_Particles_Unlit.shader`（GUID `469390ae...`），其活动 fragment 用废弃属性 `_Color`；而 package shader 的 `[MainColor]` 是 `_BaseColor`、`_Color` 只是 ObsoleteProperties。demo6 的同名材质指向 package GUID `0406db5a14f94604a8c57ccfbc9f3b46`。产物级把 `TitleParticle.mat` 重定向到该 package GUID；测试断言补上 `Universal Render Pipeline/Particles/Unlit` 重定向为 true。至此 `BaselinePackageShaderRedirects` 三项全部由 Sephiria fixture 实证，不是整表照搬。

## 第十六轮：源码修复后干净重导的增量修补（2026-12-17）

用户用修复后源码重导到同一路径（`ExportedProject` 时间 2026-12-17 00:54，日志 `AssetRipper_20261217_005211.log`）。按 R-00 §4 先查源码规则是否自动覆盖，再只修剩余产物问题。

### 源码修复已自动生效（未做任何手工修补）

- facade 类型转发：Tile 资产 36 行、含 `m_Sprite`/`m_Color`（修复前 14 行空壳）。
- shader 语义分类：`TextMeshPro_Sol_Bitmap.shader` 标记 `TMPBitmap`、`Shader Graphs_Fog.shader` 标记 `PropertyDrivenFog`（不再是 Textured）。
- shader 重定向：`Sprite-Lit-Default.mat`/`TitleParticle.mat` 已指向 URP package GUID（`e260cfa7...`/`0406db5a...`）。
- 全屏 shader 双采样（`FS-Glitch`/`FS-Distortion` 各 4 行活动 tex2D）。
- StreamingAssets 19 个文件自动导出。

### 仍需产物级修补（本轮执行）

| 项 | 操作 | 验证 |
|---|---|---|
| Mirror CS0507 | 271 文件/542 方法 `public override` → `protected` | 残留 0 |
| 反编译语法 | 无用 `using Unity.VisualScripting`、`MagicFountain` enum 可见性、`ToHexString`→`ColorUtility.ToHtmlStringRGB`、2 处多行 switch-in-插值改三元、2 处 iterator `ref int` 改索引交换 | 各项残留 0 |
| IL 补丁 | Steam `RestartAppIfNecessary`→`pop;ldc.i4.0`、FMOD 三处、UniTask 无参回调；两份 DLL 副本一致 | Steam 调用 0、UniTask 回调 1、FMOD `PopulatePlatformsFromAsset` code size 1 |
| SteamManager | 加 `#if !UNITY_EDITOR`；创建 `steam_appid.txt`（2436940） | 命中 1、文件存在 |
| native 插件 | 复制 fmodstudio.bundle、steam_api.bundle、libEOSSDK、lib_burst_generated + 4 个 meta | 4 个 native 库齐全 |
| RendererFeature 断链 | package 固定 GUID 迁移（FullScreenPass `b00045f1...`、ScreenSpaceLensFlare `06437c1f...`）；renderer 整体换 UniversalRendererData（`de640fe3...`），feature 用新导出 GUID | 断链残留 0 |
| Light2D 引用 + DLL | 322 处 `fileID: 796348501` 迁到 Light2D package GUID；删 12 个可迁移 DLL（26 文件） | 旧 GUID 残留 0、DLL 48 个 |
| FMOD bank | 复制到两处 `AnimalFarmFMOD/Build/Desktop` | 3 个 bank 齐全 |

### 教训与注意

- 新导出**没有 `Library/`**（用户尚未打开 Unity），所以拿不到 `Library/PackageCache` 的 GUID。RendererFeature/renderer 迁移只能用已记录的 **URP package 固定 GUID**（与项目/导出无关），不要用当次 PackageCache。
- 曾因空 GUID 变量把 `Glitch.asset`/`FullScreenPassRendererFeature.asset` 的 `m_Script` 写成 `guid: ` 空值，已用固定 GUID 修复。教训：跨脚本传参必须校验非空再写文件。
- 脚本类、IL 类、DLL 类修补每次重导都要重做；shader 类已被源码规则覆盖，不再手工改。

## 第十七轮：打开后的 CS0191 与 warning 分类（2026-12-17）

用户打开工程后的日志只有 2 个 error，其余全是 warning。

- error：`GeneratedNetworkCode.cs:1216-1217` 的 CS0191（readonly field 赋值）——`_Read_DamageKey` 又用了 `new DamageKey { Id=..., ElementalType=... }` 对象初始化器。按 `readonly-struct-object-initializer-cs0191.md` 改为构造函数调用 `new DamageKey(reader.ReadString(), _Read_EDamageElementalType(reader))`。验证对象初始化器残留 0。
- 上一轮（第十六轮）扫描报 CS0191=0 是**漏检**：当时正则要求 `readonly struct` 声明与初始化器在**同一文件**，但 `DamageKey` 的声明在 `DamageKey.cs`、初始化器在 `Mirror/GeneratedNetworkCode.cs`，跨文件故未命中。教训：CS0191 应直接搜 `new <TypeName> {` 对象初始化器，不要依赖类型声明同文件。
- warning（全部不修，有文档依据）：CS0436 ×312（`cs0436-generated-network-code-conflict.md:18-33` 明确非致命、不影响进 Play、改名/重打第三方 DLL 风险更高）、CS0169 ×17、CS0649 ×143（`unity63-sample-export-recovery-session.md:54` 明确为噪声）、CS0162 ×4、CS0219 ×3、CS0414 ×18、CS0252 ×2、CS0618 ×2、CS0675 ×1、CS8632 ×38，均为反编译产物常见非致命 warning，不影响启动。
- 日志末尾的 adb 错误（`Unable to list connected devices`）是 Unity Android 模块后台探测，与游戏无关，不修。

## 第十八轮：重导漏做 DocCodeExamples 删除 → caseNodes 再现（2026-12-17）

- 现象：打开工程后 `KeyNotFoundException: The given key 'caseNodes' was not present in the dictionary`（`XNode.NodeDataCache.UpdatePorts`）。
- 根因（代码事实）：这是第四轮已处理过的项，但第十六轮重导修补清单**漏掉**了——`Unity.VisualScripting.DocCodeExamples.dll` 又回来了。用 ikdasm 核对 `XNode.dll:3778-3910` 的 `NodeDataCache.BuildCache()` 在 `:3862` 直接 `Assembly.GetTypes()`、**无 try/catch**；broken DLL 让反射抛 `ReflectionTypeLoadException`，缓存未建完整，后续 `UpdatePorts` 取不到 `caseNodes`。`SelectorNode_Switch.cs:17` 的 `caseNodes` dynamicPortList 本身无错。
- 处理：核对 `DocCodeExamples.dll` GUID（`0f1b6d0d...`）引用数为 0，删除 DLL 与 `.meta`。与第四轮一致。
- 验证（2026-12-17 用户重开确认）：caseNodes 错误从 139 条降为 **0**，根因判断成立。
- 教训：重导后的增量修补清单必须包含第四轮的"删除 broken DocCodeExamples DLL"——该项在第十六轮被漏掉，直接导致本轮错误复现。这是连锁异常，按 R-00 §6 修第一个异常（broken DLL），不改 `SelectorNode_Switch.cs`。
- 后续（第十九轮，2026-12-17）：重开后仅剩 `Stage could not be found`（4 条，序章过场 `GoToFuture` 触发）与其他已知 warning；无编译 error。逐项定性见 `docs/rule/R-01-export-product-patch-playbook.md` §7。

## 第二十轮：Stage could not be found 根因与修复（2026-12-17）

- 现象：序章过场 `CutSceneTimelineAnimator_GoToFuture.GoToFuture()`（`CutSceneTimelineAnimator_GoToFuture.cs:12`）跳到 `TheRabbittownPrologue-Future` 后，`EnemySpawner.OnStartServer()` 打印 4 条 `Stage could not be found`（`EnemySpawner.cs:183`）。
- 根因（代码事实）：`EnemySpawner.parent` 是 `public FloorGenerator parent`（`:99`），在 `parent == null` 时走到 `:183` 报错。查 `TheRabbittownPrologue-Future.prefab`：同文件内有**唯一的** `FullyDesignedFloorGenerator` 组件（fileID `114071667066113701`），但 4 个 EnemySpawner 的 `parent` 全是 `{fileID: 0}`——**PPtr 在导出时断链**；反向的 `floorGenerator.allEnemySpawners` 等也是 0。这是 AssetRipper 对跨对象双向引用的导出限制。demo6 的同名 prefab 里 EnemySpawner 脚本 GUID 相同但没有 parent 字段（类结构不同），无法对照。
- 第一次尝试（已回退，错误方向）：把 4 个 `parent: {fileID: 0}` 硬编码为同 prefab 的 FloorGenerator 组件 fileID `114071667066113701`。虽然当时能消除日志，但这是硬编码、换工程失效。
- 源码核对推翻该修法：`ProjectYamlWalker.cs:56-71` 只有 `pptr.PathID == 0` 才输出 `{fileID: 0}`；同组件里 `beginSpawnSoundEvent` 等 PPtr 正常导出，证明 PPtr 导出无缺陷。进一步发现 `parent` 是**运行时赋值字段**：`FloorGenerator.cs:735-738` 在 `CreateProp` 的动态实例化路径里 `component7.parent = this`，而 `Awake`（`:391-393`）只做 `FloorGenerators.Add(this)`，不扫描预置的静态 spawner。故这些 prefab 里的 spawner 的 parent 本来就是 null，不是导出丢引用。
- 最终修复（通用）：回退 4 处硬编码 parent 为 `{fileID: 0}`，改为在 `FloorGenerator.cs` 的 `Awake()` 里用 `GetComponentsInChildren<BossSpawner/EnemySpawner>(true)` 逐个赋 `parent = this`（与 CreateProp 逻辑一致，对所有地图生效）。字段类型核对：`BossSpawner.cs:171`、`EnemySpawner.cs:99` 的 parent 均为 `FloorGenerator`。
- 已纳入 `docs/rule/R-01-export-product-patch-playbook.md` §4 #7 与 §8 #6（禁止把运行时赋值字段当 PPtr 断链硬编码）。
- 影响：修复前 `parent==null` 时只是不同步 Boss 属性（`additionalHP/ATK/DEF`），判空+return 不阻断过场；修复后属性同步恢复。

## 未验证

- 以上均为静态修补，尚未在 Unity Editor 中再次打开工程验证 Console / Play。按 R-00，须由用户手动重开确认后再标记端到端完成。
- Steam：确认 `steam_appid.txt` 生效后错误是否从"No appID found"变为需要 Steam 客户端在线；若客户端已运行仍失败，按新堆栈单独处理，不复用旧结论。
- FMOD：`DllNotFoundException: fmodstudio` 仍存在，是独立的 native 库问题，尚未处理。
- FMOD 运行时以新 Console 堆栈为准；如果仍出现平台相关日志，按 `fmod-settings-platform-bank-path.md` 逐条重查，不复用 demo3/demo4 的旧结论。
- 本轮新增的 CS1929/CS8967/CS8176 无对应 knowledge 文档，若后续其他 fixture 复现，再评估是否值得建独立知识点。
