# G2 Checklist：Unity Shader Blob / Metal MSL Extraction

- 结论：**通过**。9/9 目标 VFXG_TerrainSand compute shader 已从原始 IL2CPP 构建中提取内嵌 MSL。

| 检查项 | 状态 | 证据 |
|---|---|---|
| blob 定位 | 通过 | `kernel-mapping.json`：9/9 对象定位到 `sharedassets1.assets`，classID=72，fileID 已记录 |
| 平台确认 | 通过 | 源码为 Metal Shading Language；构建目标为 macOS ARM64 IL2CPP |
| MSL | 通过 | 9 个 `.metal` 文件，82677 bytes，全部带 SHA-256 |
| kernel 映射 | 通过 | `kernel-binding-table.md`：导出 `.asset` GUID ↔ P1 processor GUID ↔ raw object fileID ↔ kernel `computeMain` |
| 元数据保留 | 通过 | 每个对象保留 byteStart/byteSize、source offset、source length、prefix length |
| 绑定解析 | 通过 | 每个 kernel 的 `[[buffer/texture/sampler(...)]]` 已提取 |
| 证据归档 | 通过 | `shader-blobs/*.object.bin` 和 `shader-sources/*.metal` 已保存 |

## 重要观察

- 目标对象内部不是 `.metallib` / `0xF00DCAFE` 路径，而是**直接内嵌 MSL 文本**。
- 源码前有 `FE CA AD DE` 包装和长度头，长度值 = 21 字节头 + MSL 长度。
- 这说明当前 sample 的 P2 属于高置信度源码恢复，不需要先走 AIR 反编译。

## 未覆盖

- 尚未把 MSL 转成 Unity `.compute` 可接受的 HLSL，属于 P4。
- 尚未做变量绑定对齐，属于 P3。
- 尚未写回导出工程；写回只在 validation copy。

## 输出文件

- `kernel-mapping.json`
- `kernel-binding-table.md`
- `shader-sources/*.metal`
- `shader-blobs/*.object.bin`

