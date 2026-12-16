using UnityEngine;
using UnityEngine.Rendering;

public class FullscreenTransition : FullscreenEffect
{
	[SerializeField]
	private string _screenCameraTag;

	public override void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
	}
}
