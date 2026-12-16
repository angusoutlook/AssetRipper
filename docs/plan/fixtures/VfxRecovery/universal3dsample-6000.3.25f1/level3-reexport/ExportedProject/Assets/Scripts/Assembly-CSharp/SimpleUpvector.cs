using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class SimpleUpvector : MonoBehaviour
{
	private Transform parent;

	public Transform upVectorGoal;

	private Quaternion cachedRotation;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void BeginFrame(ScriptableRenderContext context, List<Camera> cams)
	{
	}

	private void EndFrame(ScriptableRenderContext context, List<Camera> cams)
	{
	}
}
