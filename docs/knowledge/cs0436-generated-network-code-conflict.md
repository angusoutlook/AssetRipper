# CS0436：GeneratedNetworkCode 类型冲突

- 记录日期：2026-12-13
- 适用：导出工程同时包含反编译的 `GeneratedNetworkCode.cs` 与含同名类型的第三方 DLL

## 现象

Unity Console 出现大量：

```text
warning CS0436: The type 'GeneratedNetworkCode' in Assets/Scripts/Assembly-CSharp/Mirror/GeneratedNetworkCode.cs
conflicts with the imported type 'GeneratedNetworkCode' in Mirror.Authenticators
```

## 根因

`Mirror.Authenticators.dll` 内含 `Mirror.GeneratedNetworkCode`，反编译脚本目录也生成了同名类型。编辑器按源码类型解析，第三方 DLL 内部仍使用自身程序集类型。

## 处理

当前不修改。该警告：

- 不是编译失败；
- 不影响游戏进入 Play；
- 重命名为源码类型或改第三方 DLL 风险更高。

## 验证

当前日志 `CS0436` 不影响流程，游戏能从 Intro 进入 Title 和新游戏。

## 注意

不要为消除 warning 盲目改类型名或重打第三方 DLL；这是当前项目可接受的非致命噪声。
