using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class DisableIfTransitionManager : MonoBehaviour
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public DisableIfTransitionManager()
	{
	}
}
