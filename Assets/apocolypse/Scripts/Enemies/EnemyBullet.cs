using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Transform renderersParent;
    private RangeEnemyAttack parentWeapon;

    [Header(" Physics ")]
    private Rigidbody2D rig;

    [Header(" Settings ")]
    [SerializeField] private float moveSpeed;
    private int damage;

    public void Configure(RangeEnemyAttack parentWeapon)
    {
        this.parentWeapon = parentWeapon;
        LeanTween.delayedCall(gameObject, 5, () => parentWeapon.ReleaseBullet(this));
    }

    public void Shoot(Vector2 direction, int damage)
    {
        this.damage = damage;
        renderersParent.up = direction;

        StoreRig();
        rig.velocity = direction * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent(out Player player))
        {
            player.TakeDamage(damage);
            GetComponent<Collider2D>().enabled = false;

            LeanTween.cancel(gameObject);
            parentWeapon.ReleaseBullet(this);
        }
    }

    public void Reload()
    {
        StoreRig();

        rig.velocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = true;
    }

    private void StoreRig()
    {
        if (rig == null)
            rig = GetComponent<Rigidbody2D>();
    }
}
