using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class FullscreenPassBase<T> : ScriptableRenderPass where T : new()
{
	public Material material;

	public bool hasYFlipKeyword;

	public LocalKeyword yFlipKeyword;

	public new string passName;

	public ScriptableRenderPassInput inputRequirements;

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
	}

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
	}

	public virtual void ExecuteRenderGraph(T passData, RasterGraphContext rgContext)
	{
	}
}
