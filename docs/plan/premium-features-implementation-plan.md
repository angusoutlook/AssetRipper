# Free 版缺失功能自实现 Plan

> 目标：在 AssetRipper Free 版源码中实现以下三项 Premium 功能：
>
> 1. Shader Decompilation
> 2. Static Mesh Separation
> 3. Asset Deduplication
>
> 本计划只描述实施路径和验收标准，不代表已完成。当前 Free 版中这些功能要么没有实际实现，要么只在 UI 上被禁用。

---

## 1. 背景与结论

用户列出的三项功能在当前 Free 版中的状态：

| 功能 | 当前状态 | 证据 |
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

# 4. Phase 0：Baseline 与测试夹具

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

# 5. Feature 1：Static Mesh Separation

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

# 6. Feature 2：Asset Deduplication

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

# 7. Feature 3：Shader Decompilation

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

# 8. 总体验收矩阵

| 功能 | 关闭时 | 开启时 | Unity 验证 |
|---|---|---|---|
| Static Mesh Separation | 与 baseline 一致 | mesh 拆分、renderer 引用正确 | 场景 mesh/material 可见 |
| Asset Deduplication | 与 baseline 一致 | 重复资源减少、引用统一 | 无 missing asset/GUID 冲突 |
| Shader Decompilation | Dummy/Yaml 不变 | 生成真实 ShaderLab | 测试 shader 可编译 |

---

# 9. 风险与决策点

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

# 10. 建议执行顺序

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

# 11. 实施状态（2026-12-12，angus 分支）

## 11.1 分支与历史核查

- 当前分支：`angus`，与 `master`、`origin/angus`、`origin/master`、`upstream/master` 同指向 `ff89de6ba`。
- 没有 premium/pro/private 分支、tag、stash 或悬空 commit 可直接 cherry-pick。
- Static Mesh Separation 的旧实现存在于 `0ed3fccab^` 之前的历史中，删除提交为 `0ed3fccab`。
- Asset Deduplication 只有配置、UI、`AssetEqualityComparer` 和引用重定向基建；没有实际去重管线。
- Shader Decompilation 旧实现在 `09221814d` 与 `2205c68da` 删除；新版为仓库外 premium 实现，当前仓库只有配置占位和许可证残留。

## 11.2 已完成

### Static Mesh Separation

- 从 `0ed3fccab^` 恢复 `Source/AssetRipper.Processing/StaticMeshes/` 六个文件。
- 从 `0ed3fccab` 恢复 `Source/AssetRipper.Processing/GameObjectNameCleaner.cs`。
- 适配当前 API：
  - `IMesh.ReadData` 参数顺序变化。
  - `IndexFormat.ToSize()` 改为 `IndexFormat.Size`。
  - `SetMeshCompression(...)` 改为 `MeshCompressionE = ...`。
  - 消除 `Array` 枚举与 `System.Array` 的命名冲突。
- 在 `ExportHandler.GetProcessors()` 中接入 `StaticMeshProcessor`，位于 `EditorFormatProcessor` 之后、`LightingDataProcessor` 之前。
- 在 Free UI 中启用 `EnableStaticMeshSeparation` 勾选框。
- 为避免现有行为突变，默认值改为 `false`。

### Asset Deduplication MVP

- 新增 `Source/AssetRipper.Export.UnityProjects/Deduplication/AssetDeduplicationRegistry.cs`。
- 当前 MVP 只处理内容完全相同的 `TextAsset`：
  - 使用 `Script_C49.Data` 的 SHA256 作为内容 key。
  - 重复资产通过 `SingleRedirectExportCollection` 指向 canonical collection 的 `MetaPtr`。
  - 不生成重复文件和 `.meta`。
- 在 `ProjectExporter.CreateCollections` 中接入注册表。
- 在 Free UI 中启用 `EnableAssetDeduplication` 勾选框。
- 开关关闭时不注册、不改变导出行为。

### 验证

- `dotnet build AssetRipper.slnx --no-restore`：成功，0 错误。
- `AssetRipper.Tests`：364 项，通过；一次并行运行中出现过 1 次 traversal 测试偶发失败，单独复跑后 364/364 通过。
- `AssetRipper.Assets.Tests`：57 项全部通过。
- `AssetRipper.GUI.Web.Tests`：6 项全部通过。

## 11.3 未完成 / 阻塞

### Shader Decompilation（已由 §11.7 更新，原状态保留作历史记录）

- 未实现。
- 原因：
  - 当前仓库没有新版反编译器代码。
  - 旧反编译器已在 `09221814d` 删除，依赖的 `DXDecompiler-ly`、UltraShaderConverter、SPIRV/Smolv 代码也已移除或 API 漂移严重。
  - 新版实现位于闭源 premium 派生 `ExportHandler` 中。
  - macOS 上无法验证 DirectX shader 路径。
