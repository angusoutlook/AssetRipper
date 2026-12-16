# Free 版缺失功能自实现 Plan

> 目标：在 AssetRipper Free 版源码中实现以下三项 Premium 功能：
>
> 1. Shader Decompilation
> 2. Static Mesh Separation
> 3. Asset Deduplication
>
> §1–10 是原始实施方案与验收标准；§11 是当前状态总表。历史过程、证据和排障细节已拆分到 `docs/knowledge/`，源码/产物归属规则见 `docs/rule/R-00-source-fix-vs-export-product-patch.md`。

---

## 1. 背景与结论（实施前）

实施前，用户列出的三项功能在 Free 版中的状态如下；当前状态以 §11 为准：

| 功能 | 实施前状态 | 证据 |
|---|---|---|
| Shader Decompilation | `Decompile` 枚举存在，但没有实际反编译导出器；Free 选择它时实际落入 Dummy | `Source/AssetRipper.Export/Configuration/ShaderExportMode.cs:16`；`Source/AssetRipper.Export.UnityProjects/ProjectExporter.Overrides.cs:142-148` |
| Static Mesh Separation | 配置存在，UI 禁用，处理器链只有占位注释 | `Source/AssetRipper.Processing/Configuration/ProcessingSettings.cs:8`；`Source/AssetRipper.GUI.Web/Pages/Settings/SettingsPage.cs:47`；`Source/AssetRipper.Export.UnityProjects/ExportHandler.cs:88` |
| Asset Deduplication | 配置存在，UI 禁用，仓库内没有消费该开关的去重实现 | `Source/AssetRipper.Processing/Configuration/ProcessingSettings.cs:9`；`Source/AssetRipper.GUI.Web/Pages/Settings/SettingsPage.cs:98` |

Premium 判定主要影响 UI：

- `Source/AssetRipper.GUI.Web/GameFileLoader.cs:38-40`
  - 注释说明 Premium 标记只用于 UI。
  - 实际能力来自不同的 `ExportHandler` 派生类，Free 仓库没有这些派生实现。

---

## 2. 实施优先级

推荐顺序：

1. **Static Mesh Separation**
   - 历史代码可从 commit `0ed3fccab^` 恢复，最容易形成闭环。
2. **Asset Deduplication**
   - 配置、UI、引用重写、相等比较器、重定向 collection 等基建齐全，适合做白名单 MVP。
3. **Shader Decompilation**
   - 依赖原生库、平台限制多、产物质量难保证，单独分支攻坚。

---

## 3. 总体原则

所有功能必须实现在核心导出管线中，不要后处理导出目录。

统一接入点：

| 用途 | 文件 |
|---|---|
| Processor 注入 | `Source/AssetRipper.Export.UnityProjects/ExportHandler.cs:47-94` |
| Premium 预留钩子 | `ExportHandler.cs:129-141` |
| Shader 导出器选择 | `Source/AssetRipper.Export.UnityProjects/ProjectExporter.Overrides.cs:142-148` |
| Collection 创建 | `Source/AssetRipper.Export.UnityProjects/ProjectExporter.cs:104-123` |
| 设置 UI | `Source/AssetRipper.GUI.Web/Pages/Settings/SettingsPage.cs:47`、`:98` |

每个功能都必须满足：

- 开关关闭时，导出结果与 baseline 一致。
- 开关开启时，功能生效且有明确日志统计。
- 有单元测试和 Unity 导出回归验证。
- 默认开关策略保守：
  - Shader Decompilation 默认仍为 `Dummy`。
  - Static Mesh Separation rollout 阶段默认关闭。
  - Asset Deduplication 默认关闭。

---

## 4. Phase 0：Baseline 与测试夹具

## 4.1 步骤

1. 用当前 Free 版本导出一个固定测试游戏，保存完整输出目录作为 baseline。
2. 记录 baseline：
   - 文件列表
   - 每个 `.meta` 的 GUID
   - `AuxiliaryFiles/path_id_map.json`
   - Unity Console 错误列表
