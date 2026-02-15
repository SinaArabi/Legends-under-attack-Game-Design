using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class DamageTextManager : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private DamageText damageTextPrefab;

    [Header(" Settings ")]
    [SerializeField] private Color criticalHitColor;

    [Header(" Pooling ")]
    private ObjectPool<DamageText> damageTextPool;

    private void Awake()
    {
        Enemy.onDamageTaken         += EnemyTakenDamageCallback;
        PlayerHealth.onAttackDodged += PlayerDodgedCallback;
    }

    private void OnDestroy()
    {
        Enemy.onDamageTaken         -= EnemyTakenDamageCallback;
        PlayerHealth.onAttackDodged -= PlayerDodgedCallback;
    }

    private void Start()
    {
        damageTextPool = new ObjectPool<DamageText>(CreateFunction, ActionOnGet, ActionOnRelease, ActionOnDestroy);
    }

    private void EnemyTakenDamageCallback(Vector2 pos, int value, bool isCriticalHit)
    {
        DamageText damageTextInstance = damageTextPool.Get();
        damageTextInstance.transform.position = pos;

        if (!isCriticalHit)
            damageTextInstance.Configure(value.ToString());
        else
            damageTextInstance.Configure(value.ToString(), criticalHitColor);

        LeanTween.delayedCall(1, () => damageTextPool.Release(damageTextInstance));
    }

    private void PlayerDodgedCallback(Vector2 pos)
    {
        DamageText damageTextInstance = damageTextPool.Get();
        damageTextInstance.transform.position = pos + Vector2.up;

        damageTextInstance.Configure("Dodge");

        LeanTween.delayedCall(1, () => damageTextPool.Release(damageTextInstance));
    }


    private DamageText CreateFunction()
    {
        return Instantiate(damageTextPrefab, transform);
    }

    private void ActionOnGet(DamageText bonusParticle)
    {
        bonusParticle.gameObject.SetActive(true);
    }

    private void ActionOnRelease(DamageText bonusParticle)
    {
        bonusParticle.gameObject.SetActive(false);
    }

    private void ActionOnDestroy(DamageText bonusParticle)
    {
        Destroy(bonusParticle);
    }

    [ContextMenu("Test Damage")]
    private void Test()
    {
        EnemyTakenDamageCallback(Vector2.zero, UnityEngine.Random.Range(100, 1000), false);
    }
}