- 后续需单独决策是否引入 SPIRV-Cross / Smolv / dxil-spirv / DXDecompiler 并跨 RID 构建。

### 功能性导出验收

- Static Mesh 与 Asset Deduplication 的代码已编译通过，但尚未用真实测试游戏验证：
  - Static Mesh：需要含 `Combined Mesh (root scene)` 的 Unity 2022.3 fixture。
  - Dedup：需要含重复 `TextAsset` 的 fixture。

## 11.4 后续更新（同日）

### Static Mesh 导出验收已完成

- 创建 Unity 2022.3 fixture：`docs/plan/fixtures/StaticBatchFixture/`
- 构建产物：`docs/plan/fixtures/StaticBatchFixture/Builds/StaticBatchFixture.app`
- 开启拆分导出：`docs/plan/fixtures/StaticBatchFixture/exports/on`
- 关闭拆分导出：`docs/plan/fixtures/StaticBatchFixture/exports/off2`
- 日志证据：
  - 开启：`Found 4 meshes combined into static batches`
  - 开启导出包含 `BatchCube_0.asset` 到 `BatchCube_3.asset`
  - 开启场景引用 4 个拆分 mesh，`Combined Mesh (root_ scene)` 引用数为 0
  - 开启场景 `m_StaticBatchInfo` 已清零（`subMeshCount: 0`）
  - 关闭场景仍引用 original `Combined Mesh (root_ scene)` 4 次，`subMeshCount: 1`

### Shader Decompilation 当前处理

- 未实现真正反编译，仍被原生依赖和闭源实现阻塞。
- 新增 `DecompiledShaderTextExporter`，当 `ShaderExportMode.Decompile` 被选择时：
  - 输出明确警告头，说明当前构建不含 shader decompiler；
  - 仍输出可编译的 dummy shader，避免静默伪装为真实反编译；
  - 日志记录一次警告。
- `ProjectExporter.Overrides.cs` 中 `Decompile` 已不再静默落入默认 Dummy 分支。
- 真正反编译仍需引入 SPIRV-Cross / Smolv / dxil-spirv / DXDecompiler 并按平台实现。

## 11.5 新增测试用例

新增 `Source/AssetRipper.Tests/PremiumFeatureTests.cs`，覆盖：

- Dedup key 对相同内容稳定、不同内容/不同 ClassID 不同
- `StaticBatchInfo.IsDefault` 与 `Initialize` 的连续/非连续范围行为
- `GameObjectNameCleaner` 对 `(Clone)`、数字后缀和首尾空白的处理
- 两个新功能开关默认关闭
- Shader Decompile fallback 输出明确 warning header

测试过程中发现并修复 `GameObjectNameCleaner` 对“带尾随空白的数字后缀名称”处理不完整的问题。

验证结果：

- `AssetRipper.Tests`：372/372 通过
- `AssetRipper.Assets.Tests`：57/57 通过
- `AssetRipper.GUI.Web.Tests`：6/6 通过
- 全解决方案编译：0 错误

## 11.6 Dedup 扩展实现与验证

### 支持矩阵

| 类型 | 状态 | 说明 |
|---|---|---|
| `TextAsset` | 已支持 | 原始字节 SHA256 |
| `MovieTexture` | 已支持 | `MovieData_C152` SHA256；类型已废弃，命中率低 |
| `VideoClip` | 已支持 | 外部资源内容 SHA256 + 帧率/帧数/尺寸/音频元数据/扩展名 discriminator |
| `AudioClip` | 已支持 | 解码后字节 SHA256 + importer 字段 + `AudioExportFormat` discriminator；仅 Default/PreferWav 模式参与 |
| `Font` | 明确排除 | `FontAssetExportCollection` 是多资产集合，附带 Material/Texture，单按 FontData 去重会丢附属资产 |
| `Texture2D` | 明确排除 | sprite/atlas、多资产 collection、mip/alpha/color-space/compression/名字路径语义都会影响安全去重 |
| `Mesh` | 明确排除 | blend shape、collision bake、LOD、骨骼元数据、combined mesh 等无法由 MeshData hash 安全覆盖 |
| `Shader` / `ComputeShader` | 明确排除 | 输出依赖 ExportMode，Yaml/Decompile 不稳定，内置 shader 还有固定 GUID |
| `MonoScript` | 明确排除 | `ScriptHashing` 是身份标识不是内容 hash，现有 `ScriptExporter` 已做身份级重定向 |
| Scene/Prefab/MonoBehaviour/AnimatorController | 明确排除 | 引用图语义不能用内容 hash 合并 |

### 关键实现

- `AssetDeduplicationRegistry` 改为按 `category:classID:sha256:discriminator` 生成 key。
- 只接受 `Exportable == true` 且 `Assets.Count == 1` 的 collection。
- canonical 指针取自 canonical collection 的 `GetExportID` + `GUID` + `AssetExporter.ToExportType`。
- `AudioClip` 仅在当前导出格式为 `Default` / `PreferWav` 时参与；`Yaml` / `Native` 跳过。
- 日志文案改为 `canonical content group(s)`，避免把内容组数误读为重复数。

