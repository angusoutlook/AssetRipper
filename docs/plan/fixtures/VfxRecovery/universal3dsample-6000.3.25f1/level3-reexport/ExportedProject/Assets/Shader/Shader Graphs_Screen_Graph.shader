Shader "Shader Graphs/Screen_Graph" {
	Properties {
		[NoScaleOffset] _ScreenColor ("ScreenColor", 2D) = "white" {}
		[NoScaleOffset] _TransitionMap ("TransitionMap", 2D) = "white" {}
		_SwitchAnimation ("SwitchAnimation", Range(0, 1)) = 0
		[HDR] _TransitionEdgeColor ("TransitionEdgeColor", Vector) = (2,1.686275,0,0)
		_Pixelation ("Pixelation", Range(0, 1)) = 1
		_MaxPixelation ("MaxPixelation", Float) = 3
		_Exposure ("Exposure", Float) = 1
		_ColorFilter ("ColorFilter", Vector) = (1,1,1,0)
		_MinimumBlackness ("MinimumBlackness", Range(0, 1)) = 0
		[Toggle(_REFLECTION_PROBE_BOX_PROJECTION)] _REFLECTION_PROBE_BOX_PROJECTION ("BoxProjected", Float) = 1
		_Color ("Color", Vector) = (0,0,0,0)
		_LEDPatternResolution ("LEDPatternResolution", Float) = 2000
		[NoScaleOffset] _SampleTexture2D_7993b56c1e704a33b1a41d663b2db587_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _Triplanar_1f79d4637eaa400fa82facc9bcd6a4eb_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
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