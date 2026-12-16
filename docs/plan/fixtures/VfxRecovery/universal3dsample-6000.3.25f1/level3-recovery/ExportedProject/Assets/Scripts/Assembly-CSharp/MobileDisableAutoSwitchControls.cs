using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class MobileDisableAutoSwitchControls : MonoBehaviour
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public MobileDisableAutoSwitchControls()
	{
	}
}
