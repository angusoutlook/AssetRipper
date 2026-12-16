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

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnMove(InputValue value)
		{
		}

		public void OnLook(InputValue value)
		{
		}

		public void OnJump(InputValue value)
		{
		}

		public void OnSprint(InputValue value)
		{
		}

		public void MoveInput(Vector2 newMoveDirection)
		{
		}

		public void LookInput(Vector2 newLookDirection)
		{
		}

		public void JumpInput(bool newJumpState)
		{
		}

		public void SprintInput(bool newSprintState)
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private void SetCursorState(bool newState)
		{
		}
	}
}
