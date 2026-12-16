Shader "URP Sample/Cockpit/Planet" {
	Properties {
		_ColorA ("ColorA", Vector) = (0.05647027,0.4433962,0.1095209,0)
		_ColorB ("ColorB", Vector) = (0.2287736,0.5065687,0.9150943,0)
		_ShadowFilter ("ShadowFilter", Vector) = (0.2924528,0.03448736,0.03448736,0)
		_Noise_Bias ("Noise Bias", Float) = 0.4
		_Noise_Scale ("Noise Scale", Vector) = (8,8,0,0)
		[ToggleUI] _Detail_Noise ("Detail Noise", Float) = 0
		_RimColor ("RimColor", Vector) = (0,0,0,0)
		_RimWidth ("RimWidth", Float) = 0
		_RimThickness ("RimThickness", Float) = 0.4
		[NoScaleOffset] _SampleTexture2D_e838d056d9bf40aea46f83039325659e_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _Texture2DAsset_ed5845bdef6b4ba39ae420b153b33345_Out_0_Texture2D ("Texture2D", 2D) = "white" {}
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