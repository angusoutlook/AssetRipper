# Unity 6.3 VFX Graph Compute Shader 恢复计划

- 记录日期：2026-12-15
- 文档定位：**专项实施计划**。本文件只描述目标、技术路线、实施步骤和验收过程；具体发现与证据在实施过程中写入 `docs/knowledge/`，是否进入 AssetRipper 源码按 `docs/rule/R-00-source-fix-vs-export-product-patch.md` 判定。
- 当前状态：**P0–P3 已完成；P4 产物已生成但 G4 未通过；P5 已执行且 G5 未通过；通用 ComputeShader source 导出能力已实现并通过 build/test/重导验证，但在当前 sample 上不触发**。后续 Play 阶段发现目标 compute shader 仍报 `was not imported correctly`，且导出脚本大量方法体为空（Level2 IL2CPP 的预期 dummy 行为），导致 Game View 无法按原工程方式工作。不能宣称 shader 恢复或运行时等价。源码能力范围见 `docs/knowledge/unity63-sample-export-recovery-session.md`。
- 适用范围：Unity `6000.3.25f1`、macOS ARM64 IL2CPP、Metal 图形 API、Visual Effect Graph `17.3.0`、URP/Core `17.3.0`。
- 主要输入：
  - 原工程：`sample/universal3dsample/`
  - 原始构建：`sample/builds/universal3dsample-macos-arm64-il2cpp.app`
  - 已做基础产物修复的导出工程：`exports/universal3dsample/2/ExportedProject`
  - 包缓存：`sample/universal3dsample/Library/PackageCache/`
- 关联规则与知识：
  - `docs/rule/R-00-source-fix-vs-export-product-patch.md`
  - `docs/knowledge/compute-shader-source-missing.md`
  - `docs/knowledge/unity63-sample-export-recovery-session.md`

---

## 1. 目标

本计划目标是建立一条可验证的工程路线，针对 Unity 6.x VFX Graph 在打包后生成的 compute shader，尽可能恢复为可在导出 Unity 工程中编译并运行的实现，使目标 VFX 的**运行效果等价或足够接近原工程**。

目标不是：

1. 恢复原作者逐字写出的 `.vfx` 图、HLSL 源码或 shader 注释。
2. 把单个项目专属公式硬编码成 AssetRipper 通用规则。
3. 用“Unity 打开无报错”替代功能等价验收。
4. 绕过加密、DRM 或用户没有合法分析权限的构建产物。

### 1.1 核心判断

经过讨论和资料检索，本计划采用以下判断：

> 打包工程里确实存在 shader 算法、绑定信息以及足够驱动运行的 VFX 元数据。  
> 这些信息分散在 Unity serialized shader blob、VFX asset、场景/脚本运行时数据、Metal library/AIR 和 GPU capture 中。  
> 恢复工作应拆成“变量/绑定恢复”和“算法代码恢复”两条线，最后再做等价验证。

这与通用反编译研究一致：编译是有损过程，不能承诺恢复原始源码；但通过格式解析、IR lifting、符号恢复、差分测试，可以重建可运行且行为接近的实现。

### 1.2 样本使用纪律（不可退让）

`sample/universal3dsample` 及其导出结果只是**验证样本和 fixture 来源**，不是通用规则来源。任何实现都不得为了跑通该 sample 而制造特定解。

| 类别 | 允许 | 禁止 |
|---|---|---|
| 源码判断依据 | Unity 版本、VFX/URP 包版本、资产 schema、serialized property 名称、opcode 枚举身份、平台 blob 格式、Metal/AIR 语法、context 类型、buffer 角色、shader 语义类别 | 项目名、场景名、文件名、资产 GUID、sample 专属路径、sample 中观察到的具体数值常量 |
| 产物修补 | 在当前导出工程内按具体 VFX 写回源码、buffer 映射或参数；记录在 `docs/knowledge/` | 把这些具体值写进 exporter 的通用判断链 |
| fixture 数据 | 在 `docs/plan/fixtures/` 或 `AuxiliaryFiles/` 保存 GUID、截图、buffer dump、dump.cs、报告 | 让生产代码读取 fixture 表来决定行为 |
| 版本 profile | 把由 Unity/VFX 版本和包结构推导的 op/attribute/template 映射放进受版本门控的 profile | 把“本 sample 的 5 个 VFX”或 `_VFXG_TerrainSand_*` 写成白名单/黑名单 |
| 未验证情况 | 只输出诊断、分类报告或已知限制 | 用样本特例猜测并自动改写 |

以下写法视为违规：

```text
if assetName == "VFXG_TerrainSand" ...
if guid == "c96fa1bbbdb150846873425d3ec5c21c" ...
if path contains "universal3dsample" ...
把 sample 中某个 capacity、seed、分支条件或 buffer 顺序写死成通用规则
为让该 sample 通过而跳过其他项目的未知情况
```

如果某条规则只有当前 sample 支持，源码侧最多实现：

1. 可复现的诊断；
2. 分类报告；
3. fixture 测试；
4. 可重放说明。

不得直接改变导出行为。只有补充第二个独立 fixture，或构造覆盖同类 schema 的合成 fixture，并通过 G6 反过拟合检查，才能进入源码能力候选。

---

## 2. 概念模型

### 2.1 三层数据

