# URP FullScreenPass 在编辑模式调用 Destroy 的警告

- 记录日期：2026-12-12
- 适用 Unity 版本：`2022.3.62f1`（URP 14.0.x，正文原始记录）与 `6000.3.25f1`（URP 17.3.0，文末 2026-12-15 补充）；其他版本需重新核对包与程序集版本
- 适用：AssetRipper 导出工程中包含 URP `FullScreenPassRendererFeature` 资产
- 状态：已知 URP/Editor 兼容问题；通过 IL 补丁修复导出产物

## 现象

Unity Editor 反复输出：

```text
Destroy may not be called from edit mode! Use DestroyImmediate instead.
Destroying an object in edit mode destroys it permanently.
UnityEngine.Rendering.RTHandle:Release ()
FullScreenPassRendererFeature/FullScreenRenderPass:Dispose ()
FullScreenPassRendererFeature:Dispose (bool)
UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset:OnDisable ()
```

工程里通常有两个 `FullScreenPassRendererFeature` 资产（例如 `Glitch`、`FullScreenPassRendererFeature`），都被 `UniversalRenderPipelineAsset_Renderer.asset` 引用。

## 根因

URP 的 `FullScreenRenderPass.Dispose()` 会调用 `RTHandle.Release()`：

```il
IL_000b: call instance void UnityEngine.Rendering.RTHandle::Release()
```

`RTHandle.Release()` 内部走的是 `CoreUtils.Destroy(Object)`，而 `CoreUtils.Destroy` 无条件调用 `Object.Destroy()`。在 Editor 中， scripting domain reload 或 URP Asset `OnDisable()` 会触发 Dispose，于是 Editor 报“edit mode 应该用 DestroyImmediate”。

这是 URP 包/版本自身的编辑模式兼容问题，不是 AssetRipper 的脚本或 shader 编译错误。它不会阻止工程打开，但会刷屏。

## 真正的根因

导出的 URP DLL 是游戏构建出来的 **Player DLL**。URP 源码里的安全销毁本来有 Editor 分支：

```csharp
#if UNITY_EDITOR
if (Application.isPlaying && !EditorApplication.isPaused)
    Object.Destroy(obj);
else
    Object.DestroyImmediate(obj);
#else
Object.Destroy(obj);
#endif
```

Player 构建时 `#if UNITY_EDITOR` 分支被裁掉，DLL 里只剩 `Object.Destroy(obj)`。AssetRipper 把 Player DLL 导出后，Unity Editor 又把这些 DLL 当编辑器程序集加载，于是编辑模式调用了运行时销毁方式。

所以逐个改 `Dispose()` 或改 `CoreUtils.Destroy` 都是补被裁掉的分支，属于过渡方案。真正治本是让工程使用带 Editor 分支的 URP 包，而不是游戏 Player DLL。

## 最终修复：恢复 URP 包

工程已按方案 A 处理：

1. `Packages/manifest.json` 加入：
   ```json
   "com.unity.render-pipelines.universal": "14.0.12"
   ```
   Unity 2022.3.62f1 属于 URP 14.0.x 兼容范围；本机缓存中已有 14.0.12。

2. 从 `Assets/Plugins` 删除所有导出的 URP/ShaderGraph 运行时 DLL 和 `.meta`、`.patched` 文件，避免和 URP 包程序集重名冲突。

3. 将从游戏还原出来的 URP 资产脚本引用，从旧 DLL GUID 改到 URP 包源码 GUID（`fileID: 11500000`）：
   - `UniversalRenderPipelineAsset` → `bf2edee5c58d82540a51f03df9d42094`
   - `UniversalRendererData` → `de640fe3d0db1804a85f9fc8f5cadab6`
   - `UniversalRenderPipelineGlobalSettings` → `2ec995e51a6e251468d2a3fd8a686257`
   - `PostProcessData` → `572910c10080c0945a0ef731ccedc739`
   - `Bloom` → `0b2db86121404754db890f4c8dfe81b2`
   - `FullScreenPassRendererFeature` → `6d613f08f173d4dd895bb07b3230baa9`
   - `Light2D` → `073797afb82c5a1438f328866b10b3f0`
   - `UniversalAdditionalCameraData` → `a79441f348de89743a2939f4d699eac1`

   共清理 7 个设置资产和 148 个场景/预制体，旧 DLL GUID 残留为 0。

4. 保留游戏还原出来的 URP Asset / Renderer Data / Global Settings / Volume 组件资产，让它们按包源码类型反序列化。

## 包解析后的连锁冲突

恢复 URP 包后，Unity 开始解析 Package Manager 依赖，又暴露出导出 DLL 与包的冲突：

### `Recorder is a namespace but is used like a type`

URP Core 的 `ProfilingScope.cs` 使用 `using UnityEngine.Profiling;` 并引用 `Recorder` 类型。导出的 `Unity.Recorder.dll` 定义了 `UnityEngine.Recorder` 命名空间，在 `UnityEngine.Rendering` 命名空间下遮蔽了 `UnityEngine.Profiling.Recorder`，导致 `CS0118`。

处理：从 `Assets/Plugins` 删除：

- `Unity.Recorder.dll`
- `Unity.Recorder.Base.dll`
- 对应 `.meta`

### 程序集与包重名

Package Manager 解析 URP 依赖后，还带入了 Burst、Mathematics、UGUI 等包。导出的同名 DLL 会报：

```text
Plugin 'Assets/Plugins/Unity.Burst.dll' has the same filename as Assembly Definition File ...
```

处理：从 `Assets/Plugins` 删除：

