using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class PlayerManager : MonoBehaviour
{
	[SerializeField]
	private bool m_FlythroughWhenIdle;

	[SerializeField]
	private float m_IdleTransitionTime;

	[SerializeField]
	private GameObject m_CrosshairCanvas;

	[SerializeField]
	private GameObject m_TouchInputCanvas;

	[SerializeField]
	private GameObject m_EventSystem;

	public PlayableDirector FlythroughDirector;

	private bool m_InFlythrough;

	private float m_TimeIdle;

	private CinemachineCamera m_VirtualCamera;

	private bool m_HasFocus;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Awake()
	{
	}

	public void EnableFlythrough()
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	public void EnableFirstPersonController()
	{
	}

	public void NotifyPlayerMoved()
	{
	}
}
