using System;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIVirtualJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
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
	public float joystickRange;

	public float magnitudeMultiplier;

	public bool invertXOutputValue;

	public bool invertYOutputValue;

	[Header("Output")]
	public Event joystickOutputEvent;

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
	private Vector2 ApplySizeDelta(Vector2 position)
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
	public UIVirtualJoystick()
	{
	}
}
