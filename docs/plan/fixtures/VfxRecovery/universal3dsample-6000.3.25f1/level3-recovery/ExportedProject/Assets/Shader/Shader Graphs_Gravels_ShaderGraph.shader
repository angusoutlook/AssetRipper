Shader "Shader Graphs/Gravels_ShaderGraph" {
	Properties {
		[NoScaleOffset] _BaseMap ("BaseMap", 2D) = "white" {}
		[NoScaleOffset] _NormalMap ("NormalMap", 2D) = "white" {}
		[NoScaleOffset] _HeightMap ("HeightMap", 2D) = "white" {}
		[NoScaleOffset] _M_AO_SmoothnessMap ("M_AO_SmoothnessMap", 2D) = "white" {}
		_NormalStrength ("NormalStrength", Float) = 0
		_AOStrength ("AOStrength", Float) = 0
		_TextureScale ("TextureScale", Float) = 0
		[Toggle(_PARALLAX)] _PARALLAX ("Parallax", Float) = 0
		_ParallaxAmplitude ("ParallaxAmplitude", Float) = 2.5
		_ParallaxSteps ("ParallaxSteps", Float) = 3
		_ParallaxLOD ("ParallaxLOD", Float) = 0
		_ParallaxLODThreshold ("ParallaxLODThreshold", Float) = 0
		[NoScaleOffset] _SampleTexture2D_5e2d669d00594920b9ca2630db1cf5f4_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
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