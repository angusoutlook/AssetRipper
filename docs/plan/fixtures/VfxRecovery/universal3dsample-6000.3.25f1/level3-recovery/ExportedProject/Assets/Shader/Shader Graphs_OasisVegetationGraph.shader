Shader "Shader Graphs/OasisVegetationGraph" {
	Properties {
		[NoScaleOffset] _ColorMap ("ColorMap", 2D) = "white" {}
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[NoScaleOffset] [Normal] _NormalMap ("NormalMap", 2D) = "bump" {}
		[NoScaleOffset] _ExtraMap ("ExtraMap", 2D) = "white" {}
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_AO_Intensity ("AO Intensity", Range(0, 1)) = 1
		[NoScaleOffset] _SubsurfaceMap ("SubsurfaceMap", 2D) = "white" {}
		[ToggleUI] _AO_SSS_Enabled ("AO SSS Enabled", Float) = 0
		[ToggleUI] _WindQuality ("Wind Enabled", Float) = 1
		[ToggleUI] _SSS_Enabled ("SSS Enabled", Float) = 0
		_Ambient_SSS_Intensity ("Ambient SSS Intensity", Range(0, 1)) = 0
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