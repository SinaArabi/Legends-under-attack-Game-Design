using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BumpyButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    float animationDuration = .6f;

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button == null || !button.interactable)
            return;

        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, new Vector2(1.1f, .9f), animationDuration).setEase(LeanTweenType.easeOutElastic).setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (button == null || !button.interactable)
            return;

        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector2.one, animationDuration).setEase(LeanTweenType.easeOutElastic).setIgnoreTimeScale(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (button == null || !button.interactable)
            return;

        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector2.one, animationDuration).setEase(LeanTweenType.easeOutElastic).setIgnoreTimeScale(true);
    }
}
