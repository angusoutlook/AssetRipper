using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class _3DSkybox : MonoBehaviour
{
	private class _3DSkyboxPass : ScriptableRenderPass
	{
		private class _3DSkyboxPassData
		{
			public CullingResults cullingResults;

			public RendererListHandle opaqueRendererListHandle;

			public RendererListHandle transparentRendererListHandle;

			public UniversalCameraData cameraData;

			public bool isYFlipped;

			[CallAnalysisNotSupported]
			[CallerCount(Count = 0)]
			public _3DSkyboxPassData()
			{
			}
		}

		public FilteringSettings filterOpaqueSettings;

		public FilteringSettings filterTransparentSettings;

		public RenderStateBlock renderStateBlock;

		public Material depthClearMat;

		private readonly List<ShaderTagId> shaderTags;

		private static ShaderTagId[] s_ShaderTagValues;

		private static RenderStateBlock[] s_RenderStateBlocks;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public _3DSkyboxPass()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void DrawSkyboxObjects(ref RenderingData renderingData, ScriptableRenderContext context, ref CommandBuffer cmd)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private RendererListHandle InitRendererLists(ContextContainer frameData, RenderGraph renderGraph, FilteringSettings filterSettings, RenderStateBlock renderStateBlock)
		{
			return default;
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void ExecuteRenderGraph(_3DSkyboxPassData passData, RasterGraphContext rgContext)
		{
		}
	}

	private _3DSkyboxPass pass;

	public LayerMask mask;

	private FilteringSettings filterOpaqueSettings;

	private FilteringSettings filterTransparentSettings;

	private RenderStateBlock renderStateBlock;

	public int stencilRef;

	private StencilState stencilState;

	public Material depthClearMat;

	public float scale;

	private Camera cam;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDisable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnBeginCamera(ScriptableRenderContext context, Camera cam)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void EndCamera(ScriptableRenderContext arg1, Camera arg2)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void TransformSkybox(Camera cam)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDrawGizmosSelected()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public _3DSkybox()
	{
	}
}
