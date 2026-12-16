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

	private void Start()
	{
	}

	private void Update()
	{
	}

	public float GetSplineTime(float distance)
	{
		return 0f;
	}
}
