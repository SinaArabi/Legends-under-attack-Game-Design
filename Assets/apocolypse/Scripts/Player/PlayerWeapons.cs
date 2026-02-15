using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapons : MonoBehaviour
{
    [Header(" Element ")]
    [SerializeField] private WeaponPosition[] weaponPositions;

    public bool TryAddWeapon(WeaponDataSO weaponData, int initialWeaponLevel)
    {
        Weapon weapon = weaponData.Prefab;

        for (int i = 0; i < weaponPositions.Length; i++)
        {
            if (weaponPositions[i].Weapon != null)
                continue;

            weaponPositions[i].AssignWeapon(weapon, initialWeaponLevel);
            return true;
        }

        return false;
    }

    public void RecycleWeapon(int weaponIndex)
    {
        int index = 0;
        foreach(WeaponPosition weaponPosition in weaponPositions)
        {
            if (weaponIndex > index)
            { 
                index++; 
                continue; 
            }

            int recyclePrice = weaponPosition.Weapon.GetRecyclePrice();
            CurrencyManager.instance.AddCurrency(recyclePrice);

            weaponPosition.RemoveWeapon();
            break;
        }
    }

    public Weapon[] GetWeapons()
    {
        List<Weapon> weapons = new List<Weapon>();

        foreach (WeaponPosition weaponPosition in weaponPositions)
            if (weaponPosition.Weapon != null)
                weapons.Add(weaponPosition.Weapon);
            else
                weapons.Add(null);

        return weapons.ToArray();
    }
}
