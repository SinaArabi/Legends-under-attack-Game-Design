using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class ScalenRotate : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        //float targetY = GetComponent<RectTransform>().anchoredPosition.y + Screen.height / 50;

        LeanTween.cancel(gameObject);

        transform.localScale = Vector2.one;
        LeanTween.scale(GetComponent<RectTransform>(), Vector2.one * 1.1f, 1).setEase(LeanTweenType.punch).setIgnoreTimeScale(true);

        transform.rotation = Quaternion.identity;
        int sign = (int)Mathf.Sign(Random.Range(-1f, 1f));
        LeanTween.rotateAround(GetComponent<RectTransform>(), Vector3.forward, sign * 15, 1f).setEase(LeanTweenType.punch).setIgnoreTimeScale(true);
    }
}