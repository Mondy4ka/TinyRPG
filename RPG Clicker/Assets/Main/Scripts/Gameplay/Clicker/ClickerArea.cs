using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickerArea : MonoBehaviour, IPointerDownHandler
{
    public event Action<PointerEventData> OnClick;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnClick?.Invoke(eventData);
    }
}