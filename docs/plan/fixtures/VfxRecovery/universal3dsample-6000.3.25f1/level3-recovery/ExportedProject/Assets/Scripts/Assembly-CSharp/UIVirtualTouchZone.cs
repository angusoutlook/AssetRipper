using System;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIVirtualTouchZone : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[Serializable]
	public class Event : UnityEvent<Vector2>
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public Event()
		{
		}
	}

	[Header("Rect References")]
	public RectTransform containerRect;

	public RectTransform handleRect;

	[Header("Settings")]
	public bool clampToMagnitude;

	public float magnitudeMultiplier;

	public bool invertXOutputValue;

	public bool invertYOutputValue;

	private Vector2 pointerDownPosition;

	private Vector2 currentPointerPosition;

	[Header("Output")]
	public Event touchZoneOutputEvent;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SetupHandle()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void OnDrag(PointerEventData eventData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void OnPointerUp(PointerEventData eventData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OutputPointerEventValue(Vector2 pointerPosition)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void UpdateHandleRectPosition(Vector2 newPosition)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void SetObjectActiveState(GameObject targetObject, bool newState)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private Vector2 GetDeltaBetweenPositions(Vector2 firstPosition, Vector2 secondPosition)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private Vector2 ClampValuesToMagnitude(Vector2 position)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private Vector2 ApplyInversionFilter(Vector2 position)
	{
		return default;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private float InvertValue(float value)
	{
		return 0f;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public UIVirtualTouchZone()
	{
	}
}
