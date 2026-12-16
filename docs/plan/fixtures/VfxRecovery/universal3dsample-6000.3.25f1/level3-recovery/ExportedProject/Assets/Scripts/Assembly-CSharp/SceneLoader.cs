using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

public class SceneLoader : MonoBehaviour
{
	public string SceneName;

	[SerializeField]
	private Volume m_CurrentVolume;

	[SerializeField]
	private Volume m_DestinationVolume;

	[SerializeField]
	private bool m_SkipLoading;

	[SerializeField]
	public GameObject ControllPanel;

	public ScreenController screen;

	public Transform ReferencePoint;

	private GameObject m_Root;

	private int m_LoadedIndex;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnTriggerEnter(Collider other)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableScene()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void DisableScene()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnTriggerExit(Collider other)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void LoadScene()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetVolumeWeights(float weight)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void SetCurrentVolume(Volume volume)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public Volume GetDestinationVolume()
	{
		return null;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SceneLoader()
	{
	}
}