- `Unity.Burst.dll`
- `Unity.Burst.Unsafe.dll`
- `Unity.Mathematics.dll`
- `UnityEngine.UI.dll`
- 对应 `.meta`

### UnityEngine.UI 脚本引用迁移

`UnityEngine.UI.dll` 被 334 个场景/预制体/资产以及 6 个动画文件引用，共 21 种脚本类型。使用 Unity 的 MD4 script fileID 算法从 DLL 类型名反算 fileID，再映射到 `com.unity.ugui@1.0.0` 包源码 GUID（统一 `fileID: 11500000`）。典型映射：

- `Image` → `fe87c0e1cc204ed48ad3b37840f39efc`
- `Button` → `4e29b1a8efbd4b44bb3f3716e73f07ff`
- `Text` → `5f7201a12d95ffc409449d95f23cf332`
- `EventSystem` → `76c392e42b5098c458856cdf6ecaaaa1`
- `StandaloneInputModule` → `4f231c4fb786f3946a6b90b886c48677`

校验：

- 旧 URP DLL GUID 残留：0
- 旧 `UnityEngine.UI.dll` GUID 残留：0
- Plugins 与当前 Package asmdef 重名程序集：0

## 验证与后续

- 旧的 URP DLL 已从工程移除，Package Manager 提供 Editor + Runtime 两套程序集。
- 需要完全关闭 Unity，删除 `Library`，重新打开工程，让 Package Manager 重新解析依赖并导入资产。
- 之前对 `CoreUtils.Destroy` 和 `FullScreenRenderPass.Dispose` 做的 IL 补丁只是过渡手段，不再作为最终方案。AuxiliaryFiles 中可能仍保留补丁过的 DLL 副本，但工程不再加载它们。

## Unity 6.3 sample 重导出的新增冲突（2026-12-15）

- URP 17.3 的 `SortingGroupEditor2DURP.cs` 报 `CS1069: 'RenderAs2D' ... forwarded to assembly 'UnityEngine.RenderAs2DModule'`。根因不是模块缺失：原始 sample 工程没有这个插件也能打开；AssetRipper 把 Player 里的 `UnityEngine.RenderAs2DModule.dll` 当成插件导出，遮蔽了 Editor 自带的真实引擎程序集。处理：删除 `Assets/Plugins/UnityEngine.RenderAs2DModule.dll` 及 `.meta`，让 Unity 使用自己的引擎模块。同类引擎模块 dummy（`UnityEngine.AdaptivePerformanceModule.dll`、`UnityEngine.UnityConsentModule.dll`）也一并删除；它们的旧 DLL GUID 在场景中均为 0 引用。
- 另有 5 个导出 DLL 与已恢复 package 的 asmdef 同名，按本文档「程序集与包重名」规则删除 DLL 与 `.meta`：
  - `Unity.RenderPipelines.GPUDriven.Runtime.dll`
  - `Unity.RenderPipelines.Core.Runtime.Shared.dll`
  - `Unity.RenderPipelines.Universal.2D.Runtime.dll`
  - `Unity.UnifiedRayTracing.Runtime.dll`（以上由 `com.unity.render-pipelines.core` / `universal` 提供）
  - `Unity.InternalAPIEngineBridge.004.dll`（由 `com.unity.ugui` 提供）
- 删除前核对：这 5 个 DLL 的 GUID 在导出 YAML 中均为 0 引用，因此不需要额外做 script GUID 迁移。
- 保留的 DLL：`Unity.Cinemachine.dll`、`Unity.Splines.dll`、`System.Runtime.CompilerServices.Unsafe.dll`、`__Generated.dll`——它们不是已恢复 package 的 asmdef 同名项。
- 校验：修补后 `Assets/Plugins` 剩余 DLL 与工程中所有 `.asmdef` 的 `name` 交集为 0。
- 后续仍需完全关闭 Unity、删除 `Library`、重新打开工程，让 Package Manager 重新解析依赖并重导入。

## 第二轮打开后的编译诊断（2026-12-15）

- `CS0672`：反编译脚本里 4 个 `ScriptableRenderPass.Execute(ScriptableRenderContext, ref RenderingData)` override 覆盖了 URP 17.3 的 obsolete 成员。只是警告，不阻断编译；按编译器提示在这 4 个方法前加 `[System.Obsolete]` 即可：`CockpitOutlinePass.cs`、`OasisFogPass.cs`、`FullscreenPassBase.cs`、`_3DSkybox.cs`。这是当前导出产物的手写修补，不是 AssetRipper 源码规则。
- `CS0122: 'DOTSCompilerGeneratedAttribute' is inaccessible due to its protection level`：`Assets/Scripts/Assembly-CSharp/__JobReflectionRegistrationOutput__1221673671587648887.cs` 使用了 `[Unity.Jobs.DOTSCompilerGenerated]`，而 Collections 2.6.8 里该 attribute 是 `internal`。这个文件里 `CreateJobReflectionData` / `EarlyInit` 都是空方法，工程内也没有其他代码引用该类型；处理为删除该 `.cs` 与 `.meta`，让 Burst/Collections 在需要时重新生成。若重开后 Unity 又生成同样文件，说明仍需把导出脚本中的 generated 文件列入过滤规则，但目前没有证据表明它会自行重新出现。
- `adb: failed to check server version: protocol fault ... Connection reset by peer` 是本机 Android SDK/adb server 与代理环境（`HTTP_PROXY` / `HTTPS_PROXY` 指向 `127.0.0.1:7897`）的问题，不是导出工程缺陷。不要为它改工程文件；需要时在终端 `adb kill-server` 后重试，或临时关闭代理/确认 adb server 正常。
