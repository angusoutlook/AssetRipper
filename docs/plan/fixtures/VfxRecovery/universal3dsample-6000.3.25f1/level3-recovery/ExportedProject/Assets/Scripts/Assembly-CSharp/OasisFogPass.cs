using Cpp2ILInjected.CallAnalysis;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class OasisFogPass : FullscreenPassBase<FullscreenPassDataBase>
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void UpdateVolumeSettings()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void ExecuteRenderGraph(FullscreenPassDataBase passData, RasterGraphContext rgContext)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public OasisFogPass()
	{
	}
}
