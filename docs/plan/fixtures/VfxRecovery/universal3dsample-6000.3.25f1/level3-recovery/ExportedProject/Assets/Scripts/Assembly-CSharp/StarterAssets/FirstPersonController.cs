using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StarterAssets
{
	[RequireComponent(typeof(CharacterController))]
	[RequireComponent(typeof(PlayerInput))]
	public class FirstPersonController : MonoBehaviour
	{
		[Header("Player")]
		[Tooltip("Move speed of the character in m/s")]
		public float MoveSpeed;

		[Tooltip("Sprint speed of the character in m/s")]
		public float SprintSpeed;

		[Tooltip("Rotation speed of the character")]
		public float RotationSpeed;

		[Tooltip("Acceleration and deceleration")]
		public float SpeedChangeRate;

		[Space(10f)]
		[Tooltip("The height the player can jump")]
		public float JumpHeight;

		[Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
		public float Gravity;

		[Space(10f)]
		[Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
		public float JumpTimeout;

		[Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
		public float FallTimeout;

		[Header("Player Grounded")]
		[Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
		public bool Grounded;

		[Tooltip("Useful for rough ground")]
		public float GroundedOffset;

		[Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
		public float GroundedRadius;

		[Tooltip("What layers the character uses as ground")]
		public LayerMask GroundLayers;

		[Header("Cinemachine")]
		[Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
		public GameObject CinemachineCameraTarget;

		[Tooltip("How far in degrees can you move the camera up")]
		public float TopClamp;

		[Tooltip("How far in degrees can you move the camera down")]
		public float BottomClamp;

		private float _cinemachineTargetPitch;

		private float _speed;

		private float _rotationVelocity;

		private float _verticalVelocity;

		private float _terminalVelocity;

		private float _jumpTimeoutDelta;

		private float _fallTimeoutDelta;

		private PlayerInput _playerInput;

		private CharacterController _controller;

		private StarterAssetsInputs _input;

		private GameObject _mainCamera;

		private const float _threshold = 0.01f;

		private bool IsCurrentDeviceMouse
		{
			[CallAnalysisNotSupported]
			[CallerCount(Count = 0)]
			get
			{
				return false;
			}
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void Awake()
		{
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
		private void LateUpdate()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void GroundedCheck()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void CameraRotation()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void Move()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void JumpAndGravity()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
		{
			return 0f;
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private void OnDrawGizmosSelected()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public FirstPersonController()
		{
		}
	}
}