3. 准备三类测试输入：
   - 有 static batch combined mesh 的 Unity 2022.3 小工程
   - 含重复 Texture/TextAsset/AudioClip 的小工程
   - 含自定义 Shader + URP Shader 的小工程

## 4.2 验收标准

| 项目 | 标准 |
|---|---|
| Baseline 稳定性 | 同样输入连续导出两次，文件树、GUID、fileID 完全一致 |
| 回归基线 | 后续功能关闭时，输出与 baseline 一致 |

---

## 5. Feature 1：Static Mesh Separation

## 5.1 现状

- 配置项存在：`ProcessingSettings.EnableStaticMeshSeparation`
- Free UI 禁用：`SettingsPage.cs:47`
- 当前处理器链占位：`ExportHandler.cs:88`  
  `//Static mesh separation goes here`
- 历史实现由 commit `0ed3fccab` 删除：
  - 提交说明：`Remove static mesh separation. It has been perfected in the premium project.`
  - 删除文件包括：
    - `StaticMeshProcessor.cs`
    - `MeshData.cs`
    - `SubMeshData.cs`
    - `TriangleEnumerable.cs`
    - `Bounds.cs`
    - `StaticMeshSeparationExtensions.cs`
  - 总删除约 1378 行，其中 `StaticMeshProcessor.cs` 814 行。

## 5.2 关键现有 API

- Combined mesh 名称识别：
  - `Source/AssetRipper.SourceGenerated.Extensions/MeshExtensions.cs:18-23`
  - 正则：`^Combined Mesh \(root scene\)( [0-9]+)?$`
- Static batch 信息：
  - `Source/AssetRipper.Processing/Editor/EditorFormatConverter.cs:22-34`
  - `StaticBatchInfo_C25`
  - `SubsetIndices_C25`
- 历史拆分辅助逻辑：
  - `git show 0ed3fccab^:Source/AssetRipper.Processing/StaticMeshes/StaticMeshSeparationExtensions.cs`

## 5.3 实施步骤

1. 从 `0ed3fccab^` 恢复历史 `Source/AssetRipper.Processing/StaticMeshes/` 目录。
2. 适配当前 API：
   - 当前 `AssetRipper.SourceGenerated` 来自 NuGet 包 1.4.0。
   - 核对 `IMesh`、`IRenderer`、`IMeshFilter`、`ITransform`、`IStaticBatchInfo`。
3. 在 `ExportHandler.GetProcessors()` 中恢复处理器：

   位置：`Source/AssetRipper.Export.UnityProjects/ExportHandler.cs:88`

   逻辑：

   ```csharp
   if (Settings.ProcessingSettings.EnableStaticMeshSeparation)
   {
       yield return new StaticMeshProcessor();
   }
   ```

4. 保持历史处理顺序：
   - `EditorFormatProcessor` 之后
   - `LightingDataProcessor` 之前

5. 恢复核心行为：
   - 识别 combined mesh。
   - 从 `StaticBatchInfo_C25` / `SubsetIndices_C25` 取每个 renderer 的 submesh 范围。
   - 提取顶点、索引、UV、法线、颜色等 mesh 数据。
   - 把每个实例的 transform 烘焙回 mesh 数据。
   - 按近似相等分组，复用已有原 mesh 或生成新 mesh。
   - 把 `MeshFilter.m_Mesh` 指向拆分后的 mesh。
   - 清理 renderer 的 static batch 信息。
   - 保留 GameObject static 标记。

6. 打开 UI：

   修改 `SettingsPage.cs:47`，去掉 `!GameFileLoader.Premium`。

7. 增加日志：

   ```text
   Separate Static Meshes
   Found N meshes combined into static batches
   Separated X instances into Y unique meshes
   ```

## 5.4 验收标准

