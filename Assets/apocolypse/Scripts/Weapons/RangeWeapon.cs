using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;
using UnityEngine.Pool;

public class RangeWeapon : Weapon, IPlayerStatsDependency
{
    [Header(" Shooting ")]
    private ObjectPool<Bullet> bulletPool;
    private Bullet bulletPrefab;

    [Header(" Settings ")]
    [SerializeField] private Transform shootingPoint;

    [Header(" Actions ")]
    public static Action onBulletShot;
    
    // Start is called before the first frame update
    new void Start()
    {
        base.Start();

        bulletPrefab = WeaponData.bulletPrefab;
        bulletPool = new ObjectPool<Bullet>(CreateFunction, ActionOnGet, ActionOnRelease, ActionOnDestroy, true, 1000);
    }

    // Update is called once per frame
    void Update()
    {
        AutoAim();
    }

    private Bullet CreateFunction()
    {
        Bullet bulletInstance = Instantiate(bulletPrefab, shootingPoint.position, Quaternion.identity);
        bulletInstance.Configure(this);

        return bulletInstance;
    }

    private void ActionOnGet(Bullet bullet)
    {
        bullet.Reload();
        bullet.transform.position = shootingPoint.position;
        bullet.gameObject.SetActive(true);
    }

    private void ActionOnRelease(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void ActionOnDestroy(Bullet bullet)
    {
        Destroy(bullet);
    }

    public void ReleaseBullet(Bullet bullet)
    {
        bulletPool.Release(bullet);
    }

    private void AutoAim()
    {
        IDamageable closestEnemy = GetClosestEnemy();

        if (closestEnemy == null)
        {
            transform.up = Vector2.Lerp(transform.up, Vector3.up, Time.deltaTime * Application.targetFrameRate * .1f);
            return;
        }

        transform.up = (closestEnemy.Transform.position - transform.position).normalized;

        ManageShooting(transform.up);
    }


    private void ManageShooting(Vector2 direction)
    {
        attackTimer += Time.deltaTime;

        if(attackTimer >= attackDelay)
        {
            attackTimer = 0;
            Shoot(direction);
        }
    }

    private void Shoot(Vector2 direction)
    {
        int damage = GetDamage(out bool isCriticalHit);

        Bullet bulletInstance = bulletPool.Get();
        bulletInstance.Shoot(direction, damage, isCriticalHit);

        onBulletShot?.Invoke();
    }

    public void UpdateStats(PlayerStatsManager playerStatsManager)
    {
        ConfigureStats();

        attackDelay /= 1 + (playerStatsManager.GetStatValue(Stat.AttackSpeed) / 100);
        damage = Mathf.RoundToInt(damage * (1 + (playerStatsManager.GetStatValue(Stat.Attack) / 100)));
        criticalChance = Mathf.RoundToInt(criticalChance * (1 + (playerStatsManager.GetStatValue(Stat.CriticalChance) / 100)));
        criticalPercent += playerStatsManager.GetStatValue(Stat.CriticalPercent);
        range += playerStatsManager.GetStatValue(Stat.Range) / 10;
    }
}
