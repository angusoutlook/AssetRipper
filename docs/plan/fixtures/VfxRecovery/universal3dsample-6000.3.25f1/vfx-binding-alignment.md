# VFX Binding Alignment：VFXG_TerrainSand

- 本文件只描述当前 sample 的**静态绑定对齐**，不是通用源码规则。
- `vfx_index` 是 VFX 系统内部 buffer 索引；`msl_slot` 是 Metal kernel 的 `[[buffer/texture/sampler(n)]]` 槽位；二者不是同一个坐标系。

## Properties

| property | graph exposed | expression index | graph default | original prefab | export scene |
|---|---|---:|---|---|---|
| Alpha | 1 | 69 | `0.503` (m_Float) | `0.824` overridden=1 | `0.824` overridden=1 |
| SandColor | 1 | 108 | `{x: 1.7207952, y: 1.3259043, z: 1.0811279, w: 1}` (m_Vector4f) | `{x: 1.6621785, y: 1.2807391, z: 1.0443007, w: 1}` overridden=1 | `{x: 1.6621785, y: 1.2807391, z: 1.0443007, w: 1}` overridden=1 |
| Wind_Dir_angles | None | 5 | `{x: 0, y: 0, z: 0}` (m_Vector3f) | `{x: 355.4527, y: 307.54663, z: -0.00000042823478}` overridden=1 | `{x: 355.4527, y: 307.54663, z: -4.2823478E-07}` overridden=1 |
| Wind_Dir_position | None | 4 | `{x: 0, y: 0, z: 0}` (m_Vector3f) | `{x: 0, y: 0, z: -157.44}` overridden=1 | `{x: 0, y: 0, z: -157.44}` overridden=1 |
| Wind_Dir_scale | None | 6 | `{x: 1, y: 1, z: 1}` (m_Vector3f) | `{x: 1, y: 1, z: 1}` overridden=1 | `{x: 1, y: 1, z: 1}` overridden=1 |
| windStrengh | 1 | 90 | `0.15` (m_Float) | `0.15` overridden=0 | `` overridden= |

脚本静态检查：`sample/universal3dsample/Assets/**/*.cs` 中未发现对这些 property 的 `SetFloat` / `SetVector3` / `SetVector4`；运行时动态覆盖仍需 capture 验证。

## Compute task alignment

