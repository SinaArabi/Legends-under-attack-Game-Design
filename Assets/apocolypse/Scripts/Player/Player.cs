using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerHealth), typeof(PlayerLevel))]
public class Player : MonoBehaviour, IDamageable
{
    public static Player instance;

    [Header(" Components ")]
    private PlayerHealth playerHealth;
    private PlayerLevel playerLevel;

    Transform IDamageable.Transform { get => transform; set { } }

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        playerHealth = GetComponent<PlayerHealth>();
        playerLevel = GetComponent<PlayerLevel>();
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false);
    }

    public void TakeDamage(int damage, bool isCriticalHit)
    {
        playerHealth.TakeDamage(damage);
    }

    public bool ShouldGetBonus()
    {
        return playerLevel.HasLeveledUpThisWave();
    }
}
