using System;
using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIVirtualButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	[Serializable]
	public class BoolEvent : UnityEvent<bool>
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public BoolEvent()
		{
		}
	}

	[Serializable]
	public class Event : UnityEvent
	{
		[CallAnalysisNotSupported]
		[CallerCount(Count = 0)]
		public Event()
		{
		}
	}

	[Header("Output")]
	public BoolEvent buttonStateOutputEvent;

	public Event buttonClickOutputEvent;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void OnPointerUp(PointerEventData eventData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OutputButtonStateValue(bool buttonState)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OutputButtonClickEvent()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public UIVirtualButton()
	{
	}
}
