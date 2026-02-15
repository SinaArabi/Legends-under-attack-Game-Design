using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class RangeEnemy : Enemy
{
    [Header(" Elements ")]
    [SerializeField] private RangeEnemyAttack weapon;

    [Header(" Damage ")]
    [SerializeField] private float range;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        weapon.Configure(player);
    }

    // Update is called once per frame
    void Update()
    {
        if (!canAttack)
            return;

        ManageAttack();
    }

    private void ManageAttack()
    {
        // if we are close enough, shoot
        float distanceFromPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (distanceFromPlayer > range)
            movement.FollowPlayer();
        else
            TryAttack();
    }

    private void FixedUpdate()
    {
        transform.localScale = player.transform.position.x > transform.position.x ? Vector3.one : Vector3.one.With(x: -1);
    }

    private void TryAttack()
    {
        if (Vector2.Distance(transform.position, player.transform.position) <= range)
            weapon.AutoAim();
    }
}
