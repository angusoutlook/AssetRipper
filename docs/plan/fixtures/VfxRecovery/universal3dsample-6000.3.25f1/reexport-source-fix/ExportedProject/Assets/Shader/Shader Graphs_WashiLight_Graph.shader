Shader "Shader Graphs/WashiLight_Graph" {
	Properties {
		_Color ("Color", Vector) = (0.7372549,0.666602,0.3081726,0.5019608)
		_Intensity ("Intensity", Float) = 1
		_Border_Distance_Fade ("Border Distance Fade", Range(0, 0.5)) = 0.25
		_Fade_Smoothness ("Fade Smoothness", Range(0.01, 8)) = 0.01
		[NoScaleOffset] _PersonsShadowTexture ("PersonsShadowTexture", 2D) = "white" {}
		_Persons_Shadow_Speed ("Persons Shadow Speed", Float) = 0.02
		_Persons_Shadow_Intensity ("Persons Shadow Intensity", Range(0, 1)) = 1
		[NoScaleOffset] _Texture ("Texture", 2D) = "white" {}
		_Texture_Channel ("Texture Channel", Float) = 0
		_World_U ("World U", Vector) = (1,0,0,0)
		_World_V ("World V", Vector) = (0,1,0,0)
		_TilingOffset ("TilingOffset", Vector) = (1,1,0,0)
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