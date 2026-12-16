using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class MediaSceneLoader : MonoBehaviour
{
	[SerializeField]
	private SceneLoader m_GardenSceneLoader;

	[SerializeField]
	private SceneLoader m_CockpitSceneLoader;

	[SerializeField]
	private SceneLoader m_OasisSceneLoader;

	private SceneLoader TerminalSceneLoader;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableGarden()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void DisableGarden()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableCockpit()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void DisableCockpit()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableTerminal()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableOasis()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void DisableOasis()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void Transition()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public SceneLoader GetTerminalSceneLoader()
	{
		return null;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public MediaSceneLoader()
	{
	}
}
