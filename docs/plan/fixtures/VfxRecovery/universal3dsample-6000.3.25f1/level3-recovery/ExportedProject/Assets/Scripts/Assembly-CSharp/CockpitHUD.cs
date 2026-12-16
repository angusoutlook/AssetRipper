using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class CockpitHUD : MonoBehaviour
{
	[Header("Fighter Ship")]
	public Transform fighterShip;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public CockpitHUD()
	{
	}
}
