using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Pool;

[RequireComponent(typeof(RangeEnemy))]
public class RangeEnemyAttack : MonoBehaviour
{
    [Header(" Elements ")]
    private Player player;

    [Header(" Settings ")]
    [SerializeField] private Transform shootingPoint;
    [SerializeField] private float fireRate;
    [SerializeField] private int damage;

    [Header(" Shooting ")]
    [SerializeField] private EnemyBullet bulletPrefab;
    private float fireDelay;
    private ObjectPool<EnemyBullet> bulletPool;
    private float shootingTimer;

    [Header(" Actions ")]
    public static Action onEnemyBulletShot;

    // Start is called before the first frame update
    void Start()
    {
        // We will need to update this with the player stats
        fireDelay = 1f / fireRate;
        shootingTimer = fireDelay;

        bulletPool = new ObjectPool<EnemyBullet>(CreateFunction, ActionOnGet, ActionOnRelease, ActionOnDestroy);
    }

    public void Configure(Player player)
    {
        this.player = player;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private EnemyBullet CreateFunction()
    {
        EnemyBullet bulletInstance = Instantiate(bulletPrefab, shootingPoint.position, Quaternion.identity);
        bulletInstance.Configure(this);

        return bulletInstance;
    }

    private void ActionOnGet(EnemyBullet bullet)
    {
        bullet.Reload();
        bullet.transform.position = shootingPoint.position;
        bullet.gameObject.SetActive(true);
    }

    private void ActionOnRelease(EnemyBullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void ActionOnDestroy(EnemyBullet bullet)
    {
        Destroy(bullet);
    }

    public void ReleaseBullet(EnemyBullet bullet)
    {
        bulletPool.Release(bullet);
    }

    public void AutoAim()
    {
        Vector2 direction = (player.transform.position - transform.position).normalized;
        ManageShooting(direction);
    }


    private void ManageShooting(Vector2 direction)
    {
        shootingTimer += Time.deltaTime;

        if (shootingTimer >= fireDelay)
        {
            shootingTimer = 0;
            Shoot(direction);
        }
    }

    private void Shoot(Vector2 direction)
    {
        EnemyBullet bulletInstance = bulletPool.Get();
        bulletInstance.Shoot(direction, damage);
    }
}