### 测试

- `PremiumFeatureTests` 新增 category/discriminator 隔离测试。
- `AssetRipper.Tests`：374/374 通过。
- `AssetRipper.Assets.Tests`：57/57 通过。
- `AssetRipper.GUI.Web.Tests`：6/6 通过。

### 真实导出验证

- 在 `docs/plan/fixtures/StaticBatchFixture` 中加入：
  - `Resources/Dedup/TextA.txt` 与 `TextB.txt`，内容相同
  - `Resources/Dedup/AudioA.wav` 与 `AudioB.wav`，内容相同
- 重新构建 Unity fixture。
- 用新发布的 AssetRipper 分别导出：
  - `exports/dedup-on`：开启 Dedup
  - `exports/dedup-off`：关闭 Dedup
- 日志：
  - 开启：`Asset deduplication redirected 2 duplicate asset(s) to 2 canonical content group(s)`
  - 关闭：未启用
- 文件差异：
  - 关闭导出比开启导出多 4 个文件：`AudioA.ogg`、`AudioA.ogg.meta`、`TextA.txt`、`TextA.txt.meta`
  - 开启导出中保留的 `AudioB.ogg` / `TextB.txt` 与关闭导出中被合并文件 SHA256 一致
  - 被合并文件的旧 GUID 在开启导出中不再出现

## 11.7 Shader Decompilation 接入（2026-12-12，续 §11.4）

### 已恢复并接入的代码

- 恢复三个未跟踪源码目录，逐文件确认与历史删除提交一致：
  - `Source/AssetRipper.Export.Modules.Shader/`（来自 `09221814d^`）
  - `Source/Smolv/`、`Source/SpirV/`（来自 `2205c68da^`）
- `AssetRipper.slnx` 加入以上三个项目；`AssetRipper.Export.UnityProjects.csproj` 增加 shader 模块项目引用。
- `Source/AssetRipper.Export.UnityProjects/Shaders/DecompiledShaderTextExporter.cs` 由旧 `USCShaderExporter` 恢复并改写：
  - DXBC shader 使用 USC 管线反编译为 HLSL。
  - Vulkan 使用 Smolv + SpirV 输出 SPIR-V 反汇编。
  - OpenGL/GLES/GlCore、Metal 使用对应 listing 导出器。
  - 任一 shader 失败时写回 dummy shader，并带明确 warning header，不再静默伪装为真实反编译。
- 恢复 `Source/AssetRipper.Export.UnityProjects/Shaders/UnityShaderConstants.cs`。
- `ProjectExporter.Overrides.cs` 的 `ShaderExportMode.Decompile` 继续使用 `DecompiledShaderTextExporter`，但现在该导出器执行真实反编译，而不是 warning-only fallback。
- Free UI 打开 Decompile 选项：
  - `ShaderExportModeDropDownSetting.cs` 去掉 `GameFileLoader.Premium` gate。
  - `PremiumFeaturesPage.cs` 的支持性检测不再要求 Windows；DXBC 反编译器为纯托管实现，可从导出数据跨平台反编译。

### SourceGenerated 1.4 / .NET 11 适配

- `SerializedExtensions.cs`：旧扩展方法改为当前 C# 14 扩展属性，例如 `SrcBlendValue()` → `SrcBlendValue`、`IsZero()` → `IsZero`、`Val` → `Value`。
- `ZTest.None` 已移除，旧判断改为 `ZTest.Disabled`。
- `GPUPlatform` 枚举改为 PascalCase（如 `d3d9` → `D3D9`、`gles3` → `Gles3x`）。

### 验证

- `dotnet build AssetRipper.slnx --no-restore`：0 错误、0 警告。
- `AssetRipper.Tests`：374/374 通过。
- `AssetRipper.Assets.Tests`：57/57 通过。
- `AssetRipper.GUI.Web.Tests`：6/6 通过。

### 真实应用导出验证（Sephiria Demo）

- 输入：`Sephiria Demo/Sephiria.app`（Unity 2022.3.62f1，macOS 构建，177 个程序集，约 52,297 个资产）。
- 通过无界面 GUI 分别导出：
  - Dummy 基线：`docs/plan/fixtures/SephiriaDemo/export-dummy`
  - Decompile：`docs/plan/fixtures/SephiriaDemo/export-decompile-final`
  - 日志：`shader-verify-final.log`

| 指标 | Dummy | Decompile |
|---|---:|---:|
| `.shader` 文件数 | 74 | 74 |
| 含 `//DummyShaderTextExporter` | 74 | 0 |
| 含 `Program "..."` 程序体 | 0 | 73 |
| 含 `metal_stdlib` 源码 | 0 | 73 |
| 含 `// No subprograms found` | 0 | 0 |

