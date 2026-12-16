using UnityEngine;

public class CapitalShipCannon : MonoBehaviour
{
	[Header("Transform Refs")]
	public Transform CannonYaw;

	public Transform CannonPitch;

	public Transform[] Barrels;

	[Header("Shooting")]
	public int teamIndex;

	public Transform ManualAim;

	public bool autoFire;

	public float fireRate;

	public float range;

	private ParticleSpawnSystem partSpawner;

	private bool firing;

	private int barrelIndex;

	public Vector3 targetPosition;

	public Vector3 aimingPosition;

	private Boids.Boid targetBoid;

	private bool newBoid;

	private float cooldown;

	private Vector3 yawValue;

	private Vector3 manualYawValue;

	private Quaternion pitchValue;

	private Quaternion manualPitchValue;

	private float pitchSmooth;

	private float pitchVel;

	[Range(0f, 1f)]
	public float manualBlend;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
	}
}
