using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class TrailRendererClear : MonoBehaviour
{
	private TrailRenderer _trailRenderer;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public TrailRendererClear()
	{
	}
}
