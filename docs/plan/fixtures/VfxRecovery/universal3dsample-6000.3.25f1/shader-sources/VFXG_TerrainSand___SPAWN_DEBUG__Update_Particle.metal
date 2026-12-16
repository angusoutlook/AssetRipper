#include <metal_stdlib>
#include <metal_texture>
using namespace metal;
struct updateParamsConst_Type
{
    uint dispatchWidth;
    float4 instancingConstants;
    uint2 instancingBufferOffsets;
    float3 cameraXRSettings;
};

struct instancingIndirectAndActiveIndirect_Type
{
    uint value[1];
};

struct deadList_Type
{
    uint value[1];
};

kernel void computeMain(
    constant updateParamsConst_Type& updateParamsConst [[ buffer(2) ]],
    const device uint *graphValuesBuffer [[ buffer(3) ]],
    const device instancingIndirectAndActiveIndirect_Type *instancingIndirectAndActiveIndirect [[ buffer(4) ]],
    device uint *attributeBuffer [[ buffer(0) ]],
    device deadList_Type *deadList [[ buffer(1) ]],
    uint3 mtl_ThreadGroupID [[ threadgroup_position_in_grid ]],
    uint3 mtl_ThreadIDInGroup [[ thread_position_in_threadgroup ]])
{
    int u_xlati0;
    uint u_xlatu0;
    int2 u_xlati1;
    float u_xlat2;
    int u_xlati2;
    float u_xlat3;
    int u_xlati3;
    uint u_xlatu3;
    float u_xlat5;
    int u_xlati6;
    uint u_xlatu6;
    bool2 u_xlatb6;
    int2 u_xlati7;
    float u_xlat9;
    int u_xlati9;
    bool u_xlatb9;
    u_xlati0 = int(mtl_ThreadGroupID.x) << 0x6;
    u_xlati3 = int(mtl_ThreadGroupID.y) * int(updateParamsConst.dispatchWidth);
    u_xlati3 = u_xlati3 << 0x6;
    u_xlatu0 = uint(u_xlati3) + uint(u_xlati0);
    {
        uint quo = u_xlatu0 / 0x600u;
        u_xlatu3 = quo;
    }
    u_xlatu6 = as_type<uint>(updateParamsConst.instancingConstants.x) + 0xffffffffu;
    u_xlatu3 = min(u_xlatu6, u_xlatu3);
    u_xlati0 = int(u_xlatu3) * int(0xfffffa00u) + int(u_xlatu0);
    u_xlati3 = int(u_xlatu3) + as_type<int>(updateParamsConst.instancingConstants.w);
    u_xlatb6.xy = (as_type<uint2>(updateParamsConst.instancingConstants.xy)<as_type<uint2>(updateParamsConst.instancingConstants.yz));
    if(u_xlatb6.x){
        u_xlati6 = u_xlati3 + int(updateParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlati3 = int(instancingIndirectAndActiveIndirect[u_xlati6].value[(0x0 >> 2) + 0]);
    }
    if(u_xlatb6.y){
        u_xlati1.x = int(instancingIndirectAndActiveIndirect[u_xlati3].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati1.x = u_xlati3;
    }
    u_xlatu6 = uint(u_xlati0) + mtl_ThreadIDInGroup.x;
    u_xlati9 = u_xlati3 * 0x30;
    u_xlat9 = as_type<float>(graphValuesBuffer[(u_xlati9 >> 2) + 0]);
    u_xlatb9 = u_xlatu6<as_type<uint>(u_xlat9);
    if(u_xlatb9){
        u_xlati9 = u_xlati1.x * 0x2400 + int(u_xlatu6);
        u_xlati9 = u_xlati9 << 0x2;
        u_xlati9 = u_xlati9 + 0x4800;
        u_xlat9 = as_type<float>(attributeBuffer[(u_xlati9 >> 2) + 0]);
        u_xlati0 = u_xlati0 << 0x1;
        u_xlati0 = int(mtl_ThreadIDInGroup.x) * 0x2 + u_xlati0;
        u_xlati0 = u_xlati1.x * 0x2400 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati7.xy = int2(u_xlati0) + int2(0x6000, 0x6004);
        u_xlat2 = as_type<float>(attributeBuffer[(u_xlati7.x >> 2) + 0]);
        u_xlat5 = as_type<float>(attributeBuffer[(u_xlati7.y >> 2) + 0]);
        if((as_type<uint>(u_xlat2))!=uint(0)){
            u_xlati3 = u_xlati3 * 0x30 + 0x28;
            u_xlat3 = as_type<float>(graphValuesBuffer[(u_xlati3 >> 2) + 0]);
            u_xlat3 = u_xlat3 + u_xlat5;
            u_xlatb9 = u_xlat9<u_xlat3;
            if(u_xlatb9){
                u_xlati9 = 0x0;
            } else {
                u_xlati9 = int(0xffffffffu);
            }
            attributeBuffer[(u_xlati7.y >> 2)] = as_type<uint>(u_xlat3);
            if((uint(u_xlati9))==uint(0)){
                attributeBuffer[(u_xlati7.x >> 2)] = 0x0u;
                u_xlati1.y = 0x0;
                u_xlati2 = atomic_fetch_add_explicit(reinterpret_cast<device atomic_int *>(&deadList[u_xlati1.x].value[u_xlati1.y >> 2]), 0x1, memory_order::memory_order_relaxed);
                u_xlati0 = as_type<int>(updateParamsConst.instancingConstants.z) << 0x1;
                u_xlati0 = u_xlati1.x * 0x5dc + u_xlati0;
                u_xlati0 = u_xlati0 + u_xlati2;
                deadList[u_xlati0].value[(0x0 >> 2)] = u_xlatu6;
            }
        }
    }
    return;
}
