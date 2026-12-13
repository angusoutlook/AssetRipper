# 反编译产物：`readonly struct` 对象初始化器导致 CS0191

- 记录日期：2026-12-12
- 适用范围：AssetRipper 导出的 Unity 工程中，ILSpy 为 `readonly struct` 生成了对象初始化器
- 关联问题：[Mirror Weaver SyncVars 引发 CS0507](mirror-weaver-cs0507.md)
- 状态：已知反编译限制，不修改 AssetRipper 源码；在导出产物上手工处理

## 现象

修复 Mirror Weaver 的 CS0507 后，Unity 继续报：

```text
Assets/Scripts/Assembly-CSharp/Mirror/GeneratedNetworkCode.cs(859,5): error CS0191: A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer)
Assets/Scripts/Assembly-CSharp/Mirror/GeneratedNetworkCode.cs(860,5): error CS0191: A readonly field cannot be assigned to
```

错误指向 `DamageKey` 的两个字段赋值。

## 根因

`DamageKey` 定义为：

```csharp
public readonly struct DamageKey : IEquatable<DamageKey>
{
    public readonly string Id;
    public readonly EDamageElementalType ElementalType;

    public DamageKey(string id, EDamageElementalType elementalType)
    {
        Id = id;
        ElementalType = elementalType;
    }
}
```

ILSpy 把 IL 中的 `initobj` + `stfld` 序列反编译成 C# 对象初始化器：

```csharp
return new DamageKey
{
    Id = reader.ReadString(),
    ElementalType = _Read_EDamageElementalType(reader)
};
```

IL 允许在构造后直接写 `readonly` 字段，但 C# 只允许在构造函数、init-only setter 或字段初始化器中赋值，因此报 CS0191。这不是游戏源码本身的错误，而是反编译器生成了 C# 语法上非法的代码。

## 排查

先列出工程中的 `readonly struct`，再核对 Mirror 生成的 reader 是否对它们使用了对象初始化器：

```bash
grep -rn "readonly struct" Assets/Scripts --include='*.cs'
grep -rn "new <TypeName>" Assets/Scripts --include='*.cs'
```

Sephiria Demo demo2 中只有 `DamageKey` 一个 `readonly struct`，对象初始化器也只在 `GeneratedNetworkCode.cs` 的 `_Read_DamageKey` 中出现。

## 处理

如果目标类型已有与字段顺序一致的构造函数，直接把对象初始化器改成构造函数调用：

```csharp
public static DamageKey _Read_DamageKey(NetworkReader reader)
{
    return new DamageKey(reader.ReadString(), _Read_EDamageElementalType(reader));
}
```

如果没有合适的构造函数，给该 `readonly struct` 补一个，参数顺序与生成代码中的字段赋值顺序一致，并在构造函数体内赋值。不要简单地删除 `readonly` 关键字来绕过编译：那会改变类型的语义，且可能影响 `Dictionary` / `HashSet` 的相等性与哈希行为。

## 验证

```bash
grep -rn "new DamageKey" Assets/Scripts --include='*.cs'
grep -rn "error CS0191" <unity-editor-log>
```

生成代码中不再出现 `new DamageKey { ... }`，Unity 控制台中不再有 CS0191 即可。demo2 已按此方式修复，`_Read_DamageKey` 位于 `GeneratedNetworkCode.cs:855`；demo4 于 2026-12-13 同样修正，剩余对象初始化器模式数为 0。

## 注意

重新导出会重新生成同样的非法代码，需要再次应用本处理。两个问题（CS0507、CS0191）通常先后出现，建议按 [mirror-weaver-cs0507.md](mirror-weaver-cs0507.md) 的顺序处理。
