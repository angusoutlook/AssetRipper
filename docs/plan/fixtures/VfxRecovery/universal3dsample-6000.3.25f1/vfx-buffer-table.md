# VFX Buffer Table：VFXG_TerrainSand

- 来源：导出 `VisualEffectAsset.asset`，仅作 sample fixture。
- 注意：`nameId`/attribute 名在本版本中是可读字符串，未发现数值 nameId。

- Buffer 数：27
- Expression 数：152
- Exposed expression 数：6

## Buffers

### [0] VFXAttributeBuffer
- target=32, size=15360, capacity=1536, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|
| lifetime | 1 | 0 | 1 | 0 |
| position | 3 | 1536 | 4 | 0 |
| alive | 19 | 1536 | 4 | 3 |
| velocity | 3 | 7680 | 3 | 0 |
| particleId | 6 | 12288 | 1 | 0 |
| age | 1 | 13824 | 1 | 0 |

### [1] VFXAttributeBuffer
- target=32, size=9216, capacity=1536, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|
| position | 3 | 0 | 3 | 0 |
| lifetime | 1 | 4608 | 1 | 0 |
| alive | 19 | 6144 | 2 | 0 |
| age | 1 | 6144 | 2 | 1 |

### [2] VFXAttributeBuffer
- target=32, size=15360, capacity=1536, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|
| lifetime | 1 | 0 | 1 | 0 |
| position | 3 | 1536 | 4 | 0 |
| alive | 19 | 1536 | 4 | 3 |
| velocity | 3 | 7680 | 3 | 0 |
| particleId | 6 | 12288 | 1 | 0 |
| age | 1 | 13824 | 1 | 0 |

### [3] VFXAttributeBuffer
- target=32, size=1, capacity=1, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|
| texIndex | 1 | 0 | 1 | 0 |

### [4] VFXDeadList
- target=16, size=1502, capacity=0, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [5] VFXInstancesIndirectionBuffer
- target=16, size=3, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [6] indirectBuffer0_aPerCamera
- target=16, size=1501, capacity=0, stride=8, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [7] sortedIndirectBuffer0_bPerCamera
- target=16, size=1501, capacity=0, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [8] VFXGraphValuesBuffer
- target=32, size=92, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [9] VFXInstancesPrefixSumBuffer
- target=16, size=3, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [10] VFXSpawnEventBuffer
- target=16, size=2, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [11] VFXAttributeBuffer
- target=32, size=0, capacity=1, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [12] VFXDeadList
- target=16, size=1502, capacity=0, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [13] VFXInstancesIndirectionBuffer
- target=16, size=2, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [14] indirectBuffer0_aPerCamera
- target=16, size=1501, capacity=0, stride=8, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [15] sortedIndirectBuffer0_bPerCamera
- target=16, size=1501, capacity=0, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [16] VFXGraphValuesBuffer
- target=32, size=12, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [17] VFXInstancesPrefixSumBuffer
- target=16, size=2, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [18] VFXSpawnEventBuffer
- target=16, size=2, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [19] VFXAttributeBuffer
- target=32, size=0, capacity=1, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [20] VFXDeadList
- target=16, size=1502, capacity=0, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [21] VFXInstancesIndirectionBuffer
- target=16, size=3, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [22] indirectBuffer0_aPerCamera
- target=16, size=1501, capacity=0, stride=8, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [23] sortedIndirectBuffer0_bPerCamera
- target=16, size=1501, capacity=0, stride=4, mode=0
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [24] VFXGraphValuesBuffer
- target=32, size=92, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [25] VFXInstancesPrefixSumBuffer
- target=16, size=3, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

### [26] VFXSpawnEventBuffer
- target=16, size=2, capacity=0, stride=4, mode=1
| name | type | bucket | structure | element |
|---|---:|---:|---:|---:|

## Exposed expressions

| nameId | expression index | space |
|---|---:|---:|
| Alpha | 69 | -1 |
| SandColor | 108 | -1 |
| Wind_Dir_angles | 5 | 1 |
| Wind_Dir_position | 4 | 1 |
| Wind_Dir_scale | 6 | 1 |
| windStrengh | 90 | -1 |

## Systems

- Spawn system: type=0, capacity=0, tasks=3
- Spawn system (1): type=0, capacity=0, tasks=0
- Spawn system (2): type=0, capacity=0, tasks=2
- GroupedSpawn: type=1, capacity=1500, tasks=5
- SPAWN_DEBUG: type=1, capacity=1500, tasks=5
- SparseSpawn: type=1, capacity=1500, tasks=5
