#pragma kernel CSMain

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

cbuffer CB_updateParamsConst : register(b2)
{
    updateParamsConst_Type updateParamsConst;
};
SamplerState samplertexture_a : register(s0);
Texture2D<float> texture_a : register(t0);

[numthreads(64,1,1)]
void CSMain(uint3 mtl_ThreadGroupID : SV_GroupID, uint3 mtl_ThreadIDInGroup : SV_GroupThreadID)
{
int u_xlati0;
    uint u_xlatu0;
    int2 u_xlati1;
    int2 u_xlati2;
    float4 u_xlat3;
    float3 u_xlat4;
    float2 u_xlat5;
    int4 u_xlati5;
    float2 u_xlat6;
    float4 u_xlat7;
    int4 u_xlati7;
    bool3 u_xlatb7;
    float4 u_xlat8;
    bool4 u_xlatb8;
    float4 u_xlat9;
    float4 u_xlat10;
    float3 u_xlat11;
    float4 u_xlat12;
    bool3 u_xlatb12;
    float3 u_xlat13;
    int u_xlati14;
    uint u_xlatu14;
    bool u_xlatb14;
    int u_xlati28;
    uint u_xlatu28;
    bool2 u_xlatb28;
    int u_xlati29;
    float u_xlat30;
    float2 u_xlat33;
    bool2 u_xlatb33;
    int2 u_xlati34;
    float u_xlat42;
    int u_xlati42;
    bool u_xlatb42;
    float u_xlat43;
    float u_xlat44;
    int u_xlati44;
    bool u_xlatb44;
    float u_xlat46;
    u_xlati0 = int(mtl_ThreadGroupID.x) << 0x6;
    u_xlati14 = int(mtl_ThreadGroupID.y) * int(updateParamsConst.dispatchWidth);
    u_xlati14 = u_xlati14 << 0x6;
    u_xlatu0 = uint(u_xlati14) + uint(u_xlati0);
    {
        uint quo = u_xlatu0 / 0x600u;
        u_xlatu14 = quo;
    }
    u_xlatu28 = asuint(updateParamsConst.instancingConstants.x) + 0xffffffffu;
    u_xlatu14 = min(u_xlatu28, u_xlatu14);
    u_xlati0 = int(u_xlatu14) * int(0xfffffa00u) + int(u_xlatu0);
    u_xlati14 = int(u_xlatu14) + asint(updateParamsConst.instancingConstants.w);
    u_xlatb28.xy = (asuint(updateParamsConst.instancingConstants.xy)<asuint(updateParamsConst.instancingConstants.yz));
    if(u_xlatb28.x){
        u_xlati28 = u_xlati14 + int(updateParamsConst.instancingBufferOffsets.xyxx.x);
        u_xlati14 = int(instancingIndirectAndActiveIndirect[u_xlati28].value[(0x0 >> 2) + 0]);
    }
    if(u_xlatb28.y){
        u_xlati1.x = int(instancingIndirectAndActiveIndirect[u_xlati14].value[(0x0 >> 2) + 0]);
    } else {
        u_xlati1.x = u_xlati14;
    }
    u_xlatu28 = uint(u_xlati0) + mtl_ThreadIDInGroup.x;
    u_xlati42 = u_xlati14 * 0x170;
    u_xlat42 = asfloat(graphValuesBuffer[(u_xlati42 >> 2) + 0]);
    u_xlatb42 = u_xlatu28<asuint(u_xlat42);
    if(u_xlatb42){
        u_xlati42 = u_xlati1.x * 0x3c00;
        u_xlati29 = u_xlati1.x * 0x3c00 + int(u_xlatu28);
        u_xlati29 = u_xlati29 << 0x2;
        u_xlat43 = asfloat(attributeBuffer[(u_xlati29 >> 2) + 0]);
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = int(mtl_ThreadIDInGroup.x) * 0x4 + u_xlati0;
        u_xlati0 = u_xlati1.x * 0x3c00 + u_xlati0;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati2.xy = int2(u_xlati0) + int2(0x1800, 0x180c);
        u_xlat3.xyz = float3(asfloat(attributeBuffer[(u_xlati2.x >> 2) + 0]), asfloat(attributeBuffer[(u_xlati2.x >> 2) + 1]), asfloat(attributeBuffer[(u_xlati2.x >> 2) + 2]));
        u_xlati0 = int(u_xlatu28) * 0x3 + u_xlati42;
        u_xlati0 = u_xlati0 << 0x2;
        u_xlati0 = u_xlati0 + 0x7800;
        u_xlat4.xyz = float3(asfloat(attributeBuffer[(u_xlati0 >> 2) + 0]), asfloat(attributeBuffer[(u_xlati0 >> 2) + 1]), asfloat(attributeBuffer[(u_xlati0 >> 2) + 2]));
        u_xlat42 = asfloat(attributeBuffer[(u_xlati2.y >> 2) + 0]);
        u_xlati29 = u_xlati29 + 0xd800;
        u_xlat30 = asfloat(attributeBuffer[(u_xlati29 >> 2) + 0]);
        if((asuint(u_xlat42))!=uint(0)){
            u_xlati42 = u_xlati14 * 0x170 + 0x13c;
            u_xlat42 = asfloat(graphValuesBuffer[(u_xlati42 >> 2) + 0]);
            u_xlatb44 = u_xlat42!=0.0;
            if(u_xlatb44){
                u_xlati5.xyz = int3(u_xlati14) * int3(0x170, 0x170, 0x170) + int3(0xf0, 0x100, 0x14c);
                u_xlat6.x = asfloat(graphValuesBuffer[(u_xlati5.x >> 2) + 0]);
                u_xlati5.xw = u_xlati5.xy + int2(0x8, 0x8);
                u_xlat6.y = asfloat(graphValuesBuffer[(u_xlati5.x >> 2) + 0]);
                u_xlat5.x = asfloat(graphValuesBuffer[(u_xlati5.y >> 2) + 0]);
                u_xlat5.y = asfloat(graphValuesBuffer[(u_xlati5.w >> 2) + 0]);
                u_xlat44 = asfloat(graphValuesBuffer[(u_xlati5.z >> 2) + 0]);
                u_xlat46 = u_xlat42 * -0.216404259;
                u_xlat46 = exp2(u_xlat46);
                u_xlat4.xyz = float3(u_xlat46) * u_xlat4.xyz;
                if((asuint(u_xlat44))==uint(0)){
                    u_xlati7 = int4(u_xlati14) * int4(0x170, 0x170, 0x170, 0x170) + int4(0x90, 0xa0, 0xb0, 0xc0);
                    u_xlat8.xyz = float3(asfloat(graphValuesBuffer[(u_xlati7.x >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati7.x >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati7.x >> 2) + 2]));
                    u_xlat9.xyz = float3(asfloat(graphValuesBuffer[(u_xlati7.y >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati7.y >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati7.y >> 2) + 2]));
                    u_xlat7.xyz = float3(asfloat(graphValuesBuffer[(u_xlati7.z >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati7.z >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati7.z >> 2) + 2]));
                    u_xlat10.xyz = float3(asfloat(graphValuesBuffer[(u_xlati7.w >> 2) + 0]), asfloat(graphValuesBuffer[(u_xlati7.w >> 2) + 1]), asfloat(graphValuesBuffer[(u_xlati7.w >> 2) + 2]));
                    u_xlat11.xyz = float3(u_xlat42) * u_xlat4.xyz;
                    u_xlat12.xyz = mad(float3(u_xlat42), u_xlat4.xyz, u_xlat3.xyz);
                    u_xlat13.xyz = u_xlat9.xyz * u_xlat12.yyy;
                    u_xlat12.xyw = mad(u_xlat8.xyz, u_xlat12.xxx, u_xlat13.xyz);
                    u_xlat12.xyz = mad(u_xlat7.xyz, u_xlat12.zzz, u_xlat12.xyw);
                    u_xlat12.xyz = u_xlat10.xyz + u_xlat12.xyz;
                    u_xlatb12.xyz = (float3(0.5, 0.5, 0.5)<abs(u_xlat12.xyz));
                    u_xlatb14 = u_xlatb12.y || u_xlatb12.x;
                    u_xlatb14 = u_xlatb12.z || u_xlatb14;
                    if(u_xlatb14){
                        u_xlat12 = u_xlat3.yyyy * u_xlat9.yzxz;
                        u_xlat12 = mad(u_xlat8.yzxz, u_xlat3.xxxx, u_xlat12);
                        u_xlat12 = mad(u_xlat7.yzxz, u_xlat3.zzzz, u_xlat12);
                        u_xlat10 = u_xlat10.yzxz + u_xlat12;
                        u_xlatb12.xyz = (float3(0.5, 0.5, 0.5)>=abs(u_xlat10.zxw));
                        u_xlatb14 = u_xlatb12.y && u_xlatb12.x;
                        u_xlatb14 = u_xlatb12.z && u_xlatb14;
                        if(u_xlatb14){
                            u_xlat9 = u_xlat9.yzxz * u_xlat11.yyyy;
                            u_xlat8 = mad(u_xlat8.yzxz, u_xlat11.xxxx, u_xlat9);
                            u_xlat7 = mad(u_xlat7.yzxz, u_xlat11.zzzz, u_xlat8);
                            u_xlatb8.xyz = (u_xlat7.zxw>=float3(0.0, 0.0, 0.0));
                            u_xlat8.x = (u_xlatb8.x) ? float(1.0) : float(-1.0);
                            u_xlat8.y = (u_xlatb8.y) ? float(1.0) : float(-1.0);
                            u_xlat8.z = (u_xlatb8.z) ? float(1.0) : float(-1.0);
                            u_xlat7 = u_xlat7 * u_xlat8.yzxz;
                            u_xlat7 = max(u_xlat7, float4(9.99999975e-06, 9.99999975e-06, 9.99999975e-06, 9.99999975e-06));
                            u_xlat7 = u_xlat7 * u_xlat8.yzxz;
                            u_xlat8.xyz = mad(u_xlat8.xyz, float3(0.5, 0.5, 0.5), (-u_xlat10.zxw));
                            u_xlat8.xyz = u_xlat8.xyz / u_xlat7.zxw;
                            u_xlat9 = mad(u_xlat8.xxyy, u_xlat7, u_xlat10);
                            u_xlat33.xy = mad(u_xlat8.zz, u_xlat7.zx, u_xlat10.zx);
                            u_xlatb7.xyz = (u_xlat8.xyz>=float3(0.0, 0.0, 0.0));
                            u_xlatb8.xyz = (u_xlat8.xyz<float3(1.0, 1.0, 1.0));
                            u_xlati7.xyz = int3((uint3(u_xlatb7.xyz) * 0xffffffffu) & (uint3(u_xlatb8.xyz) * 0xffffffffu));
                            u_xlatb8 = (abs(u_xlat9)<float4(0.5, 0.5, 0.5, 0.5));
                            u_xlati34.xy = int2((uint2(u_xlatb8.yw) * 0xffffffffu) & (uint2(u_xlatb8.xz) * 0xffffffffu));
                            u_xlati34.xy = int2(uint2(u_xlati34.xy) & uint2(u_xlati7.xy));
                            u_xlatb33.xy = (abs(u_xlat33.xy)<float2(0.5, 0.5));
                            u_xlatb14 = u_xlatb33.y && u_xlatb33.x;
                            u_xlati14 = u_xlatb14 ? u_xlati7.z : int(0);
                            u_xlati44 = int(uint(u_xlati34.y) | uint(u_xlati34.x));
                            u_xlati14 = int(uint(u_xlati14) | uint(u_xlati44));
                        } else {
                            u_xlati14 = int(0xffffffffu);
                        }
                    } else {
                        u_xlati14 = 0x0;
                    }
                    if((uint(u_xlati14))!=uint(0)){
                        u_xlati14 = 0x0;
                    } else {
                        u_xlati14 = int(0xffffffffu);
                    }
                } else {
                    u_xlati14 = int(0xffffffffu);
                }
                u_xlat33.xy = u_xlat3.xz + (-u_xlat6.xy);
                u_xlat5.xy = u_xlat33.xy / u_xlat5.xy;
                u_xlat44 = texture_a.SampleLevel(samplertexture_a, u_xlat5.xy, 0.0).w;
                u_xlat3.w = (-u_xlat44);
                u_xlat3.xyz = mad(u_xlat4.xyz, float3(u_xlat42), u_xlat3.xwz);
                u_xlat30 = u_xlat42 + u_xlat30;
                u_xlatb42 = u_xlat43<u_xlat30;
                if(u_xlatb42){
                    u_xlati14 = 0x0;
                }
            } else {
                u_xlati14 = int(0xffffffffu);
            }
            attributeBuffer[(u_xlati2.x >> 2)] = asuint(u_xlat3.x);
            attributeBuffer[(u_xlati2.x >> 2) + 1] = asuint(u_xlat3.y);
            attributeBuffer[(u_xlati2.x >> 2) + 2] = asuint(u_xlat3.z);
            attributeBuffer[(u_xlati0 >> 2)] = asuint(u_xlat4.x);
            attributeBuffer[(u_xlati0 >> 2) + 1] = asuint(u_xlat4.y);
            attributeBuffer[(u_xlati0 >> 2) + 2] = asuint(u_xlat4.z);
            attributeBuffer[(u_xlati29 >> 2)] = asuint(u_xlat30);
            if((uint(u_xlati14))==uint(0)){
                attributeBuffer[(u_xlati2.y >> 2)] = 0x0u;
                u_xlati1.y = 0x0;
                u_xlati2.x = atomic_fetch_add_explicit(reinterpret_cast<device atomic_int *>(&deadList[u_xlati1.x].value[u_xlati1.y >> 2]), 0x1, memory_order::memory_order_relaxed);
                u_xlati0 = asint(updateParamsConst.instancingConstants.z) << 0x1;
                u_xlati0 = u_xlati1.x * 0x5dc + u_xlati0;
                u_xlati0 = u_xlati0 + u_xlati2.x;
                deadList[u_xlati0].value[(0x0 >> 2)] = u_xlatu28;
            }
        }
    }
    return;
}
