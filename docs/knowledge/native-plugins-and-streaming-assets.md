# 导出工程缺少原生插件与 StreamingAssets

- 记录日期：2026-12-12
- 最近整理：2026-12-13
- 文档定位：单个知识点的“原生插件/StreamingAssets 缺失”；FMOD、Steam、URP Core、shader 重映射等已拆分为独立 knowledge

## 现象

导出的 Unity 工程运行 Intro 或进入游戏时，Console 出现：

```text
DllNotFoundException: steam_api
DllNotFoundException: fmodstudio
Could not find .../Assets/StreamingAssets/UnityServicesProjectConfiguration.json
```

还可能出现 Mirror relay 初始化依赖 Steam 客户端的日志。

## 根因

AssetRipper 导出托管程序集和资源对象，但不复制原游戏包中的原生插件目录。`StreamingAssets` 由源码中的 `StreamingAssetsPostExporter` 复制，默认模式为 `Extract`；若那次导出未生成 `Assets/StreamingAssets`，应检查导出设置和平台结构是否提供了有效的 StreamingAssets 路径，而不是把它当成必然的产物级手工修补。

原生插件缺失以及导出设置/路径未命中时，工程会缺少：

- `steam_api` / `fmodstudio` / `resonanceaudio` 等 native bundle；
- `AppleEventIntegration.bundle`、`HotReloadNativeHelper.dylib` 等平台库；
- Unity Services 配置、FMOD bank、本地化 JSON 等运行时数据。

## 处理

按实际情况处理：

1. 原生插件仍需要从原游戏目录复制到 `Assets/Plugins/`；
2. `StreamingAssets` 通常由源码自动复制；若缺失，先检查 `StreamingAssetsMode` 与平台结构路径，再决定是否手工复制；
3. 运行前确保 Steam 客户端可用，否则 Steam 初始化仍会失败。

原生插件复制属于产物级修补。源码侧会扫描导出脚本里的 `DllImport` / `LibraryImport`，对照 `Assets/Plugins` 中的文件名报告疑似缺失项；报告只用于诊断，不自动复制第三方游戏的原生库，也不把某个游戏的库清单提升为通用规则。

## 外部依赖与关联问题

- Steam 弹窗与 `RestartAppIfNecessary`：见 `steam-relaunch-dialog-in-editor.md`。
- FMOD 主设置、平台列表和 bank 路径：见 `fmod-settings-platform-bank-path.md`。
- 移除 URP Core Player DLL 后的脚本断链：见 `urp-core-script-guid-migration.md`。
- 白色/不可见 shader 与 `m_Shader` PPtr 类型错误：见 `shader-material-remap-pptr-type.md`。

## 验证

- `Assets/Plugins` 中存在所需 native bundle / dylib。
- `Assets/StreamingAssets` 中存在 `UnityServicesProjectConfiguration.json`、FMOD bank 与本地化 JSON。
- Steam 客户端运行后，`steam_api` 不再因文件缺失而抛出 `DllNotFoundException`。

文件存在不等于运行时完全通过；FMOD 设置和 bank 路径仍需按独立知识点验证。

## 规则边界

按 `docs/rule/R-00-source-fix-vs-export-product-patch.md`，外部原生库依赖具体游戏、版权、路径与版本，不能写入通用源码判断。`StreamingAssets` 的复制依据是平台结构中的通用目录角色，不属于项目专属规则。源码侧允许的是扫描与报告，不允许把某个游戏的文件清单提升为通用规则。
