using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class BasicRigidBodyPush : MonoBehaviour
{
	public LayerMask pushLayers;

	public bool canPush;

	[Range(0.5f, 5f)]
	public float strength;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void PushRigidBodies(ControllerColliderHit hit)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public BasicRigidBodyPush()
	{
	}
}
