# ComputeShader 导入失败：AssetRipper 导出资产没有 source

- 记录日期：2026-12-15
- 适用 Unity 版本：`6000.3.25f1`（URP 17.3.0 / VFX Graph 17.3.0）
- 适用：AssetRipper 导出 Unity 6.3 工程后，Console 出现 `Compute shader ... was not imported correctly`
- 关联：`docs/rule/R-00-source-fix-vs-export-product-patch.md`

## 现象

`universal3dsample` 导出工程打开后共 35 条 `Compute shader ... was not imported correctly`。检查 `Assets/ComputeShader/*.asset` 可见 `source:` 为空；Unity 没有 HLSL 可编译。

这不阻止工程打开，也不影响普通场景/材质，但依赖这些 compute shader 的 VFX/调试功能会失效。

## 分类

按名称逐项核对 `Library/PackageCache`：

- **可从包源码恢复：8 个**。对应 `.compute` 文件随 Unity 包一起分发：
  - VFX Graph 17.3.0：`UpdateStrips`、`Sort`、`VFXPrefixSum`、`VFXCopyBuffer`、`VFXFillIndirectArgs`、`GenSdfRayMap`
  - URP 17.3.0：`ProbeVolumeSamplingDebugPositionNormal`
  - Core 17.3.0：`VrsTexture`
- **无法从产物恢复：27 个**。全部是 VFX Graph 生成的 compute shader（`[VFXG_TerrainSand] ...`、`[VFXG_Insects] ...` 等）。导出工程里既没有对应 `.asset`，PackageCache 里也没有同名 `.compute`；它们是 VFX Graph 编译产物，源码只存在于原工程 VFX Graph 资源中。

## 产物级处理

对 8 个可恢复项，把 `Library/PackageCache` 中同名 `.compute` 的内容写入导出 `.asset` 的 `source:` 字段。格式必须用 Unity 接受的双引号转义字符串：`source: "#pragma kernel ...\n..."`，换行写成 `\n`、引号写成 `\"`、反斜杠写成 `\\`。

不要用 YAML 块标量 `source: |`：Unity 的 YAML 解析器不接受这种写法，会把 HLSL 里的 `: ` 当成映射语法，报 `Parser Failure ... Expect ':' between key and value within mapping`。2026-12-15 首次修补就踩过这个坑，已改为双引号字符串。保持原有 GUID、kernel 元数据和其他字段不变。

不要为 27 个 VFX Graph 项凭空生成或复制其他 shader 的源码：它们与原 VFX Graph 的 context/system 结构绑定，错误源码会引入更难排查的行为差异。

## 验证

- 8 个 `.asset` 的 `source:` 都是单行双引号字符串，JSON 反序列化后与 PackageCache 的 `.compute` 内容逐字一致；`sourceFile:` / `kernels:` 等字段仍在原位。
- 27 个 VFX Graph 项无资产文件，保持原状；这部分只能作为已知导出限制记录。
- 本轮只改导出产物，未改 AssetRipper 源码。若未来要从源码解决，按 R-00 另立规则：判断依据必须是资产类型与 inner compute shader 结构，且需有 fixture；不能把当前 8 个包名硬编码进通用逻辑。

## 注意

若用户需要恢复 VFX 粒子行为，正确路径是在**原 Unity 工程**中打开 VFX Graph 并重新编译/导出，或从原工程取得生成的 HLSL，再由用户决定如何注入当前导出工程。AI 不应伪造这些源码。
