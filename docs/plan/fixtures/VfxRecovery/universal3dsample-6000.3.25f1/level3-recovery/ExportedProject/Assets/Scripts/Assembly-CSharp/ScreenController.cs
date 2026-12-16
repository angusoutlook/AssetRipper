using System;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScreenController : MonoBehaviour
{
	public LoadingBar controlPanel;

	private Action m_Callback;

	private MeshRenderer m_MeshRenderer;

	private Animator m_ScreenAnimator;

	private Vector2 rtLastSize;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void TurnScreenOn()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetScreenRT()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void TurnScreenOff(Action callback)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void Callback()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public ScreenController()
	{
	}
}
