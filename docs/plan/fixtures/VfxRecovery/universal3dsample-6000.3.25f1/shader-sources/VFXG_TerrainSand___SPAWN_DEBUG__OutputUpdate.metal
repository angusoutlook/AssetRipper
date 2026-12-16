#include <metal_stdlib>
#include <metal_texture>
using namespace metal;
struct Globals_Type
{
    float3 _WorldSpaceCameraPos;
};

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

struct outputBuffer0_Type
{
    uint value[2];
};

kernel void computeMain(
    constant Globals_Type& Globals [[ buffer(1) ]],
    constant updateParamsConst_Type& updateParamsConst [[ buffer(2) ]],
    const device uint *graphValuesBuffer [[ buffer(3) ]],
    const device uint *attributeBuffer [[ buffer(4) ]],
    const device instancingIndirectAndActiveIndirect_Type *instancingIndirectAndActiveIndirect [[ buffer(5) ]],
    device outputBuffer0_Type *outputBuffer0 [[ buffer(0) ]],
    uint3 mtl_ThreadGroupID [[ threadgroup_position_in_grid ]],
    uint3 mtl_ThreadIDInGroup [[ thread_position_in_threadgroup ]])
{
    float3 u_xlat0;
    int u_xlati0;
    uint u_xlatu0;
    int2 u_xlati1;
    float2 u_xlat2;
    int u_xlati3;
    uint u_xlatu3;
    bool2 u_xlatb3;
    float u_xlat6;
    int u_xlati6;
    uint u_xlatu6;
    bool u_xlatb6;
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
    u_xlati1.x = int(u_xlatu3) + as_type<int>(updateParamsConst.instancingConstants.w);
    u_xlatb3.xy = (as_type<uint2>(updateParamsConst.instancingConstants.xy)<as_type<uint2>(updateParamsConst.instancingConstants.yz));
    if(u_xlatb3.x){
        u_xlati3 = u_xlati1.x + int(updateParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlati1.x = int(instancingIndirectAndActiveIndirect[u_xlati3].value[(0x0 >> 2) + 0]);
    }
    if(u_xlatb3.y){
        u_xlati3 = int(instancingIndirectAndActiveIndirect[u_xlati1.x].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati3 = u_xlati1.x;
    }
    u_xlat2.y = as_type<float>(u_xlati0 + int(mtl_ThreadIDInGroup.x));
    u_xlati6 = u_xlati1.x * 0x30;
    u_xlat6 = as_type<float>(graphValuesBuffer[(u_xlati6 >> 2) + 0]);
    u_xlatb6 = as_type<uint>(u_xlat2.y)<as_type<uint>(u_xlat6);
    if(u_xlatb6){
        u_xlati6 = u_xlati3 * 0x2400;
        u_xlati0 = u_xlati0 << 0x1;
        u_xlati0 = int(mtl_ThreadIDInGroup.x) * 0x2 + u_xlati0;
        u_xlati0 = u_xlati3 * 0x2400 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = u_xlati0 + 0x6000;
        u_xlat0.x = as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 0]);
        if((as_type<uint>(u_xlat0.x))!=uint(0)){
            u_xlati0 = as_type<int>(u_xlat2.y) * 0x3 + u_xlati6;
            u_xlati0 = u_xlati0 << 0x2;
            u_xlat0.xyz = float3(as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 0]), as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 1]), as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 2]));
            u_xlat0.xyz = u_xlat0.xyz + (-Globals._WorldSpaceCameraPos.xyzx.xyz);
            u_xlat2.x = dot(u_xlat0.xyz, u_xlat0.xyz);
            u_xlati1.y = 0x4;
            u_xlati0 = atomic_fetch_add_explicit(reinterpret_cast<device atomic_int *>(&outputBuffer0[u_xlati1.x].value[u_xlati1.y >> 2]), 0x1, memory_order::memory_order_relaxed);
            u_xlati3 = u_xlati1.x * 0x5dc + as_type<int>(updateParamsConst.instancingConstants.z);
            u_xlati0 = u_xlati3 + u_xlati0;
            outputBuffer0[u_xlati0].value[(0x0 >> 2)] = as_type<uint>(u_xlat2.x);
            outputBuffer0[u_xlati0].value[(0x0 >> 2) + 1] = as_type<uint>(u_xlat2.y);
        }
    }
    return;
}
