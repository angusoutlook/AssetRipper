using System;
using Cpp2ILInjected.CallAnalysis;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class Boids : MonoBehaviour
{
	[BurstCompile]
	private struct BoidMovementJob : IJobFor
	{
		public NativeArray<Boid> _boids;

		[ReadOnly]
		public NativeArray<Boid> _boidsAlt;

		[ReadOnly]
		public float deltaTime;

		[ReadOnly]
		public int playerBoid;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void Execute(int index)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private float3 RotateTowards(float3 start, float3 end, float maxAngle, float maxMagnitude)
		{
			return default;
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private static float ClampedMove(float start, float end, float clampedDelta)
		{
			return 0f;
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		private static float3 Slerp(float3 start, float3 end, float percent)
		{
			return default;
		}
	}

	[BurstCompile]
	private struct BoidCopyJob : IJobParallelFor
	{
		public NativeArray<ParticleSystem.Particle> _particles;

		[ReadOnly]
		public NativeArray<Boid> _boids;

		[ReadOnly]
		public int playerBoid;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void Execute(int index)
		{
		}
	}

	public struct Boid
	{
		public float3 position;

		public float3 velocity;

		public float3 smoothVel;

		public float3 destination;

		public bool active;

		public bool shooting;

		public float health;

		public float damage;

		public float rateOfFire;

		public float speed;

		public float turningSpeed;

		public int targetID;

		public int targetAge;

		public int team;

		public int id;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void Init(int team, int id)
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void ResetBoid()
		{
		}

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public void Spawn(Vector3 position, Vector3 direction)
		{
		}
	}

	[Serializable]
	public class Team
	{
		public Color shipColor;

		public Color laserColor;

		public Transform[] spawnPoints;

		public Ship ship;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public Team()
		{
		}
	}

	[Serializable]
	public class Ship
	{
		public Mesh mesh;

		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public Ship()
		{
		}
	}

	private static Boids _instance;

	[Header("System Settings")]
	public int boidsPerTeam;

	private int maxBoids;

	public ParticleSystem system;

	private ParticleSystemRenderer systemRenderer;

	public ParticleSystem explosionSystem;

	public ParticleSystem.EmitParams explosionSystem_ep;

	public ParticleSystem laserSystem;

	public ParticleSystem.EmitParams laserSystem_ep;

	public float spawnRate;

	public Team[] teams;

	[Header("Boid Settings")]
	public float boidSpeed;

	public float boidSpeedVariation;

	public float boidTurnSpeed;

	public float boidTurnSpeedVariation;

	public Transform randomBoid;

	private Boid nullBoid;

	private int boidIndex;

	private int boidSpawnIndex;

	private NativeArray<Boid> _boids;

	[NonSerialized]
	public NativeArray<Boid> _boidsAlt;

	private NativeArray<ParticleSystem.Particle> _particles;

	private JobHandle _boidMovementHandle;

	private JobHandle _boidCopyHandle;

	private float[] DamageList;

	private bool startFrame;

	private bool resetNextFrame;

	private float spawnTicker;

	public static Boids Instance
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		get
		{
			return null;
		}
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDisable()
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
	public Boid GetBoid(int id)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public Boid GetClosestBoid(Vector3 positionWS)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public Boid GetClosestBoid(Vector3 positionWS, int team)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void ResetBoids()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void DamageBoid(int id, float damage)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SpawnLasers()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SpawnExplosions()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SpawnNewShips()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SpawnTicker()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void ResetTicker()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public Boids()
	{
	}
}
