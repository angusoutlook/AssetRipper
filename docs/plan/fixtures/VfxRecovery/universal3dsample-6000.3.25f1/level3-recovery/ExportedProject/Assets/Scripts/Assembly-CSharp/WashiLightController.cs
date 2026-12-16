using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class WashiLightController : MonoBehaviour
{
	private enum ChannelIndex
	{
		r = 0,
		g = 1,
		b = 2,
		a = 3
	}

	[SerializeField]
	private Vector3 size;

	[SerializeField]
	private Material referenceMaterial;

	private Material _instancedMaterial;

	[SerializeField]
	private Texture2D texture;

	[SerializeField]
	private ChannelIndex channelIndex;

	[SerializeField]
	private float minIntensity;

	[SerializeField]
	private float maxIntensity;

	[SerializeField]
	private float randomDuration;

	[SerializeField]
	private float presenceRandomDuration;

	[SerializeField]
	[Range(0f, 1f)]
	private float presenceAmount;

	[SerializeField]
	private Shader shaderSearchFilter;

	[SerializeField]
	private Renderer[] renderers;

	private Vector3 worldU;

	private Vector3 worldV;

	private Vector4 tilingOffset;

	[SerializeField]
	private bool displayAffectedRenderers;

	private float intensitySeed;

	private float presenceSeed;

	private Material instancedMaterial
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		get
		{
			return null;
		}
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnValidate()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[ContextMenu("Apply Texture")]
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void ApplyTexture()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDrawGizmosSelected()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public WashiLightController()
	{
	}
}
