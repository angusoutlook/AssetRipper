using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class WormLazerBeam : MonoBehaviour
{
	public bool hitting;

	private bool cachedActive;

	public GameObject beamHitObj;

	public GameObject beamMissObj;

	private Vector3 cachedBeamScale;

	private Vector3 beamScale;

	public Transform beamPivot;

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
	public WormLazerBeam()
	{
	}
}
