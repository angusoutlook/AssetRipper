using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Splines;

[ExecuteAlways]
public class SplineFollower : MonoBehaviour
{
	public SplineContainer splineContainer;

	public Transform handAnimatedTransform;

	[Range(0f, 1f)]
	public float animationLerp;

	[Range(0f, 1f)]
	public float BankContribution;

	public float Distance;

	public float Prediction;

	public float SmoothTime;

	public float BankSampleDistance;

	public float splineLength;

	private Quaternion rotVel;

	private float rollVel;

	private float currentRotationSpeed;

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
	public static Quaternion SmoothDamp(Quaternion rot, Quaternion target, ref Quaternion deriv, float time)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private float GetSplineTime(float distance)
	{
		return 0f;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SplineFollower()
	{
	}
}
