using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class OffsetCamera : MonoBehaviour
{
	[Tooltip("The camera which this camera will follow with an offset")]
	[SerializeField]
	private Camera m_MainCamera;

	private Vector3 m_Offset;

	private Camera m_Camera;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void ToggleOffset()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetOffset(Vector3 offset)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public Vector3 GetOffset()
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void UpdateWithOffset()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public OffsetCamera()
	{
	}
}