| 层 | 内容 | 主要来源 | 工具 |
|---|---|---|---|
| CPU 资产层 | VFX asset、exposed properties、buffers、events、systems、prewarm、shader 引用 | `VisualEffectAsset.asset`、场景、prefab、脚本、IL2CPP metadata | AssetRipper、UABEA、Ghidra、Cpp2IL、Frida/LLDB |
| Shader 编译层 | Shader/ComputeShader serialized object、`compressedBlob`、Metal subprogram、MSL/AIR、kernel 名、cbuffer/binding | 原始 `.app` 内 Unity serialized files、`.metallib` | 自定义 Unity blob parser、MetalLibraryArchive、`llvm-dis`、`metal-objdump` |
| GPU 运行层 | 当前帧实际 pipeline state、dispatch、threadgroup、buffer/texture 绑定、shader 变量值 | Xcode GPU Frame Capture、Metal Debugger | Xcode、Metal Shader Debugger |

### 2.2 两条恢复线

```text
变量线：
exposed property
+ cbuffer / structured buffer
+ attribute nameId
+ buffer index / stride / capacity
+ dispatch geometry
+ runtime set values

算法线：
Unity shader subprogram blob
+ Metal MSL source 或 AIR/bitcode
+ VFX expression opcode
+ context 模板代码
+ MSL → HLSL 转换规则

合并：
变量绑定 + 算法代码 + 调度数据
→ Unity ComputeShader source
→ 导出工程内运行验证
```

---

## 3. 前置条件

| 类别 | 前置条件 | 不满足时的后果 |
|---|---|---|
| 合法权限 | 只分析用户有权处理的工程和构建产物 | 不继续 |
| 版本匹配 | Unity `6000.3.25f1`、VFX Graph `17.3.0`、URP/Core `17.3.0` | opcode、blob、buffer layout 可能解释错误 |
| 原始构建 | 保留 `universal3dsample-macos-arm64-il2cpp.app` | 无法拿到 Unity serialized shader blob |
| 包缓存 | 保留同版本 VFX/URP/Core PackageCache | 无法确认 operation 枚举、attribute 表和模板 |
| Ghidra + Cpp2IL/Il2CppDumper | 映射 IL2CPP 方法名、字段偏移、native 函数 | 难以定位 VFX 运行时表和 shader 加载路径 |
| Xcode / Metal 工具链 | GPU capture、`metal-objdump`、`llvm-dis`、Metal Debugger | 无法验证 dispatch、binding 和 AIR |
| Frida / LLDB | 运行时 property、函数名、buffer 值抓取 | 只能依赖静态推断，验收强度下降 |
| 可运行参照 | 原 Unity 工程或原 IL2CPP player 至少其一可运行 | 无法做最终视觉/行为差分 |
| Fixture 协议 | 固定场景、相机、时间、随机种子、截图时刻 | 粒子随机性会导致结论不可复现 |

### 3.1 当前 6.3 sample 的具体验证对象

本计划使用 `sample/universal3dsample` 作为**主要验证样本和垂直切片**，不是通用规则来源，也不是唯一允许的输入。下面的路径、GUID、资产名只用于 fixture wiring、证据对照和产物级修补，不得进入源码通用判断链。

已核实的可验证输入如下：

| 用途 | 路径 / 值 | 说明 |
|---|---|---|
| 原 Unity 工程 | `sample/universal3dsample/` | 用于打开 `.vfx`、Externalize generated shader、运行 Oasis 场景作为参照 |
| 原 VFX Graph 文件目录 | `sample/universal3dsample/Assets/Scenes/Oasis/VFX/VFXGraph/` | 原工程保留完整 `.vfx` 图，优先于二进制逆向 |
| 试点 VFX Graph | `sample/universal3dsample/Assets/Scenes/Oasis/VFX/VFXGraph/VFXG_TerrainSand.vfx` | 最小闭环试点 |
| 试点原始 GUID | `f0162a0d777570a40b3ad5122f90d97f` | 来自 `VFXG_TerrainSand.vfx.meta` |
| 原工程引用 prefab | `sample/universal3dsample/Assets/Scenes/Oasis/VFX/Prefabs/VFX_Oasis.prefab` | 已确认引用上述 5 个 VFX Graph |
| 原参照场景 | `sample/universal3dsample/Assets/Scenes/Oasis/OasisScene.unity` | 最终视觉/GPU capture 参照场景 |
| 原始 IL2CPP 构建 | `sample/builds/universal3dsample-macos-arm64-il2cpp.app` | 提供 Unity serialized shader blob、Metal subprogram |
| 导出工程 | `exports/universal3dsample/2/ExportedProject` | 修复目标，不复制 1 号产物 `.meta` |
| 导出 VFX asset 目录 | `exports/universal3dsample/2/ExportedProject/Assets/VisualEffectAsset/` | 包含 5 个 `VFXG_*.asset` |
| 试点导出 VFX asset | `exports/universal3dsample/2/ExportedProject/Assets/VisualEffectAsset/VFXG_TerrainSand.asset` | 编译后的运行时 VFX 元数据 |
| 试点导出 GUID | `c96fa1bbbdb150846873425d3ec5c21c` | 来自导出 `.asset.meta`，与原工程 GUID 不同属正常 |
| 导出引用场景 | `exports/universal3dsample/2/ExportedProject/Assets/Scenes/Oasis/OasisScene.unity` | 已确认引用 `VFXG_TerrainSand.asset` |
| 导出 compute shader 目录 | `exports/universal3dsample/2/ExportedProject/Assets/ComputeShader/` | 27 个 `_VFXG_*` compute shader 的 `source:` 当前为空 |
| 试点 compute 文件族 | `Assets/ComputeShader/_VFXG_TerrainSand_*.asset` | 优先选其中 1 个 kernel 做最小闭环 |

