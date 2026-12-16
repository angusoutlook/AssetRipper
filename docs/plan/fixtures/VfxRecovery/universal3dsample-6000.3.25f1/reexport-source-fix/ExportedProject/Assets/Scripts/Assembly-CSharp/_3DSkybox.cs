using System.Collections.Generic;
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
		}

		public FilteringSettings filterOpaqueSettings;

		public FilteringSettings filterTransparentSettings;

		public RenderStateBlock renderStateBlock;

		public Material depthClearMat;

		private readonly List<ShaderTagId> shaderTags;

		private static ShaderTagId[] s_ShaderTagValues;

		private static RenderStateBlock[] s_RenderStateBlocks;

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		private void DrawSkyboxObjects(ref RenderingData renderingData, ScriptableRenderContext context, ref CommandBuffer cmd)
		{
		}

		private RendererListHandle InitRendererLists(ContextContainer frameData, RenderGraph renderGraph, FilteringSettings filterSettings, RenderStateBlock renderStateBlock)
		{
			return default;
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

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

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnBeginCamera(ScriptableRenderContext context, Camera cam)
	{
	}

	private void EndCamera(ScriptableRenderContext arg1, Camera arg2)
	{
	}

	private void TransformSkybox(Camera cam)
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}
