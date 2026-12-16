#pragma kernel CSMain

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
    u_xlatu6 = asuint(updateParamsConst.instancingConstants.x) + 0xffffffffu;
    u_xlatu3 = min(u_xlatu6, u_xlatu3);
    u_xlati0 = int(u_xlatu3) * int(0xfffffa00u) + int(u_xlatu0);
    u_xlati1.x = int(u_xlatu3) + asint(updateParamsConst.instancingConstants.w);
    u_xlatb3.xy = (asuint(updateParamsConst.instancingConstants.xy)<asuint(updateParamsConst.instancingConstants.yz));
    if(u_xlatb3.x){
        u_xlati3 = u_xlati1.x + int(updateParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlati1.x = int(instancingIndirectAndActiveIndirect[u_xlati3].value[(0x0 >> 2) + 0]);
    }
    if(u_xlatb3.y){
        u_xlati3 = int(instancingIndirectAndActiveIndirect[u_xlati1.x].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati3 = u_xlati1.x;
    }
    u_xlat2.y = asfloat(u_xlati0 + int(mtl_ThreadIDInGroup.x));
    u_xlati6 = u_xlati1.x * 0x30;
    u_xlat6 = asfloat(graphValuesBuffer[(u_xlati6 >> 2) + 0]);
    u_xlatb6 = asuint(u_xlat2.y)<asuint(u_xlat6);
    if(u_xlatb6){
        u_xlati6 = u_xlati3 * 0x2400;
        u_xlati0 = u_xlati0 << 0x1;
        u_xlati0 = int(mtl_ThreadIDInGroup.x) * 0x2 + u_xlati0;
        u_xlati0 = u_xlati3 * 0x2400 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = u_xlati0 + 0x6000;
        u_xlat0.x = asfloat(attributeBuffer[(u_xlati0 >> 2) + 0]);
        if((asuint(u_xlat0.x))!=uint(0)){
            u_xlati0 = asint(u_xlat2.y) * 0x3 + u_xlati6;
            u_xlati0 = u_xlati0 << 0x2;
            u_xlat0.xyz = float3(asfloat(attributeBuffer[(u_xlati0 >> 2) + 0]), asfloat(attributeBuffer[(u_xlati0 >> 2) + 1]), asfloat(attributeBuffer[(u_xlati0 >> 2) + 2]));
            u_xlat0.xyz = u_xlat0.xyz + (-Globals._WorldSpaceCameraPos.xyzx.xyz);
            u_xlat2.x = dot(u_xlat0.xyz, u_xlat0.xyz);
            u_xlati1.y = 0x4;
            u_xlati0 = atomic_fetch_add_explicit(reinterpret_cast<device atomic_int *>(&outputBuffer0[u_xlati1.x].value[u_xlati1.y >> 2]), 0x1, memory_order::memory_order_relaxed);
            u_xlati3 = u_xlati1.x * 0x5dc + asint(updateParamsConst.instancingConstants.z);
            u_xlati0 = u_xlati3 + u_xlati0;
            outputBuffer0[u_xlati0].value[(0x0 >> 2)] = asuint(u_xlat2.x);
            outputBuffer0[u_xlati0].value[(0x0 >> 2) + 1] = asuint(u_xlat2.y);
        }
    }
    return;
}
