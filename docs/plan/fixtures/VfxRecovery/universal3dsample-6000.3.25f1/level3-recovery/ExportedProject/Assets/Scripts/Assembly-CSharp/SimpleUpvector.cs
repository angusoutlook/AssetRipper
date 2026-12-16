using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class SimpleUpvector : MonoBehaviour
{
	private Transform parent;

	public Transform upVectorGoal;

	private Quaternion cachedRotation;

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
	private void BeginFrame(ScriptableRenderContext context, List<Camera> cams)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void EndFrame(ScriptableRenderContext context, List<Camera> cams)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SimpleUpvector()
	{
	}
}
