using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
	[SerializeField]
	public float m_PositionJitterScale;

	[SerializeField]
	public float m_RotationJitterScale;

	[SerializeField]
	public float m_IntensityJitterScale;

	[SerializeField]
	public float m_Timescale;

	private Vector3 m_InitialPosition;

	private float m_InitialIntensity;

	private Quaternion m_InitialRotation;

	private float m_XSeed;

	private float m_YSeed;

	private float m_ZSeed;

	private Light m_Light;

	private float m_flickerIntensityOffset;

	public float flickerIntensityOffset
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		get
		{
			return 0f;
		}
	}

	public float modifiedIntensity
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		get
		{
			return 0f;
		}
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private Vector3 PerlinNoise3D(Vector3 uv, int Octaves, float freq)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public LightFlicker()
	{
	}
}
