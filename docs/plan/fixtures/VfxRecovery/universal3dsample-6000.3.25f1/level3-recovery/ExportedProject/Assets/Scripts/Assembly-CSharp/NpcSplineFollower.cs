using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Splines;

[ExecuteAlways]
public class NpcSplineFollower : MonoBehaviour
{
	public Transform HandAnimatedTransform;

	[Range(0f, 1f)]
	public float HandAnimationWeight;

	public SplineContainer Spline;

	public float Distance;

	public float m_SplineLength;

	private Quaternion RotVel;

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
	public float GetSplineTime(float distance)
	{
		return 0f;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public NpcSplineFollower()
	{
	}
}
