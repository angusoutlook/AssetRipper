using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class FullscreenEffectBase<T> : MonoBehaviour where T : new()
{
	private T _pass;

	[SerializeField]
	private string _passName;

	[SerializeField]
	private Material _material;

	[SerializeField]
	private RenderPassEvent _injectionPoint;

	[SerializeField]
	private int _injectionPointOffset;

	[SerializeField]
	private ScriptableRenderPassInput _inputRequirements;

	[SerializeField]
	private CameraType _cameraType;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public virtual void SetupPass()
	{
	}

	public virtual void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
	}

	private void OnValidate()
	{
	}
}
