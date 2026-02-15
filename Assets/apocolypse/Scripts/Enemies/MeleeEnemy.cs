using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
public class MeleeEnemy : Enemy
{
    [Header(" Damage ")]
    [SerializeField] private int damage;
    [SerializeField] private float detectionRadius;
    [SerializeField] private float attackRate;
    private float attackDelay;
    private float attackTimer;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        attackDelay = 1f / attackRate;
    }

    // Update is called once per frame
    void Update()
    {
        if (!canAttack)
            return;

        movement.FollowPlayer();

        if (attackTimer >= attackDelay)
            TryAttack();
        else
            Wait();
    }

    private void TryAttack()
    {
        if (Vector2.Distance(transform.position, player.transform.position) <= detectionRadius)
            Attack();
    }

    private void Wait()
    {
        attackTimer += Time.deltaTime;
    }

    private void Attack()
    {
        player.TakeDamage(damage);
        attackTimer = 0;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
