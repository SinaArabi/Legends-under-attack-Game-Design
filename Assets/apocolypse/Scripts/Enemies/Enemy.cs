using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public abstract class Enemy : MonoBehaviour, IDamageable
{
    Transform IDamageable.Transform { get => transform; set { } }

    [Header(" Components ")]
    protected EnemyMovement movement;

    [Header(" Elements ")]
    protected Player player;

    [Header(" Settings ")]
    protected bool canAttack;

    [Header(" Health ")]
    [SerializeField] private int maxHealth;
    private int health;

    [Header(" Effects ")]
    [SerializeField] private ParticleSystem passAwayParticles;
    [SerializeField] private GameObject[] bodyAndShadow;
    [SerializeField] private SpriteRenderer spawnIndicator;

    [Header(" Actions ")]
    public static Action<Vector2, int, bool> onDamageTaken;
    public static Action<Vector2> onPassedAway;

    protected void Awake()
    {
        SetBodyAndShadowVisibility(false);
    }

    // Start is called before the first frame update
    protected virtual void Start()
    {
        // Store the player at start
        player = FindFirstObjectByType<Player>();

        if (player == null)
        {
            Debug.LogError("No player found... Auto-Destroying");
            Destroy(gameObject);
            return;
        }

        health = maxHealth;

        movement = GetComponent<EnemyMovement>();

        StartSpawnSequence();
    }

    private void SetBodyAndShadowVisibility(bool enabled)
    {
        foreach (GameObject go in bodyAndShadow)
            go.SetActive(enabled);

        GetComponent<Collider2D>().enabled = enabled;
    }

    private void StartSpawnSequence()
    {
        Vector3 targetScale = spawnIndicator.transform.localScale;
        spawnIndicator.transform.localScale = targetScale / 2;

        LeanTween.scale(spawnIndicator.gameObject, targetScale, .15f).setLoopPingPong(4).setOnComplete(SpawnSequenceCompleted);
    }

    private void SpawnSequenceCompleted()
    {
        SetBodyAndShadowVisibility(true);
        spawnIndicator.gameObject.SetActive(false);

        canAttack = true;
        movement.StartMoving(player);
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false);
    }

    public void TakeDamage(int damage, bool isCriticalHit)
    {
        int realDamage = Mathf.Min(damage, health);

        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        onDamageTaken?.Invoke(transform.position, realDamage, isCriticalHit);

        if (health <= 0)
            PassAway();
    }

    private void PassAway()
    {
        onPassedAway?.Invoke(transform.position);

        passAwayParticles.transform.SetParent(null);
        passAwayParticles.Play();

        Destroy(gameObject);
    }
}
