Shader "Shader Graphs/MossRock_Graph" {
	Properties {
		[NoScaleOffset] _BaseMap ("BaseMap", 2D) = "white" {}
		[NoScaleOffset] _MetallicMap ("MetallicMap", 2D) = "black" {}
		[NoScaleOffset] [Normal] _NormalMap ("NormalMap", 2D) = "bump" {}
		[NoScaleOffset] _NoiseMap ("NoiseMap", 2D) = "white" {}
		_MossColorA ("MossColorA", Vector) = (0,0,0,0)
		_MossColorB ("MossColorB", Vector) = (0,0,0,0)
		_MossAmount ("MossAmount", Range(0, 1)) = 0
		[ToggleUI] _Use_Triplanar ("Use Triplanar", Float) = 0
		_Triplanar_Scale ("Triplanar Scale", Vector) = (0.3,0.8,0,0)
		_Triplanar_Tile ("Triplanar Tile", Float) = 1
		_Triplanar_Blend ("Triplanar Blend", Float) = 0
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