Decompile 导出中 73 个 shader 带真实 Metal 程序体，另 1 个由内嵌源码直出；全部 dummy 标记消失。

`Hidden/Universal Render Pipeline/UberPost.shader` 已从回退改为正确输出：223,538 行，含 723 个 `Program "..."`、721 条 `SubProgram`、721 处 `metal_stdlib`，没有 warning header 或 dummy 标记。

验证过程中发现并修复三个实际问题：
- `--no-build` 启动旧 GUI 输出目录导致缺少 `AssetRipper.Export.Modules.Shaders.dll`；重建 GUI 后依赖被正确复制，导出成功。
- 旧 USC 逻辑只查 D3D11 子程序，macOS/Metal 构建首次导出 73/74 个 shader 输出 `// No subprograms found`。已增加 `ExportGenericPrograms` 回退，改用平台 listing 导出器输出真实 Metal/SPIR-V/GLSL 程序体。
- `Shader program version 538976288 doesn't match`：诊断确认参数 blob 与程序 blob 位于不同 segment，旧 `GetSubProgram(blobIndex, paramBlobIndex)` 用同一个 segment 读取两者。已改为参数区使用自身 segment 的 reader；`PlayerSubPrograms` 与 `ParameterBlobIndices` 也改为成对枚举，避免层级错配。

## 11.8 许可证补全与 DXIL 接入（2026-12-12，续 §11.7）

### 许可证

已新增并加入 `AssetRipper.slnx` 的 `/Solution Items/Licenses/`：

- `Source/Licenses/DXDecompiler.md`
- `Source/Licenses/UltraShaderConverter.md`
- `Source/Licenses/DirectXShaderCompiler-MS.md`
- `Source/Licenses/DirectXShaderCompiler-LLVM.md`

### DXIL / DirectX 12

- shader 模块新增 `PackageReference Microsoft.Direct3D.DXC 1.7.2207.8`。
- 新增 `Source/AssetRipper.Export.Modules.Shader/Handlers/DxilHandler.cs`：
  - 从 DXBC 容器中识别 `DXIL` chunk。
  - 通过 `dxcompiler.dll` 的 `IDxcCompiler3.Disassemble` 输出 DXIL LLVM IR 反汇编。
  - 非 Windows 明确返回 unsupported，并写入 warning，不崩溃。
- `ShaderDXExporter` 与 `USCShaderDXExporter` 在旧 DXBC/DX9 路径前优先尝试 DXIL 导出。
- `AssetRipper.Export.Modules.Shaders.csproj` 显式复制 DXC 的 x64/arm64 `dxcompiler.dll` 与 `dxil.dll`；Windows x64 发布目录已验证包含这些原生依赖。
- 新增单测 `PremiumFeatureTests.DxilIsDetectedFromDxbcContainer` 与 `DxilDisassemblyRequiresWindowsDxc`；测试数变为 376。

### DX9

- `USCShaderDXExporter` 现在在 USC 之前调用 `TryExportDx9`。
- DX9 shader 优先走 `DXDecompilerlyHandler.TryDecompile`，输出 HLSL；失败时继续走既有反汇编/listing。
- DXBC（DX11）仍走 USC；DXIL chunk 在更早位置优先命中。

### 验证

- `dotnet build AssetRipper.slnx --no-restore`：0 错误。
- `AssetRipper.Tests`：376/376 通过。
- `AssetRipper.Assets.Tests`：57/57 通过。
- `AssetRipper.GUI.Web.Tests`：6/6 通过。
- `dotnet publish ... -r win-x64 -p:PublishAot=false`：输出包含 `dxcompiler.dll` / `dxil.dll`。

### Windows fixture 构建尝试

- 在 `docs/plan/fixtures/StaticBatchFixture/Assets/Editor/FixtureBuilder.cs` 新增 `BuildWindowsDx12()`：
  - 构建 `BuildTarget.StandaloneWindows64`；
  - 图形 API 只设为 `Direct3D12`；
  - 输出到 `Builds/StaticBatchFixture_Win64`。
- 本机 macOS Unity 2022.3.62f1 构建失败：`build target was unsupported`，缺少 Windows standalone build module。
- 该脚本保留，可在装有 Windows build module 的 Unity 上继续生成 fixture。

### 仍未完成

- Windows DX12/DXIL 真实 Unity fixture 未构建：本机 Unity 缺少 Windows standalone build module；`BuildWindowsDx12()` 脚本已准备好，待在可构建 Windows 的 Unity 上执行。
- 没有 Windows DX12/DXIL 真实 fixture，未做端到端导出验证；DXIL 目前输出的是 LLVM IR 反汇编，不是还原后的 HLSL 源码。
- DXIL 反汇编依赖 Windows 原生 `dxcompiler.dll`；非 Windows 只能写 unsupported warning。
- DX9 HLSL 路径已接入，但尚无真实 DX9 fixture 做端到端验证。
- 自动化测试新增了 DXIL 容器识别与非 Windows unsupported 行为，但真实 shader 导出对照仍是人工端到端验证；Sephiria Demo 结果见 §11.7。
- 未把导出的 Unity 工程重新导入 Unity 2022.3 做编译验收。

