# Decompile 导出的 Shader 不能被 Unity 编译

- 记录日期：2026-12-12
- 适用模式：AssetRipper `ShaderExportMode.Decompile`
- 状态：已实现第一阶段“可编译 ShaderLab”；语义等价的反编译仍是未完成目标

## 现象

Unity 打开 Decompile 模式导出的工程后，Console 出现大量：

```text
Shader error in '': Parse error: syntax error, unexpected TVAL_ID, expecting TOK_SETTEXTURE or '}' at line 18
```

Sephiria Demo 一次导出有 74 条这类错误，数量与 `.shader` 文件数相近。脚本编译错误清零后，这类错误会单独暴露出来。

## 根因

`DecompiledShaderTextExporter` 对 DXBC 使用 USC 管线生成 `CGPROGRAM` / HLSL；但 Metal、Vulkan、OpenGL 等平台走的是 Unity **编译产物 dump 格式**：

```text
GpuProgramID 61308
Program "vp" {
    SubProgram "Metal " {
        #include <metal_stdlib>
        using namespace metal;
        ...
```

这些是 Unity 内部 shader 编译结果的转储语法，不是可编译的 ShaderLab 源码。Unity 的 ShaderLab 导入器在 `GpuProgramID`、`Program "vp"` 和 `#include <metal_stdlib>` 等位置都会解析失败。

## 决策与实现

完整把 Metal/SPIR-V listing 语义等价转换为 HLSL 需要跨语言编译器级别的工作，短期不可行。因此先实现“可编译 + 保留反编译信息”的第一阶段：

1. `SerializedExtensions.Export(ISerializedPassState, ...)` 把 `GpuProgramID` 写成注释。
2. `DecompiledShaderTextExporter.ExportGenericPrograms` 不再直接输出 `Program/SubProgram` dump：
   - 先把原本的 dump 内容写入临时 `ShaderWriter`；
   - 再逐行以 `//` 注释形式写入 `.shader` 文件，供人工查看；
   - 最后为每个 Pass 写一个最小可编译的 `CGPROGRAM` / HLSL fallback。

生成的可编译程序只做基础顶点变换并输出白色：

```hlsl
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata { float4 vertex : POSITION; };
struct v2f { float4 pos : SV_POSITION; };
v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); return o; }
fixed4 frag(v2f i) : SV_Target { return fixed4(1, 1, 1, 1); }
ENDCG
```

## 影响

- 工程可以被 Unity 编译和打开，不再因为 shader 语法错误进入异常状态。
- 原反编译 listing 保留在注释里，可用于分析平台程序体、keywords、资源绑定等。
- **渲染结果不等价于原游戏**：活动程序只是 fallback，颜色为白色。
- 这与 `DummyShaderTextExporter` 的区别是：Dummy 不保留反编译 listing；本模式保留 listing，但同样不保证视觉语义。

## 验证

- `dotnet build AssetRipper.slnx --no-restore`：成功。
- `dotnet test Source/AssetRipper.Tests/AssetRipper.Tests.csproj --no-build`：历史阶段 376/376 通过；当前测试总数见 `docs/plan/00-assetripper-improvement-plan.md`。
- `exports/sephiliria-demo2` 的 71 个 `.shader` 已应用等价文本修正：
  - 70 个文件插入 `CGPROGRAM` fallback；
  - 活跃的 `Program "..."` 与 `GpuProgramID` 残留均为 0。

## 后续发现的语法问题（demo3）

修正 dump 语法后，Unity 日志还剩 3 条错误，来自另外两类非法 ShaderLab 写法：

- `Fog { Mode 0 }`：`FogModeValue` 是枚举（0 = `Off`），但导出器直接写了整数。已改为写枚举名，例如 `Mode Off`。
- 空 `SubShader`：部分 shader 没有 `Pass`，Unity 报 `unexpected '}'`。导出器现在会为没有 Pass 的 SubShader 自动插入一个带 fallback HLSL 的 Pass。

demo3 已应用等价文本修正：71/71 个 `.shader` 含 `CGPROGRAM`，`Mode 0` 残留为 0；重新编译后这 3 条错误消失。

## URP local keyword

日志中还可能出现：

```text
Local keyword BLIT_DECODE_HDR doesn't exist in the shader.
```

这是 URP 后处理 blit 使用的 local keyword。fallback HLSL 未声明该 keyword，导致运行时启用它时找不到变体。修复方式是在 fallback program 中加入：

```hlsl
#pragma multi_compile_local _ BLIT_DECODE_HDR
```

导出器已默认输出该 pragma；demo3 的 71 个 shader 已同步插入。

## 后续

若要达到计划 §7.3 的完整验收标准，仍需要真正的平台程序到 HLSL 的语义转换，包括输入/输出语义、constant buffer、纹理采样、keywords 和 multi_compile 生成。这不是当前 fallback 能覆盖的范围。

## ShaderExportMode=Dummy 会让全部 shader 变成单 Pass（2026-12-15）

- 适用 Unity 版本：`6000.3.25f1`。
- 用源码版 GUI（`dotnet run AssetRipper.GUI.Free`）重导出时，如果没把 `ShaderExportMode` 从默认的 `Dummy` 改回 `Decompile`，所有 shader 都会被写成 `//DummyShaderTextExporter` + 单个白色 Pass。
- 后果：URP 按 Pass 索引调用的后处理会报 `RenderingCommandBuffer: shader Hidden/Universal Render Pipeline/Bloom: invalid pass index 1/2/3 in DrawProcedural`、`TemporalAA: invalid pass index 2`。这不是 shader 编译错误，而是 Pass 数量不匹配。
- 2026-12-15 曾因此把 `exports/universal3dsample/1` 的 117 个 shader 全覆盖成 dummy。修复方式：用正确设置（`ShaderExportMode=Decompile`、`ScriptContentLevel=Level2`、`BundledAssetsExportMode=DirectExport`、`EnableStaticMeshSeparation=True`、`EnableAssetDeduplication=True`）重导到临时目录，只把 `.shader` 内容拷回当前工程，**保留当前 `.meta`**——每次导出的资产 GUID 都会重新生成，不能连 `.meta` 一起覆盖，否则场景/材质引用会断。
- 验证：当前工程 117 个 shader 均不含 `DummyShaderTextExporter`；Bloom 7 个 Pass、TemporalAA 6 个 Pass，与包源码结构一致。
