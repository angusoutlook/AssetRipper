using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class QualityLevelToggle : MonoBehaviour
{
	[SerializeField]
	private int m_Mask;

	[SerializeField]
	private string[] m_ValidLevels;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void UpdateActiveState()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void PrintValidLevels()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public QualityLevelToggle()
	{
	}
}
