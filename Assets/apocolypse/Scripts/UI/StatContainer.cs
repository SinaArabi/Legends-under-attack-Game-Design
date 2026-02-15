using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatContainer : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Image statImage;
    [SerializeField] private TextMeshProUGUI statText;
    [SerializeField] private TextMeshProUGUI valueText;

    public void Configure(Sprite icon, string statName, string valueString, int statValueSign)
    {
        statImage.sprite = icon;
        statText.text = statName;
        valueText.text = valueString;

        if (statValueSign == 1)
            valueText.color = Color.green;
        else if (statValueSign == -1)
            valueText.color = Color.red;
        else
            valueText.color = Color.white;
    }

    public float GetFontSize()
    {
        return statText.fontSize;
    }

    public void SetFontSize(float fontSize)
    {
        statText.fontSizeMax = fontSize;
        valueText.fontSizeMax = fontSize;
    }
}
