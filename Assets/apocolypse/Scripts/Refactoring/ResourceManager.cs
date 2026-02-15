using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ResourceManager 
{
    const string weaponsPath        = "Data/Weapons/";
    const string objectsPath        = "Data/Objects/";
    const string charactersPath     = "Data/Characters/";
    const string statIconDataPath   = "Data/Stat Icons";

    public static WeaponDataSO[] Weapons 
    { 
        get { return Resources.LoadAll<WeaponDataSO>(weaponsPath); }
        private set { }
    }

    public static ObjectDataSO[] Objects
    {
        get { return Resources.LoadAll<ObjectDataSO>(objectsPath); }
        private set { }
    }
    
    public static CharacterDataSO[] Characters
    {
        get { return Resources.LoadAll<CharacterDataSO>(charactersPath); }
        private set { }
    }


    private static StatIcon[] statIcons;
    public static Sprite GetStatIcon(Stat playerStat)
    {
        if(statIcons == null)
        {
            StatIconDataSO data = Resources.Load<StatIconDataSO>(statIconDataPath);
            statIcons = data.StatIcons;
        }

        foreach (StatIcon playerStatIcon in statIcons)
            if (playerStatIcon.stat == playerStat)
                return playerStatIcon.icon;

        return null;
    }
}
