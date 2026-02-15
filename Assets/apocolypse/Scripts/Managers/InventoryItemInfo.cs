using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryItemInfo : MonoBehaviour
{
    [Header(" Basic ")]
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI recyclePriceText;
    [field: SerializeField] public Button RecycleButton { get; private set; }

    [Header(" Colors ")]
    [SerializeField] private Image[] rarityDependentImages;

    [Header(" Weapon Specific ")]
    [SerializeField] private Button mergeButton;

    [Header(" Stats ")]
    [SerializeField] private Transform statContainersParent;

    public void Configure(Weapon weapon)
    {
        Color rarityColor = ColorHolder.GetColor(weapon.Level);

        StatData[] stats = WeaponStatsCalculator.GetStats(weapon.WeaponData, weapon.Level);

        Configure
        (
            weapon.WeaponData.Icon,
            weapon.WeaponData.Name + " (lvl " + (weapon.Level + 1) + ")",
            rarityColor,
            weapon.GetRecyclePrice(),
            stats
        );

        mergeButton.gameObject.SetActive(true);

        mergeButton.interactable = WeaponMerger.instance.CanMerge(weapon);
        mergeButton.onClick.RemoveAllListeners();
        mergeButton.onClick.AddListener(WeaponMerger.instance.Merge);
    }

    public void Configure(ObjectDataSO objectData)
    {
        Color rarityColor = ColorHolder.GetColor(objectData.Rarity);

        Configure
        (
            objectData.Icon,
            objectData.Name,
            rarityColor,
            objectData.RecyclePrice, 
            objectData.Stats
        );

        mergeButton.gameObject.SetActive(false);
    }

    private void Configure(Sprite itemIcon, string name, Color rarityColor, int recyclePrice, StatData[] stats)
    {
        statContainersParent.Clear();

        icon.sprite = itemIcon;
        nameText.text = name;
        nameText.color = rarityColor;

        foreach (Image image in rarityDependentImages)
            image.color = rarityColor;

        recyclePriceText.text = recyclePrice.ToString();

        StatContainerManager.GenerateStatContainers(stats, statContainersParent);
    }
}
