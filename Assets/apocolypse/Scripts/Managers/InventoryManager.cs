using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour, IGameStateListener
{
    [Header(" Managers ")]
    [SerializeField] private ShopManagerUI shopManagerUI;
    [SerializeField] private InventoryItemInfo itemInfo;

    [Header(" Elements ")]
    [SerializeField] private Transform itemContainersParent;
    [SerializeField] private Transform pauseItemContainersParent;
    [SerializeField] private InventoryItemContainer itemContainer;

    [Header(" Player Stuff ")]
    [SerializeField] private PlayerWeapons playerWeapons;
    [SerializeField] private PlayerObjects playerObjects;

    private void Awake()
    {
        ShopManager.onItemPurchased += WeaponPurchasedCallback;
        WeaponMerger.onMerge        += WeaponMergedCallback;
        GameManager.onGamePaused    += Configure;
    }


    private void OnDestroy()
    {
        ShopManager.onItemPurchased -= WeaponPurchasedCallback;        
        WeaponMerger.onMerge        -= WeaponMergedCallback;
        GameManager.onGamePaused    -= Configure;
    }

    private void RecycleWeapon(int weaponIndex)
    {
        // Tell the player to destroy the weapon at that index
        playerWeapons.RecycleWeapon(weaponIndex);
        shopManagerUI.HideItemInfo();
        Configure();
    }

    private void RecycleObject(ObjectDataSO objectData)
    {
        playerObjects.RecycleObject(objectData);
        shopManagerUI.HideItemInfo();
        Configure();
    }

    public void GameStateChangedCallback(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.SHOP:
                Configure();
                break;
        }
    }

    public void Configure()
    {
        itemContainersParent.Clear();
        pauseItemContainersParent.Clear();

        // Here what we need to do is check what weapons the player has and display a container for each one of these!!!
        Weapon[] weapons = playerWeapons.GetWeapons();

        for (int i = 0; i < weapons.Length; i++)
        {
            Weapon weapon = weapons[i];

            // This ensures that we give the proper index to each inventoryWeaponContainer
            // Additionnaly, I could have passed on the WeaponPosition as an argument
            // Deserves reflection
            if (weapon == null)
                continue;

            InventoryItemContainer containerInstance = Instantiate(itemContainer, itemContainersParent);
            InventoryItemContainer pauseContainerInstance = Instantiate(itemContainer, pauseItemContainersParent);

            containerInstance.Configure(weapon, i, (containerInstance) => ShowItemInfo(containerInstance));
            pauseContainerInstance.Configure(weapon, i, null);
        }

        ObjectDataSO[] objectDatas = playerObjects.Objects.ToArray();

        for (int i = 0; i < objectDatas.Length; i++)
        {
            InventoryItemContainer containerInstance = Instantiate(itemContainer, itemContainersParent);
            InventoryItemContainer pauseContainerInstance = Instantiate(itemContainer, pauseItemContainersParent);

            containerInstance.Configure(objectDatas[i], (containerInstance) => ShowItemInfo(containerInstance));
            pauseContainerInstance.Configure(objectDatas[i], null);
        }
    }

    public void ShowItemInfo(InventoryItemContainer itemContainer)
    {
        // Check if that's a weapon or an object
        Weapon weapon = itemContainer.Weapon;
        if(weapon != null)
        {
            ConfigureWeaponInfo(weapon, itemContainer.Index);
            return;
        }    

        ObjectDataSO objectData = itemContainer.ObjectData;
        ConfigureObjectInfo(objectData);
    }

    private void ConfigureWeaponInfo(Weapon weapon, int index)
    {
        itemInfo.Configure(weapon);

        itemInfo.RecycleButton.onClick.RemoveAllListeners();
        itemInfo.RecycleButton.onClick.AddListener(() => RecycleWeapon(index));

        shopManagerUI.ShowItemInfo();
    }

    private void ConfigureObjectInfo(ObjectDataSO objectData)
    {
        itemInfo.Configure(objectData);

        itemInfo.RecycleButton.onClick.RemoveAllListeners();
        itemInfo.RecycleButton.onClick.AddListener(() => RecycleObject(objectData));

        shopManagerUI.ShowItemInfo();
    }

    private void WeaponPurchasedCallback()
    {
        Configure();
    }


    private void WeaponMergedCallback(Weapon mergedWeapon)
    {
        ConfigureAfterMerge(mergedWeapon);
        itemInfo.Configure(mergedWeapon);
    }

    private void ConfigureAfterMerge(Weapon mergedWeapon)
    {
        itemContainersParent.Clear();

        Weapon[] weapons = playerWeapons.GetWeapons();

        for (int i = 0; i < weapons.Length; i++)
        {
            Weapon weapon = weapons[i];

            if (weapon == null)
                continue;

            InventoryItemContainer containerInstance = Instantiate(itemContainer, itemContainersParent);
            containerInstance.Configure(weapon, i, (containerInstance) => ShowItemInfo(containerInstance));

            if (weapon == mergedWeapon)
                ShowItemInfo(containerInstance);
        }

        ObjectDataSO[] objectDatas = playerObjects.Objects.ToArray();

        for (int i = 0; i < objectDatas.Length; i++)
        {
            InventoryItemContainer containerInstance = Instantiate(itemContainer, itemContainersParent);
            containerInstance.Configure(objectDatas[i], (containerInstance) => ShowItemInfo(containerInstance));
        }
    }
}
