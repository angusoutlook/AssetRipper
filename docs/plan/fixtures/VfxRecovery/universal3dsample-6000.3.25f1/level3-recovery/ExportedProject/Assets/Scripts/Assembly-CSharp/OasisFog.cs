using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

public class OasisFog : FullscreenEffectBase<OasisFogPass>
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public OasisFog()
	{
	}
}
