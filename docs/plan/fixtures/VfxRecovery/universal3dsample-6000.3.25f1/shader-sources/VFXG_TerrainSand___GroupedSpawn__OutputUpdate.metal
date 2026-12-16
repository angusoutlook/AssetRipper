#include <metal_stdlib>
#include <metal_texture>
using namespace metal;
struct Globals_Type
{
    float3 _WorldSpaceCameraPos;
    float4 hlslcc_mtx4x4unity_MatrixVP[4];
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
    bool u_xlatb0;
    int2 u_xlati1;
    float2 u_xlat2;
    float3 u_xlat3;
    float u_xlat4;
    int u_xlati4;
    uint u_xlatu4;
    bool2 u_xlatb4;
    float u_xlat8;
    int u_xlati8;
    uint u_xlatu8;
    bool u_xlatb8;
    u_xlati0 = int(mtl_ThreadGroupID.x) << 0x6;
    u_xlati4 = int(mtl_ThreadGroupID.y) * int(updateParamsConst.dispatchWidth);
    u_xlati4 = u_xlati4 << 0x6;
    u_xlatu0 = uint(u_xlati4) + uint(u_xlati0);
    {
        uint quo = u_xlatu0 / 0x600u;
        u_xlatu4 = quo;
    }
    u_xlatu8 = as_type<uint>(updateParamsConst.instancingConstants.x) + 0xffffffffu;
    u_xlatu4 = min(u_xlatu8, u_xlatu4);
    u_xlati0 = int(u_xlatu4) * int(0xfffffa00u) + int(u_xlatu0);
    u_xlati1.x = int(u_xlatu4) + as_type<int>(updateParamsConst.instancingConstants.w);
    u_xlatb4.xy = (as_type<uint2>(updateParamsConst.instancingConstants.xy)<as_type<uint2>(updateParamsConst.instancingConstants.yz));
    if(u_xlatb4.x){
        u_xlati4 = u_xlati1.x + int(updateParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlati1.x = int(instancingIndirectAndActiveIndirect[u_xlati4].value[(0x0 >> 2) + 0]);
    }
    if(u_xlatb4.y){
        u_xlati4 = int(instancingIndirectAndActiveIndirect[u_xlati1.x].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati4 = u_xlati1.x;
    }
    u_xlat2.y = as_type<float>(u_xlati0 + int(mtl_ThreadIDInGroup.x));
    u_xlati8 = u_xlati1.x * 0x170;
    u_xlat8 = as_type<float>(graphValuesBuffer[(u_xlati8 >> 2) + 0]);
    u_xlatb8 = as_type<uint>(u_xlat2.y)<as_type<uint>(u_xlat8);
    if(u_xlatb8){
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = int(mtl_ThreadIDInGroup.x) * 0x4 + u_xlati0;
        u_xlati0 = u_xlati4 * 0x3c00 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati8 = u_xlati0 + 0x180c;
        u_xlat8 = as_type<float>(attributeBuffer[(u_xlati8 >> 2) + 0]);
        if((as_type<uint>(u_xlat8))!=uint(0)){
            u_xlati8 = u_xlati1.x * 0x170 + 0x15c;
            u_xlat8 = as_type<float>(graphValuesBuffer[(u_xlati8 >> 2) + 0]);
            u_xlati0 = u_xlati0 + 0x1800;
            u_xlat3.xyz = float3(as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 0]), as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 1]), as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 2]));
            u_xlati0 = u_xlati4 * 0x3c00 + as_type<int>(u_xlat2.y);
            u_xlati0 = u_xlati0 << 0x2;
            u_xlati0 = u_xlati0 + 0xc000;
            u_xlat0.x = as_type<float>(attributeBuffer[(u_xlati0 >> 2) + 0]);
            u_xlatu0 = as_type<uint>(u_xlat8) ^ as_type<uint>(u_xlat0.x);
            u_xlatu4 = u_xlatu0 >> 0x10u;
            u_xlati0 = int(u_xlatu0 ^ u_xlatu4);
            u_xlatu0 = uint(u_xlati0) * 0x45d9f3bu;
            u_xlatu4 = u_xlatu0 >> 0x10u;
            u_xlati0 = int(u_xlatu0 ^ u_xlatu4);
            u_xlatu0 = uint(u_xlati0) * 0x45d9f3bu;
            u_xlatu4 = u_xlatu0 >> 0x10u;
            u_xlatu0 = u_xlatu0 ^ u_xlatu4;
            u_xlatu0 = u_xlatu0 >> 0x9u;
            u_xlat0.x = as_type<float>(int(u_xlatu0) + 0x3f800000);
            u_xlat0.x = u_xlat0.x + -1.0;
            u_xlat0.x = fma(u_xlat0.x, 1.5, 1.0);
            u_xlat4 = (-u_xlat0.x) + 48.0;
            u_xlat4 = float(1.0) / u_xlat4;
            u_xlat8 = u_xlat3.y * Globals.hlslcc_mtx4x4unity_MatrixVP[1].w;
            u_xlat8 = fma(Globals.hlslcc_mtx4x4unity_MatrixVP[0].w, u_xlat3.x, u_xlat8);
            u_xlat8 = fma(Globals.hlslcc_mtx4x4unity_MatrixVP[2].w, u_xlat3.z, u_xlat8);
            u_xlat8 = u_xlat8 + Globals.hlslcc_mtx4x4unity_MatrixVP[3].w;
            u_xlat0.x = (-u_xlat0.x) + u_xlat8;
            u_xlat0.x = u_xlat4 * u_xlat0.x;
            u_xlat0.x = clamp(u_xlat0.x, 0.0f, 1.0f);
            u_xlatb0 = u_xlat0.x==0.0;
            if(u_xlatb0){
                u_xlati0 = 0x0;
            } else {
                u_xlati0 = int(0xffffffffu);
            }
            if((uint(u_xlati0))!=uint(0)){
                u_xlat0.xyz = u_xlat3.xyz + (-Globals._WorldSpaceCameraPos.xyzx.xyz);
                u_xlat2.x = dot(u_xlat0.xyz, u_xlat0.xyz);
                u_xlati1.y = 0x4;
                u_xlati0 = atomic_fetch_add_explicit(reinterpret_cast<device atomic_int *>(&outputBuffer0[u_xlati1.x].value[u_xlati1.y >> 2]), 0x1, memory_order::memory_order_relaxed);
                u_xlati4 = u_xlati1.x * 0x5dc + as_type<int>(updateParamsConst.instancingConstants.z);
                u_xlati0 = u_xlati4 + u_xlati0;
                outputBuffer0[u_xlati0].value[(0x0 >> 2)] = as_type<uint>(u_xlat2.x);
                outputBuffer0[u_xlati0].value[(0x0 >> 2) + 1] = as_type<uint>(u_xlat2.y);
            }
        }
    }
    return;
}
