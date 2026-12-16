using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class Wobble : MonoBehaviour
{
	private Vector3 cachedPosition;

	private Vector3 randOffset;

	private Vector3 posOffset;

	private Vector3 offsetVel;

	private Vector3 cachedScale;

	private Vector3 randScale;

	private Vector3 scaleOffset;

	private Vector3 scaleVel;

	public bool positionJitter;

	public bool scaleJitter;

	public float scale;

	public float speed;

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
	private void OnBeginCamera(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void EndCamera(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public Wobble()
	{
	}
}
