using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class WeaponSelectionContainer : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Button button;
    [SerializeField] private Image outline;
    [SerializeField] private Transform statsParent;
    //[SerializeField] private PlayerStatContainer statsContainerPrefab;

    [Header(" Local Elements ")]
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI nameText;

    public WeaponDataSO Data { get; private set; }

    [Header(" Colors ")]
    [SerializeField] private Image[] rarityDependentImages;
    [SerializeField] private Outline[] rarityDependentOutlines;

    /*
    [Header(" Actions ")]
    public static Action<WeaponSelectionContainer> onSelected;
    */

    public void Configure(WeaponDataSO data, int level, Action callback)
    {
        Configure(data.Icon, data.Name, level, data);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => callback?.Invoke());
    }

    private void Configure(Sprite icon, string name, int level, WeaponDataSO data)
    {
        Color rarityColor = ColorHolder.GetColor(level);
        Color rarityOutlineColor = ColorHolder.GetOutlineColor(level);

        Data = data;

        image.sprite = icon;

        nameText.text = name + " (lvl " + (level+1) + ")";
        nameText.color = rarityColor;

        foreach (Image toColor in rarityDependentImages)
            toColor.color = rarityColor;

        foreach (Outline toColor in rarityDependentOutlines)
            toColor.effectColor = rarityOutlineColor;

        StatData[] stats = WeaponStatsCalculator.GetStats(data, level);
        StatContainerManager.GenerateStatContainers(stats, statsParent);
    }

    public void Select()
    {
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector3.one * 1.075f, .3f).setEase(LeanTweenType.easeInOutSine);
    }

    public void Deselect()
    {
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector3.one, .3f);
    }
}
