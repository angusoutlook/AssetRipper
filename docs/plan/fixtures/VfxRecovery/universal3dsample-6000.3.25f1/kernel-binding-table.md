# VFXG_TerrainSand Kernel Mapping and Metal Bindings

- 来源：原始 IL2CPP 构建 `sharedassets1.assets`。
- 注意：这些 kernel 名、GUID 和数值只用于当前 sample 的 fixture，不进入源码判断链。

| asset | GUID | fileID | source bytes | lines | source sha256 |
|---|---|---:|---:|---:|---|
| _VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset | b3c91efcd7a78634aa1148c55a82ac36 | 458 | 17694 | 370 | `0e0bacbf0e1cc0cb09d840940295932a0b8707c8ad18d2387773905fc8511fe4` |
| _VFXG_TerrainSand_ _GroupedSpawn_ Update Particle.asset | 5f36f7420458dfc4fb24c85e71596f9d | 463 | 11792 | 227 | `892ea003adf70d1a5962e6e80882959f3ceda5dc798fcb9e17493c2aed745d7b` |
| _VFXG_TerrainSand_ _GroupedSpawn_ OutputUpdate.asset | c3aa4b41d5e6e9a468f6f0c33e399cc8 | 479 | 5738 | 137 | `2f07152bd5624661ea85eda7e4c495b8d3382b10e488ffb6eab97cbef7266245` |
| _VFXG_TerrainSand_ _SPAWN_DEBUG_ Initialize Particle.asset | c4c3d4c2b0d199e4390bdce2e264facd | 468 | 6978 | 170 | `d8b14c97ad9f3f0e35ac37ac0c73aa9d8ef73637f92e838d351c039d19479236` |
| _VFXG_TerrainSand_ _SPAWN_DEBUG_ Update Particle.asset | 42ca49d0f3136b44382b6282c7767c55 | 472 | 4117 | 109 | `767a506ee7dc01048dc11e0ed085de650aaf468f52c6af8c248e8ea0122c8451` |
| _VFXG_TerrainSand_ _SPAWN_DEBUG_ OutputUpdate.asset | 6c9fa8b0a5a861d47a046a0398aa6b84 | 480 | 3909 | 99 | `99ffadbeb457e73cf4e1d00e5687b3748a3a85d33df905ed85294c6a30408d13` |
| _VFXG_TerrainSand_ _SparseSpawn_ Initialize Particle.asset | fbcb91b8d964a2b4a9a6d175624c565a | 476 | 14919 | 303 | `2466a57cab4c814f81a862f66b37b51f67ff5201b346688b1aae5166559c7888` |
| _VFXG_TerrainSand_ _SparseSpawn_ Update Particle.asset | d859adbf068e35340840c3d38c9dc0e6 | 478 | 11792 | 227 | `892ea003adf70d1a5962e6e80882959f3ceda5dc798fcb9e17493c2aed745d7b` |
| _VFXG_TerrainSand_ _SparseSpawn_ OutputUpdate.asset | 4ef84e6fd69d36e40a82f7afc34d62fe | 481 | 5738 | 137 | `2f07152bd5624661ea85eda7e4c495b8d3382b10e488ffb6eab97cbef7266245` |

## Bindings

### _VFXG_TerrainSand_ _GroupedSpawn_ Initialize Particle.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___GroupedSpawn__Initialize_Particle.metal`
- kernel: `computeMain`
- bindings: buffer(2), sampler(0), buffer(3), texture(0), texture(1), buffer(4), buffer(5), buffer(6), buffer(7), buffer(0), buffer(1)

### _VFXG_TerrainSand_ _GroupedSpawn_ Update Particle.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___GroupedSpawn__Update_Particle.metal`
- kernel: `computeMain`
- bindings: buffer(2), sampler(0), buffer(3), texture(0), buffer(4), buffer(0), buffer(1)

### _VFXG_TerrainSand_ _GroupedSpawn_ OutputUpdate.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___GroupedSpawn__OutputUpdate.metal`
- kernel: `computeMain`
- bindings: buffer(1), buffer(2), buffer(3), buffer(4), buffer(5), buffer(0)

### _VFXG_TerrainSand_ _SPAWN_DEBUG_ Initialize Particle.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SPAWN_DEBUG__Initialize_Particle.metal`
- kernel: `computeMain`
- bindings: buffer(2), buffer(3), texture(0), buffer(4), buffer(5), buffer(0), buffer(1)

### _VFXG_TerrainSand_ _SPAWN_DEBUG_ Update Particle.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SPAWN_DEBUG__Update_Particle.metal`
- kernel: `computeMain`
- bindings: buffer(2), buffer(3), buffer(4), buffer(0), buffer(1)

### _VFXG_TerrainSand_ _SPAWN_DEBUG_ OutputUpdate.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SPAWN_DEBUG__OutputUpdate.metal`
- kernel: `computeMain`
- bindings: buffer(1), buffer(2), buffer(3), buffer(4), buffer(5), buffer(0)

### _VFXG_TerrainSand_ _SparseSpawn_ Initialize Particle.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SparseSpawn__Initialize_Particle.metal`
- kernel: `computeMain`
- bindings: buffer(2), sampler(0), buffer(3), texture(0), texture(1), buffer(4), buffer(5), buffer(0), buffer(1)

### _VFXG_TerrainSand_ _SparseSpawn_ Update Particle.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SparseSpawn__Update_Particle.metal`
- kernel: `computeMain`
- bindings: buffer(2), sampler(0), buffer(3), texture(0), buffer(4), buffer(0), buffer(1)

### _VFXG_TerrainSand_ _SparseSpawn_ OutputUpdate.asset
- source: `docs/plan/fixtures/VfxRecovery/universal3dsample-6000.3.25f1/shader-sources/VFXG_TerrainSand___SparseSpawn__OutputUpdate.metal`
- kernel: `computeMain`
- bindings: buffer(1), buffer(2), buffer(3), buffer(4), buffer(5), buffer(0)

