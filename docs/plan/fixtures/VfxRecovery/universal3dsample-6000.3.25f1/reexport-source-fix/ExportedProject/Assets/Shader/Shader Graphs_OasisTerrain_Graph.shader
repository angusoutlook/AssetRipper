Shader "Shader Graphs/OasisTerrain_Graph" {
	Properties {
		_Sand_Highlight_Color ("Sand Highlight Color", Vector) = (1,0.8039216,0.5686275,0.7411765)
		_Sand_Dark_Color ("Sand Dark Color", Vector) = (0.4862745,0.2627451,0.07058824,0.7843137)
		_Sand_Smooth_Packed ("Sand Smooth Packed", 2D) = "white" {}
		[NoScaleOffset] _Sand_Harsh_Packed ("Sand Harsh Packed", 2D) = "white" {}
		[NoScaleOffset] _Sand_Footsteps_Packed ("Sand Footsteps Packed", 2D) = "white" {}
		[NoScaleOffset] _Sands_Height ("Sands Height", 2D) = "white" {}
		_SmoothFade ("SmoothFade", Range(0, 1)) = 0
		_Gravels_Color_Smoothness ("Gravels Color Smoothness", 2D) = "white" {}
		[NoScaleOffset] _Gravels_Normal ("Gravels Normal", 2D) = "white" {}
		_Wet_Gravels_Darkening ("Wet Gravels Darkening", Range(0, 1)) = 0
		_Wet_Gravels_Smoothness ("Wet Gravels Smoothness", Range(0, 1)) = 0
		[NoScaleOffset] _Gravels_Height ("Gravels Height", 2D) = "white" {}
		_Gravels_Height_Remap ("Gravels Height Remap", Vector) = (0,1,0,0)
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