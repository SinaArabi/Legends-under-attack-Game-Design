using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

using Random = UnityEngine.Random;

public class PlayerHealth : MonoBehaviour, IPlayerStatsDependency
{
    [Header(" Settings ")]
    [SerializeField] private int baseMaxHealth;
    private int maxHealth;
    private float health;
    private float dodge;
    private float armor;
    private float healthRecoverySpeed;
    private float healthRecoveryTimer;
    private float healthRecoveryDuration;
    private float lifeSteal;

    [Header(" Visuals ")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header(" Actions ")]
    public static Action<Vector2> onAttackDodged;

    private void Awake()
    {
        Enemy.onDamageTaken += EnemyTookDamageCallback;
    }

    private void OnDestroy()
    {
        Enemy.onDamageTaken -= EnemyTookDamageCallback;
    }

    private void EnemyTookDamageCallback(Vector2 pos, int damage, bool isCritical)
    {
        if (health >= maxHealth)
            return;

        float lifeStealValue = damage * lifeSteal;

        float healToAdd = Mathf.Min(lifeStealValue, maxHealth - health);

        health += healToAdd;
        UpdateHealthUI();
    }

    private void Update()
    {
        if (health < maxHealth)
            RecoverHealth();
    }

    private void RecoverHealth()
    {
        healthRecoveryTimer += Time.deltaTime;

        if(healthRecoveryTimer >= healthRecoveryDuration)
        {
            healthRecoveryTimer = 0;

            float healthToAdd = Mathf.Min(.1f, maxHealth - health);

            health += healthToAdd;
            UpdateHealthUI();
        }
    }

    private void UpdateHealthUI()
    {
        healthText.text = (int)health + " / " + maxHealth;
        healthBar.value = health / maxHealth;
    }

    public void TakeDamage(int value)
    {
        if (ShouldDodge())
        {
            onAttackDodged?.Invoke(transform.position);            
            return;
        }

        float realDamage = value * Mathf.Clamp(1 - armor / 1000, 0, 10000);

        health -= realDamage;

        UpdateHealthUI();

        if (health <= 0)
            PassAway();
    }

    private void PassAway()
    {
        Debug.Log("Ded");
        GameManager.instance.SetGameState(GameState.GAMEOVER);
    }

    private bool ShouldDodge()
    {
        return Random.Range(0f, 100f) < dodge;
    }

    public void UpdateStats(PlayerStatsManager playerStatsManager)
    {
        int addedHealth = (int)playerStatsManager.GetStatValue(Stat.MaxHealth);

        maxHealth = baseMaxHealth + addedHealth;
        maxHealth = Mathf.Max(maxHealth, 1);

        health = maxHealth;

        UpdateHealthUI();

        // Dodge Percent
        dodge = playerStatsManager.GetStatValue(Stat.Dodge);
        armor = playerStatsManager.GetStatValue(Stat.Armor);
        
        // Using a small value to prevent infinite ones
        healthRecoverySpeed = Mathf.Max(0.0001f, playerStatsManager.GetStatValue(Stat.HealthRecoverySpeed));
        healthRecoveryDuration = 1f / healthRecoverySpeed;

        lifeSteal = playerStatsManager.GetStatValue(Stat.LifeSteal) / 100;
    }
}
