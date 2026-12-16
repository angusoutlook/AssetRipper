using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class HDRFogOverride : MonoBehaviour
{
	private Color _previousFogColor;

	[ColorUsage(false, true)]
	public Color FogColor;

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
	public HDRFogOverride()
	{
	}
}