当前 `sample/universal3dsample/Library/ShaderCache/` 中未发现按 `VFXG_TerrainSand` 文件名命中的缓存，因此计划不依赖现有 ShaderCache。若用户在原工程中打开 `.vfx` 并触发编译或 externalization，再把生成的 `.vfxshader` / MSL 作为最高置信度参考加入证据链。

#### 3.1.1 证据优先级

对每个目标 VFX，按以下优先级选择算法来源：

1. 原工程 `.vfx` + Unity externalized generated shader / `Library/ShaderCache`；
2. 原 IL2CPP 构建中 Unity shader blob 内嵌的 Metal MSL；
3. `.metallib` / AIR bitcode 反汇编；
4. 导出 `VisualEffectAsset.asset` 的 opcode DAG 与模板重建；
5. 运行时 GPU capture 的行为对齐。

上述优先级只用于**当前导出产物的修补验证**。原工程 `.vfx`、generated shader 和 sample 专属值不得作为 AssetRipper 源码通用判断链的证据来源；源码化仍只允许使用版本、schema、枚举身份和平台格式。

#### 3.1.2 试点顺序

1. `VFXG_TerrainSand`：主试点，先跑通 P0–P5。
2. `VFXG_Dune_Sand`：同场景同类 sand 效果，验证模板可复用性。
3. `VFXG_Falling_Sand_Rocks`：更复杂的 spawn/update/output 组合。
4. `VFXG_LocalizedSand`：验证 localized / fog 类变化。
5. `VFXG_Insects`：验证非 sand 类 system/operator，作为泛化分界点。

---

## 4. 技术路线与网上资料对应关系

| 本计划步骤 | 资料依据 | 结论 |
|---|---|---|
| 解析 Unity shader blob，优先提取 Metal MSL | Unity shader compilation 文档说明 build 时编译各平台 variant；Metal 逆向资料记录 `0xF00DCAFE` 容器内常含 MSL source | 路线成立，MSL 是最高价值中间产物 |
| VFX metadata 单独解析 | Unity `VisualEffectAsset` 文档说明 asset 含 graph elements、exposed properties、compiled shaders、operator bytecode | `m_Expressions` / `m_Buffers` / `m_Events` 是合法恢复对象 |
| 不把 GPU shader 交给 Ghidra | Apple Metal 文档说明 `.metallib` 存 Metal IR/AIR；Ghidra 面向 CPU ISA | Ghidra 用于 CPU 侧，不用于 shader bitcode |
| 用 Frida/LLDB 补运行时值 | Ghidra Debugger 支持 macOS/ARM64 LLDB；Frida 可 hook 运行时函数 | 可作为静态数据之外的辅助证据 |
| 用 GPU capture 验收 | Apple Metal Debugger 可查看 pipeline、资源绑定和 compute dispatch | 运行层必须用 GPU 工具验证 |
| 不承诺原始源码还原 | 反编译综述和 Java 反编译实证均说明编译有损；GPU 翻译论文说明语义规则必须显式保留 | 目标应是等价效果，而非原文 |
| 语义等价需要验证 | Volta/Racer 等 GPU kernel 等价检查研究说明差分/符号验证可行但受限 | 本计划采用差分测试 + capture 对齐，不先承诺形式化等价 |

参考资料见第 11 节。

---

## 5. R-00 归属边界

| 工作项 | 归属 | 理由 |
|---|---|---|
| VFX 元数据报告、shader blob 分类报告、缺失 source 报告 | 可评估为源码通用诊断能力 | 判断依据是资产结构、Unity 版本、平台 blob，不含项目名/GUID |
| 按版本解析 `VFXExpressionOperation` / attribute 表 | 可作为源码 profile 能力候选 | 由 Unity/VFX 版本和程序集结构决定，但必须有 fixture 和测试 |
| MSL → HLSL 通用规则表 | 可作为源码能力候选 | 规则来自语言/平台语义，不来自项目专属值；需跨 fixture 验证 |
| 某个 VFX 的具体 HLSL 源码回填 | 产物级修补 | 依赖具体 VFX 的 buffer、property、opcode DAG 和效果验证 |
| 具体 buffer/property 名称到游戏语义的映射 | 产物级修补 | 含项目专属语义，不能写入通用规则 |
| 为当前导出工程写回 `ComputeShader.asset.source` | 产物级修补 | 当前工程功能恢复，不自动等于 exporter 完成 |
| 把截图、函数名、buffer diff 固化为测试夹具 | 源码化前置条件 | 没有 fixture 就不能宣称通用修复 |

### 5.1 反过拟合检查清单

任何声称“源码通用修复”的 diff 必须同时满足：

1. 判断链中不存在项目名、场景名、资产名、GUID、sample 专属路径。
2. 不存在只为当前 5 个 VFX 服务的白名单、黑名单或特殊分支。
3. 不存在从当前 sample 直接抄来的 capacity、seed、buffer 顺序、opcode 数值或文件偏移作为通用常量。
4. op/attribute/template 映射有明确来源：Unity/VFX 版本、包 schema、枚举身份或平台格式。
5. 未验证 Unity 版本、VFX 版本、平台和管线时默认关闭，只输出报告。
6. 关闭开关后，已有 baseline 导出结果不变。
7. 至少有一个独立 fixture 或覆盖同类 schema 的合成 fixture；只有当前 sample 时不得源码化行为。
8. 源码审查时能用 grep 确认没有 `universal3dsample`、`VFXG_TerrainSand` 及本计划记录的样本 GUID。
9. 数据文件如果包含 sample 专属值，只能位于 fixture / test / knowledge 目录，生产代码不得读取其作为判断依据。

