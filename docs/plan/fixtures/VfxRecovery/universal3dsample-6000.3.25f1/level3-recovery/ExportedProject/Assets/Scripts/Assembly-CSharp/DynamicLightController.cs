using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

[ExecuteAlways]
public class DynamicLightController : MonoBehaviour
{
	[SerializeField]
	private float maxDisplayDistance;

	[SerializeField]
	private float attenuationDistance;

	[SerializeField]
	private AnimationCurve intensityCurve;

	[SerializeField]
	private AnimationCurve rangeCurve;

	private Light m_light;

	private LightFlicker m_flicker;

	private float m_origIntensity;

	private float m_origRange;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Awake()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDestroy()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void UpdateForCamera(Camera _camera)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void Reset()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public DynamicLightController()
	{
	}
}
