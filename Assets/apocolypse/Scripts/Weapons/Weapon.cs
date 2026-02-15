using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public abstract class Weapon : MonoBehaviour
{
    // data
    [field: SerializeField] public WeaponDataSO WeaponData { get; private set; }

    [Header(" Elements ")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected Transform rendererTransform;

    [Header(" Layer Mask  ")]
    [SerializeField] protected LayerMask enemyMask;

    [Header(" Stats ")]
    protected float range;
    protected int damage;
    protected float criticalPercent;
    protected int criticalChance;

    [Header(" Attacking ")]
    protected float attackTimer;
    protected float attackDelay;

    [Header(" Level ")]
    public int Level { get; private set; }

    [Header(" Actions ")]
    public static Action onSpawned;

    // Start is called before the first frame update
    protected void Start()
    {
        // We will need to update this with the player stats
        //attackDelay = WeaponData.ReloadTime;
        ConfigureStats();

        if (animator != null)
            animator.runtimeAnimatorController = WeaponData.AnimatorOverride;

        onSpawned?.Invoke();
    }

    protected void ConfigureStats()
    {
        StatData[] statDatas = WeaponStatsCalculator.GetStats(WeaponData, Level);

        damage = (int)WeaponStatsCalculator.GetStat(statDatas, Stat.Attack);

        attackDelay = 1f / WeaponStatsCalculator.GetStat(statDatas, Stat.AttackSpeed);
        attackTimer = attackDelay;

        range = WeaponStatsCalculator.GetStat(statDatas, Stat.Range);

        criticalChance = (int)WeaponStatsCalculator.GetStat(statDatas, Stat.CriticalChance);
        criticalPercent = WeaponStatsCalculator.GetStat(statDatas, Stat.CriticalPercent);
    }

    protected IDamageable GetClosestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemyMask);

        if (enemies.Length <= 0)
            return null;

        IDamageable closestEnemy = null;
        float minDistance = 5000;

        for (int i = 0; i < enemies.Length; i++)
        {
            float distance = Vector2.Distance(transform.position, enemies[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemies[i].GetComponent<IDamageable>();
            }
        }

        return closestEnemy;
    }

    protected int GetDamage(out bool isCriticalHit)
    {
        isCriticalHit = Random.Range(0, 100) <= criticalChance;

        if (isCriticalHit)
            return Mathf.RoundToInt(damage * criticalPercent);
        
        return damage;
    }

    public StatData[] GetStats() => WeaponStatsCalculator.GetStats(WeaponData, Level);

    public int GetRecyclePrice()
    {
        return (int)(WeaponData.RecyclePrice * (1 + ((float)Level / 3)));
    }

    [NaughtyAttributes.Button]
    public void Upgrade()
    {
        Level++;
        ConfigureStats();
    }

    public void UpgradeTo(int level)
    {
        Level = level;
        ConfigureStats();
    }
}
