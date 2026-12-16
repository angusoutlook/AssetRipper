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

	private void Start()
	{
	}

	public void EnableGarden()
	{
	}

	public void DisableGarden()
	{
	}

	public void EnableCockpit()
	{
	}

	public void DisableCockpit()
	{
	}

	public void EnableTerminal()
	{
	}

	public void EnableOasis()
	{
	}

	public void DisableOasis()
	{
	}

	public void Transition()
	{
	}

	public SceneLoader GetTerminalSceneLoader()
	{
		return null;
	}
}
