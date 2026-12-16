Shader "Shader Graphs/Waterfall_Graph" {
	Properties {
		Vector2_92d1909da0354c988e3e0c9c5f6542ba ("NoiseTiling", Vector) = (1.4,1,0,0)
		_Waterfall_End_Offset ("Waterfall End Offset", Float) = 0
		_Water_Color ("Water Color", Vector) = (0,0,0,0)
		_Water_Surface_Smoothness ("Water Surface Smoothness", Range(0, 1)) = 0
		_Water_Surface_Alpha ("Water Surface Alpha", Range(0, 1)) = 0
		[NoScaleOffset] _Normal_Map ("Normal Map", 2D) = "white" {}
		_Normal_Strength ("Normal Strength", Float) = 0
		_Normal_Tiling ("Normal Tiling", Vector) = (1,1,0,0)
		_Normal_Offset ("Normal Offset", Float) = 2
		_Normal_speed ("Normal speed", Float) = 20
		_Reflection_Strength ("Reflection Strength", Float) = 1
		_WaterFall_Alpha ("WaterFall Alpha", Float) = 0
		_Water_Fall_Speed ("Water Fall Speed", Vector) = (0,0,0,0)
		_Waterfall_Smoothness ("Waterfall Smoothness", Range(0, 1)) = 0
		_Waterfall_Color_1 ("Waterfall Color 1", Vector) = (0,0,0,0)
		_Waterfall_Color_2 ("Waterfall Color 2", Vector) = (0.5849056,0.5849056,0.5849056,0)
		_Waterfall_Foam_Color ("Waterfall Foam Color", Vector) = (0,0,0,0)
		_Waterfall_Foam_Strength ("Waterfall Foam Strength", Float) = 0
		_Waterfall_Foam_Distance ("Waterfall Foam Distance", Range(0, 1)) = 0
		_Foam_Color ("Foam Color", Vector) = (1,0.9494789,0.664151,0)
		_Foam_Strength ("Foam Strength", Float) = 0.5
		_Foam_Distance ("Foam Distance", Float) = 0.3
		_Tiling ("Tiling", Vector) = (2.03,0.62,0,0)
		_Offset ("Offset", Vector) = (0,0,0,0)
		_Noise_Speed ("Noise Speed", Vector) = (0,0,0,0)
		_Color ("Color", Vector) = (0,0,0,0)
		_Float ("Float", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}