using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

using Random = UnityEngine.Random;

public class DropManager : MonoBehaviour, IPlayerStatsDependency
{
    [Header(" Drops ")]
    [SerializeField] private GameObject candyPrefab;
    [SerializeField] private GameObject cashPrefab;
    [SerializeField] private GameObject chestPrefab;

    [Header(" Chest Testing ")]
    [SerializeField] [Range(0, 100)] private int chestDropChance;
    [SerializeField] [Range(0, 10)] private int cashDropChance;

    [Header(" Pooling ")]
    private ObjectPool<GameObject> candyPool;
    private ObjectPool<GameObject> cashPool;

    [Header(" Luck ")]
    private float luck;

    private void Awake()
    {
        Enemy.onPassedAway  += EnemyPassedAwayCallback;
        Candy.onCollected   += ReleaseCandy;
        Cash.onCollected    += ReleaseCash;
    }

    private void OnDestroy()
    {
        Enemy.onPassedAway  -= EnemyPassedAwayCallback;
        Candy.onCollected   -= ReleaseCandy;
        Cash.onCollected    -= ReleaseCash;
    } 

    // Start is called before the first frame update
    void Start()
    {
        candyPool = new ObjectPool<GameObject>
            (
            CandyCreateFunction, 
            CandyActionOnGet, 
            CandyActionOnRelease, 
            CandyActionOnDestroy
            );

        cashPool = new ObjectPool<GameObject>
            (
            CashCreateFunction,
            CashActionOnGet,
            CashActionOnRelease,
            CashActionOnDestroy
            );
    }

    private GameObject CandyCreateFunction() => Instantiate(candyPrefab, transform);
    private void CandyActionOnGet(GameObject candy) => candy.gameObject.SetActive(true);
    private void CandyActionOnRelease(GameObject candy) => candy.gameObject.SetActive(false);
    private void CandyActionOnDestroy(GameObject candy) => Destroy(candy);

    private GameObject CashCreateFunction() => Instantiate(cashPrefab, transform);
    private void CashActionOnGet(GameObject cash) => cash.gameObject.SetActive(true);
    private void CashActionOnRelease(GameObject cash) => cash.gameObject.SetActive(false);
    private void CashActionOnDestroy(GameObject cash) => Destroy(cash);

    private void EnemyPassedAwayCallback(Vector2 pos)
    {
        bool dropCash = Random.Range(0, 100) <= cashDropChance;

        GameObject droppable = dropCash ? cashPool.Get() : candyPool.Get();
        droppable.transform.position = pos;

        TryDropChest(pos);
    }

    private void TryDropChest(Vector2 pos)
    {
        bool shouldDrop = Random.Range(0, 100) <= (chestDropChance + luck);

        if (!shouldDrop)
            return;

        Instantiate(chestPrefab, pos, Quaternion.identity);
    }

    private void ReleaseCandy(GameObject candy) => candyPool.Release(candy);
    private void ReleaseCash(GameObject cash)   => cashPool.Release(cash);

    public void UpdateStats(PlayerStatsManager playerStatsManager)
    {
        luck = playerStatsManager.GetStatValue(Stat.Luck);
    }
}
