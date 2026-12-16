using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class LoadingBar : MonoBehaviour
{
	[SerializeField]
	private bool m_Armed;

	[SerializeField]
	private Transform m_LookAtTransform;

	[SerializeField]
	private float m_ActivationDistance;

	[SerializeField]
	private float m_LookSize;

	[SerializeField]
	private bool m_AlwaysOn;

	private bool m_Loading;

	private GameObject m_BaseCam;

	private Animator m_ControlPanelAnimator;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void UpdateRotation(Vector3 cameraPosition)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private bool PointOfViewWithinArea(Vector3 cameraPosition, Vector3 cameraLookDirection)
	{
		return false;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void StartLoading()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void StopLoading()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void TurnOn()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void TurnOff()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public LoadingBar()
	{
	}
}
