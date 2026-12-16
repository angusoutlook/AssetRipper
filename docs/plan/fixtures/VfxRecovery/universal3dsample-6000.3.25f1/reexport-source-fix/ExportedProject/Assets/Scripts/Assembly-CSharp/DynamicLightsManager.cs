using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DynamicLightsManager
{
	private static DynamicLightsManager m_instance;

	private static List<DynamicLightController> m_dynamicLightsControllers;

	public static DynamicLightsManager instance => null;

	[RuntimeInitializeOnLoadMethod]
	private static void Init()
	{
	}

	private static void OnBeginCameraRendering(ScriptableRenderContext _ctx, Camera _camera)
	{
	}

	private static void UpdateLightsForCamera(Camera _camera)
	{
	}

	private static void ResetAllLights()
	{
	}

	public static void AddLight(DynamicLightController dynamicLightController)
	{
	}

	public static void RemoveLight(DynamicLightController dynamicLightController)
	{
	}

	public static void Clear()
	{
	}
}
