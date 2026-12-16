Shader "Shader Graphs/WaterSurface_Graph" {
	Properties {
		_Water_Color ("Water Color", Vector) = (0,0,0,0)
		_Smoothness ("Smoothness", Range(0, 1)) = 0
		_Alpha ("Alpha", Float) = 0
		_Reflection_Strength ("Reflection Strength", Float) = 1
		_Noise_Tiling ("Noise Tiling", Vector) = (1,1,0,0)
		_Flow_Density ("Flow Density", Float) = 0
		_Foam_Color ("Foam Color", Vector) = (1,0.9494789,0.664151,0)
		_Foam_Strength ("Foam Strength", Float) = 0.5
		_Foam_Distance ("Foam Distance", Float) = 0.3
		[NoScaleOffset] _Normal_Map ("Normal Map", 2D) = "white" {}
		_Normal_Strength ("Normal Strength", Float) = 0
		_Normal_Tiling ("Normal Tiling", Vector) = (1,1,0,0)
		_Normal_Tiling_2 ("Normal Tiling 2", Vector) = (1,1,0,0)
		_Normal_speed ("Normal speed", Float) = 20
		_Water_Trail_Tiling ("Water Trail Tiling", Vector) = (2,5,0,0)
		_Water_Trail_Mask ("Water Trail Mask", Float) = 1.19
		_Water_Trail_Strength ("Water Trail Strength", Range(0, 1)) = 0
		_Water_Trail_Color ("Water Trail Color", Vector) = (0,0,0,0)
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