任一项不满足时，该实现只能标注为“当前导出产物修补”或“诊断/报告能力”。

---

## 6. 实施阶段

### P0：建立基线与 Fixture 协议

#### 步骤

1. 冻结输入：
   - 记录原始 `.app`、导出工程、原 Unity 工程、PackageCache 的路径和哈希。
2. 建立验证副本：
   - 以 `exports/universal3dsample/2/ExportedProject` 为只读修复基线；
   - 写回前复制到独立验证副本，避免污染已完成基础修复的 2 号工程；
   - 禁止从 1 号导出复制 `.meta`，1 号工程当前也不作为依据。
3. 选择纵向切片：
   - 原图：`sample/universal3dsample/Assets/Scenes/Oasis/VFX/VFXGraph/VFXG_TerrainSand.vfx`；
   - 导出运行时资产：`exports/universal3dsample/2/ExportedProject/Assets/VisualEffectAsset/VFXG_TerrainSand.asset`；
   - 导出 compute shader：`exports/universal3dsample/2/ExportedProject/Assets/ComputeShader/_VFXG_TerrainSand_*.asset`；
   - 验证场景：`Assets/Scenes/Oasis/OasisScene.unity`；
   - 先选其中 1 个 system / 1 个 context / 1 个 compute kernel 作为最小闭环。
4. 定义参照：
   - 优先用原 Unity 工程的 `sample/universal3dsample/Assets/Scenes/Oasis/OasisScene.unity` 在 Editor 中播放 `VFX_Oasis` prefab；
   - 若原工程不可运行，则使用 `sample/builds/universal3dsample-macos-arm64-il2cpp.app` 的视频/截图/GPU capture；
   - 两套参照都记录时，以原 Unity 工程生成源码/图结构为语义参照，以 IL2CPP player 为最终平台行为参照。
5. 定义固定验证条件：
   - 场景、相机、时间、随机种子、触发事件、prewarm 状态。
6. 建立输出目录规范：
   - 建议在各 export 的 `AuxiliaryFiles/vfx-recovery/` 下保存报告、dump 和截图，不覆盖原始资产。
7. 明确验收阈值：
   - 截图相似度阈值；
   - buffer 数值容差；
   - dispatch/threadgroup 是否要求完全一致；
   - 哪些差异允许作为已知噪声。

#### 验收门 G0

| 检查项 | 通过标准 |
|---|---|
| 输入哈希 | 所有输入文件路径和 SHA-256 已记录 |
| 试点目标 | 已选定一个 VFX、一个 context、一个 kernel |
| 参照协议 | 原工程或原 player 可用，固定时间和场景已记录 |
| 阈值 | 视觉、buffer、dispatch 三类阈值已固化 |
| 备份策略 | 写回导出工程前有可回滚副本 |

---

### P1：VFX 元数据解码器

#### 步骤

1. 先解析原工程 `.vfx` 图：
   - `sample/universal3dsample/Assets/Scenes/Oasis/VFX/VFXGraph/VFXG_TerrainSand.vfx`；
   - 提取 system、context、block、operator、custom HLSL、exposed property；
   - 若用户能在 Unity 中打开原工程，优先 Externalize generated shader 或记录 Inspector Shaders 列表。
2. 解析导出 `VisualEffectAsset.asset`：
   - `exports/universal3dsample/2/ExportedProject/Assets/VisualEffectAsset/VFXG_TerrainSand.asset`；
   - `m_Infos`
   - `m_ExposedExpressions`
   - `m_Buffers`
   - `m_Events`
   - `m_Systems`
   - `m_PreWarmStepCount`
   - `m_PreWarmDeltaTime`
   - `m_InitialEventName`
3. 解析导出资产中的 `m_Expressions`：
   - `op`
   - `valueIndex`
   - `data[0..3]`
4. 从同版本 VFX 包和 IL2CPP 元数据分析：
   - `VFXExpressionOperation` 数值映射；
   - `VFXAttribute` / `nameId` 映射；
   - custom attribute descriptor；
   - `sample/universal3dsample/Library/PackageCache/com.unity.visualeffectgraph@a963c7d0e87b/` 中的 expression 类与 template。
5. 交叉核对原图与导出元数据：
   - 原图 system/context/block 应与导出 `m_Systems` / `m_Expressions` 对应；
   - 原工程 `.vfx.meta` GUID `f0162a0d777570a40b3ad5122f90d97f` 与导出 asset GUID `c96fa1bbbdb150846873425d3ec5c21c` 不作为同一身份，只作为“同一逻辑资产的两个导出世代”处理；
   - 禁止把原工程 GUID 写回导出工程。
6. 重建 expression DAG：
   - 节点 = expression index；
   - 边 = valueIndex/data 引用；
   - 输出 = context / system / buffer。
7. 输出人和程序都可读的报告：
   - `vfx-metadata-report.json`
   - `vfx-expression-dag.dot`
   - `vfx-buffer-table.md`

#### 验收门 G1

| 检查项 | 通过标准 |
|---|---|
| 原图解析 | `VFXG_TerrainSand.vfx` 的 system、context、block、operator、custom HLSL、exposed property 已输出报告 |
| 字段覆盖 | `m_Infos`、`m_Buffers`、`m_Events`、`m_Systems` 全部解析 |
| opcode | 试点 VFX 的 opcode 有名称映射，未知 opcode 单独列出 |
| buffer | capacity、debugName、stride/字段能从 metadata 或 blob 确定 |
| system/event | OnPlay、playSystems、stopSystems 与 systems 对得上 |
| 交叉对账 | 原图 system/context/block 与导出 `m_Systems` / `m_Expressions` 对得上；GUID 不作为身份匹配依据 |
| DAG | 可输出 expression 依赖图，无循环或循环被明确标记 |
| 证据 | 原始 YAML 片段与解析结果可逐项对账 |

