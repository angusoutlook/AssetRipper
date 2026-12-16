using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class ParticleSpawnSystem : MonoBehaviour
{
	public ParticleSystem PS;

	public float speed;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void Spawn(Vector3 positionWS, Vector3 directionWS, Vector3 endPoint)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public ParticleSpawnSystem()
	{
	}
}
