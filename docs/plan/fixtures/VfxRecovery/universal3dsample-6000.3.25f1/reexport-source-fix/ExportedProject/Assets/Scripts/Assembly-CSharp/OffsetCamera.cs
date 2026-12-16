using UnityEngine;

public class OffsetCamera : MonoBehaviour
{
	[Tooltip("The camera which this camera will follow with an offset")]
	[SerializeField]
	private Camera m_MainCamera;

	private Vector3 m_Offset;

	private Camera m_Camera;

	private void Start()
	{
	}

	public void ToggleOffset()
	{
	}

	public void SetOffset(Vector3 offset)
	{
	}

	public Vector3 GetOffset()
	{
		return default;
	}

	public void UpdateWithOffset()
	{
	}
}