---

### P2：Unity Shader Blob 与 Metal Shader 提取

#### 步骤

1. 并行收集两类算法来源：
   - 原始 `.app` 的 Unity serialized files：`Shader`、`ComputeShader`、`VisualEffectAsset`；
   - 原工程中 `VFXG_TerrainSand.vfx` 的 generated shader：若用户在 Unity 中 Externalize 或触发编译，则收集 `.vfxshader` / generated HLSL / MSL；当前仓库 `Library/ShaderCache` 未发现按名命中的缓存，不作为硬前置条件。
2. 解析 Unity shader object：
   - `m_ParsedForm`
   - `compressedBlob`
   - `m_SubPrograms`
   - platform blob。
3. 解压并识别平台 blob：
   - 优先查找 Metal subprogram；
   - 识别 `0xF00DCAFE` 容器；
   - 提取 MSL source、keywords、cbuffer、binding、sourceMap。
4. 若没有内嵌 MSL：
   - 查找 `.metallib`；
   - 用 MetalLibraryArchive / `llvm-dis` / `metal-objdump` 得到 AIR 或反汇编；
   - 标记为“低置信度算法来源”。
5. 建立 kernel 映射表：
   - VFX asset 中的 system/context；
   - 导出工程中的 `Assets/ComputeShader/_VFXG_*.asset`；
   - 原始 shader blob 中的 kernel/subprogram。

#### 验收门 G2

| 检查项 | 通过标准 |
|---|---|
| blob 定位 | 试点 kernel 能在原始构建中定位到唯一 shader/compute object |
| 平台确认 | 确认为 Metal subprogram，而非 DXBC/SPIR-V |
| MSL/AIR | 至少得到 MSL source 或 AIR/bitcode dump |
| kernel 映射 | VFX context ↔ ComputeShader asset ↔ raw subprogram 一一对应 |
| 元数据保留 | keywords、cbuffer、binding、sourceMap 已保存 |
| 证据 | 原始 blob、提取源码、哈希和解析日志已归档 |

---

### P3：变量与绑定对齐

#### 步骤

1. 从 MSL/AIR 中解析：
   - kernel 函数名；
   - buffer argument index；
   - cbuffer 字段；
   - threadgroup / grid 相关语义；
   - texture/sampler 绑定。
2. 从 VFX metadata 中解析：
   - buffer name；
   - capacity；
   - attribute；
   - exposed property。
3. 从当前 sample 的 scene/prefab/script 中解析：
   - 原工程：`sample/universal3dsample/Assets/Scenes/Oasis/VFX/Prefabs/VFX_Oasis.prefab` 与 `sample/universal3dsample/Assets/Scenes/Oasis/OasisScene.unity`；
   - 导出工程：`exports/universal3dsample/2/ExportedProject/Assets/Scenes/Oasis/OasisScene.unity`；
   - property 默认值；
   - 运行时赋值；
   - event 触发。
4. 用 Frida / LLDB 或 Xcode capture 补运行时值：
   - `MTLLibrary.functionNames`
   - `makeFunction(name:)`
   - `dispatchThreadgroups`
   - 绑定 buffer 的 size/stride/内容。
5. 输出对齐表：
   - `property → cbuffer field`
   - `VFX buffer → Metal buffer slot`
   - `attribute nameId → struct field`
   - `context → kernel/function`

#### 验收门 G3

| 检查项 | 通过标准 |
|---|---|
| 变量覆盖 | 试点 kernel 的所有 buffer/cbuffer 参数都有来源说明 |
| property | 默认值和运行时覆盖值区分清楚 |
| buffer slot | VFX buffer 与 Metal buffer index 对齐 |
| dispatch | threadgroup/grid 参数从 capture 或 runtime hook 得到 |
| 未知项 | 未知字段数量为零，或明确列为阻塞 |
| 证据 | 对齐表、capture 片段、hook 日志已归档 |

---

### P4：MSL/AIR 到 HLSL 转换与写回

#### 步骤

1. 建立 MSL → HLSL 规则表，至少覆盖：
   - `thread_position_in_grid` → `SV_DispatchThreadID`
   - `threadgroup_position_in_grid` → `SV_GroupID`
   - `thread_position_in_threadgroup` → `SV_GroupThreadID`
   - `threadgroup_barrier` → `GroupMemoryBarrierWithGroupSync`
   - `fma`、`fract`、`rint`、`select`、`as_type` 等 intrinsic
   - texture sample/read 方法
   - vector constructor 差异
2. 生成 HLSL kernel：
   - 保留 `#pragma kernel`
   - 保持 buffer/struct 对齐
   - 不引入项目专属命名到通用规则
3. 写回当前导出工程：
   - 只写 `ComputeShader.asset` 的 `source:` 字段；
   - 使用双引号转义字符串；
   - 保留当前 `.meta`、GUID、kernel 元数据；
   - 不跨导出复制 `.meta`。
4. Unity 重新导入并检查 shader import 结果。

#### 验收门 G4

| 检查项 | 通过标准 |
|---|---|
| Shader 导入 | Unity Console 无该 shader 的 import/compile error |
| Kernel | 原 kernel 名仍存在，数量不减少 |
| 参数 | cbuffer/structured buffer 名字与 G3 对齐表一致 |
| 写回范围 | 只改 `source:`，未改 `.meta` GUID |
| 可回滚 | 写回前有文件级备份 |
| 置信度 | MSL 来源标为高；AIR/反汇编来源标为中或低 |

