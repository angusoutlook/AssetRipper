#pragma kernel CSMain

struct initParamsConst_Type
{
    uint dispatchWidth;
    float4 instancingConstants;
    uint2 instancingBufferOffsets;
};

struct spawnBuffer_Type
{
    uint value[1];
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
SamplerState samplertexture_e : register(s0);
Texture2D<float> texture_a : register(t0);
Texture2D<float> texture_e : register(t1);

[numthreads(64,1,1)]
void CSMain(uint3 mtl_ThreadGroupID : SV_GroupID, uint3 mtl_ThreadIDInGroup : SV_GroupThreadID)
{
int u_xlati0;
    uint u_xlatu0;
    float2 u_xlat1;
    int3 u_xlati1;
    uint u_xlatu1;
    bool2 u_xlatb1;
    float3 u_xlat2;
    int4 u_xlati2;
    float3 u_xlat3;
    int u_xlati3;
    float3 u_xlat4;
    float4 u_xlat5;
    float3 u_xlat6;
    int4 u_xlati6;
    float4 u_xlat7;
    float4 u_xlat8;
    float4 u_xlat9;
    float3 u_xlat10;
    uint4 u_xlatu10;
    float4 u_xlat11;
    uint2 u_xlatu11;
    float4 u_xlat12;
    float3 u_xlat13;
    int2 u_xlati13;
    uint u_xlatu13;
    bool u_xlatb13;
    int u_xlati14;
    float3 u_xlat20;
    float2 u_xlat26;
    int u_xlati26;
    uint u_xlatu26;
    float2 u_xlat27;
    int u_xlati27;
    uint2 u_xlatu27;
    bool u_xlatb27;
    float u_xlat39;
    int u_xlati39;
    uint u_xlatu39;
    bool u_xlatb39;
    int u_xlati40;
    uint u_xlatu40;
    float u_xlat41;
    uint u_xlatu41;
    bool u_xlatb41;
    float4 TempArray0[3];
    float4 TempArray1[3];
    u_xlati0 = int(mtl_ThreadGroupID.x) * 0x40 + int(mtl_ThreadIDInGroup.x);
    u_xlati13.x = int(mtl_ThreadGroupID.y) * int(initParamsConst.dispatchWidth);
    u_xlati13.x = u_xlati13.x << 0x6;
    u_xlatu0 = uint(u_xlati13.x) + uint(u_xlati0);
    u_xlati13.x = asint(initParamsConst.instancingConstants.w) + asint(initParamsConst.instancingConstants.x);
    u_xlat13.x = asfloat(u_xlati13.x + int(0xffffffffu));
    u_xlat26.x = initParamsConst.instancingConstants.w;
    u_xlat26.y = u_xlat13.x;
    while(true){
        u_xlatb1.x = asuint(u_xlat26.x)>=asuint(u_xlat26.y);
        if(u_xlatb1.x){break;}
        u_xlatu1 = asuint(u_xlat26.y) + asuint(u_xlat26.x);
        u_xlat1.y = asfloat(u_xlatu1 >> 0x1u);
        u_xlatu27.x = instancingPrefixSum[asint(u_xlat1.y)].value[(0x0 >> 2) + 0];
        u_xlatb27 = u_xlatu0<u_xlatu27.x;
        if(u_xlatb27){
            u_xlat1.x = u_xlat26.x;
            u_xlat26.xy = u_xlat1.xy;
        } else {
            u_xlat26.x = asfloat(asint(u_xlat1.y) + 0x1);
        }
    }
    u_xlatb13 = asuint(initParamsConst.instancingConstants.w)<asuint(u_xlat26.x);
    if(u_xlatb13){
        u_xlati39 = asint(u_xlat26.x) + int(0xffffffffu);
        u_xlati39 = int(instancingPrefixSum[u_xlati39].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati39 = 0x0;
    }
    u_xlatu0 = (-uint(u_xlati39)) + u_xlatu0;
    u_xlatb1.xy = (asuint(initParamsConst.instancingConstants.xy)<asuint(initParamsConst.instancingConstants.yz));
    if(u_xlatb1.x){
        u_xlati39 = asint(u_xlat26.x) + int(initParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlat39 = asfloat(instancingIndirectAndActiveIndirect[u_xlati39].value[(0x0 >> 2) + 0]);
    } else {
        u_xlat39 = u_xlat26.x;
    }
    if(u_xlatb1.y){
        u_xlat1.x = asfloat(instancingIndirectAndActiveIndirect[asint(u_xlat39)].value[(0x0 >> 2) + 0]);
    } else {
        u_xlat1.x = u_xlat39;
    }
    u_xlati27 = int(spawnBuffer[asint(u_xlat39)].value[(0x0 >> 2) + 0]);
    if((asuint(u_xlat39))!=uint(0)){
        u_xlati40 = asint(u_xlat39) + int(0xffffffffu);
        u_xlati40 = int(spawnBuffer[u_xlati40].value[(0x0 >> 2) + 0]);
        u_xlati27 = (-u_xlati40) + u_xlati27;
    }
    u_xlatu40 = instancingPrefixSum[asint(u_xlat26.x)].value[(0x0 >> 2) + 0];
    if(u_xlatb13){
        u_xlati13.x = asint(u_xlat26.x) + int(0xffffffffu);
        u_xlati13.x = int(instancingPrefixSum[u_xlati13.x].value[(0x0 >> 2) + 0]);
        u_xlatu40 = (-uint(u_xlati13.x)) + u_xlatu40;
    }
    u_xlati13.x = asint(u_xlat1.x) + asint(initParamsConst.instancingConstants.z);
    u_xlatu13 = deadList[u_xlati13.x].value[(0x0 >> 2) + 0];
    u_xlatu13 = min(u_xlatu13, u_xlatu40);
    u_xlatb13 = u_xlatu0<u_xlatu13;
    if(u_xlatb13){
        u_xlati13.x = asint(u_xlat39) * 0x170 + 0x4;
        u_xlat13.xy = float2(asfloat(graphValuesBuffer[(u_xlati13.x >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati13.x >> 2) + 1]));
        u_xlati2 = asint(float4(u_xlat39)) * int4(0x170, 0x170, 0x170, 0x170) + int4(0x10, 0x20, 0x30, 0xf0);
        u_xlat3.xyz = float3(asfloat(graphValuesBuffer[(u_xlati2.x >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati2.x >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati2.x >> 2) + 2]));
        u_xlat4.xyz = float3(asfloat(graphValuesBuffer[(u_xlati2.y >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati2.y >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati2.y >> 2) + 2]));
        u_xlat2.xyz = float3(asfloat(graphValuesBuffer[(u_xlati2.z >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati2.z >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati2.z >> 2) + 2]));
        u_xlat5.x = asfloat(graphValuesBuffer[(u_xlati2.w >> 2) + 0]);
        u_xlati40 = u_xlati2.w + 0x8;
        u_xlati6 = asint(float4(u_xlat39)) * int4(0x170, 0x170, 0x170, 0x170) + int4(0x100, 0x110, 0x120, 0x130);
        u_xlat5.yzw = float3(asfloat(graphValuesBuffer[(u_xlati40 >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati40 >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati40 >> 2) + 2]));
        u_xlati40 = u_xlati6.x + 0x8;
        u_xlat7.xy = float2(asfloat(graphValuesBuffer[(u_xlati40 >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati40 >> 2) + 1]));
        u_xlat8 = float4(asfloat(graphValuesBuffer[(u_xlati6.y >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati6.y >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati6.y >> 2) + 2]), asfloat(graphValuesBuffer[(u_xlati6.y >> 2) + 3]));
        u_xlat9 = float4(asfloat(graphValuesBuffer[(u_xlati6.z >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati6.z >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati6.z >> 2) + 2]), asfloat(graphValuesBuffer[(u_xlati6.z >> 2) + 3]));
        u_xlat6.xyz = float3(asfloat(graphValuesBuffer[(u_xlati6.w >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati6.w >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati6.w >> 2) + 2]));
        if((asuint(u_xlat39))!=uint(0)){
            u_xlati39 = asint(u_xlat39) + int(0xffffffffu);
            u_xlati39 = int(spawnBuffer[u_xlati39].value[(0x0 >> 2) + 0]);
        } else {
            u_xlati39 = 0x0;
        }
        u_xlatu27.y = uint(u_xlati39) + asuint(initParamsConst.instancingConstants.y);
        u_xlati27 = u_xlati27 + int(u_xlatu27.y);
        u_xlatu27.x = uint(u_xlati27) + 0xffffffffu;
        u_xlatu10.xy = u_xlatu27.yx;
        while(true){
            u_xlatb41 = u_xlatu10.x>=u_xlatu10.y;
            if(u_xlatb41){break;}
            u_xlatu41 = u_xlatu10.y + u_xlatu10.x;
            u_xlatu11.y = u_xlatu41 >> 0x1u;
            u_xlatu41 = spawnBuffer[u_xlatu11.y].value[(0x0 >> 2) + 0];
            u_xlatb41 = u_xlatu0<u_xlatu41;
            if(u_xlatb41){
                u_xlatu11.x = u_xlatu10.x;
                u_xlatu10.xy = u_xlatu11.xy;
            } else {
                u_xlatu10.x = u_xlatu11.y + 0x1u;
            }
        }
        u_xlati27 = (-int(u_xlatu27.y)) + int(u_xlatu10.x);
        u_xlati39 = u_xlati39 + u_xlati27;
        u_xlati39 = u_xlati39 << 0x2;
        u_xlat39 = asfloat(sourceAttributeBuffer[(u_xlati39 >> 2) + 0]);
        u_xlati0 = asint(u_xlat13.y) + int(u_xlatu0);
        u_xlatu13 = asuint(u_xlat13.x) ^ uint(u_xlati0);
        u_xlati26 = int(u_xlatu13 ^ 0x3du);
        u_xlatu13 = u_xlatu13 >> 0x10u;
        u_xlati13.x = int(u_xlatu13 ^ uint(u_xlati26));
        u_xlatu13 = uint(u_xlati13.x) * 0x9u;
        u_xlatu26 = u_xlatu13 >> 0x4u;
        u_xlati13.x = int(u_xlatu26 ^ u_xlatu13);
        u_xlatu13 = uint(u_xlati13.x) * 0x27d4eb2du;
        u_xlatu26 = u_xlatu13 >> 0xfu;
        u_xlati13.x = int(u_xlatu26 ^ u_xlatu13);
        u_xlatu13 = 0x19660du * uint(u_xlati13.x) + 0x3c6ef35fu;
        u_xlatu26 = u_xlatu13 >> 0x9u;
        u_xlat26.x = asfloat(int(u_xlatu26) + 0x3f800000);
        u_xlat26.x = u_xlat26.x + -1.0;
        u_xlat26.x = mad(u_xlat26.x, 2.0, 6.0);
        u_xlatu39 = uint(u_xlat39);
        {
            uint quo = u_xlatu39 / asuint(u_xlat5.z);
            u_xlatu27.x = quo;
        }
        u_xlatu39 = (-u_xlatu27.x) * asuint(u_xlat5.z) + u_xlatu39;
        {
            uint quo = u_xlatu39 / asuint(u_xlat7.y);
            u_xlatu10.y = quo;
        }
        u_xlatu10.x = (-u_xlatu10.y) * asuint(u_xlat7.y) + u_xlatu39;
        u_xlatu10.z = uint(0x0u);
        u_xlatu10.w = uint(0x0u);
        u_xlat27.xy = texture_a.Load(int3(u_xlatu10.xy, u_xlatu10.w)).xz;
        u_xlat27.xy = u_xlat27.xy + float2(0.0, -157.440002);
        u_xlatu13 = 0x19660du * u_xlatu13 + 0x3c6ef35fu;
        u_xlatu39 = u_xlatu13 >> 0x9u;
        u_xlat39 = asfloat(int(u_xlatu39) + 0x3f800000);
        u_xlat39 = u_xlat39 + -1.0;
        u_xlat39 = rsqrt(u_xlat39);
        u_xlat39 = float(1.0) / u_xlat39;
        u_xlatu13 = 0x19660du * u_xlatu13 + 0x3c6ef35fu;
        u_xlatu13 = u_xlatu13 >> 0x9u;
        u_xlat13.x = asfloat(int(u_xlatu13) + 0x3f800000);
        u_xlat13.x = u_xlat13.x + -1.0;
        u_xlat13.x = u_xlat13.x * 6.28318548;
        u_xlat10.x = sin(u_xlat13.x);
        u_xlat11.x = cos(u_xlat13.x);
        u_xlatu13 = asuint(u_xlat8.w) ^ uint(u_xlati0);
        u_xlatu41 = u_xlatu13 >> 0x10u;
        u_xlati13.x = int(u_xlatu13 ^ u_xlatu41);
        u_xlatu13 = uint(u_xlati13.x) * 0x45d9f3bu;
        u_xlatu41 = u_xlatu13 >> 0x10u;
        u_xlati13.x = int(u_xlatu13 ^ u_xlatu41);
        u_xlatu13 = uint(u_xlati13.x) * 0x45d9f3bu;
        u_xlatu41 = u_xlatu13 >> 0x10u;
        u_xlatu13 = u_xlatu13 ^ u_xlatu41;
        u_xlatu13 = u_xlatu13 >> 0x9u;
        u_xlat13.x = asfloat(int(u_xlatu13) + 0x3f800000);
        u_xlat13.x = u_xlat13.x + -1.0;
        u_xlat13.x = mad(u_xlat13.x, 1.5, 5.0);
        u_xlat41 = u_xlat13.x * 0.99999994;
        u_xlat10.y = u_xlat11.x;
        u_xlat20.xz = float2(u_xlat39) * u_xlat10.xy;
        u_xlat10.x = u_xlat13.x * u_xlat20.x;
        u_xlat10.z = u_xlat41 * u_xlat20.z;
        u_xlat10.xz = u_xlat27.xy + u_xlat10.xz;
        u_xlat13.xz = (-u_xlat5.xy) + u_xlat10.xz;
        u_xlat7.z = u_xlat5.w;
        u_xlat13.xz = u_xlat13.xz / u_xlat7.zx;
        u_xlat13.x = texture_e.SampleLevel(samplertexture_e, u_xlat13.xz, 0.0).w;
        u_xlat10.y = (-u_xlat13.x);
        u_xlatu13 = asuint(u_xlat9.w) ^ uint(u_xlati0);
        u_xlatu39 = u_xlatu13 >> 0x10u;
        u_xlati13.x = int(u_xlatu13 ^ u_xlatu39);
        u_xlatu13 = uint(u_xlati13.x) * 0x45d9f3bu;
        u_xlatu39 = u_xlatu13 >> 0x10u;
        u_xlati13.x = int(u_xlatu13 ^ u_xlatu39);
        u_xlatu13 = uint(u_xlati13.x) * 0x45d9f3bu;
        u_xlatu39 = u_xlatu13 >> 0x10u;
        u_xlatu13 = u_xlatu13 ^ u_xlatu39;
        u_xlatu13 = u_xlatu13 >> 0x9u;
        u_xlat13.x = asfloat(int(u_xlatu13) + 0x3f800000);
        u_xlat13.x = u_xlat13.x + -1.0;
        u_xlat13.x = mad(u_xlat13.x, 9.80000019, 0.200000003);
        u_xlat5.xyz = u_xlat8.xyz * u_xlat13.xxx;
        u_xlat7 = u_xlat9.xzyx + u_xlat10.xzyx;
        TempArray0[0].xy = float2(0.0, 0.0);
        TempArray0[1].xy = float2(0.0, 0.0);
        TempArray0[2].xy = float2(0.0, 0.0);
        u_xlat9 = u_xlat7 + float4(100.0, 100.0, 200.0, 200.0);
        TempArray1[0].xy = u_xlat7.yz;
        TempArray1[1].xy = u_xlat9.xy;
        TempArray1[2].xy = u_xlat9.zw;
        u_xlati13.x = 0x0;
        while(true){
            u_xlatb39 = u_xlati13.x>=0x3;
            if(u_xlatb39){break;}
            u_xlat27.xy = TempArray1[u_xlati13.x].xy;
            u_xlat7.xy = u_xlat27.xy * float2(0.100000001, 0.100000001);
            u_xlat7.xy = floor(u_xlat7.xy);
            u_xlat9 = mad(u_xlat27.xyxy, float4(0.100000001, 0.100000001, 0.100000001, 0.100000001), (-u_xlat7.xyxy));
            u_xlat7.zw = u_xlat7.xy + float2(1.0, 1.0);
            u_xlat11 = u_xlat7 * float4(0.0140845068, 0.0140845068, 0.0140845068, 0.0140845068);
            u_xlat11 = floor(u_xlat11);
            u_xlat7 = mad((-u_xlat11), float4(71.0, 71.0, 71.0, 71.0), u_xlat7);
            u_xlat7 = u_xlat7 + float4(26.0, 161.0, 26.0, 161.0);
            u_xlat7 = u_xlat7 * u_xlat7;
            u_xlat7 = u_xlat7.yyww * u_xlat7.xzxz;
            u_xlat7 = u_xlat7 * float4(0.00105137471, 0.00105137471, 0.00105137471, 0.00105137471);
            u_xlat7 = frac(u_xlat7);
            u_xlat11 = u_xlat9.zwzw * u_xlat9.zwzw;
            u_xlat12 = mad(u_xlat9.zwzw, float4(6.0, 6.0, 0.0, 0.0), float4(-15.0, -15.0, 30.0, 30.0));
            u_xlat12 = mad(u_xlat9.zwzw, u_xlat12, float4(10.0, 10.0, -60.0, -60.0));
            u_xlat9 = mad(u_xlat9, u_xlat12, float4(0.0, 0.0, 30.0, 30.0));
            u_xlat9 = u_xlat9 * u_xlat11;
            u_xlat11 = (-u_xlat7.xyxz) + u_xlat7.zwyw;
            u_xlat7 = mad(u_xlat9.yyxx, u_xlat11, u_xlat7.xyxz);
            u_xlat27.xy = (-u_xlat7.xz) + u_xlat7.yw;
            u_xlat7.xy = TempArray0[u_xlati13.x].xy;
            u_xlat27.xy = mad(u_xlat27.xy, u_xlat9.zw, u_xlat7.xy);
            TempArray0[u_xlati13.x].xy = u_xlat27.xy;
            u_xlati13.x = u_xlati13.x + 0x1;
        }
        u_xlat13.x = TempArray0[2].x;
        u_xlat39 = TempArray0[1].y;
        u_xlat7.x = (-u_xlat39) + u_xlat13.x;
        u_xlat13.x = TempArray0[0].x;
        u_xlat39 = TempArray0[2].y;
        u_xlat7.y = (-u_xlat39) + u_xlat13.x;
        u_xlat13.x = TempArray0[1].x;
        u_xlat39 = TempArray0[0].y;
        u_xlat7.z = (-u_xlat39) + u_xlat13.x;
        u_xlat9.xyz = u_xlat7.xyz * float3(8.5, 8.5, 8.5);
        u_xlat13.xz = u_xlat9.yz * u_xlat9.yz;
        u_xlat13.x = u_xlat13.x + u_xlat13.z;
        u_xlat13.x = mad(u_xlat9.x, u_xlat9.x, u_xlat13.x);
        u_xlat13.x = rsqrt(u_xlat13.x);
        u_xlat9.xyz = u_xlat13.xxx * u_xlat9.xyz;
        u_xlat13.xz = u_xlat8.yz * u_xlat9.yz;
        u_xlat13.x = u_xlat13.x + u_xlat13.z;
        u_xlat13.x = mad(u_xlat9.x, u_xlat8.x, u_xlat13.x);
        u_xlat13.x = clamp(u_xlat13.x, 0.0f, 1.0f);
        u_xlat7.xyz = mad(u_xlat7.xyz, float3(8.5, 8.5, 8.5), (-u_xlat5.xyz));
        u_xlat5.xyz = mad(u_xlat13.xxx, u_xlat7.xyz, u_xlat5.xyz);
        u_xlat5.xyz = u_xlat6.xyz * u_xlat5.xyz;
        u_xlat4.xyz = u_xlat4.xyz * u_xlat5.yyy;
        u_xlat3.xyz = mad(u_xlat3.xyz, u_xlat5.xxx, u_xlat4.xyz);
        u_xlat2.xyz = mad(u_xlat2.xyz, u_xlat5.zzz, u_xlat3.xyz);
        u_xlat1.y = 0.0;
        u_xlati3 = atomic_fetch_add_explicit(reinterpret_cast<device atomic_uint *>(&deadList[asuint(u_xlat1.x)].value[asuint(u_xlat1.y) >> 2u]), int(0xffffffffu), memory_order::memory_order_relaxed);
        u_xlati13.x = u_xlati3 + int(0xffffffffu);
        u_xlati39 = asint(initParamsConst.instancingConstants.z) << 0x1;
        u_xlati14 = asint(u_xlat1.x) * 0x3c00;
        u_xlati39 = asint(u_xlat1.x) * 0x5dc + u_xlati39;
        u_xlati13.x = u_xlati39 + u_xlati13.x;
        u_xlati13.x = int(deadList[u_xlati13.x].value[(0x0 >> 2) + 0]);
        u_xlati39 = asint(u_xlat1.x) * 0x3c00 + u_xlati13.x;
        u_xlati39 = u_xlati39 << 0x2;
        attributeBuffer[(u_xlati39 >> 2)] = asuint(u_xlat26.x);
        u_xlati26 = u_xlati13.x << 0x2;
        u_xlati26 = asint(u_xlat1.x) * 0x3c00 + u_xlati26;
        u_xlati26 = u_xlati26 << 0x2;
        u_xlati1.xz = int2(u_xlati26) + int2(0x1800, 0x180c);
        attributeBuffer[(u_xlati1.x >> 2)] = asuint(u_xlat10.x);
        attributeBuffer[(u_xlati1.x >> 2) + 1] = asuint(u_xlat10.y);
        attributeBuffer[(u_xlati1.x >> 2) + 2] = asuint(u_xlat10.z);
        u_xlati13.x = u_xlati13.x * 0x3 + u_xlati14;
        u_xlati13.x = u_xlati13.x << 0x2;
        u_xlati13.x = u_xlati13.x + 0x7800;
        attributeBuffer[(u_xlati13.x >> 2)] = asuint(u_xlat2.x);
        attributeBuffer[(u_xlati13.x >> 2) + 1] = asuint(u_xlat2.y);
        attributeBuffer[(u_xlati13.x >> 2) + 2] = asuint(u_xlat2.z);
        u_xlati13.xy = int2(u_xlati39) + int2(0xc000, 0xd800);
        attributeBuffer[(u_xlati13.x >> 2)] = uint(u_xlati0);
        attributeBuffer[(u_xlati1.z >> 2)] = 0x1u;
        attributeBuffer[(u_xlati13.y >> 2)] = 0x0u;
    }
    return;
}
