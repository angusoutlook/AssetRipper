using Cpp2ILInjected.CallAnalysis;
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

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Awake()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableFlythrough()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnApplicationFocus(bool hasFocus)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void EnableFirstPersonController()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void NotifyPlayerMoved()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public PlayerManager()
	{
	}
}