---

### P5：运行时等价验证

#### 步骤

1. 分别运行参照与导出工程：
   - 参照 A：原 Unity 工程 `sample/universal3dsample/`，场景 `sample/universal3dsample/Assets/Scenes/Oasis/OasisScene.unity`，观察 `VFX_Oasis` prefab 中的 `VFXG_TerrainSand`；
   - 参照 B：原 IL2CPP player `sample/builds/universal3dsample-macos-arm64-il2cpp.app`；
   - 目标：P0 建立的导出工程验证副本，场景 `<validation-copy>/Assets/Scenes/Oasis/OasisScene.unity`；不得直接在原始 2 号工程上进行 P4 写回验收。
2. 使用 G0 固定协议：
   - 同一场景：Oasis；
   - 同一相机与视角；
   - 同一时间点；
   - 同一触发事件，例如 `OnPlay`；
   - 相同或可控随机种子。
3. 采集证据：
   - 截图；
   - 粒子数量、生命周期、位置/速度范围；
   - compute buffer dump；
   - Xcode GPU Frame Capture；
   - compute function name、threadgroup、binding。
4. 差分分析：
   - 函数/threadgroup/binding 对齐；
   - buffer 数值按 G0 容差比较；
   - 截图按 G0 阈值比较；
   - 人工确认视觉结构是否一致。
5. 若不一致：
   - 回到 P3 检查变量对齐；
   - 回到 P4 检查 intrinsic/精度/线程索引；
   - 不直接改游戏画面对象掩盖问题。

#### 验收门 G5

| 检查项 | 通过标准 |
|---|---|
| Shader error | 目标工程无相关 shader error |
| Dispatch | 同一帧的 compute function 和 threadgroup 与参照一致，或差异有解释 |
| Binding | buffer/texture slot 与参照一致 |
| Buffer diff | 在 G0 容差内 |
| 视觉 diff | 在 G0 阈值内，且人工确认无结构性错误 |
| 稳定性 | 同条件连续运行多次结果一致 |
| 证据 | 截图、buffer dump、`.gputrace`、日志已归档 |

---

### P6：泛化、分类与 R-00 决策

#### 步骤

1. 将 P1–P5 流水线应用到其余 VFXG compute shader。
2. 按结果分类：

| 分类 | 含义 | 处理 |
|---|---|---|
| A：高置信度源码恢复且验证通过 | 原工程 generated shader 或 Metal MSL 来源明确，运行效果通过 G5 | 可作为当前产物修补保留 |
| B：中置信度重建且验证通过 | AIR 反编译、opcode DAG 或模板重建后差分验证通过 | 当前产物修补，记录风险 |
| C：算法恢复但效果不通过 | 缺少变量/调度/精度信息 | 保留为已知限制，不伪造源码 |
| D：无法定位 blob 或 function | 原始资源缺失或格式未知 | 报告阻塞，等待新输入或工具 |

3. 更新 `docs/knowledge/`：
   - 记录新格式、新 opcode、新工具链发现；
   - 不把项目专属 buffer/property 提升为通用规则。
4. 按 R-00 判断源码化：
   - 只有不依赖项目名/GUID/具体效果值，且有 fixture 的能力进入源码；
   - 否则保留产物级修补说明。
5. 若进入源码：
   - 增加版本门控；
   - 增加 fixture；
   - 增加报告；
   - 补单元测试。

#### 验收门 G6

| 检查项 | 通过标准 |
|---|---|
| 27 个 VFXG 项 | 每项都有 A/B/C/D 分类 |
| 报告 | 每项有来源、置信度、验证结果、未解决项 |
| R-00 | 每个修复明确标为源码能力或产物级修补 |
| fixture | 所有宣称源码化的能力都有独立 fixture 或合成 fixture 和测试 |
| 反硬编码扫描 | 源码 diff 中无项目名、场景名、资产名、样本 GUID、sample 专属路径 |
| 反特殊分支 | 无只为当前 5 个 VFX 服务的白名单、黑名单、文件名分支或数值特例 |
| 数据来源审查 | opcode/attribute/template 映射来自版本化 schema、包源码或枚举身份，不来自当前 sample 的观测值 |
| 默认关闭 | 未验证版本、管线和平台时功能默认关闭，只输出报告 |
| baseline | 关闭开关后原有导出结果不变 |
| 文档 | knowledge 与 plan 状态已更新 |

---

## 7. 总体验收流程

```text
G0 基线通过
→ G1 VFX 元数据解码通过
→ G2 Metal shader blob 提取通过
→ G3 变量与绑定对齐通过
→ G4 HLSL 写回与 Unity 编译通过
→ G5 运行时等价通过
→ G6 泛化与 R-00 归档通过
```

只有 G5 通过，才能说某个 VFX “恢复成功”。  
只有 G6 通过，才能说某类能力“可以源码化”。

### 7.1 完成定义

本计划完成需同时满足：

1. 至少 1 个 VFX context/kernel 通过 G0–G5 全链路。
2. 27 个 VFXG compute shader 全部完成 A/B/C/D 分类。
3. 每个 A/B 项都有证据链。
4. 每个 C/D 项都说明阻塞原因。
5. 所有可泛化能力经过 R-00 判定和 5.1 反过拟合检查。
6. 文档状态更新，不把产物级修补写成源码完成。
7. 不把“可编译”写成“语义等价”。
8. sample 仅作为验证与证据来源；没有因 sample 而产生特殊代码路径。
9. 仅为当前导出工程写入的 HLSL、buffer 映射和参数值全部标记并归档为产物级修补。

