using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Splines;

[ExecuteAlways]
public class WormSplineFollower : MonoBehaviour
{
	public SplineContainer Spline;

	public bool flipDirection;

	public float Distance;

	public float PositionOffset;

	public float ScaleOffset;

	private float m_SplineLength;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void BeginFrame(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	private void EndFrame(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	private (Vector3, Quaternion) GotPositionAndRotation(float distance)
	{
		return default;
	}

	private float GetSplineTime(float distance)
	{
		return 0f;
	}
}
