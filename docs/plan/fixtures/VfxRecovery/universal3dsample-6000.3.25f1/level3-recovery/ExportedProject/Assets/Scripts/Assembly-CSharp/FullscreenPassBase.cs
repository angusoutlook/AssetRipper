using Cpp2ILInjected.CallAnalysis;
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

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public virtual void ExecuteRenderGraph(T passData, RasterGraphContext rgContext)
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public FullscreenPassBase()
	{
	}
}