---

## 8. 风险与应对

| 风险 | 影响 | 应对 |
|---|---|---|
| Unity blob 不含 MSL，只含 AIR/binary | 算法恢复质量下降 | 降级为 AIR 分析 + capture 验证，标低置信度 |
| opcode 表版本不匹配 | expression DAG 错误 | 强制版本 profile，不跨版本套表 |
| property 运行时由脚本覆盖 | 变量值错误 | Frida/LLDB 或 GPU capture 抓真实值 |
| 粒子随机性导致截图不稳定 | 视觉 diff 不可复现 | 固定 seed/时间/事件，先用 buffer diff |
| GPU 语义差异 | 编译成功但效果不同 | MSL→HLSL 规则表 + 差分测试 |
| Ghidra 权限受限 | 无法动态调试 | 静态分析为主，必要时用户侧授权调试 |
| 符号被 strip | 定位困难 | Cpp2IL/Il2CppDumper + 字符串/引用定位 |
| 效果依赖 output shader | compute 对了画面仍错 | 同时检查 output Shader/material/render state |
| 论文级等价验证成本高 | 无法形式化证明 | 采用工程差分验收，明确不承诺形式化等价 |

---

## 9. 工具清单

| 工具 | 用途 | 必需程度 |
|---|---|---|
| Ghidra | 逆向 `GameAssembly.dylib`、定位 native 函数和结构 | 高 |
| Cpp2IL / Il2CppDumper | 恢复 IL2CPP 方法名、字段、RVA | 高 |
| Xcode GPU Frame Capture | 抓 Metal pipeline、dispatch、buffer binding | 高 |
| Metal Debugger | 查看 shader function 和运行状态 | 高 |
| `xcrun metal-objdump` / `llvm-dis` | 分析 AIR/bitcode | 中高 |
| MetalLibraryArchive | 解析 `.metallib` 函数列表和 bitcode | 中高 |
| Frida / LLDB | 运行时 hook 和内存验证 | 中高 |
| AssetStudio / UABEA / 自定义 parser | 提取 Unity serialized shader blob | 高 |
| Python / C# | 编写解析器和报告生成器 | 高 |
| Unity `6000.3.25f1` | 最终导入、编译、运行验证 | 必须 |

---

## 10. 预期产物

所有验证产物建议放在：

```text
exports/universal3dsample/2/AuxiliaryFiles/vfx-recovery/
```

Fixture 与跨导出可复用证据建议放在：

```text
docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/
```

| 产物 | 路径建议 | 阶段 |
|---|---|---|
| 输入哈希清单 | `AuxiliaryFiles/vfx-recovery/input-hashes.txt` | P0 |
| 原 `.vfx` 解析报告 | `AuxiliaryFiles/vfx-recovery/vfx-graph-report.json` | P1 |
| 原工程 generated shader / externalized source | `AuxiliaryFiles/vfx-recovery/generated-sources/` | P1/P2 |
| VFX 元数据报告 | `AuxiliaryFiles/vfx-recovery/vfx-metadata-report.json` | P1 |
| Expression DAG | `AuxiliaryFiles/vfx-recovery/vfx-expression-dag.dot` | P1 |
| Buffer / property 对齐表 | `AuxiliaryFiles/vfx-recovery/vfx-binding-table.md` | P3 |
| 原始 shader blob dump | `AuxiliaryFiles/vfx-recovery/shader-blobs/` | P2 |
| 提取的 MSL/AIR | `AuxiliaryFiles/vfx-recovery/shader-sources/` | P2 |
| MSL→HLSL 规则表 | `AuxiliaryFiles/vfx-recovery/msl-to-hlsl-rules.md` | P4 |
| 写回差异报告 | `AuxiliaryFiles/vfx-recovery/source-writeback-diff.txt` | P4 |
| 截图与 buffer dump | `AuxiliaryFiles/vfx-recovery/validation/` | P5 |
| GPU capture | `AuxiliaryFiles/vfx-recovery/captures/*.gputrace` | P5 |
| 27 项分类报告 | `AuxiliaryFiles/vfx-recovery/vfxg-classification.md` | P6 |
| knowledge 更新 | `docs/knowledge/` | P6 |

---

## 11. 参考资料

