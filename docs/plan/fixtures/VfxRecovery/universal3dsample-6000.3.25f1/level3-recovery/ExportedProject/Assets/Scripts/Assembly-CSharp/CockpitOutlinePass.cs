using Cpp2ILInjected.CallAnalysis;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class CockpitOutlinePass : FullscreenPassBase<FullscreenPassDataBase>
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private bool IsOutlineEnabled()
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public CockpitOutlinePass()
	{
	}
}