| 项目 | 标准 |
|---|---|
| 开关关闭 | 输出与 baseline 完全一致 |
| 开关开启 | combined mesh 被拆成独立 mesh，或复用内容相同的已有 mesh |
| Renderer 引用 | `MeshFilter.m_Mesh` 指向拆分后的 mesh |
| Submesh | 每个 renderer 只保留原本属于自己的 submesh 范围 |
| 材质 | 材质引用不丢失，submesh 与 material 数量对应 |
| 变换 | 顶点世界位置与原 static batch 中实例位置一致 |
| Static 标记 | GameObject 仍保持 static |
| 场景打开 | Unity 中无 missing mesh / missing material |
| 无 combined mesh 项目 | 输出不变 |
| 性能 | 有处理耗时日志，不对普通项目引入显著开销 |

---

## 6. Feature 2：Asset Deduplication

## 6.1 现状

- 配置项存在：`ProcessingSettings.cs:9`
- Free UI 禁用：`SettingsPage.cs:98`
- 仓库内没有消费该开关的去重逻辑。
- 现有可复用基建：

| 能力 | 文件 |
|---|---|
| 深相等比较 | `Source/AssetRipper.Assets/Cloning/AssetEqualityComparer.cs` |
| PPtr 到 YAML 引用重写 | `Source/AssetRipper.Export.UnityProjects/Project/ProjectYamlWalker.cs:56-72` |
| asset 到 collection 映射 | `Source/AssetRipper.Export.UnityProjects/ProjectAssetContainer.cs:49-72` |
| 重定向 collection | `RedirectExportCollection.cs`、`SingleRedirectExportCollection.cs` |
| 引擎资源固定 GUID 重定向范式 | `EngineAssets/PredefinedAssetCache.cs` |

## 6.2 实施步骤

1. 新增去重注册器：

   `Source/AssetRipper.Export.UnityProjects/Deduplication/AssetDeduplicationRegistry.cs`

   维护：

   ```text
   DedupKey -> canonical IExportCollection
   ```

2. 接入 `ProjectExporter.CreateCollections`：

   位置：`Source/AssetRipper.Export.UnityProjects/ProjectExporter.cs:104-123`

   流程：

   - 创建 collection 后计算 key。
   - 若已有 canonical collection，则当前资产注册为 redirect。
   - 否则登记为 canonical。

3. 使用白名单资源类型，MVP 只包含：

   - `ITextAsset`，排除 `IMonoScript`
   - `ITexture2D`
   - `IAudioClip`
   - `IFont`
   - `IVideoClip`
   - `IMovieTexture`

4. MVP 明确排除：

   - `GameObject`
   - `Component`
   - `MonoBehaviour`
   - `PrefabInstance`
   - `SceneAsset`
   - AnimatorController 层级资源
   - 多资产 collection 内成员

5. Key 设计：

   两阶段，避免 O(n²) 深比较：

   ```text
   coarse key = ClassID + Name + ExportFormat + coarse hash
   final check = AssetEqualityComparer.Equals 或导出字节 hash
   ```

   对 `Texture2D` / `AudioClip` / `TextAsset`，优先用导出字节 hash。

6. 重复资产不生成自己的 `.meta`，通过 `SingleRedirectExportCollection` 返回 canonical 的 `MetaPtr`。

7. 增加日志：

   ```text
   Deduplication: N duplicate assets redirected to M canonical assets
   Saved X files
   ```

8. 打开 UI：

   修改 `SettingsPage.cs:98`，去掉 `!GameFileLoader.Premium`。

## 6.3 验收标准

