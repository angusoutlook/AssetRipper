using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class WormLazerBeam : MonoBehaviour
{
	public bool hitting;

	private bool cachedActive;

	public GameObject beamHitObj;

	public GameObject beamMissObj;

	private Vector3 cachedBeamScale;

	private Vector3 beamScale;

	public Transform beamPivot;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnBeginCamera(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	private void EndCamera(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}
}
