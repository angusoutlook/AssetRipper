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

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static Quaternion SmoothDamp(Quaternion rot, Quaternion target, ref Quaternion deriv, float time)
	{
		return default;
	}

	private float GetSplineTime(float distance)
	{
		return 0f;
	}
}
