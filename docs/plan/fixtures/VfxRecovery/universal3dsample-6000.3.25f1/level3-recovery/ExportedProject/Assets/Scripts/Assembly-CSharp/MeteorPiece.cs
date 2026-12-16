using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class MeteorPiece : MonoBehaviour
{
	public Transform explosionOrigin;

	[Range(0f, 1f)]
	public float T;

	private Vector3 m_RelativePosition;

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
	public MeteorPiece()
	{
	}
}
