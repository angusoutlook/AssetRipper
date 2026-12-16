using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class DeviceTypeUI : MonoBehaviour
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public DeviceTypeUI()
	{
	}
}