### GroupedSpawn / Initialize (_VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset)
- processor GUID: `b3c91efcd7a78634aa1148c55a82ac36`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___GroupedSpawn__Initialize_Particle.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 0 | attributeBuffer | buffer | 0 |
| graphValuesBuffer | 8 | graphValuesBuffer | buffer | 3 |
| deadList | 4 | deadList | buffer | 1 |
| sourceAttributeBuffer | 3 | sourceAttributeBuffer | buffer | 4 |
| spawnBuffer | 10 | spawnBuffer | buffer | 5 |
| instancingPrefixSum | 9 | instancingPrefixSum | buffer | 6 |
| instancingIndirectAndActiveIndirect | 5 | instancingIndirectAndActiveIndirect | buffer | 7 |
- generated/value bindings: initParamsConst:buffer(2), samplertexture_e:sampler(0), texture_a:texture(0), texture_e:texture(1), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### GroupedSpawn / Update (_VFXG_TerrainSand_ _GroupedSpawn_ Update Particle.asset)
- processor GUID: `5f36f7420458dfc4fb24c85e71596f9d`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___GroupedSpawn__Update_Particle.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 0 | attributeBuffer | buffer | 0 |
| graphValuesBuffer | 8 | graphValuesBuffer | buffer | 3 |
| deadList | 4 | deadList | buffer | 1 |
| instancingIndirectAndActiveIndirect | 5 | instancingIndirectAndActiveIndirect | buffer | 4 |
- generated/value bindings: updateParamsConst:buffer(2), samplertexture_a:sampler(0), texture_a:texture(0), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### GroupedSpawn / OutputUpdate (_VFXG_TerrainSand_ _GroupedSpawn_ OutputUpdate.asset)
- processor GUID: `c3aa4b41d5e6e9a468f6f0c33e399cc8`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___GroupedSpawn__OutputUpdate.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 0 | attributeBuffer | buffer | 4 |
| graphValuesBuffer | 8 | graphValuesBuffer | buffer | 3 |
| instancingIndirectAndActiveIndirect | 5 | instancingIndirectAndActiveIndirect | buffer | 5 |
| outputBuffer0 | 6 | outputBuffer0 | buffer | 0 |
- unmatched VFX buffers: sortedIndirectBuffer(7)
- generated/value bindings: Globals:buffer(1), updateParamsConst:buffer(2), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### SPAWN_DEBUG / Initialize (_VFXG_TerrainSand_ _SPAWN_DEBUG_ Initialize Particle.asset)
- processor GUID: `c4c3d4c2b0d199e4390bdce2e264facd`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SPAWN_DEBUG__Initialize_Particle.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 1 | attributeBuffer | buffer | 0 |
| graphValuesBuffer | 16 | graphValuesBuffer | buffer | 3 |
| deadList | 12 | deadList | buffer | 1 |
| instancingPrefixSum | 17 | instancingPrefixSum | buffer | 4 |
| instancingIndirectAndActiveIndirect | 13 | instancingIndirectAndActiveIndirect | buffer | 5 |
- unmatched VFX buffers: sourceAttributeBuffer(11), spawnBuffer(18)
- generated/value bindings: initParamsConst:buffer(2), texture_a:texture(0), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### SPAWN_DEBUG / Update (_VFXG_TerrainSand_ _SPAWN_DEBUG_ Update Particle.asset)
- processor GUID: `42ca49d0f3136b44382b6282c7767c55`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SPAWN_DEBUG__Update_Particle.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 1 | attributeBuffer | buffer | 0 |
| graphValuesBuffer | 16 | graphValuesBuffer | buffer | 3 |
| deadList | 12 | deadList | buffer | 1 |
| instancingIndirectAndActiveIndirect | 13 | instancingIndirectAndActiveIndirect | buffer | 4 |
- generated/value bindings: updateParamsConst:buffer(2), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### SPAWN_DEBUG / OutputUpdate (_VFXG_TerrainSand_ _SPAWN_DEBUG_ OutputUpdate.asset)
- processor GUID: `6c9fa8b0a5a861d47a046a0398aa6b84`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SPAWN_DEBUG__OutputUpdate.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 1 | attributeBuffer | buffer | 4 |
| graphValuesBuffer | 16 | graphValuesBuffer | buffer | 3 |
| instancingIndirectAndActiveIndirect | 13 | instancingIndirectAndActiveIndirect | buffer | 5 |
| outputBuffer0 | 14 | outputBuffer0 | buffer | 0 |
- unmatched VFX buffers: sortedIndirectBuffer(15)
- generated/value bindings: Globals:buffer(1), updateParamsConst:buffer(2), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### SparseSpawn / Initialize (_VFXG_TerrainSand_ _SparseSpawn_ Initialize Particle.asset)
- processor GUID: `fbcb91b8d964a2b4a9a6d175624c565a`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SparseSpawn__Initialize_Particle.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 2 | attributeBuffer | buffer | 0 |
| graphValuesBuffer | 24 | graphValuesBuffer | buffer | 3 |
| deadList | 20 | deadList | buffer | 1 |
| instancingPrefixSum | 25 | instancingPrefixSum | buffer | 4 |
| instancingIndirectAndActiveIndirect | 21 | instancingIndirectAndActiveIndirect | buffer | 5 |
- unmatched VFX buffers: sourceAttributeBuffer(19), spawnBuffer(26)
- generated/value bindings: initParamsConst:buffer(2), samplertexture_e:sampler(0), texture_a:texture(0), texture_e:texture(1), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### SparseSpawn / Update (_VFXG_TerrainSand_ _SparseSpawn_ Update Particle.asset)
- processor GUID: `d859adbf068e35340840c3d38c9dc0e6`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SparseSpawn__Update_Particle.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 2 | attributeBuffer | buffer | 0 |
| graphValuesBuffer | 24 | graphValuesBuffer | buffer | 3 |
| deadList | 20 | deadList | buffer | 1 |
| instancingIndirectAndActiveIndirect | 21 | instancingIndirectAndActiveIndirect | buffer | 4 |
- generated/value bindings: updateParamsConst:buffer(2), samplertexture_a:sampler(0), texture_a:texture(0), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

### SparseSpawn / OutputUpdate (_VFXG_TerrainSand_ _SparseSpawn_ OutputUpdate.asset)
- processor GUID: `4ef84e6fd69d36e40a82f7afc34d62fe`
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SparseSpawn__OutputUpdate.metal`
| VFX nameId | VFX index | MSL name | MSL kind | MSL slot |
|---|---:|---|---|---:|
| attributeBuffer | 2 | attributeBuffer | buffer | 4 |
| graphValuesBuffer | 24 | graphValuesBuffer | buffer | 3 |
| instancingIndirectAndActiveIndirect | 21 | instancingIndirectAndActiveIndirect | buffer | 5 |
| outputBuffer0 | 22 | outputBuffer0 | buffer | 0 |
- unmatched VFX buffers: sortedIndirectBuffer(23)
- generated/value bindings: Globals:buffer(1), updateParamsConst:buffer(2), mtl_ThreadGroupID:threadgroup_position_in_grid, mtl_ThreadIDInGroup:thread_position_in_threadgroup

