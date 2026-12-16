using Cpp2ILInjected.CallAnalysis;

public class FullscreenEffect : FullscreenEffectBase<FullscreenPassBase<FullscreenPassDataBase>>
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public FullscreenEffect()
	{
	}
}
