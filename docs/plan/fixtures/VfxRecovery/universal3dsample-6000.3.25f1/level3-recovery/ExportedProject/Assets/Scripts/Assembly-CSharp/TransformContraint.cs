using System.Collections.Generic;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class TransformContraint : MonoBehaviour
{
	public Transform pivot;

	[Header("Constraints")]
	public Transform constraintA;

	public Transform constraintB;

	[Range(0f, 1f)]
	public float blendContraints;

	[Header("Blend Controls")]
	[Range(0f, 1f)]
	public float blendTotal;

	[Range(0f, 1f)]
	public float blendPosition;

	[Range(0f, 1f)]
	public float blendRotation;

	[Range(0f, 1f)]
	public float blendScale;

	private Vector3 positionWS;

	private Quaternion rotation;

	private Vector3 scale;

	public float dampening;

	private Vector3 posVel;

	private Quaternion rotVel;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnEnable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDisable()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void BeginFrame(ScriptableRenderContext context, List<Camera> cameras)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void EndFrame(ScriptableRenderContext context, List<Camera> cameras)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void UpdateConstraint()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public TransformContraint()
	{
	}
}
