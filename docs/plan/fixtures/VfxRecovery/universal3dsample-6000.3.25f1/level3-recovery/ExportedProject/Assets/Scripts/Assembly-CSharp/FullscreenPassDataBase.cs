using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class FullscreenPassDataBase
{
	public bool hasYFlipKeyword;

	public bool isHandleFlipped;

	public Material material;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public FullscreenPassDataBase()
	{
	}
}
