Shader "Shader Graphs/Water" {
	Properties {
		_Metallic ("Metallic", Range(0, 1)) = 0
		[NoScaleOffset] [Normal] _Normal_Map ("Normal Map", 2D) = "bump" {}
		_NormalTiling1 ("NormalTiling1", Float) = 0.0025
		_NormalTiling2 ("NormalTiling2", Float) = 0.01
		_NormalMapStrength ("NormalMapStrength", Range(0, 1)) = 0.2
		_OffsetSpeed ("OffsetSpeed", Float) = 0.2
		[NoScaleOffset] _Blend_Map ("Blend Map", 2D) = "white" {}
		_BlendTiling ("BlendTiling", Float) = 0
		_BlendOffsetSpeed ("BlendOffsetSpeed", Vector) = (0,0,0,0)
		_RefractionFade ("RefractionFade", Vector) = (2.3,17.78,0,0)
		_RefractionIntensity ("RefractionIntensity", Range(0, 5)) = 0
		_EdgeFade ("EdgeFade", Range(0, 1)) = 0.2
		_EdgeColor ("EdgeColor", Vector) = (0,0.7647791,1,0)
		_WaterDepthRange ("WaterDepthRange", Vector) = (0,0,0,0)
		_ColorBright ("ColorBright", Vector) = (0.1137255,0.4789602,0.6235294,0)
		_ColorDeep ("ColorDeep", Vector) = (0.09545213,0.3113208,0.256497,0)
		_ColorAlpha ("ColorAlpha", Range(0, 1)) = 0
		[HideInInspector] _WorkflowMode ("_WorkflowMode", Float) = 1
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 0
		[HideInInspector] _ReceiveShadows ("_ReceiveShadows", Float) = 1
		[HideInInspector] _Surface ("_Surface", Float) = 1
		[HideInInspector] _Blend ("_Blend", Float) = 0
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 0
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("_SrcBlendAlpha", Float) = 1
		[HideInInspector] _DstBlendAlpha ("_DstBlendAlpha", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 0
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 2
		[HideInInspector] _AlphaToMask ("_AlphaToMask", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}