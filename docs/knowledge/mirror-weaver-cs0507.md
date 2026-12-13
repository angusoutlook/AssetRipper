# 导出工程 Safe Mode：Mirror Weaver SyncVars 引发 CS0507

- 记录日期：2026-12-12
- 适用范围：AssetRipper 导出的 Unity 工程中包含 Mirror `NetworkBehaviour` 子类时
- 状态：已知问题，不纳入 AssetRipper 源码修复；需要在导出产物上手工处理

## 现象

Unity 打开导出工程后立即进入 safe mode，Console 中刷出大量同型错误：

```text
Assets/Scripts/Assembly-CSharp/WieldingItem.cs(41,23): error CS0507: 'WieldingItem.SerializeSyncVars(NetworkWriter, bool)': cannot change access modifiers when overriding 'protected' inherited member 'NetworkBehaviour.SerializeSyncVars(NetworkWriter, bool)'
Assets/Scripts/Assembly-CSharp/WieldingItem.cs(56,23): error CS0507: 'WieldingItem.DeserializeSyncVars(NetworkReader, bool)': cannot change access modifiers when overriding 'protected' inherited member 'NetworkBehaviour.DeserializeSyncVars(NetworkReader, bool)'
```

Sephiria Demo 的导出结果是 132 条（66 个类 × 2 个方法）。错误只涉及这两个方法，与 Shader Decompilation、Asset Deduplication、Static Mesh Separation 无关。

## 根因证据

用 `ikdasm` 检查原游戏程序集和导出的 Mirror 运行时：

```text
# 原游戏 Assembly-CSharp.dll
.method public hidebysig virtual instance void
        SerializeSyncVars([Mirror]Mirror.NetworkWriter writer, bool forceAll) cil managed

# ExportedProject/Assets/Plugins/Mirror.dll
.method family hidebysig newslot virtual
        instance void SerializeSyncVars(class Mirror.NetworkWriter writer, bool initialState) cil managed
```

`family` 对应 C# 的 `protected`。Mirror Weaver 在编译之后把 `SerializeSyncVars` / `DeserializeSyncVars` 注入为 `public virtual`，IL 层允许这种可见性扩展；ILSpy 反编译后写成 C# 的 `public override`，而 C# 要求重写方法可见性与基类一致，于是报 `CS0507`。

## 决策

不在 AssetRipper 源码里加按方法名的文本替换：

- 该替换只覆盖 Mirror 的两个特定方法名，其他 weaver 或框架生成的同类 IL 仍然会漏；
- 逐个方法名维护替换规则不可持续，且存在误伤正常 `public override` 的风险；
- 导出脚本本身是可按目标工程二次修正的产物，手工处理更合适。

曾实现过 `ILSpyWholeProjectDecompiler.CreateFile` 缓冲并替换访问修饰符的方案，编译和当时 378 项测试均通过（历史快照，非当前总数），但已按上述理由撤销。

## 手工处理

在导出工程的 `Assets/Scripts` 目录（或整个工程的根目录）执行：

```bash
python3 - <<'PY'
import pathlib, re

root = pathlib.Path("Assets/Scripts")
pattern = re.compile(
    r"(?m)^(?P<indent>[ \t]*)public"
    r"(?P<rest>[ \t]+override[ \t]+void[ \t]+(?:Serialize|Deserialize)SyncVars[ \t]*\()"
)

changed = 0
for path in root.rglob("*.cs"):
    text = path.read_text(encoding="utf-8", errors="surrogateescape")
    fixed = pattern.sub(lambda m: m.group("indent") + "protected" + m.group("rest"), text)
    if fixed != text:
        path.write_text(fixed, encoding="utf-8", errors="surrogateescape")
        changed += 1

print(f"patched {changed} files")
PY
```

然后重新打开 Unity 让它重新编译。如果仍停留在 safe mode，删除工程目录下的 `Library/ScriptAssemblies` 后重开。

## 验证

```bash
grep -rn "public override void \(Serialize\|Deserialize\)SyncVars" \
  Assets/Scripts --include='*.cs'
```

无输出即表示处理干净。Sephiria Demo 的 `export-dummy` 与 `export-decompile-final` 已各修正 138 个脚本文件；`exports/sephiliria-demo4/ExportedProject` 于 2026-12-13 按同法修正 138 个脚本文件、276 个方法，剩余模式数为 0。

## 衍生问题：CS0191

修复 CS0507 后，demo2 又暴露出 `readonly struct` 对象初始化器导致的 CS0191。现象、根因和处理方式已单独记录于 [readonly-struct-object-initializer-cs0191.md](readonly-struct-object-initializer-cs0191.md)。

## 衍生 warning：CS0436 GeneratedNetworkCode

CS0436 的现象、根因、处理与验证已独立记录于 [cs0436-generated-network-code-conflict.md](cs0436-generated-network-code-conflict.md)，本文件不重复维护。

## 注意

每次从同一个游戏重新导出都会复现这些问题，需要重新应用上面的处理。不要把它们误判为 shader 反编译或资源导出错误。
