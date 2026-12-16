using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class GetClosestBoidTest : MonoBehaviour
{
	private Boids.Boid boid;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDrawGizmos()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public GetClosestBoidTest()
	{
	}
}