| 项目 | 标准 |
|---|---|
| 开关关闭 | 输出与 baseline 完全一致 |
| 两个相同 TextAsset | 只导出 1 个文件 + 1 个 `.meta` |
| 引用重写 | 两个原始资产引用最终指向同一 `{fileID, guid, type}` |
| 内容不同但同名 | 不得误合并 |
| 类型不同但内容相同 | 不得合并 |
| Texture/Audio | 导出字节相同才允许合并 |
| Scene/Prefab | 不参与 MVP 去重 |
| AnimatorController | 既有刻意克隆逻辑不受影响 |
| Unity 打开 | 无 missing asset、无 GUID 冲突 |
| 确定性 | 同样输入导出两次，文件集合/GUID/fileID 一致 |
| 日志 | 报告合并数量和节省文件数 |

---

## 7. Feature 3：Shader Decompilation

## 7.1 现状

当前 Free 仓库没有可用的 shader 反编译器：

- `ShaderExportMode.Decompile` 枚举存在：`ShaderExportMode.cs:16`
- 导出器 switch 没有 Decompile 分支：  
  `ProjectExporter.Overrides.cs:142-148`  
  `_ => new DummyShaderTextExporter()`
- 旧 shader decompiler 在 commit `09221814d` 删除。
- 仓库保留许可证线索：
  - `SPIRV-Cross`
  - `Smolv`
  - `SpirV`
  - `dxil-spirv`
- 平台限制：
  - `Source/AssetRipper.GUI.Web/Pages/PremiumFeaturesPage.cs:56-58`
  - DirectX 仅 Windows
  - Vulkan / OpenGL 可跨平台

## 7.2 实施步骤

### Stage 1：导出器骨架

1. 新增：

   `Source/AssetRipper.Export.UnityProjects/Shaders/DecompiledShaderTextExporter.cs`

2. 继承 `ShaderExporterBase`，复用 `ShaderExportCollection` 生成 `.shader` + `.meta`。

3. 修改：

   `ProjectExporter.Overrides.cs:142-148`

   增加：

   ```csharp
   ShaderExportMode.Decompile => new DecompiledShaderTextExporter(...)
   ```

4. 注意 `SimpleShaderExporter` 在 `:148` 最后注册、优先级最高，需要避免它抢走所有 shader。

### Stage 2：解析编译后的 shader blob

复用：

- `Source/AssetRipper.SourceGenerated.Extensions/SerializedPassExtensions.cs`
- `SerializedProgramExtensions.cs`
- `Enums/Shader/GpuProgramType/ShaderGpuProgramType.cs`
- `ShaderExtensions.cs`

目标链路：

```text
IShader
  -> ParsedForm.SubShaders
  -> Passes
  -> SerializedProgram
  -> SubPrograms
  -> GPUPlatform
  -> shader binary blob
```

### Stage 3：按平台实现反编译

优先级：

1. OpenGL / GLSL
2. Vulkan / SPIR-V
3. DirectX DXBC，仅 Windows
4. DXIL

可能需要引入：

- SPIRV-Cross
- Smolv
- dxil-spirv
- DXDecompiler 类库

需要修改：

- `AssetRipper.Export.UnityProjects.csproj`
- `AssetRipper.slnx`
- 许可证清单

### Stage 4：生成 ShaderLab

输出必须包含：

- Shader 名
- Properties
- SubShader
- Pass
- compile target / tier
- keywords / multi_compile
- Fallback
- CustomEditor 注释
- 必需的 include / CGPROGRAM / HLSLPROGRAM

目标是**可编译且语义尽量接近**，不是恢复原始源码文本。

### Stage 5：打开 UI

1. `ShaderExportModeDropDownSetting.cs:23-25` 去掉 Premium gate。
2. `PremiumFeaturesPage.cs` 保留支持性检测。
3. 本地化文案标注“实验性，可能产生编译错误”。

## 7.3 验收标准

