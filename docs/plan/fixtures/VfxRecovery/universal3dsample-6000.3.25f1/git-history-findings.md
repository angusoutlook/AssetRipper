# Git 历史与分支检查结果

检查时间：2026-12-16  
检查范围：

- 当前工作树；
- 本地 `angus` / `master`；
- `cnb/angus`；
- `origin/*` 与 `upstream/*` 全部远程分支；
- 全部 tags；
- `git fsck --unreachable` 找到的悬空对象；
- `git log --all -G/-S` 与 `git grep <symbol> <ref>`。

当前分支状态：

```text
HEAD       f0a24922f (angus)
master     ff89de6ba
cnb/angus  c1e99334a
master..angus = 15 commits
cnb/angus..angus = 2 commits
```

## 1. ComputeShader 可导入格式

### 结论

在已提交历史和其他分支中，**没有发现**可直接复用的：

- `ComputeShaderSourceExporter`
- `ComputeShaderExportCollection`
- 输出 `.compute` 的通用 exporter；
- 给任意 ComputeShader 写入源码并生成 `ComputeShaderImporter` 的完整实现。

当前工作树里的 `ComputeShaderSourceExporter.cs` 和 `ComputeShaderExportCollection.cs` 是本轮新增、尚未提交的实现，不在任何历史 ref 中。

### 全 refs 搜索结果

所有 refs 中：

- `PremiumExportHandler`：无命中；
- `AsmResolverDllOutputFormatIlRecovery`：无命中；
- `ComputeShaderSourceExporter`：无命中。

`ComputeShaderImporter` 只在个别分支的 generated `ClassIDType` 映射中出现，不是 exporter 实现。

### 相关历史提交

- `8476df09d Overhaul Engine Assets Export`
  - 标题含 “Properly export engine compute shaders”；
  - 实际是 engine/predefined assets 和 package 资源导出，不是从任意 serialized ComputeShader 生成 `.compute` 源码；
  - 不适用于 VFX Graph 生成的 compute shader。
- `e137b0f97 Do not export low-value assets in primary content extraction`
  - 只增加 primary content 的 empty extractor；
  - 与 Unity 工程内 compute shader 导入格式无关。
- `02648730c feat(export): add source-level export support modules`
  - 增加的是 diagnostics、package migration、shader compatibility、font atlas 等模块；
  - 文件列表中没有 ComputeShader exporter。
- `PrimaryContentExporter.cs`
  - 当前及历史中都是 `RegisterEmptyHandler<IComputeShader>()`；
  - 没有发现曾被替换为源码导出器。

### 当前可复用程度

无历史代码可直接恢复。当前工作树的新实现是唯一可用源码侧实现，但它只在资产自带源码时触发；当前 6.3 sample 原始 build 的 35 个 ComputeShader `source:` 全为空，因此不能解决该 sample。

## 2. IL2CPP 方法体恢复

### 结论

历史中**有 Level3 注入点，但没有找到真正给注入点赋值的实现**；其他分支也没有完整实现。

`Script Content Level 3` 的设计从一开始就是“允许外部/Premium 注入恢复层”的扩展点，不是开源树内的完整方法体恢复器。

### 关键提交

#### `89bdb81b9 Script Content Level 3`（2024-12-25）

引入：

- `DefaultProcessingLayers`
- `DefaultOutputFormat`
- `RecoveryProcessingLayers { get; set; }`
- `RecoveryOutputFormat { get; set; }`
- `Level3` 时选择 recovery 注入点的分支逻辑。

但两个 recovery 属性没有默认赋值。该提交同时把 enum 注释从“Level3 与 Level2 相同”改成“安全恢复 IL2CPP 方法”，但没有提供恢复实现。

#### `3e916493e Remove Script Content Level 3 and 4 from UI`

只从 UI 移除 Level3/4，没有新增实现。

#### `b6fdf8844 Update AsmResolver and clean up empty method bodies`

在 `AssetRipper.AssemblyDumper/Passes/Pass998_SaveAssembly.cs` 中移除空 CIL method body，因为空 body 非法。这是 AssemblyDumper 保存生成 assembly 时的清理，不是从 IL2CPP native code 恢复方法体。

#### `9b85998ac Improve decompolation of obfuscated code`

修改 `ObfuscationRepairProcessor.cs`。这属于混淆修复，不是 IL2CPP native 方法体恢复。

#### `dfd878549 Delete decompilation project`

删除旧的 `AssetRipper.Decompilation.CSharp` 项目。它是托管 CIL 的 C# 反编译器，不是 IL2CPP native body recovery。

#### `e07cd7c38 Use AssetRipper.CIL for method stubbing`

方法 stub 相关，不是恢复。

#### `3183daf3e ExportHandler class`

建立普通 GUI `ExportHandler` 基类，不是 `PremiumExportHandler`。所有 refs 中无 `PremiumExportHandler` 符号。

### ARM64 相关历史

- `987df8f50 Use Capstone for Arm V8`
  - `bool useNewArm64 = false;`
- `b3d503e81 Disable Capstone`
  - 曾短暂设为 `true`；
- `ddb5e47c0 Revert "Disable Capstone"`
  - 又改回 `false`。

当前源码仍是 `false`。历史上确实存在切换 ARM64 指令实现的开关，但没有配套恢复成功的记录或测试，不能直接视为可用方案。

### 全历史精确搜索

- `RecoveryProcessingLayers =`：无提交命中；
- `RecoveryOutputFormat =`：无提交命中；
- `AsmResolverDllOutputFormatIlRecovery`：无提交命中；
- `PremiumExportHandler`：无 refs 命中。

已安装 Nuget 包 `AssetRipper.Cpp2IL.Core 1.0.9` 内有 `AsmResolverDllOutputFormatIlRecovery` 类型，但仓库源码历史从未接线。本轮实验性接线后在本 sample 上未恢复出方法体，实验接线已撤销。

### 悬空对象

`git fsck --no-reflogs --unreachable` 只发现一个 unreachable commit：

```text
c30917cc1 chore(lfs): archive game and demo6 exports with git lfs
```

内容是 LFS 归档说明和两个 zip pointer，与 ComputeShader 或 IL2CPP 恢复无关。

## 3. 总结

| 方向 | 历史可用代码 | 其他分支可用代码 | 结论 |
|---|---|---|---|
| ComputeShader `.compute` 导出 | 无 | 无 | 当前工作树新增实现是唯一候选；sample 不触发 |
| IL2CPP Level3 恢复实现 | 只有注入点 | 没有完整实现 | 需要新的通用恢复实现；Premium 不是已证明的必要条件 |
| ARM64 新指令实现开关 | 有历史切换 | 各分支一致为 false | 可实验，但历史未证明能恢复本 sample |
| Premium ExportHandler | 无 | 无 | 当前 refs 没有可恢复的 Premium 派生类 |

因此，不能通过切分支或 cherry-pick 历史提交直接解决当前 G4/G5 阻塞。后续若继续，应以当前工作树的 ComputeShader exporter 为基础，另立通用 IL2CPP 恢复能力或为 VFX shader 提供可重导的源码来源。
