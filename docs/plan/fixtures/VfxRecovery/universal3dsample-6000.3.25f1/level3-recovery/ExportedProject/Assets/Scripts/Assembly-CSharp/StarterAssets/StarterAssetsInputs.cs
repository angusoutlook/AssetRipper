using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StarterAssets
{
	public class StarterAssetsInputs : MonoBehaviour
	{
		[Header("Character Input Values")]
		public Vector2 move;

		public Vector2 look;

		public bool jump;

		public bool sprint;

		[Header("Movement Settings")]
		public bool analogMovement;

		[Header("Mouse Cursor Settings")]
		public bool cursorLocked;

		public bool cursorInputForLook;

		public PlayerManager CameraManager;

		private bool m_IgnoreInput;

		private static bool m_FocusActionsSetUp;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void Start()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void OnDestroy()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void OnMove(InputValue value)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void OnLook(InputValue value)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void OnJump(InputValue value)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void OnSprint(InputValue value)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void MoveInput(Vector2 newMoveDirection)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void LookInput(Vector2 newLookDirection)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void JumpInput(bool newJumpState)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void SprintInput(bool newSprintState)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void OnApplicationFocus(bool hasFocus)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void SetCursorState(bool newState)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public StarterAssetsInputs()
		{
		}
	}
}
