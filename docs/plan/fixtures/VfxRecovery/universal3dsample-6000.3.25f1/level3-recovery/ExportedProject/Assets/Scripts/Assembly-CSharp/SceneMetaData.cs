using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class SceneMetaData : MonoBehaviour
{
	public Light mainLight;

	public Material skybox;

	public Cubemap reflection;

	[Tooltip("This is used if the scene loaded needs the player to be locked in place")]
	public Transform CameraLockTransform;

	public Transform WorldUpTransform;

	public Transform SpawnTransform;

	public PlayableDirector FlythroughDirector;

	public PlayableDirector SequenceDirector;

	public GameObject Root;

	public Scene Scene;

	public GameObject TerminalLoader;

	public bool FogEnabled;

	public bool PostProcessingEnabled;

	public bool StartActive;

	public int RendererIndex;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SetUp()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SceneMetaData()
	{
	}
}