| 项目 | 标准 |
|---|---|
| Dummy 模式 | 保持当前行为 |
| Yaml 模式 | 保持当前行为 |
| Decompile 模式 | 支持的 shader 不再出现 `//DummyShaderTextExporter` |
| 支持平台 | OpenGL/Vulkan fixture 反编译成功 |
| Windows DX | DXBC fixture 在 Windows 反编译成功 |
| 非 Windows DX | 明确 warning + fallback，不崩溃 |
| ShaderLab | 生成文件能被 Unity 2022.3 编译 |
| Properties | 属性名/类型/默认值与原 shader 一致 |
| Keywords | `BLIT_DECODE_HDR` 等 keyword 不再缺失 |
| Fallback | Fallback 保留 |
| 多 Pass | Pass 数量不丢失 |
| 错误处理 | 单个 shader 失败不影响整次导出 |
| 日志 | 成功/失败/跳过的 shader 数量清晰 |
| 限制说明 | UI 明确写“实验性，不保证完美语义” |

---

## 8. 总体验收矩阵

| 功能 | 关闭时 | 开启时 | Unity 验证 |
|---|---|---|---|
| Static Mesh Separation | 与 baseline 一致 | mesh 拆分、renderer 引用正确 | 场景 mesh/material 可见 |
| Asset Deduplication | 与 baseline 一致 | 重复资源减少、引用统一 | 无 missing asset/GUID 冲突 |
| Shader Decompilation | Dummy/Yaml 不变 | 生成真实 ShaderLab | 测试 shader 可编译 |

---

## 9. 风险与决策点

1. **Shader Decompilation 最大风险是原生依赖和平台。**  
   macOS 上不能直接验证 DirectX shader。

2. **Static Mesh Separation 可直接从历史提交恢复。**  
   但历史代码是 2023 年的，需要适配当前 SourceGenerated 1.4.0。

3. **Asset Deduplication 必须限制白名单。**  
   一旦把场景对象、Prefab、AnimatorController 层级纳入去重，很容易破坏引用语义。

4. **默认开关策略：**
   - Shader Decompilation：默认仍 `Dummy`
   - Static Mesh Separation：rollout 阶段默认关闭
   - Asset Deduplication：默认关闭

5. **需要准备 3 个小 Unity 测试工程/构建产物。**  
   否则只能写代码，无法做真实导出验收。

---

## 10. 建议执行顺序

1. 建 baseline 和测试夹具。
2. 分支：`feature/static-mesh-separation`
   - 恢复历史代码
   - 适配当前 API
   - 单测 + Unity 场景验收
3. 分支：`feature/asset-deduplication`
   - 白名单 MVP
   - 引用重定向
   - GUID/fileID 确定性验收
4. 分支：`feature/shader-decompilation`
   - 导出器骨架
   - OpenGL/Vulkan 先行
   - Windows DirectX 支持
   - ShaderLab 生成与 Unity 编译验收

优先从 Static Mesh Separation 开始，因为它有历史代码可恢复，最容易形成完整闭环。

---

## 11. 当前实施状态（2026-12-16）

> 本节只记录计划状态。具体问题的现象、证据、处理方式和验证细节在 `docs/knowledge/`；源码通用修复与导出产物修补的归属按 `docs/rule/R-00-source-fix-vs-export-product-patch.md` 判定。

- 当前源码验证：`dotnet build AssetRipper.slnx --no-restore` 成功；`dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj` 为 **422/422 通过**（`ForwardedTypeLookupTests` 2 项覆盖引擎 facade 类型转发；6.3 shader 能力门控 1 项）。
- 历史日志中的 364、372、374、376、378、380、393、394、397、402、418、421 等测试数字都是各阶段快照，不再作为当前状态；当前统一以 422/422 为准。
- 总体状态：P0–P4 的源码能力已落地；Unity 6.3 `universal3dsample` 导出工程经源码修复与产物级修补后可打开；2026-12-16 新增 Sephiria（`6000.3.21f1`）fixture 完成端到端重导与 8 轮产物级修补，字体与启动流程已确认恢复，详见 `docs/knowledge/sephiria-export-product-patches.md`。P1–P4 的完整 Unity 端到端 fixture 矩阵与 baseline 对照仍未完成，不能标记为全部完成。

