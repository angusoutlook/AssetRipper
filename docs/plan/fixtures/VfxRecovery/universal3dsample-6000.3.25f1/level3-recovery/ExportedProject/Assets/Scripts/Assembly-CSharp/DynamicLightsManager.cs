using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

public class DynamicLightsManager
{
	private static DynamicLightsManager m_instance;

	private static List<DynamicLightController> m_dynamicLightsControllers;

	public static DynamicLightsManager instance
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		get
		{
			return null;
		}
	}

	[RuntimeInitializeOnLoadMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private static void Init()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private static void OnBeginCameraRendering(ScriptableRenderContext _ctx, Camera _camera)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private static void UpdateLightsForCamera(Camera _camera)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private static void ResetAllLights()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void AddLight(DynamicLightController dynamicLightController)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void RemoveLight(DynamicLightController dynamicLightController)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public static void Clear()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public DynamicLightsManager()
	{
	}
}
