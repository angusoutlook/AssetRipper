# UniTask 粒子回调签名与 Unity 消息不匹配

- 记录日期：2026-12-12
- 适用：AssetRipper 导出工程中包含 `UniTask.dll` 且使用 `AsyncParticleUpdateJobScheduledTrigger`
- 状态：已知兼容问题；通过 IL 补丁修复导出产物

## 现象

Unity Console 反复出现：

```text
Script error: OnParticleUpdateJobScheduled
The message may not have any parameters.
The message will be ignored.
```

## 根因

Unity 的 `MonoBehaviour.OnParticleUpdateJobScheduled()` 是固定签名的消息回调，**不接受参数**。

但原游戏的 `UniTask.dll` 中：

```csharp
private void OnParticleUpdateJobScheduled(ParticleSystemJobs.ParticleSystemJobData particles)
```

这个方法带一个 `ParticleSystemJobData` 参数。Unity 扫描到同名方法但签名不符，于是拒绝调用并忽略。

## 为什么原游戏运行时看不到问题

这不代表原游戏“调用正确”，而是问题没有以可见形式暴露：

1. 这条 `Script error` 主要是 Unity Editor 在编译/加载脚本时做消息签名检查打印的。打包后的 Player 不会像 Editor 那样把这类检查结果输出到 Console。
2. Player 同样不会正确调用这个带参方法，但它只是静默忽略，不会崩溃。
3. 原游戏大概率没有实际使用 `AsyncParticleUpdateJobScheduledTrigger.OnParticleUpdateJobScheduledAsync()`，所以这个回调不触发也没有可见症状。

换句话说，原游戏更可能是“回调被忽略，但没人依赖它”，而不是“带参数版本能正常工作”。如果游戏某处真的等待这个异步触发器，原游戏也会有潜在问题，只是不容易观察到。

导出工程在 Editor 中打开时，这条提示每次编译都会出现，并且如果依赖该 trigger 会导致异步等待卡住，因此值得修复。

## 修复

对导出工程里的 `UniTask.dll` 做 IL 补丁：

1. 把原私有方法重命名为 `OnParticleUpdateJobScheduled_Internal(ParticleSystemJobData)`。
2. 新增一个无参的私有方法 `OnParticleUpdateJobScheduled()`。
3. 新方法创建 `default(ParticleSystemJobData)`，调用 `_Internal` 方法，从而触发 UniTask 的 `RaiseEvent`，让等待该 trigger 的异步流程继续执行。

使用 Mono.Cecil 实现，补丁工具的核心逻辑：

```csharp
oldMethod.Name = "OnParticleUpdateJobScheduled_Internal";

MethodDefinition newMethod = new MethodDefinition(
    "OnParticleUpdateJobScheduled",
    MethodAttributes.Private | MethodAttributes.HideBySig,
    module.TypeSystem.Void);

VariableDefinition jobData = new VariableDefinition(jobDataType);
newMethod.Body.Variables.Add(jobData);

ILProcessor il = newMethod.Body.GetILProcessor();
il.Emit(OpCodes.Ldarg_0);
il.Emit(OpCodes.Ldloca_S, jobData);
il.Emit(OpCodes.Initobj, jobDataType);
il.Emit(OpCodes.Ldloc_0);
il.Emit(OpCodes.Call, module.ImportReference(oldMethod));
il.Emit(OpCodes.Ret);
```

## 影响与限制

- Unity 不再报 `OnParticleUpdateJobScheduled` 消息签名错误。
- UniTask 的异步等待会被触发，但传给等待方的是 `default(ParticleSystemJobData)`，不是真实粒子 job 数据。
- 如果后续逻辑依赖粒子数据内容，需要进一步实现从无参回调获取真实 job data 的桥接。当前修复只保证异步信号恢复。

## 已应用

- `exports/sephiliria-demo3/ExportedProject/Assets/Plugins/UniTask.dll`
- `exports/sephiliria-demo3/AuxiliaryFiles/GameAssemblies/UniTask.dll`
- `exports/sephiliria-demo4/ExportedProject/Assets/Plugins/UniTask.dll`（2026-12-13，使用 demo4 自身 DLL 版本重新 IL 补丁，未复制 demo3 文件）
- `exports/sephiliria-demo4/AuxiliaryFiles/GameAssemblies/UniTask.dll`

`ikdasm` 验证：类里同时存在带参数的 `OnParticleUpdateJobScheduled_Internal` 和无参的 `OnParticleUpdateJobScheduled`。
