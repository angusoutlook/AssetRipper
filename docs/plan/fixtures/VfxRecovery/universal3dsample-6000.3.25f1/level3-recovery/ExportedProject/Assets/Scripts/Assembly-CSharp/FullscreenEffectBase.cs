using Cpp2ILInjected.CallAnalysis;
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

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDisable()
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public virtual void SetupPass()
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public virtual void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnValidate()
	{
	}

	[DeduplicatedMethod]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public FullscreenEffectBase()
	{
	}
}
