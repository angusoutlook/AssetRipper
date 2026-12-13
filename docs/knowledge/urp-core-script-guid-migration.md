# 移除 URP Core Player DLL 后的脚本断链

- 记录日期：2026-12-12
- 适用：导出工程删除 `Unity.RenderPipelines.Core.Runtime.dll` 并恢复 URP Package 后

## 现象

场景/预制体出现：

```text
The referenced script (Unknown) on this Behaviour is missing!
```

旧 GUID：

```text
57c9a3e5193e26c4b968cc86e528416d
```

仍有 34 种脚本 fileID 引用，常见类型：

- `UnityEngine.Rendering.Volume`
- `UnityEngine.Rendering.VolumeProfile`
- `UnityEngine.Rendering.UI.DebugUIHandler*`

## 根因

这些脚本原本来自 Player DLL。删除 DLL 并恢复 URP Package 后，资产 YAML 仍引用旧 DLL GUID，需要改到 `com.unity.render-pipelines.core@14.0.12` 包源码 GUID。

## 处理

使用 Unity MD4 script fileID 算法按类型名反算旧 fileID，再映射到包源码 GUID：

```text
34 种脚本
95 处引用
32 个文件
```

## 验证

- 旧 URP Core DLL GUID 残留：0
- missing script signatures：0

## 注意

script GUID、fileID、asset fileID 是运行时引用身份，不能随意清空或全局替换。源码中的通用迁移必须按程序集身份 + namespace + 类名 + profile 包缓存 GUID 匹配。
