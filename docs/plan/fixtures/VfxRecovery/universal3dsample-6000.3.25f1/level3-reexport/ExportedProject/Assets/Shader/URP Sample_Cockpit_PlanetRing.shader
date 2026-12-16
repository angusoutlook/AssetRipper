Shader "URP Sample/Cockpit/PlanetRing" {
	Properties {
		[NoScaleOffset] _Mask ("Mask", 2D) = "white" {}
		_DistanceRemap ("DistanceRemap", Vector) = (0,1,0,0)
		_ShadowRotation ("ShadowRotation", Float) = 0
		_ShadowOffset ("ShadowOffset", Range(0, 1)) = 0
		_ShadowScale ("ShadowScale", Vector) = (0,0,0,0)
		_ShadowStrength ("ShadowStrength", Range(0, 1)) = 0
		_ColorA ("ColorA", Vector) = (0.9056604,0.6855052,0.01281593,1)
		_ColorB ("ColorB", Vector) = (0.4056604,0.04018334,0.04018334,1)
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