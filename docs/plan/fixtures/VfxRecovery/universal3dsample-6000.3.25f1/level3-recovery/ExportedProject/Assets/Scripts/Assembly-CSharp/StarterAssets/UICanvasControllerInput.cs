using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

namespace StarterAssets
{
	public class UICanvasControllerInput : MonoBehaviour
	{
		[Header("Output")]
		public StarterAssetsInputs starterAssetsInputs;

		public PlayerManager CameraManager;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void VirtualMoveInput(Vector2 virtualMoveDirection)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void VirtualLookInput(Vector2 virtualLookDirection)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void VirtualJumpInput(bool virtualJumpState)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void VirtualSprintInput(bool virtualSprintState)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public UICanvasControllerInput()
		{
		}
	}
}
