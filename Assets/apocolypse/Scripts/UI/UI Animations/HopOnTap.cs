using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class HopOnTap : MonoBehaviour, IPointerDownHandler
{
    private Vector2 initialPos;

    private void Start()
    {
        initialPos = GetComponent<RectTransform>().anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        float targetY = initialPos.y + Screen.height / 50;

        LeanTween.cancel(gameObject);
        GetComponent<RectTransform>().anchoredPosition = initialPos;
        LeanTween.moveY(GetComponent<RectTransform>(), targetY, .6f).setEase(LeanTweenType.punch).setIgnoreTimeScale(true);
    }
}
