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

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void UpdateForCamera(Camera _camera)
	{
	}

	public void Reset()
	{
	}
}
