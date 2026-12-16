using Cpp2ILInjected.CallAnalysis;
using UnityEngine.Rendering;

[VolumeComponentMenu("Sample Scene/Outline")]
public class OutlineVolumeComponent : VolumeComponent
{
	public BoolParameter Enabled;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public OutlineVolumeComponent()
	{
	}
}
