using UnityEngine;

public class MeteorPiece : MonoBehaviour
{
	public Transform explosionOrigin;

	[Range(0f, 1f)]
	public float T;

	private Vector3 m_RelativePosition;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
