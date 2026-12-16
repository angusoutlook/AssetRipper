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

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void UpdateRotation(Vector3 cameraPosition)
	{
	}

	private bool PointOfViewWithinArea(Vector3 cameraPosition, Vector3 cameraLookDirection)
	{
		return false;
	}

	public void StartLoading()
	{
	}

	public void StopLoading()
	{
	}

	public void TurnOn()
	{
	}

	public void TurnOff()
	{
	}
}