---

## 11.9 当前工作区状态备注（2026-12-12）

### Git 状态

- 分支 `angus` 领先 `origin/angus` 5 个提交；已提交内容为静态网格拆分、去重与计划文档，非本轮工作区改动。
- 工作区有 10 个已跟踪文件被修改（含本备注），无暂存内容；改动即 §11.7、§11.8 的 shader 反编译接入、DXIL/DX9 扩展、许可证、测试与本备注。
- 未跟踪文件 119 个：三个 shader 相关源码目录（`AssetRipper.Export.Modules.Shader`、`Smolv`、`SpirV`）和四份许可证仍待入库。
- `.gitignore` 已补 `docs/plan/fixtures/**/export-*/` 与 `/shader-verify-final.log`；Sephiria Demo 两次导出产物和验证日志不再计入 git 状态。§11.1 中“各分支同指向 `ff89de6ba`”为历史快照，已被本轮提交推翻。

### 实施情况汇总

| 功能 | 状态 | 依据 |
|---|---|---|
| Static Mesh Separation | 已完成：代码恢复/适配、UI 打开、默认值关闭，并有 Unity fixture 导出对照 | §11.2、§11.4 |
| Asset Deduplication | MVP 已完成并扩展至 `TextAsset`、`MovieTexture`、`VideoClip`、`AudioClip`；Unity fixture 导出对照通过；高风险类型明确排除，默认关闭 | §11.6 |
| Shader Decompilation | 主体已接入：DXBC/USC→HLSL，Vulkan/Smolv+SpirV，OpenGL/Metal listing；Sephiria Demo 74 个 shader 全部去掉 dummy 标记，其中 73 个含真实程序体 | §11.7 |
| DXIL / DX9 | 路径已接入并有单元测试，但缺真实 Windows fixture；DXIL 当前输出 LLVM IR 反汇编，非还原 HLSL | §11.8 |

### 仍需收尾

1. 在装有 Windows standalone build module 的 Unity 上执行 `BuildWindowsDx12()`，补 DX12/DXIL 端到端验证。
2. 补真实 DX9 fixture，验证 `TryExportDx9` 端到端结果。
3. 把导出的 Unity 工程重新导入 Unity 2022.3，做 ShaderLab 编译验收；发现 dump 语法不可编译，已实现可编译 fallback（§11.11），但语义等价仍未完成。
4. 119 个未跟踪源码/许可证文件已纳入提交（`0ff303aed`）；§11.1、§11.3 保留为历史记录，当前状态以 §11.7、§11.8、§11.10 和本备注为准。

## 11.10 导出脚本 CS0507：记录为已知问题（2026-12-12）

### 问题

- 最新导出工程打开 Unity 后进入 safe mode，132 条编译错误均为 `CS0507`：`WieldingItem.SerializeSyncVars` 等类重写 `NetworkBehaviour` 的 `protected` 成员时改成 `public`。
- 原始 `Assembly-CSharp.dll` 中这些方法是 `public hidebysig virtual`；`Mirror.dll` 中 `NetworkBehaviour.SerializeSyncVars` / `DeserializeSyncVars` 是 `.method family ... virtual`。这是 Mirror Weaver 在编译后注入的 IL，在 IL 层合法，但 ILSpy 反编译成 `public override` 后 C# 编译器拒绝。

### 决策

- 曾尝试在 `ILSpyWholeProjectDecompiler.CreateFile` 中按方法名把这两个方法改为 `protected override`，并新增回归测试；编译与测试均通过。
- 但该方案只覆盖 Mirror Weaver 的两个特定方法，属于按名特例，长期维护成本高，也可能误伤其他 weaver 产物，因此不采纳；源码修改和测试已撤销。
- 详细原因与手工处理方式记录于 `docs/knowledge/mirror-weaver-cs0507.md`。

### 当前处理

- 对 `docs/plan/fixtures/SephiriaDemo/export-dummy`、`export-decompile-final` 和 `exports/sephiliria-demo2` 三个现有导出工程各手工修正 138 个脚本文件的 CS0507，作为一次性产物修复。
- demo2 的 CS0507 修完后又暴露出 `readonly struct DamageKey` 的对象初始化器 CS0191，已把 `GeneratedNetworkCode.cs` 的 `_Read_DamageKey` 改为调用现有构造函数。
- 重新导出后会复现这些问题，按 `docs/knowledge/mirror-weaver-cs0507.md` 与 `docs/knowledge/readonly-struct-object-initializer-cs0191.md` 重新应用即可。