## 11.1 三项 Premium 功能状态

| 功能 | 当前源码状态 | 当前验收状态 | 文档 |
|---|---|---|---|
| Static Mesh Separation | 已从历史提交恢复并适配当前 API；接入 `ExportHandler.GetProcessors()`；Free UI 已启用；默认关闭 | 早期 Unity fixture 导出对照已完成；最终 P4 矩阵仍待执行 | 本计划 §5 |
| Asset Deduplication | MVP 已接入；支持 `TextAsset`、`MovieTexture`、`VideoClip`、`AudioClip`；高风险类型明确排除；Free UI 已启用；默认关闭 | 早期 Unity fixture 导出对照已完成；最终 P4 矩阵仍待执行 | 本计划 §6 |
| Shader Decompilation | DXBC/USC→HLSL、Vulkan/Smolv+SpirV、OpenGL/Metal listing 已接入；语义模板与 ShaderLab 可编译化已实现；DX9/DXIL 路径已接入 | Sephiria Demo 的 Decompile 导出做过文本级对照；Windows DX12/DXIL 与 DX9 真实 fixture 未完成；重新导入 Unity 的编译验收未完成 | `docs/knowledge/decompiled-shader-compilability.md` |

## 11.2 P0–P4 状态总表

| 阶段 | 当前源码状态 | 当前验收状态 | 导航 |
|---|---|---|---|
| P0 文档与决策固化 | knowledge / plan / rule 三类文档已拆分；R-00 已抽象为归属规则 | 持续执行：新发现需及时写 knowledge 并按 R-00 判断是否进源码 | `docs/plan/00-assetripper-improvement-plan.md`、`docs/rule/R-00-source-fix-vs-export-product-patch.md` |
| P1 Shader Decompile v2 | profile/classifier/templates、材质重定向、atlas 导入规范化已实现；2026-12-15 增加动态 TMP atlas 占位与 meta 换行修复；2026-12-16 为 6000.3 URP profile 补齐 fixture 验证过的四项 shader 能力（含 Fog） | Unity 6.3 sample 的 117 个 shader 已用 `Decompile` 恢复，dummy 覆盖问题有操作规则；仍未完成最终重导出稳定性、`Shader error=0`、TMP/UI/Fog/Water 免手工修补 | `docs/knowledge/decompiled-shader-compilability.md`、`docs/knowledge/custom-shader-fallback-restoration.md`、`docs/knowledge/tmp-bitmap-font-and-atlas.md`、`docs/knowledge/uigui-white-stencil.md`、`docs/knowledge/fog-fullscreen-overlay.md`、`docs/knowledge/title-water-rendertexture.md`、`docs/knowledge/unity-version-shader-capability-gate.md` |
| P2 官方 DLL / Package 自动迁移 | manifest、1991 项 script GUID 映射、可迁移 DLL 写出过滤、分类报告已实现；2026-12-15 增加 Unity 6 内置模块版本门控 | Unity 6.3 sample 的 URP/Core 残留、Cinemachine 3.1.6 / Splines 2.9.1 已按包源码迁移并删除 dummy DLL；仍未完成跨版本 fixture 的 Plugins/GUID/asmdef 残留和 Player-only warning 检查 | `docs/knowledge/unity-package-dll-migration.md`、`docs/knowledge/urp-fullscreen-pass-destroy-edit-mode.md`、`docs/knowledge/input-system-player-dll-editor-update-type.md`、`docs/knowledge/urp-core-script-guid-migration.md`、`docs/knowledge/unity6-built-in-module-manifest.md` |
| P3 运行时兼容与 patch 管理 | registry/scanner/report 已实现；只扫描和报告，不自动改写 | 未完成：Unity 内 patch 前后行为与 Console diff | `docs/knowledge/native-plugins-and-streaming-assets.md`、`docs/knowledge/fmod-settings-platform-bank-path.md`、`docs/knowledge/mirror-weaver-cs0507.md`、`docs/knowledge/readonly-struct-object-initializer-cs0191.md`、`docs/knowledge/unitask-onparticleupdatejobscheduled.md`、`docs/knowledge/steam-relaunch-dialog-in-editor.md` |
| P4 回归 fixture 与自动验收 | `ExportValidator`、`ConsoleErrorClassifier`、`ExportFixtureRegistry`、报告输出已实现 | 未完成：真实 fixture 导出、Console、截图与视觉对照 | `docs/plan/00-assetripper-improvement-plan.md` |

