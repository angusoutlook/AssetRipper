using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
	[Tooltip("Enable to debug the transition effect")]
	[SerializeField]
	private bool m_OverrideTransition;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_ManualTransition;

	[Tooltip("The amount of time it takes to transition between two scenes")]
	[SerializeField]
	private float m_TransitionTime;

	private Camera m_MainCamera;

	private Camera m_ScreenCamera;

	private CharacterController m_Player;

	private PlayerManager m_CameraManager;

	private bool m_InitialSceneLoad;

	private static SceneTransitionManager instance;

	[Tooltip("Layers to render when in a location")]
	[SerializeField]
	private LayerMask locationLayer;

	[Tooltip("Layers to render when in the terminal")]
	[SerializeField]
	private LayerMask m_TerminalLayer;

	private bool InTerminal;

	private bool m_DisableCharacterForTime;

	private float m_DisabledCharacterTime;

	private SceneLoader m_Loader;

	private Transform spawnTransform;

	private Vector3 m_PositionAtLock;

	private Quaternion m_RotationAtLock;

	private bool InTransition;

	private bool CoolingOff;

	private float ElapsedTimeInTransition;

	private Dictionary<string, SceneMetaData> registeredScenes;

	private SceneMetaData screenScene;

	private SceneMetaData currentScene;

	private int m_ScenesLoading;

	private Vector3 m_CameraPosition;

	private Quaternion m_CameraRotation;

	private MediaSceneLoader m_MediaSceneLoader;

	private int m_TransitionAmountShaderProperty;

	private bool m_ScreenOff;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Awake()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetupSingleton()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetupReferences()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetupInitialState()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void TriggerTeleport()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void ToggleMainLight(SceneMetaData scene, bool value)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void CinemachineTeleport()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void Teleport()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void UpdateCullingMasks()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SetTerminalLoaderAndDirector(SceneMetaData scene, bool isActive)
	{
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
	public static void RegisterScene(string name, SceneMetaData metaData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void NotifySceneLoading()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void EnableScene(SceneLoader sceneLoader)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void EnableScene(SceneMetaData sceneMetaData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void DisableScene(SceneLoader sceneLoader)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void DisableScene(SceneMetaData sceneMetaData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void DisableLoadedScene()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void StartTransition()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void StartTransition(MediaSceneLoader mediaSceneLoader)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void StopTransition()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static bool DissolveNeeded()
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static bool IsLoaded(string sceneName)
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static RenderTexture GetScreenRT()
	{
		return null;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static bool HasNotLoadedScene()
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static bool IsAvailable()
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static GameObject GetMainCamera()
	{
		return null;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static SceneMetaData GetCurrentSceneData()
	{
		return null;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static bool IsInTerminal()
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SceneTransitionManager()
	{
	}
}