## 11.11 ShaderLab 可编译化第一阶段（2026-12-12）

### 问题

- demo2 的脚本编译错误清零后，Unity 日志出现 74 条 `Shader error`：Decompile 导出的 shader 使用 `GpuProgramID` / `Program "vp"` / `SubProgram "Metal "` dump 语法，Unity ShaderLab 导入器无法把 `#include <metal_stdlib>` 等内容当作合法源码解析。
- 这证明 §11.7 的“带真实程序体”只验证了文本存在，没有满足 §7.3 的“ShaderLab 可被 Unity 编译”验收。

### 实现

- `SerializedExtensions.Export(ISerializedPassState, ...)`：`GpuProgramID` 改为注释输出。
- `DecompiledShaderTextExporter.ExportGenericPrograms`：
  - 把原本的 `Program/SubProgram` dump 写入临时 `ShaderWriter`；
  - 再以 `//` 注释形式写入 `.shader`，保留反编译 listing 供分析；
  - 为每个 Pass 插入最小可编译的 `CGPROGRAM` / HLSL fallback（基础顶点变换 + 白色输出）。
- 这一步让工程可编译，但活动程序不是语义等价的反编译结果；输出颜色为白色。完整平台程序到 HLSL 的语义转换仍属后续工作。

### 应用与验证

- 已对 `exports/sephiliria-demo2/ExportedProject/Assets/Shader` 应用等价文本修正：71 个文件中 70 个插入 fallback，活跃 `Program "..."` 与 `GpuProgramID` 残留均为 0。
- `dotnet build AssetRipper.slnx --no-restore`：成功。
- `dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj --no-build`：376/376 通过。
- demo3 重新导出并修完脚本问题后，日志中只剩 3 条 shader 错误：`Fog { Mode 0 }` 写成了整数，以及一个空 `SubShader` 没有 Pass。已在导出器中改为写 `Mode Off`，并为无 Pass 的 SubShader 自动插入 fallback Pass。
- demo3 已应用等价文本修正：71/71 个 `.shader` 含 `CGPROGRAM`，`Mode 0` 残留为 0；C# 错误与 shader 错误均清零。
- `dotnet build AssetRipper.slnx --no-restore`：成功，0 错误；无新增警告。
- 详细原因与限制记录于 `docs/knowledge/decompiled-shader-compilability.md`。

## 11.12 运行时兼容修复（2026-12-12）

### UniTask 粒子回调

- Unity 的 `OnParticleUpdateJobScheduled()` 是无参消息；`UniTask.dll` 里的私有方法带 `ParticleSystemJobData` 参数，导致 Unity 打印 3 条 `Script error` 并忽略调用。
- 已用 Mono.Cecil 对 demo3 的两份 `UniTask.dll`（Plugins 与 AuxiliaryFiles）做 IL 补丁：原方法改名为 `OnParticleUpdateJobScheduled_Internal`，新增无参 `OnParticleUpdateJobScheduled()` 入口并调用内部方法。
- 效果：消息签名匹配，异步等待可被触发；但传入的是 `default(ParticleSystemJobData)`，不是真实粒子 job 数据。详见 `docs/knowledge/unitask-onparticleupdatejobscheduled.md`。

### URP `BLIT_DECODE_HDR`

- fallback HLSL 未声明 URP local keyword，运行时提示 `Local keyword BLIT_DECODE_HDR doesn't exist in the shader`。
- `DecompiledShaderTextExporter.WriteCompilableFallbackProgram` 已加入 `#pragma multi_compile_local _ BLIT_DECODE_HDR`。
- demo3 的 71 个 `.shader` 已同步插入该 pragma。

### 验证

- `dotnet build AssetRipper.slnx --no-restore`：成功，0 错误、0 警告。
- `ikdasm` 确认 `AsyncParticleUpdateJobScheduledTrigger` 同时有无参入口和改名后的内部方法。
- demo3 中 `BLIT_DECODE_HDR` pragma 出现 71 次。

### URP FullScreenPass 编辑模式 Destroy 警告

