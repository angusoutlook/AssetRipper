# G4 Unity Batchmode Analysis

- 运行时间：2026-12-16
- 命令：

```bash
/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -quit \
  -projectPath /Users/anpisces/workspace/game/AssetRipper/exports/universal3dsample/2-vfx-validation/ExportedProject \
  -logFile /Users/anpisces/workspace/game/AssetRipper/docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g4-unity-batchmode.log
```

- 进程结果：exit code `0`，耗时约 `13s`。
- 日志：`g4-unity-batchmode.log`，51,181 bytes。

## 结果

| 检查项 | 结果 |
|---|---|
| AssetDatabase refresh | 完成；日志含 `Asset Pipeline Refresh ... Total: 5.937 seconds` |
| UnityShaderCompiler | 已启动并连接 |
| `Shader error` | 0 |
| `Shader compile error` | 0 |
| compute shader error | 0 |
| `error CS####` | 0 |
| shader/compute 相关异常 | 0 |
| 最终退出 | `Exiting batchmode successfully now!` |

## 非阻断日志

日志中出现：

```text
Curl error 42: Callback aborted
CommandInvokationFailure: Unable to kill ADB server...
exit code: 1
...
UnityEditor.Android.ADB.KillServer
...
Exiting batchmode successfully now!
```

该 `exit code: 1` 是 Unity 退出阶段调用 Android SDK `adb kill-server` 失败产生的子进程错误，与 shader/compute shader 无关。外层 Unity batchmode 进程 exit code 仍为 `0`，且日志明确成功退出。

## 写回后一致性

Unity 导入完成后重新核对：

- 9/9 `_VFXG_TerrainSand_*.asset` 的 `source:` 仍与 `hlsl-candidates/` 中候选文件完全一致；
- 9/9 `.meta` 与原始 2 号导出工程逐字节一致；
- `Temp/UnityLockfile` 和 `Library/EditorInstance.json` 在退出后均不存在。

## 结论补充（2026-12-16 修正）

本分析只证明 batchmode 打开/退出正常且写回内容未被改写。后续 P5 Play 日志发现 `Compute shader ... was not imported correctly`，且目标 `VFXG_TerrainSand` kernel 也在其中。因此不能再表述为“G4 运行验证通过”。

当前结论：

- batchmode 项目导入：正常；
- 写回内容一致性：正常；
- Play 阶段 compute shader 导入/编译：**失败，待修**；
- G4 总体：**未通过**。
