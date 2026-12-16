using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

[ExecuteAlways]
public class TopFoldout : MonoBehaviour
{
	public float RotationSpeed;

	public float PieceOffset;

	private Transform[] children;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public TopFoldout()
	{
	}
}
