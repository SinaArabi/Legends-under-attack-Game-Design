using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Transform renderersParent;
    [SerializeField] private TrailRenderer trail;
    private RangeWeapon parentWeapon;

    [Header(" Physics ")]
    private Rigidbody2D rig;

    [Header(" Settings ")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private LayerMask enemyMask;
    private IDamageable target;
    private int damage;
    private bool isCriticalHit;

    private void Start()
    {

    }

    public void Configure(RangeWeapon parentWeapon)
    {
        this.parentWeapon = parentWeapon;        
        //LeanTween.delayedCall(gameObject, 1, () => parentWeapon.ReleaseBullet(this));
    }

    public void Shoot(Vector2 direction, int damage, bool isCriticalHit)
    {
        Invoke("Release", 1);
     
        this.damage = damage;
        this.isCriticalHit = isCriticalHit;
        renderersParent.up = direction;

        rig = GetComponent<Rigidbody2D>();
        rig.velocity = direction * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (IsInLayerMask(collider.gameObject.layer, enemyMask))
        {
            if (target != null)
                return;

            target = collider.GetComponent<IDamageable>();
            GetComponent<Collider2D>().enabled = false;
            AttackEnemy(target);
        }
    }

    private void AttackEnemy(IDamageable damageable)
    {
        damageable.TakeDamage(damage, isCriticalHit);

        CancelInvoke();
        //LeanTween.cancel(gameObject);
        parentWeapon.ReleaseBullet(this);
    }

    private void Release()
    {
        trail.Clear();
        
        if (gameObject.activeSelf)
        {
            parentWeapon.ReleaseBullet(this);
        }
    }

    public void Reload()
    {
        trail.Clear();
        target = null;
     
        if(rig == null)
            rig = GetComponent<Rigidbody2D>();

        rig.velocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = true;
    }

    private bool IsInLayerMask(int layer, LayerMask layerMask)
    {
        return (layerMask.value & (1 << layer)) != 0;
    }
}
