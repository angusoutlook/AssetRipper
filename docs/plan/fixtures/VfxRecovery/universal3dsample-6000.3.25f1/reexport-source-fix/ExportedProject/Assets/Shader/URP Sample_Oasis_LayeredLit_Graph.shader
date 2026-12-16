Shader "URP Sample/Oasis/LayeredLit_Graph" {
	Properties {
		[NoScaleOffset] _BaseMap ("BaseMap (Normal XY, Noise, AO)", 2D) = "grey" {}
		[NoScaleOffset] _Cliff_Ramp ("Cliff Ramp (Albedo, Smoothness)", 2D) = "grey" {}
		_ScaleLarge ("Scale", Range(0.01, 0.2)) = 0.06
		_OffsetLarge ("Offset", Vector) = (1,5,0,0)
		[NoScaleOffset] _Vertical_Mask ("Vertical Mask (TNx, TNy, D, AO)", 2D) = "white" {}
		_ScaleVertical ("ScaleVert", Range(1, 50)) = 9
		[NoScaleOffset] _Horizontal_Mask ("Horizontal Mask  (TNx, TNy, D, AO)", 2D) = "white" {}
		_ScaleHorz ("ScaleHorz", Range(0.05, 2)) = 0.5
		[ToggleUI] _EnableTerrainBlending ("Enable", Float) = 0
		[NoScaleOffset] _TerrainData ("TerrainData", 2D) = "white" {}
		_BlendDistance ("BlendDistance", Float) = 0
		_MinimumBlendDistance ("MinimumBlendDistance", Range(0, 1)) = 0
		[NoScaleOffset] _SandAlbedoMap ("SandAlbedoMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _SandNormalMap ("SandNormalMap", 2D) = "bump" {}
		_SandTiling ("SandTiling", Float) = 1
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