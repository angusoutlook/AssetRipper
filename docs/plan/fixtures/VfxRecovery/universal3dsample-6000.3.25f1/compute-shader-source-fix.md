# ComputeShader 源码导出修复验证

## 源码改动

- `Source/AssetRipper.Export.UnityProjects/Shaders/ComputeShaderSourceExporter.cs`
  - 当 `IComputeShader.Has_CompilationContext` 且 `CompilationContext.Source` 非空并含 `#pragma kernel` 时，导出 `.compute` 文本。
- `Source/AssetRipper.Export.UnityProjects/Shaders/ComputeShaderExportCollection.cs`
  - 使用 `.compute` 扩展名；
  - 创建 `ComputeShaderImporter`；
  - 保留可复制的 AssetBundleName。
- `Source/AssetRipper.Export.UnityProjects/ProjectExporter.Overrides.cs`
  - 注册 `IComputeShader` exporter。
- `Source/AssetRipper.Tests/PremiumFeatureTests.cs`
  - 测试只有含 `#pragma kernel` 的文本才被视为可导出的 compute shader 源码。

判断依据不包含项目名、GUID、asset 名或样本数值，符合 R-00 的通用修复边界。

## 验证结果

- `dotnet build AssetRipper.slnx --no-restore`：成功。
- `dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj --no-build`：419/419 通过。
- 使用修改后的 headless AssetRipper 重导原始 `.app` 到 `reexport-source-fix/`：成功。
- 新导出中 35 个 ComputeShader 的 `source:` 全为空；无 `.compute` 文件生成。
- 源码改动文件中不存在 `universal3dsample`、`VFXG_TerrainSand` 或样本 GUID。

## 结论

源码侧新增的是**通用能力**：当 Unity 资产自身带有可编译 compute shader 源码时，导出为 Unity 可导入的 `.compute` 文件；无源码时保持原行为。

当前 6.3 sample 的原始 IL2CPP build 不带 compute shader 源码，因此该能力在本 fixture 上不触发。它不能解决 27 个 VFX Graph 生成 shader 的源码缺失，也不能让当前 Game View 脱离全黑。该修复不等同于 G4/G5 通过。
