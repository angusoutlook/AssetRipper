Shader "URP Sample/Cockpit/FX/StarBG" {
	Properties {
		[NoScaleOffset] _Stars ("Stars", 2D) = "black" {}
		[HDR] _Galaxy_Primary ("Galaxy Primary", Vector) = (0.4481132,0.8766913,1,0)
		[HDR] _Galaxy_Alt ("Galaxy Alt", Vector) = (0.2001529,0,1,0)
		[HDR] _Swirly_Nebular ("Swirly Nebular", Vector) = (0.03177287,0.3207547,0.08292012,0)
		[HDR] _Space_Dust ("Space Dust", Vector) = (0.3867925,0.03831435,0.3759025,0)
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