- Unity Editor 在 URP Asset `OnDisable()` 时反复报 `Destroy may not be called from edit mode!`，调用链经过 `FullScreenPassRendererFeature/FullScreenRenderPass.Dispose()` → `RTHandle.Release()` → `CoreUtils.Destroy()`。
- 这是 URP 自身的 Editor 兼容问题，不影响工程打开。
- 已对 demo3 的 `Unity.RenderPipelines.Universal.Runtime.dll` 做 IL 补丁：把 `FullScreenRenderPass.Dispose()` 改为空实现，覆盖 `Glitch` 和 `FullScreenPassRendererFeature` 两个共用该类型的 Renderer Feature。
- 重启 Unity 后仍剩少量只有 `UniversalRenderPipelineAsset.OnDisable()` 栈的警告，说明 URP 其他路径也走 `CoreUtils.Destroy()`。已进一步对 `Unity.RenderPipelines.Core.Runtime.dll` 做 IL 补丁：`CoreUtils.Destroy` 在编辑模式走 `Object.DestroyImmediate`，Play 模式仍走 `Object.Destroy`。
- 进一步确认根因：导出的 URP DLL 是 Player 构建，`#if UNITY_EDITOR` 的 `DestroyImmediate` 分支被裁掉，Unity Editor 加载 Player DLL 后才会报编辑模式错误。IL 补丁只是过渡。
- 最终按方案 A 处理：在 `Packages/manifest.json` 引入 `com.unity.render-pipelines.universal@14.0.12`，删除 `Assets/Plugins` 中所有导出的 URP/ShaderGraph DLL，并将 7 个设置资产与 148 个场景/预制体的脚本引用从旧 DLL GUID 改到 URP 包源码 GUID。旧 DLL GUID 残留为 0。
- 重新打开后 Package Manager 依赖解析又暴露导出 DLL 与包冲突：删除 `Unity.Recorder*.dll`（`UnityEngine.Recorder` 命名空间遮蔽 URP 的 `Profiling.Recorder`），以及 `Unity.Burst*.dll`、`Unity.Mathematics.dll`、`UnityEngine.UI.dll`（与包程序集重名）。
- `UnityEngine.UI.dll` 的 21 种脚本类型已按 Unity MD4 script fileID 算法映射到 `com.unity.ugui@1.0.0` 包 GUID，覆盖 334 个场景/预制体/资产和 6 个动画文件；旧 UI DLL GUID 残留为 0。
- 需要完全关闭 Unity、删除 `Library`、重新打开工程让 Package Manager 重新解析依赖。详见 `docs/knowledge/urp-fullscreen-pass-destroy-edit-mode.md`。

### Input System Editor 更新类型错误

- 打开 `Intro.unity` 后 Console 大量报 `ArgumentException: Unrecognized InputUpdateType: Editor`，栈来自 `Unity.InputSystem.InputManager.OnBeforeUpdate/OnUpdate`。
- 根因同样是 Player DLL：导出的 `Unity.InputSystem.dll` 版本为 1.7.0.0，只包含 Player 输入更新路径，Unity Editor 使用的 `InputUpdateType.Editor` 不在其中。
- 已按方案 A 处理：`Packages/manifest.json` 加入 `com.unity.inputsystem@1.7.0`，删除 `Unity.InputSystem.dll` / `Unity.InputSystem.ForUI.dll`，并将 5 种 InputSystem 脚本类型迁移到包源码 GUID，覆盖 47 个文件；旧 DLL GUID 残留为 0。详见 `docs/knowledge/input-system-player-dll-editor-update-type.md`。

### 启动场景与启动流程

- demo3 的 Build Settings 启动场景是 `Assets/Scenes/Intro.unity`，随后是 `Title.unity`、`MainWorld.unity`。
- `IntroScene` 等待 Mirror `NetworkManager.singleton` 和 5 秒计时器，检查 Steam/Workshop 状态；有存档则加载 Title，无存档则创建存档并直接 `StartHost()`。
- 复现原启动需要打开 `Intro.unity` 后按 Play；Editor 默认播放当前打开场景，不等于 Build Settings 第一场景。详见 `docs/knowledge/demo3-startup-scene.md`。

### 官方 Package DLL 批量迁移

- 按优先级处理 TextMeshPro、Tilemap Extras、Timeline、VFX Graph、2D/AI/Collections 等官方包 DLL。
- 已完成：`com.unity.textmeshpro@3.0.9`（6 类型/174 文件/1436 处替换）、`com.unity.timeline@1.7.7`（2 类型/4 文件）、`com.unity.visualeffectgraph@14.0.12`（1 类型/1 文件）。
- 已加入并移除对应 Player DLL：`com.unity.2d.animation@9.2.0`、`com.unity.2d.common@8.1.0`、`com.unity.2d.spriteshape@9.1.0`、`com.unity.ai.navigation@1.1.6`、`com.unity.collections@2.6.8`、`com.unity.memoryprofiler@1.1.6`、`com.unity.profiling.core@1.0.2`、`com.unity.visualscripting@1.9.4`。
- Tilemap Extras 暂缓：`RuleTile` 可映射，但 `WeightedRandomTile` 在当前可用包源码中缺失，为避免 3 个资产丢脚本，保留 `Unity.2D.Tilemap.Extras.dll`。
- Unity Services 暂缓：5 个脚本直接使用 `Unity.Services.Analytics/Core`，需确认原始 UGS 版本后再迁移，避免 API 不兼容。
- Package Manager 解析后 `Unity.InternalAPIEngineBridge.001.dll` 与 `com.unity.2d.common` 的 `InternalBridgeDef.asmdef` 程序集同名，已移除导出 DLL；重新扫描 Plugins 与 Package asmdef 重名数为 0。
- 校验：TextMeshPro/Timeline/VFX 旧 DLL GUID 残留为 0。详见 `docs/knowledge/unity-package-dll-migration.md`。

