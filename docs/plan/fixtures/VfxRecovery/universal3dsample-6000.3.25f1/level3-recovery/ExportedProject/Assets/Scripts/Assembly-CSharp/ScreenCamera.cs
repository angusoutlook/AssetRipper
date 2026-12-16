using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class ScreenCamera : MonoBehaviour
{
	[SerializeField]
	private float m_RenderTextureScale;

	private Camera m_Camera;

	private Vector2 lastSize;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Awake()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void UpdateTarget()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public ScreenCamera()
	{
	}
}
