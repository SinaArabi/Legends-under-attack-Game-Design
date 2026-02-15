using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class WeaponMerger : MonoBehaviour
{
    public static WeaponMerger instance;

    [Header(" Elements ")]
    [SerializeField] private PlayerWeapons playerWeapons;
    private List<Weapon> weaponsToMerge = new List<Weapon>(2);


    [Header(" Actions ")]
    public static Action<Weapon> onMerge;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void Merge()
    {
        if(weaponsToMerge.Count <= 1)
        {
            Debug.LogError("Nothing to merge, something went wrong...");
            return;
        }

        DestroyImmediate(weaponsToMerge[1].gameObject);

        weaponsToMerge[0].Upgrade();

        Weapon weapon = weaponsToMerge[0];
        weaponsToMerge.Clear();

        onMerge?.Invoke(weapon);
    }

    public bool CanMerge(Weapon weapon)
    {
        // If the weapon is already max level, prevent merging
        if (weapon.Level >= 3)
            return false;

        weaponsToMerge.Clear();
        weaponsToMerge.Add(weapon);

        // Loop through all of the player weapons and check if we have 2 instances of this weapon with the same level
        Weapon[] weapons = playerWeapons.GetWeapons();

        foreach(Weapon playerWeapon in weapons)
        {
            if (playerWeapon == null)
                continue;

            if (playerWeapon == weapon)
                continue;

            // Same type ?
            if (weapon.WeaponData.Name != playerWeapon.WeaponData.Name)
                continue;

            // Same level ?
            if (weapon.Level != playerWeapon.Level)
                continue;

            weaponsToMerge.Add(playerWeapon);

            // At this point, same weapon, same level, we can merge
            return true;
        }

        return false;
    }
}
