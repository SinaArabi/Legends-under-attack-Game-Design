using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

using Random = UnityEngine.Random;

public class ShopManager : MonoBehaviour, IGameStateListener
{
    [Header(" Shop ")]
    [SerializeField] private Transform containersParent;
    [SerializeField] private ShopItemContainer itemContainerPrefab;

    [Header(" Player Stuff ")]
    [SerializeField] private PlayerWeapons playerWeapons;
    [SerializeField] private PlayerObjects playerObjects;

    [Header(" Reroll ")]
    [SerializeField] private int rerollPrice;
    [SerializeField] private Button rerollButton;
    [SerializeField] private TextMeshProUGUI rerollPriceText;

    [Header(" Actions ")]
    public static Action onItemPurchased;

    private void Awake()
    {
        ShopItemContainer.onPurchased += ItemPurchasedCallback;
        CurrencyManager.onUpdated += CurrencyUpdatedCallback;
    }

    private void OnDestroy()
    {
        ShopItemContainer.onPurchased -= ItemPurchasedCallback;    
        CurrencyManager.onUpdated -= CurrencyUpdatedCallback;
    }

    public void GameStateChangedCallback(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.SHOP:
                Configure();
                UpdateReroll();
                break;
        }
    }

    private void Configure()
    {
        List<GameObject> toDestroy = new List<GameObject>();
        for (int i = 0; i < containersParent.childCount; i++)
        {
            ShopItemContainer container = containersParent.GetChild(i).GetComponent<ShopItemContainer>();

            if (!container.IsLocked)
                toDestroy.Add(container.gameObject);
        }

        while(toDestroy.Count > 0)
        {
            Transform t = toDestroy[0].transform;
            t.SetParent(null);
            Destroy(t.gameObject);
            toDestroy.RemoveAt(0);
        }
        
        int containersToAdd = 6 - containersParent.childCount;
        int weaponContainersCount = Random.Range(Mathf.Min(2, containersToAdd), containersToAdd);
        int objectContainersCount = containersToAdd - weaponContainersCount;

        // I will also have to consider objects
        WeaponDataSO[] weaponDatas = ResourceManager.Weapons;

        for (int i = 0; i < weaponContainersCount; i++)
        {
            WeaponDataSO weaponData = weaponDatas[Random.Range(0, weaponDatas.Length)];
            int weaponLevel = Random.Range(0, 2);

            ShopItemContainer containerInstance = Instantiate(itemContainerPrefab, containersParent);
            containerInstance.Configure(weaponData, weaponLevel);
        }

        ObjectDataSO[] objectDatas = ResourceManager.Objects;

        for (int i = 0; i < objectContainersCount; i++)
        {
            ObjectDataSO objectData = objectDatas[Random.Range(0, objectDatas.Length)];

            ShopItemContainer containerInstance = Instantiate(itemContainerPrefab, containersParent);
            containerInstance.Configure(objectData);
        }
    }

    public void Reroll()
    {
        CurrencyManager.instance.UseCurrency(rerollPrice);
        Configure();
    }

    private void UpdateReroll()
    {
        rerollPriceText.text = rerollPrice.ToString();
        rerollButton.interactable = CurrencyManager.instance.HasEnoughCurrency(rerollPrice);
    }

    private void ItemPurchasedCallback(ShopItemContainer container, int level)
    {
        if (container.WeaponData != null)
            TryPurchaseWeapon(container, level);
        else
            PurchaseObject(container);
    }

    private void TryPurchaseWeapon(ShopItemContainer container, int level)
    {
        if (playerWeapons.TryAddWeapon(container.WeaponData, level))
        {
            int price = WeaponStatsCalculator.GetPrice(container.WeaponData, level);
            CurrencyManager.instance.UseCurrency(price);

            onItemPurchased?.Invoke();

            Destroy(container.gameObject);
        }
    }

    private void PurchaseObject(ShopItemContainer container)
    {
        playerObjects.AddObject(container.ObjectData);

        CurrencyManager.instance.UseCurrency(container.ObjectData.Price);

        onItemPurchased?.Invoke();

        Destroy(container.gameObject);
    }

    private void CurrencyUpdatedCallback()
    {
        UpdateReroll();
    }
}
