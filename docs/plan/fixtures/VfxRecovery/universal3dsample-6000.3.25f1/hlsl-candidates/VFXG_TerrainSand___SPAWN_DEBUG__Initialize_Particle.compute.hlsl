#pragma kernel CSMain

struct initParamsConst_Type
{
    uint dispatchWidth;
    float4 instancingConstants;
    uint2 instancingBufferOffsets;
};

struct instancingPrefixSum_Type
{
    uint value[1];
};

struct instancingIndirectAndActiveIndirect_Type
{
    uint value[1];
};

struct deadList_Type
{
    uint value[1];
};

cbuffer CB_initParamsConst : register(b2)
{
    initParamsConst_Type initParamsConst;
};
Texture2D<float> texture_a : register(t0);

[numthreads(64,1,1)]
void CSMain(uint3 mtl_ThreadGroupID : SV_GroupID, uint3 mtl_ThreadIDInGroup : SV_GroupThreadID)
{
float3 u_xlat0;
    int u_xlati0;
    uint u_xlatu0;
    float2 u_xlat1;
    uint u_xlatu1;
    bool2 u_xlatb1;
    float3 u_xlat2;
    int u_xlati2;
    uint4 u_xlatu3;
    float u_xlat4;
    int u_xlati4;
    uint u_xlatu4;
    bool u_xlatb4;
    int u_xlati5;
    float2 u_xlat8;
    int u_xlati8;
    int u_xlati9;
    uint u_xlatu9;
    bool u_xlatb9;
    float u_xlat12;
    int u_xlati12;
    u_xlati0 = int(mtl_ThreadGroupID.x) * 0x40 + int(mtl_ThreadIDInGroup.x);
    u_xlati4 = int(mtl_ThreadGroupID.y) * int(initParamsConst.dispatchWidth);
    u_xlati4 = u_xlati4 << 0x6;
    u_xlatu0 = uint(u_xlati4) + uint(u_xlati0);
    u_xlati4 = asint(initParamsConst.instancingConstants.w) + asint(initParamsConst.instancingConstants.x);
    u_xlat4 = asfloat(u_xlati4 + int(0xffffffffu));
    u_xlat8.x = initParamsConst.instancingConstants.w;
    u_xlat8.y = u_xlat4;
    while(true){
        u_xlatb1.x = asuint(u_xlat8.x)>=asuint(u_xlat8.y);
        if(u_xlatb1.x){break;}
        u_xlatu1 = asuint(u_xlat8.y) + asuint(u_xlat8.x);
        u_xlat1.y = asfloat(u_xlatu1 >> 0x1u);
        u_xlatu9 = instancingPrefixSum[asint(u_xlat1.y)].value[(0x0 >> 2) + 0];
        u_xlatb9 = u_xlatu0<u_xlatu9;
        if(u_xlatb9){
            u_xlat1.x = u_xlat8.x;
            u_xlat8.xy = u_xlat1.xy;
        } else {
            u_xlat8.x = asfloat(asint(u_xlat1.y) + 0x1);
        }
    }
    u_xlatb4 = asuint(initParamsConst.instancingConstants.w)<asuint(u_xlat8.x);
    if(u_xlatb4){
        u_xlati12 = asint(u_xlat8.x) + int(0xffffffffu);
        u_xlati12 = int(instancingPrefixSum[u_xlati12].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati12 = 0x0;
    }
    u_xlatu0 = (-uint(u_xlati12)) + u_xlatu0;
    u_xlatb1.xy = (asuint(initParamsConst.instancingConstants.xy)<asuint(initParamsConst.instancingConstants.yz));
    if(u_xlatb1.x){
        u_xlati12 = asint(u_xlat8.x) + int(initParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlat12 = asfloat(instancingIndirectAndActiveIndirect[u_xlati12].value[(0x0 >> 2) + 0]);
    } else {
        u_xlat12 = u_xlat8.x;
    }
    if(u_xlatb1.y){
        u_xlat1.x = asfloat(instancingIndirectAndActiveIndirect[asint(u_xlat12)].value[(0x0 >> 2) + 0]);
    } else {
        u_xlat1.x = u_xlat12;
    }
    u_xlatu9 = instancingPrefixSum[asint(u_xlat8.x)].value[(0x0 >> 2) + 0];
    if(u_xlatb4){
        u_xlati4 = asint(u_xlat8.x) + int(0xffffffffu);
        u_xlati4 = int(instancingPrefixSum[u_xlati4].value[(0x0 >> 2) + 0]);
        u_xlatu9 = (-uint(u_xlati4)) + u_xlatu9;
    }
    u_xlati4 = asint(u_xlat1.x) + asint(initParamsConst.instancingConstants.z);
    u_xlatu4 = deadList[u_xlati4].value[(0x0 >> 2) + 0];
    u_xlatu4 = min(u_xlatu4, u_xlatu9);
    u_xlatb4 = u_xlatu0<u_xlatu4;
    if(u_xlatb4){
        u_xlati4 = asint(u_xlat12) * 0x30 + 0x8;
        u_xlat4 = asfloat(graphValuesBuffer[(u_xlati4 >> 2) + 0]);
        u_xlati8 = asint(u_xlat12) * 0x30 + 0x1c;
        u_xlat2.xyz = float3(asfloat(graphValuesBuffer[(u_xlati8 >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati8 >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati8 >> 2) + 2]));
        u_xlati0 = asint(u_xlat4) + int(u_xlatu0);
        u_xlatu0 = asuint(u_xlat2.x) ^ uint(u_xlati0);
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
        u_xlat0.x = u_xlat0.x * 503.0;
        u_xlatu0 = uint(u_xlat0.x);
        {
            uint quo = u_xlatu0 / asuint(u_xlat2.y);
            u_xlatu4 = quo;
        }
        u_xlatu0 = (-u_xlatu4) * asuint(u_xlat2.y) + u_xlatu0;
        {
            uint quo = u_xlatu0 / asuint(u_xlat2.z);
            u_xlatu3.y = quo;
        }
        u_xlatu3.x = (-u_xlatu3.y) * asuint(u_xlat2.z) + u_xlatu0;
        u_xlatu3.z = uint(0x0u);
        u_xlatu3.w = uint(0x0u);
        u_xlat0.xyz = texture_a.Load(int3(u_xlatu3.xy, u_xlatu3.w)).xyz;
        u_xlat0.xyz = u_xlat0.xyz + float3(0.0, 0.0, -157.440002);
        u_xlat1.y = 0.0;
        u_xlati2 = atomic_fetch_add_explicit(reinterpret_cast<device atomic_uint *>(&deadList[asuint(u_xlat1.x)].value[asuint(u_xlat1.y) >> 2u]), int(0xffffffffu), memory_order::memory_order_relaxed);
        u_xlati12 = u_xlati2 + int(0xffffffffu);
        u_xlati5 = asint(initParamsConst.instancingConstants.z) << 0x1;
        u_xlati9 = asint(u_xlat1.x) * 0x2400;
        u_xlati5 = asint(u_xlat1.x) * 0x5dc + u_xlati5;
        u_xlati12 = u_xlati12 + u_xlati5;
        u_xlati12 = int(deadList[u_xlati12].value[(0x0 >> 2) + 0]);
        u_xlati5 = u_xlati12 * 0x3 + u_xlati9;
        u_xlati5 = u_xlati5 << 0x2;
        attributeBuffer[(u_xlati5 >> 2)] = asuint(u_xlat0.x);
        attributeBuffer[(u_xlati5 >> 2) + 1] = asuint(u_xlat0.y);
        attributeBuffer[(u_xlati5 >> 2) + 2] = asuint(u_xlat0.z);
        u_xlati0 = asint(u_xlat1.x) * 0x2400 + u_xlati12;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = u_xlati0 + 0x4800;
        attributeBuffer[(u_xlati0 >> 2)] = 0x3f800000u;
        u_xlati0 = u_xlati12 << 0x1;
        u_xlati0 = asint(u_xlat1.x) * 0x2400 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = u_xlati0 + 0x6000;
        attributeBuffer[(u_xlati0 >> 2)] = uint(0x1u);
        attributeBuffer[(u_xlati0 >> 2) + 1] = uint(0x0u);
    }
    return;
}
