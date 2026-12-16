using Cpp2ILInjected.CallAnalysis;

public class CockpitOutline : FullscreenEffectBase<CockpitOutlinePass>
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public CockpitOutline()
	{
	}
}