## 11.3 当前产物级修补清单

以下项目是当前导出产物的一次性修补，不视为 AssetRipper 源码完成；重新导出后按 knowledge 重新应用，并按 R-00 评估是否可泛化：

- 脚本生成：CS0507、CS0191、DOTSCompilerGeneratedAttribute；CS0436 与 CS0169/CS0649 为已知非致命 warning，不修改。
- 官方包与程序集：manifest 包依赖、冲突 Player DLL 删除、script GUID + fileID 迁移、Cinemachine/Splines 包迁移、Unity 6 内置模块补入。
- 运行时资产：renderer feature 空元素与 map 同步、反编译 VolumeComponent 字段初始化器、动态 TMP atlas 占位图 meta。
- Shader / ComputeShader：dummy shader 覆盖后以 `Decompile` 重导并只拷回 `.shader`；8 个包自带 compute shader 从 PackageCache 恢复源码，27 个 VFX Graph 生成项不可恢复。
- 原生与运行时：native plugins、StreamingAssets、FMOD 设置与 bank 路径、Steam 重启调用、UniTask 粒子回调。
- 画面语义：TMP bitmap shader 与 atlas 导入、UIWhite stencil、Fog、Title Water、材质 shader 重映射、WaterReflection 处理。Sephiria 2026-12-16 的字体问题最终定位为 UI/TMP shader 活动 Pass 的 `ColorMask 0`（不是 fragment 公式或 atlas 设置），13 个 shader 按 `generated-ui-shader-colormask-zero.md` 改写，详见 `docs/knowledge/sephiria-export-product-patches.md`。
- Sephiria（`exports/saphiria-1`）专项：完整 8 轮产物级修补清单（Mirror CS0507、StreamingAssets/native 插件、Steam/FMOD IL、官方 DLL 删除、反编译语法错误、RendererFeatures 脚本断链、ColorMask、Steam appID、存档冲突删除）集中在 `docs/knowledge/sephiria-export-product-patches.md`，每项含判断依据与验证结果。

## 11.4 未完成与阻塞

1. 在装有 Windows standalone build module 的 Unity 上构建 DX12 fixture，补 DXIL 端到端验证。
2. 补真实 DX9 fixture，验证 `TryExportDx9` 端到端结果。
3. 把导出的 Unity 工程重新导入 Unity 2022.3，做 ShaderLab 编译验收。
4. 在不覆盖当前修补产物的位置做最终一次重导出：先核对 `ShaderExportMode=Decompile` 等设置，验证 P1/P2/P3/P4 的源码规则自动生效，并保存两次导出稳定性对照。
5. 完成 P2 的 Plugins/旧 GUID + fileID/asmdef 残留检查与 Player-only warning 检查；配置差异先按 `docs/knowledge/unity63-sample-export-recovery-session.md` 区分构建裁剪与导出器错误。
6. 完成 P3 的 Unity patch 前后行为与 Console diff。
7. 完成 P4 的版本矩阵 fixture、报告、截图和 baseline 对照。

## 11.5 历史记录口径

§11 的早期版本保存了大量按日期堆叠的状态日志、测试数字和 Git 快照。这些内容已不再是当前状态来源：历史排障证据保留在对应 knowledge，历史提交可在 git 中查阅，当前状态只以本节和 `docs/plan/00-assetripper-improvement-plan.md` 为准。
