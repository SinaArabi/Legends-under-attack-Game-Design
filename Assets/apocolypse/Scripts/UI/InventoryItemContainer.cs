using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class InventoryItemContainer : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Image coloredContainer;
    [SerializeField] private Image image;
    public int Index { get; private set; }
    public Weapon Weapon { get; private set; }
    public ObjectDataSO ObjectData { get; private set; }
    private Action<InventoryItemContainer> clickedCallback;

    public void Configure(Sprite icon)
    {
        image.sprite = icon;

        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(() => clickedCallback?.Invoke(this));
    }

    public void Configure(Weapon weapon, int index, Action<InventoryItemContainer> clickedCallback)
    {
        Index = index;
        Weapon = weapon;

        coloredContainer.color = ColorHolder.GetColor(weapon.Level);

        this.clickedCallback = clickedCallback;
        Configure(weapon.WeaponData.Icon);
    }

    public void Configure(ObjectDataSO objectData, Action<InventoryItemContainer> clickedCallback)
    {
        coloredContainer.color = ColorHolder.GetColor(objectData.Rarity);

        ObjectData = objectData;
        this.clickedCallback = clickedCallback;
        Configure(objectData.Icon);
    }
}
