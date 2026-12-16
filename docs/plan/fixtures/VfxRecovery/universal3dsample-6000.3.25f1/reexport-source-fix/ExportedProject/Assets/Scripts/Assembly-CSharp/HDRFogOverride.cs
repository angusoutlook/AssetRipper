using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class HDRFogOverride : MonoBehaviour
{
	private Color _previousFogColor;

	[ColorUsage(false, true)]
	public Color FogColor;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void BeginFrame(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}

	private void EndFrame(ScriptableRenderContext arg1, List<Camera> arg2)
	{
	}
}
