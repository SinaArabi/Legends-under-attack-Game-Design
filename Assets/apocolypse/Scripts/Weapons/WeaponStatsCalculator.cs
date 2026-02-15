using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WeaponStatsCalculator 
{
    public static StatData[] GetStats(WeaponDataSO WeaponData, int Level)
    {
        List<StatData> stats = new List<StatData>();

        float multiplier = 1 + (float)Level / 3;

        stats.Add(new StatData(Stat.Attack, (int)(WeaponData.GetStat(Stat.Attack) * multiplier)));
        stats.Add(new StatData(Stat.AttackSpeed, WeaponData.GetStat(Stat.AttackSpeed) * multiplier));

        if (WeaponData.Prefab.GetType() == typeof(RangeWeapon))
            stats.Add(new StatData(Stat.Range, WeaponData.GetStat(Stat.Range) * multiplier));
        else
            stats.Add(new StatData(Stat.Range, WeaponData.GetStat(Stat.Range)));

        stats.Add(new StatData(Stat.CriticalChance, (int)(WeaponData.GetStat(Stat.CriticalChance) * multiplier)));
        stats.Add(new StatData(Stat.CriticalPercent, WeaponData.GetStat(Stat.CriticalPercent) * multiplier));

        return stats.ToArray();
    }

    public static float GetStat(StatData[] data, Stat stat)
    {
        foreach (StatData statData in data)
            if (statData.playerStat == stat)
                return statData.value;

        return 0;
    }

    public static int GetPrice(WeaponDataSO data, int level)
    {
        float multiplier = 1 + (float)level / 3;
        return (int)(data.Price * multiplier);
    }
}
