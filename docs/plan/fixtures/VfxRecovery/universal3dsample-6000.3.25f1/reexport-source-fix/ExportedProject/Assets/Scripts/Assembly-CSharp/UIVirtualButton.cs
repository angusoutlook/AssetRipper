using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIVirtualButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	[Serializable]
	public class BoolEvent : UnityEvent<bool>
	{
	}

	[Serializable]
	public class Event : UnityEvent
	{
	}

	[Header("Output")]
	public BoolEvent buttonStateOutputEvent;

	public Event buttonClickOutputEvent;

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	private void OutputButtonStateValue(bool buttonState)
	{
	}

	private void OutputButtonClickEvent()
	{
	}
}
