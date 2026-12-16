using Cpp2ILInjected.CallAnalysis;
using Unity.Cinemachine;
using UnityEngine;

public class DollyOffset : MonoBehaviour
{
	public CinemachineSplineCart cart;

	public CinemachineSplineCart targetCart;

	public float offset;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void LateUpdate()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public DollyOffset()
	{
	}
}
