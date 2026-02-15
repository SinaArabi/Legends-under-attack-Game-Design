using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSelectionManager : MonoBehaviour, IGameStateListener
{
    [Header(" Elements ")]
    [SerializeField] private PlayerWeapons playerWeapons;
    [SerializeField] private Transform containersParent;
    [SerializeField] private WeaponSelectionContainer weaponContainerPrefab;

    [Header(" Data ")]
    [SerializeField] private WeaponDataSO[] starterWeapons;
    private WeaponDataSO selectedWeapon;
    private int initialWeaponLevel;

    public void GameStateChangedCallback(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.GAME:

                // Prevent adding it twice
                if(selectedWeapon != null)
                {
                    playerWeapons.TryAddWeapon(selectedWeapon, initialWeaponLevel);
                    
                    selectedWeapon = null;
                    initialWeaponLevel = 0;
                }
                
                break;

            case GameState.WEAPONSELECTION:
                Configure();
                break;
        }
    }

    [NaughtyAttributes.Button]
    private void Configure()
    {
        containersParent.Clear();

        for (int i = 0; i < 3; i++)
            GenerateWeapon();        
    }

    private void GenerateWeapon()
    {
        WeaponSelectionContainer container = Instantiate(weaponContainerPrefab, containersParent);

        WeaponDataSO weaponData = starterWeapons[Random.Range(0, starterWeapons.Length)];
        int level = Random.Range(0, 2);

        container.Configure(weaponData, level, () => WeaponSelectedAction(container, weaponData, level));
    }

    private void WeaponSelectedAction(WeaponSelectionContainer selectedContainer, WeaponDataSO weaponData, int weaponLevel)
    {
        WeaponSelectedCallback(selectedContainer);

        selectedWeapon = weaponData;
        initialWeaponLevel = weaponLevel;
    }

    private void WeaponSelectedCallback(WeaponSelectionContainer selectedContainer)
    {
        foreach(WeaponSelectionContainer container in containersParent.GetComponentsInChildren<WeaponSelectionContainer>())
        {
            if (selectedContainer == container)
                container.Select();
            else
                container.Deselect();
        }
    }
}
