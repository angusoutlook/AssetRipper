using System.Collections.Generic;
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

	private void Awake()
	{
	}

	public void SetupSingleton()
	{
	}

	public void SetupReferences()
	{
	}

	public void SetupInitialState()
	{
	}

	private void Update()
	{
	}

	private void TriggerTeleport()
	{
	}

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
	}

	private void ToggleMainLight(SceneMetaData scene, bool value)
	{
	}

	public static void CinemachineTeleport()
	{
	}

	public static void Teleport()
	{
	}

	private void UpdateCullingMasks()
	{
	}

	private void SetTerminalLoaderAndDirector(SceneMetaData scene, bool isActive)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public static void RegisterScene(string name, SceneMetaData metaData)
	{
	}

	public static void NotifySceneLoading()
	{
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	public static void EnableScene(SceneLoader sceneLoader)
	{
	}

	public static void EnableScene(SceneMetaData sceneMetaData)
	{
	}

	public static void DisableScene(SceneLoader sceneLoader)
	{
	}

	public static void DisableScene(SceneMetaData sceneMetaData)
	{
	}

	public static void DisableLoadedScene()
	{
	}

	public static void StartTransition()
	{
	}

	public static void StartTransition(MediaSceneLoader mediaSceneLoader)
	{
	}

	public static void StopTransition()
	{
	}

	public static bool DissolveNeeded()
	{
		return false;
	}

	public static bool IsLoaded(string sceneName)
	{
		return false;
	}

	public static RenderTexture GetScreenRT()
	{
		return null;
	}

	public static bool HasNotLoadedScene()
	{
		return false;
	}

	public static bool IsAvailable()
	{
		return false;
	}

	public static GameObject GetMainCamera()
	{
		return null;
	}

	public static SceneMetaData GetCurrentSceneData()
	{
		return null;
	}

	public static bool IsInTerminal()
	{
		return false;
	}
}
