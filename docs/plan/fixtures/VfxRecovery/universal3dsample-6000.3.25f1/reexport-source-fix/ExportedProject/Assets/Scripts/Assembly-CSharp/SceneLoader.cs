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

	public void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	public void EnableScene()
	{
	}

	public void DisableScene()
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	private void LoadScene()
	{
	}

	public void SetVolumeWeights(float weight)
	{
	}

	public void SetCurrentVolume(Volume volume)
	{
	}

	public Volume GetDestinationVolume()
	{
		return null;
	}
}
