using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChestObjectContainer : MonoBehaviour
{
    [Header(" Managers ")]
    private WaveTransitionManager waveTransitionManager;

    [Header(" Elements ")]
    [SerializeField] private Transform statsParent;

    [Header(" Local Elements ")]
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI nameText;
    public ObjectDataSO ObjectData { get; private set; }

    [Header(" Selling ")]
    [SerializeField] private Button takeButton;
    [SerializeField] private Button recycleButton;
    [SerializeField] private TextMeshProUGUI recyclePriceText;

    [Header(" Colors ")]
    [SerializeField] private Image[] rarityDependentImages;
    [SerializeField] private Outline[] rarityDependentOutlines;

    public void Configure(ObjectDataSO data, WaveTransitionManager waveTransitionManager)
    {
        Color rarityColor = ColorHolder.GetColor(data.Rarity);

        ObjectData = data;
        this.waveTransitionManager = waveTransitionManager;

        image.sprite = data.Icon;

        nameText.text = data.Name;
        nameText.color = rarityColor;

        foreach (Image toColor in rarityDependentImages)
            toColor.color = rarityColor;

        foreach (Outline toColor in rarityDependentOutlines)
            toColor.effectColor = rarityColor;

        recyclePriceText.text = data.RecyclePrice.ToString();

        takeButton.onClick.AddListener(Take);
        recycleButton.onClick.AddListener(Recycle);

        StatContainerManager.GenerateStatContainers(data.Stats, statsParent);
    }

    private void Take()
    {
        waveTransitionManager.TakeObject();
    }

    private void Recycle()
    {
        waveTransitionManager.RecycleObject();
    }
}
