# HLSL Candidates（未写回、未编译）

- 本阶段只生成候选文件到 fixture。
- Unity 导入/编译验收属于 G4，需用户明确授权后执行。

| asset | candidate | bytes | lines | sha256 | leftover MSL constructs |
|---|---|---:|---:|---|---|
| _VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___GroupedSpawn__Initialize_Particle.compute.hlsl` | 16471 | 364 | `65bb8839ba3f0eb52ec94fc9a496220344980c9d6847c99a7a3d6bfa2e03a759` | none |
| _VFXG_TerrainSand_ _GroupedSpawn_ Update Particle.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___GroupedSpawn__Update_Particle.compute.hlsl` | 11120 | 224 | `98447ac4f602d297b270345815ceed4b790d3cb1faca8b24b3703d4b7e602b18` | none |
| _VFXG_TerrainSand_ _GroupedSpawn_ OutputUpdate.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___GroupedSpawn__OutputUpdate.compute.hlsl` | 5238 | 137 | `758935f63d2cc3ee9a3f4486335ad8504956d4971138a25fc852a0799641b416` | none |
| _VFXG_TerrainSand_ _SPAWN_DEBUG_ Initialize Particle.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___SPAWN_DEBUG__Initialize_Particle.compute.hlsl` | 6206 | 166 | `41925488a28875fd8ca14f6aa228ea111f0f8548de52f41773886cf842d0a351` | none |
| _VFXG_TerrainSand_ _SPAWN_DEBUG_ Update Particle.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___SPAWN_DEBUG__Update_Particle.compute.hlsl` | 3683 | 106 | `98a0c487608d7e7b9420b31800f133442bbb16052896fb6ab4aeca591e5cd427` | none |
| _VFXG_TerrainSand_ _SPAWN_DEBUG_ OutputUpdate.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___SPAWN_DEBUG__OutputUpdate.compute.hlsl` | 3444 | 99 | `e0d295f7c2431ec0169d04872ac2d42f5bf3e4a5abaa1cad15a805caa71202b8` | none |
| _VFXG_TerrainSand_ _SparseSpawn_ Initialize Particle.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___SparseSpawn__Initialize_Particle.compute.hlsl` | 13885 | 299 | `7d0c0882f7dacfdd90cb96c314a0ef60f832e4b4e3a43959212ae42f304a6674` | none |
| _VFXG_TerrainSand_ _SparseSpawn_ Update Particle.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___SparseSpawn__Update_Particle.compute.hlsl` | 11120 | 224 | `98447ac4f602d297b270345815ceed4b790d3cb1faca8b24b3703d4b7e602b18` | none |
| _VFXG_TerrainSand_ _SparseSpawn_ OutputUpdate.asset | `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/hlsl-candidates/VFXG_TerrainSand___SparseSpawn__OutputUpdate.compute.hlsl` | 5238 | 137 | `758935f63d2cc3ee9a3f4486335ad8504956d4971138a25fc852a0799641b416` | none |

## Rules

- `as_type<T>(x)` → `asuint/asint/asfloat(x)`
- `fma(a,b,c)` → `mad(a,b,c)`
- `fract(x)` → `frac(x)`
- `level(x)` 解包
- `texture.sample(sampler, uv, level)` → `SampleLevel(...)
- `texture.read(coord,lod)` → `Load(int3(coord,lod))`
- Metal buffer/texture/sampler attributes → HLSL registers
- `computeMain` → `CSMain`，`numthreads(64,1,1)`

