using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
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

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDisable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void BeginFrame(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void EndFrame(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private (Vector3, Quaternion) GotPositionAndRotation(float distance)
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
	public WormSplineFollower()
	{
	}
}