### 原生插件与 StreamingAssets

- 运行 `Intro.unity` 报 `DllNotFoundException: steam_api` / `fmodstudio`，并缺少 `UnityServicesProjectConfiguration.json`。
- 根因：AssetRipper 不复制游戏包中的原生插件目录和 StreamingAssets。
- 已从原游戏复制 `steam_api.bundle`、`fmodstudio.bundle`、`resonanceaudio.bundle`、`AppleEventIntegration.bundle`、`HotReloadNativeHelper.dylib` 到 `Assets/Plugins`，并复制完整 StreamingAssets（含 Unity Services 配置、FMOD bank、本地化 JSON）。
- 原生库是 universal binary，支持 x86_64 与 arm64。Steam 初始化仍依赖 Steam 客户端运行。详见 `docs/knowledge/demo3-native-plugins-and-streaming-assets.md`。
- 运行 Intro 时 Steam 客户端弹出 `Launch Game with custom arguments`，根因是 `SteamworksBehaviour.OnEnable()` 调用 `RestartAppIfNecessary`，在 Editor 中会被 Steam 理解为请求重新启动游戏。已对 `Heathen.Steamworks.dll` 做 IL 补丁，将该调用改为返回 false；并在反编译的 `SteamManager.cs` 中用 `#if !UNITY_EDITOR` 跳过同类调用。场景组件保持启用，避免 IntroScene 等待状态卡住。详见 `docs/knowledge/steam-relaunch-dialog-in-editor.md`。
- 新日志确认弹窗消失，Intro 在 Steam 初始化失败后仍走到 `Steam 초기화 안됨` 与 `Go To Title`，说明 IntroScene 状态机正常。剩余大量 FMOD 错误根因是 `Resources.Load("FMODStudioSettings")` 找不到主设置：真正的 `FMODUnity.Settings` 资产被导出为 `FMODStudioSettings_3.asset`，而同名的 `fmodstudiosettings.asset` 实际是 `PlatformWebGL`。已将主设置改名回 `FMODStudioSettings.asset`，并把原小写文件改名为 `fmodstudiosettings_webgl.asset`；GUID 与平台引用保持不变。
- 再次运行后 `Cannot find integration settings` 消失，但 `RuntimeManager.Initialize() [0x00016]` 仍空引用。IL 定位为 `Settings.FindCurrentPlatform()` 返回 null：`Settings.OnEnable()` 调用 `PopulatePlatformsFromAsset()` 先清空平台列表，再用 `Resources.LoadAll<Platform>("FMODStudioSettings")` 重填；AssetRipper 拆成多文件后这个 LoadAll 取不到平台。主设置 YAML 里 11 个 Platform GUID 引用均有效，因此已对 `FMODUnity.dll` 做 IL 补丁，将 `PopulatePlatformsFromAsset()` 改为直接 `ret`，保留反序列化出的平台列表。两份 DLL 已同步，方法体验证为单条 `ret`。
- 平台补丁后日志只剩 `BankLoadException: AnimalFarmFMOD/Build/Desktop/Master.strings.bank not found` 和两个 missing script 提示。FMOD PlayInEditor 路径由 `sourceBankPath: AnimalFarmFMOD/Build` + `Desktop` 拼成，而原游戏只把 bank 放在 StreamingAssets 根目录。已将 `Master.bank` / `Master.strings.bank` 同时复制到 `ExportedProject/AnimalFarmFMOD/Build/Desktop/` 与 `ExportedProject/Assets/StreamingAssets/AnimalFarmFMOD/Build/Desktop/`。
- 移除导出的 `Unity.RenderPipelines.Core.Runtime.dll` 后，场景/预制体仍引用旧 GUID `57c9a3e5193e26c4b968cc86e528416d`。已按 MD4 script fileID 算法将 34 种脚本、95 处引用迁移到 `com.unity.render-pipelines.core@14.0.12` 包源码（32 个文件）；旧 GUID 残留为 0，missing script signatures 为 0。
- 画面仍出现白块/UI 不可见，根因是所有导出 shader 的活动程序都输出白色。新增 `Assets/Shader/AssetRipper/TexturedUnlitFallback.shader`，并按 shader 名称重映射材质引用：34 个包同名 URP shader 指向包版本，18 个 Sprite ShaderGraph 指向 URP Sprite-Unlit，11 个 UI/TMP 指向 UI/Default，8 个特殊 shader 指向新 fallback；共修改 197 个文件，旧白色 shader 引用为 0。注意这只是可见性修复，不等价于原始 shader 语义。
