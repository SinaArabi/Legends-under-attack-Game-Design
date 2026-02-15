using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "Character", menuName = "Scriptable Objects/New Character", order = 0)]
public class CharacterDataSO : ScriptableObject
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Sprite { get; private set; }

    [field: SerializeField] public int PurchasePrice { get; private set; }

    [NaughtyAttributes.HorizontalLine]
    [SerializeField] [Tooltip("Percent")]       private float attack;
    [SerializeField] [Tooltip("Percent")]       private float attackSpeed;
    [SerializeField] [Tooltip("Percent")]       private float criticalChance;
    [SerializeField] [Tooltip("Addend")]        private float criticalPercent;
    [SerializeField] [Tooltip("Percent")]       private float moveSpeed;
    [SerializeField] [Tooltip("Addend")]        private float maxHealth;
    [SerializeField] [Tooltip("Addend")]        private float range;
    [SerializeField] [Tooltip("Frequency")]     private float healthRecoverySpeed;
    [SerializeField] [Tooltip("Percent")]       private float armor;
    [SerializeField] [Tooltip("Percent")]       private float luck;
    [SerializeField] [Tooltip("Percent")]       private float dodge;
    [SerializeField] [Tooltip("Percent")]       private float lifeSteal;

    public StatData[] PlayerStats 
    {
        get
        {
            return new StatData[] 
            { 
                new StatData(Stat.Attack,               attack),
                new StatData(Stat.AttackSpeed,          attackSpeed),
                new StatData(Stat.CriticalChance,       criticalChance),
                new StatData(Stat.CriticalPercent,      criticalPercent),
                new StatData(Stat.MoveSpeed,            moveSpeed),
                new StatData(Stat.MaxHealth,            maxHealth),
                new StatData(Stat.Range,                range),
                new StatData(Stat.HealthRecoverySpeed,  healthRecoverySpeed),
                new StatData(Stat.Armor,                armor),
                new StatData(Stat.Luck,                 luck),
                new StatData(Stat.Dodge,                dodge),
                new StatData(Stat.LifeSteal,            lifeSteal)
            };
        }
        private set { } 
    }




    public StatData[] GetNonNeutralStats()
    {
        List<StatData> nonNeutralStats = new List<StatData>();

        for (int i = 0; i < PlayerStats.Length; i++)
        {
            if (PlayerStats[i].value == 0)
                continue;

            nonNeutralStats.Add(PlayerStats[i]);
        }

        return nonNeutralStats.ToArray();
    }
}


[Serializable]
public struct StatData
{
    public Stat playerStat;
    public float value;

    public StatData (Stat playerStat, float value)
    {
        this.playerStat = playerStat;
        this.value = value;
    }

    public static StatData operator +(StatData data1, StatData data2)
    {
        if(data1.playerStat != data2.playerStat)
        {
            Debug.LogError("Invalid operation, Data types do not match...\nFalling back to the first element.");
            return data1;
        }

        float result = data1.value + data2.value;
        

        return new StatData(data1.playerStat, result);
    }

    public static StatData operator -(StatData data1, StatData data2)
    {
        if (data1.playerStat != data2.playerStat)
        {
            Debug.LogError("Invalid operation, Data types do not match...\nFalling back to the first element.");
            return data1;
        }

        StatData psd = new StatData(data2.playerStat, -data2.value);
        return data1 + psd;
    }
}