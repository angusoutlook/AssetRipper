using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

public class FullscreenTransition : FullscreenEffect
{
	[SerializeField]
	private string _screenCameraTag;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public override void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public FullscreenTransition()
	{
	}
}
