using Cpp2ILInjected.CallAnalysis;
using UnityEngine.Rendering;

[VolumeComponentMenu("Sample Scene/Oasis Fog")]
public class OasisFogVolumeComponent : VolumeComponent
{
	public ClampedFloatParameter Density;

	public MinFloatParameter StartDistance;

	public Vector2Parameter HeightRange;

	public ColorParameter Tint;

	public MinFloatParameter SunScatteringIntensity;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public OasisFogVolumeComponent()
	{
	}
}
