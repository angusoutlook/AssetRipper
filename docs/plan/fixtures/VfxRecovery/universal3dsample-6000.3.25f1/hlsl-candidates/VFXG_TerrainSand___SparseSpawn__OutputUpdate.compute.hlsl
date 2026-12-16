#pragma kernel CSMain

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

cbuffer CB_Globals : register(b1)
{
    Globals_Type Globals;
};
cbuffer CB_updateParamsConst : register(b2)
{
    updateParamsConst_Type updateParamsConst;
};

[numthreads(64,1,1)]
void CSMain(uint3 mtl_ThreadGroupID : SV_GroupID, uint3 mtl_ThreadIDInGroup : SV_GroupThreadID)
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
    u_xlatu8 = asuint(updateParamsConst.instancingConstants.x) + 0xffffffffu;
    u_xlatu4 = min(u_xlatu8, u_xlatu4);
    u_xlati0 = int(u_xlatu4) * int(0xfffffa00u) + int(u_xlatu0);
    u_xlati1.x = int(u_xlatu4) + asint(updateParamsConst.instancingConstants.w);
    u_xlatb4.xy = (asuint(updateParamsConst.instancingConstants.xy)<asuint(updateParamsConst.instancingConstants.yz));
    if(u_xlatb4.x){
        u_xlati4 = u_xlati1.x + int(updateParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlati1.x = int(instancingIndirectAndActiveIndirect[u_xlati4].value[(0x0 >> 2) + 0]);
    }
    if(u_xlatb4.y){
        u_xlati4 = int(instancingIndirectAndActiveIndirect[u_xlati1.x].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati4 = u_xlati1.x;
    }
    u_xlat2.y = asfloat(u_xlati0 + int(mtl_ThreadIDInGroup.x));
    u_xlati8 = u_xlati1.x * 0x170;
    u_xlat8 = asfloat(graphValuesBuffer[(u_xlati8 >> 2) + 0]);
    u_xlatb8 = asuint(u_xlat2.y)<asuint(u_xlat8);
    if(u_xlatb8){
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = int(mtl_ThreadIDInGroup.x) * 0x4 + u_xlati0;
        u_xlati0 = u_xlati4 * 0x3c00 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati8 = u_xlati0 + 0x180c;
        u_xlat8 = asfloat(attributeBuffer[(u_xlati8 >> 2) + 0]);
        if((asuint(u_xlat8))!=uint(0)){
            u_xlati8 = u_xlati1.x * 0x170 + 0x15c;
            u_xlat8 = asfloat(graphValuesBuffer[(u_xlati8 >> 2) + 0]);
            u_xlati0 = u_xlati0 + 0x1800;
            u_xlat3.xyz = float3(asfloat(attributeBuffer[(u_xlati0 >> 2) + 0]), asfloat(attributeBuffer[(u_xlati0 >> 2) + 1]), asfloat(attributeBuffer[(u_xlati0 >> 2) + 2]));
            u_xlati0 = u_xlati4 * 0x3c00 + asint(u_xlat2.y);
            u_xlati0 = u_xlati0 << 0x2;
            u_xlati0 = u_xlati0 + 0xc000;
            u_xlat0.x = asfloat(attributeBuffer[(u_xlati0 >> 2) + 0]);
            u_xlatu0 = asuint(u_xlat8) ^ asuint(u_xlat0.x);
            u_xlatu4 = u_xlatu0 >> 0x10u;
            u_xlati0 = int(u_xlatu0 ^ u_xlatu4);
            u_xlatu0 = uint(u_xlati0) * 0x45d9f3bu;
            u_xlatu4 = u_xlatu0 >> 0x10u;
            u_xlati0 = int(u_xlatu0 ^ u_xlatu4);
            u_xlatu0 = uint(u_xlati0) * 0x45d9f3bu;
            u_xlatu4 = u_xlatu0 >> 0x10u;
            u_xlatu0 = u_xlatu0 ^ u_xlatu4;
            u_xlatu0 = u_xlatu0 >> 0x9u;
            u_xlat0.x = asfloat(int(u_xlatu0) + 0x3f800000);
            u_xlat0.x = u_xlat0.x + -1.0;
            u_xlat0.x = mad(u_xlat0.x, 1.5, 1.0);
            u_xlat4 = (-u_xlat0.x) + 48.0;
            u_xlat4 = float(1.0) / u_xlat4;
            u_xlat8 = u_xlat3.y * Globals.hlslcc_mtx4x4unity_MatrixVP[1].w;
            u_xlat8 = mad(Globals.hlslcc_mtx4x4unity_MatrixVP[0].w, u_xlat3.x, u_xlat8);
            u_xlat8 = mad(Globals.hlslcc_mtx4x4unity_MatrixVP[2].w, u_xlat3.z, u_xlat8);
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
                u_xlati4 = u_xlati1.x * 0x5dc + asint(updateParamsConst.instancingConstants.z);
                u_xlati0 = u_xlati4 + u_xlati0;
                outputBuffer0[u_xlati0].value[(0x0 >> 2)] = asuint(u_xlat2.x);
                outputBuffer0[u_xlati0].value[(0x0 >> 2) + 1] = asuint(u_xlat2.y);
            }
        }
    }
    return;
}
