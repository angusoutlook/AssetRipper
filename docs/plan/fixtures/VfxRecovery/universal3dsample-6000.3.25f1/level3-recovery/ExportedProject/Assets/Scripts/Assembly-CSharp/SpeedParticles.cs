using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

[ExecuteAlways]
public class SpeedParticles : MonoBehaviour
{
	public Transform Ship;

	private ParticleSystem m_SpeedParticles;

	private Vector3 m_LastShipPos;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SpeedParticles()
	{
	}
}
