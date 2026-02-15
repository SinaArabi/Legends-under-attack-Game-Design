using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ShopItemContainer : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Button purchaseButton;
    [SerializeField] private Transform statsParent;

    [Header(" Local Elements ")]
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI nameText;
    public WeaponDataSO WeaponData { get; private set; }
    public ObjectDataSO ObjectData { get; private set; }
    private int weaponLevel;

    [Header(" Selling ")]
    [SerializeField] private TextMeshProUGUI priceText;

    [Header(" Colors ")]
    [SerializeField] private Image[] rarityDependentImages;
    [SerializeField] private Outline[] rarityDependentOutlines;

    [Header(" Lock Settings ")]
    [SerializeField] private Button lockButton;
    [SerializeField] private Image lockImage;
    [SerializeField] private Sprite lockedSprite, unlockedSprite;
    public bool IsLocked { get; private set; }

    [Header(" Actions ")]
    public static Action<ShopItemContainer, int> onPurchased;

    private void Awake()
    {
        CurrencyManager.onUpdated += CurrencyUpdatedCallback;
    }

    private void OnDestroy()
    {
        CurrencyManager.onUpdated -= CurrencyUpdatedCallback;
    }

    public void Configure(WeaponDataSO data, int level)
    {
        weaponLevel = level;

        Color rarityColor = ColorHolder.GetColor(level);
        Color rarityOutlineColor = ColorHolder.GetOutlineColor(level);

        WeaponData = data;
        int weaponPrice = WeaponStatsCalculator.GetPrice(data, level);
        StatData[] stats = WeaponStatsCalculator.GetStats(data, level);

        Configure(
            data.Icon,
            data.Name + " (lvl " + (level + 1) + ")",
            rarityColor,
            rarityOutlineColor,
            weaponPrice,
            stats
            );

        lockButton.onClick.AddListener(LockButtonCallback);
        UpdateLockVisuals();
    }

    public void Configure(ObjectDataSO data)
    {
        Color rarityColor = ColorHolder.GetColor(data.Rarity);
        Color rarityOutlineColor = ColorHolder.GetOutlineColor(data.Rarity);

        ObjectData = data;

        Configure(
            data.Icon,
            data.Name,
            rarityColor,
            rarityOutlineColor,
            data.Price,
            data.Stats
            );        

        lockButton.onClick.AddListener(LockButtonCallback);
        UpdateLockVisuals();
    }

    private void Configure(Sprite icon, string name, Color rarityColor, Color outlineColor, int price, StatData[] stats)
    {
        image.sprite = icon;

        nameText.text = name;
        nameText.color = rarityColor;

        priceText.text = price.ToString();

        foreach (Image toColor in rarityDependentImages)
            toColor.color = rarityColor;

        foreach (Outline toColor in rarityDependentOutlines)
            toColor.effectColor = outlineColor;

        purchaseButton.onClick.AddListener(Purchase);
        purchaseButton.interactable = CurrencyManager.instance.HasEnoughCurrency(price);

        StatContainerManager.GenerateStatContainers(stats, statsParent);
    }

    private void CurrencyUpdatedCallback()
    {
        int itemPrice;

        if (WeaponData != null)
            itemPrice = WeaponStatsCalculator.GetPrice(WeaponData, weaponLevel);
        else
            itemPrice = ObjectData.Price;

        purchaseButton.interactable = CurrencyManager.instance.HasEnoughCurrency(itemPrice);
    }

    private void Purchase()
    {
        onPurchased?.Invoke(this, weaponLevel);
    }

    private void LockButtonCallback()
    {
        IsLocked = !IsLocked;
        UpdateLockVisuals();
    }

    private void UpdateLockVisuals()
    {
        lockImage.sprite = IsLocked ? lockedSprite : unlockedSprite;
    }
}
