using System;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScreenController : MonoBehaviour
{
	public LoadingBar controlPanel;

	private Action m_Callback;

	private MeshRenderer m_MeshRenderer;

	private Animator m_ScreenAnimator;

	private Vector2 rtLastSize;

	private void Start()
	{
	}

	public void TurnScreenOn()
	{
	}

	public void SetScreenRT()
	{
	}

	private void Update()
	{
	}

	public void TurnScreenOff(Action callback)
	{
	}

	public void Callback()
	{
	}
}
