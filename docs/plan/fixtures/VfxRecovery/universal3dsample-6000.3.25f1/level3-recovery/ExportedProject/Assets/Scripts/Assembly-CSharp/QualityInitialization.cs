using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class QualityInitialization : MonoBehaviour
{
	private const string k_QualityPCLow = "PC Low";

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SetQualityLevel()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private int GetQualityLevelFromName(string qualityName)
	{
		return 0;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public QualityInitialization()
	{
	}
}