| 资料 | 用途 |
|---|---|
| Unity Shader compilation 文档：<https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-compilation> | 说明 build 时编译 variant，以及 DXBC/SPIR-V/Metal 平台产物 |
| Unity VisualEffectAsset 文档：<https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/vfxgraph/class-visual-effect-asset> | 说明 VFX asset 含 graph elements、exposed properties、compiled shaders、operator bytecode |
| VFX generated shader 讨论：<https://forum.unity.com/threads/where-does-generated-shader-for-vfx-graph-live.1324449/> | 说明生成 shader 位于 Library/ShaderCache，可通过 externalization 导出 |
| VFXGraphCompiledData.cs：<https://github.com/Unity-Technologies/FPSSample/blob/master/Packages/com.unity.visualeffectgraph/Editor/Compiler/VFXGraphCompiledData.cs> | 说明编辑器侧生成源码写入 `resource.shaderSources` |
| Unity Metal shader 格式整理：`Castlevania-Grimoire-of-Souls-Recomp/docs/SHADERS.md` | 说明 Unity macOS Metal subprogram、`0xF00DCAFE`、MSL source、binding/cbuffer |
| Apple Metal libraries：<https://developer.apple.com/documentation/metal/metal-libraries> | 说明 `.metal` → Metal IR/AIR → GPU binary |
| Apple Inspecting shaders：<https://developer.apple.com/documentation/xcode/inspecting-shaders> | 说明 Xcode Shader Editor 显示源码需要 embedded source 或符号文件 |
| Apple Embedded shader sources：<https://developer.apple.com/documentation/xcode/building-your-project-with-embedded-shader-sources> | 说明生产构建通常不嵌入源码 |
| Metallib file format：<https://github.com/gfx-rs/naga/wiki/Metallib-file-format> | 说明 `.metallib` 结构和 AIR bitcode |
| MetalLibraryArchive：<https://github.com/YuAo/MetalLibraryArchive> | 解析 `.metallib`、函数列表、bitcode、可能的 source |
| Binary Decompilation 综述：<https://arxiv.org/html/2608.24955> | 说明反编译是有损恢复，典型流水线与正确性验证方式 |
| SoK: AI-Augmented Binary Reversing：<https://arxiv.org/pdf/2606.17398> | 说明编译丢失高层语义，完美自动恢复一般不可行 |
| Java Decompilers 实证：<https://arxiv.org/abs/1908.06895> | 说明即使成熟语言反编译也不能保证 100% 语法正确和语义等价 |
| CrossTL：<https://arxiv.org/abs/2508.21256v2> | 说明 GPU 语言语义规则、launch geometry、buffer encoding 对等价性至关重要 |
| CuLifter：<https://arxiv.org/abs/2604.27486> | 说明 GPU binary lifting 可行，但类型恢复和控制流恢复是核心难点 |
| Volta / Racer GPU equivalence checking：<https://arxiv.org/html/2511.12638v1>、<https://arxiv.org/abs/2610.28429> | 说明 GPU kernel 等价验证可行但受模型限制 |
| Ghidra Debugger 文档：<https://ghidradocs.com/12.1_PUBLIC/help/Debugger/help/topics/Debugger/GettingStarted.html> | 说明 Ghidra Debugger 支持 macOS/ARM64 用户态调试 |
| Ghidra LLDB Launcher：<https://ghidradocs.com/12.1_PUBLIC/help/Debugger-agent-lldb/help/topics/lldb/lldb.html> | 说明 Ghidra 通过 LLDB 调试 macOS 目标 |

---

## 12. 当前下一步

当前完成状态：

```text
P0 静态基线完成，G0 条件通过：docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g0-checklist.md
P1 静态解码完成，G1 通过：docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g1-checklist.md
P2 静态提取完成，G2 通过：docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g2-checklist.md
P3 静态绑定对齐完成，G3 静态部分通过：docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g3-checklist.md
P4 HLSL 候选生成与验证副本写回完成；Unity batchmode 静态导入正常，但 Play 阶段 compute shader 导入失败，G4 未通过：docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g4-checklist.md
P5 运行时采集已执行，G5 未通过：docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/g5-checklist.md
```

P2 关键结果：9/9 个 `VFXG_TerrainSand` compute shader 在原 IL2CPP 构建的 `sharedassets1.assets` 中找到，源码以 MSL 文本直接嵌入对象，不经过 AIR 反编译。

P4 关键结果：9/9 个 MSL 已转为 HLSL 候选并写入 `exports/universal3dsample/2-vfx-validation/ExportedProject` 的 `ComputeShader.asset.source`；`.meta` 与 2 号基线逐字节一致，写回前文件已备份到 fixture。Unity batchmode 导入正常退出，日志无 shader/compute/C# 编译错误，详见 `g4-batchmode-analysis.md`。

P5 结果与当前阻塞：

1. 用户已确认交互式 Unity Game View 也全黑，不是 batchmode 采集限制。
2. 验证副本与未写回基线截图逐字节一致；黑屏不是 P4 写回 VFX HLSL 造成的。
3. P5 Play 日志中 compute shader import failure 存在：未写回基线 3,266 条、写回副本 8,874 条、原工程 0 条。
4. 导出脚本大量方法体为空（61 个文件中 53 个含空方法，约 239/275 方法为空），`SceneTransitionManager` 的 culling/scene/light/RenderSettings 逻辑全部丢失。
5. 这些是导出工程的通用性问题，不能通过 sample 专属硬编码或复制原工程脚本掩盖；VFX property 一致也不能代替运行时等价。

当前通用能力边界：

1. 已新增 ComputeShader source exporter：资产自带可编译 HLSL 时输出 `.compute`；当前 sample 的原始 build 没有源码，故不触发。
2. 产物级验证已证明：把 9 个目标 ComputeShader 改为 `.compute + ComputeShaderImporter.meta` 后，目标 `VFXG_TerrainSand` 的 `was not imported correctly` 从 24 降到 0。但整体工程仍有其他 ComputeShader import failure，且截图仍全黑。详见 `compute-format-validation.md`。
3. IL2CPP 空方法体是 `ScriptContentLevel.Level2` 的预期行为。headless 后端实测允许写入 Level3，但当前源码默认没有恢复层；接入 free Cpp2IL 包自带 recovery output/layers 后，本 sample 仍未恢复出可用方法体。付费 Premium 不是已被证明的必要条件；真正需要的是对该 Unity/macOS/ARM64 build 有效的 IL2CPP 方法体恢复实现。
4. 因此当前 sample 的 G4/G5 仍不能通过。后续若获得有效的通用方法体恢复实现或新的 compute shader 通用恢复来源，再以当前 6.3 sample 做验证并重跑 G4/G5。

已记录非阻断 warning：URP shadow atlas 容量提示与 VFX compute shader 编译无关，不据此修改 shader 或工程设置。
