using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;
using UnityEngine.Pool;

public class MeleeWeapon : Weapon, IPlayerStatsDependency
{
    enum State { Idle, Attacking }
    private State state;

    [Header(" Attacking ")]
    [SerializeField] private Transform hitDetectionPosition;

    [Header(" Actions ")]
    public static Action<AudioClip> onAttack;

    [Header(" Effects ")]
    [SerializeField] private ParticleSystem hitParticles;

    // Update is called once per frame
    void Update()
    {
        ManageState();
    }

    private void ManageState()
    {
        switch(state)
        {
            case State.Idle:
                AutoAim();
                break;

            case State.Attacking:
                AttackingState();
                break;
        }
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

        ManageAttack();
    }


    private void ManageAttack()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackDelay)
        {
            attackTimer = 0;
            Attack();
        }
    }

    List<IDamageable> damageablesAttacked = new List<IDamageable>();
    private void Attack()
    {        
        state = State.Attacking;
       
        damageablesAttacked.Clear();

        animator.speed = 1f / attackDelay;

        animator.Play("Attack");
    }

    private void AttackingState()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(hitDetectionPosition.position, .1f, enemyMask);

        foreach(Collider2D enemyCollider in enemies)
        {
            if (damageablesAttacked.Contains(enemyCollider.GetComponent<IDamageable>()))
                continue;

            damageablesAttacked.Add(enemyCollider.GetComponent<IDamageable>());

            hitParticles.Play();

            onAttack?.Invoke(WeaponData.AttackSound);

            int damage = GetDamage(out bool isCriticalHit);
            enemyCollider.GetComponent<Enemy>().TakeDamage(damage, isCriticalHit);
        }
    }

    // This is called by Animation Event
    private void StopAttack()
    {
        state = State.Idle;
    }
      

    public void UpdateStats(PlayerStatsManager playerStatsManager)
    {
        // We do this to reset the weapon stats, and take its level into account 
        ConfigureStats();

        attackDelay /= 1 + (playerStatsManager.GetStatValue(Stat.AttackSpeed) / 100);
        damage = Mathf.RoundToInt(damage * (1 + (playerStatsManager.GetStatValue(Stat.Attack) / 100)));
        criticalChance = Mathf.RoundToInt(criticalChance * (1 + (playerStatsManager.GetStatValue(Stat.CriticalChance) / 100)));
        criticalPercent += playerStatsManager.GetStatValue(Stat.CriticalPercent);

    }
}
