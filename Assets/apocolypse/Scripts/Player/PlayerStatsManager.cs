using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerStatsManager : MonoBehaviour, IGameStateListener
{
    [Header(" Settings ")]
    [SerializeField] private CharacterDataSO baseStats;
    Dictionary<Stat, StatData> playerStatsDictionnary = new Dictionary<Stat, StatData>();

    [Header(" New Addends ")]
    Dictionary<Stat, StatData> addends = new Dictionary<Stat, StatData>();
    Dictionary<Stat, StatData> objectsAddends = new Dictionary<Stat, StatData>();

    private void Awake()
    {
        ShopManagerUI.onStatsPanelOpened    += UpdatePlayerStats;

        foreach (StatData data in baseStats.PlayerStats)
        {
            playerStatsDictionnary.Add(data.playerStat, data);

            // Initialize the addends
            addends.Add(data.playerStat, new StatData(data.playerStat, 0));
            objectsAddends.Add(data.playerStat, new StatData(data.playerStat, 0));
        }
    }

    private void OnDestroy()
    {
        ShopManagerUI.onStatsPanelOpened    -= UpdatePlayerStats;
    }

    private void Start()
    {
        UpdatePlayerStats();
    }

    private void UpdatePlayerStats()
    {
        IEnumerable<IPlayerStatsDependency> playerStatsDependencies =
            FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<IPlayerStatsDependency>();

        foreach (IPlayerStatsDependency dependency in playerStatsDependencies)
            dependency.UpdateStats(this);
    }

    public void AddPlayerStat(Stat stat, float value)
    {
        StatData dataToAdd = new StatData(stat, value);
        addends[stat] += dataToAdd;

        UpdatePlayerStats();
    }

    public void AddObjectStat(StatData data)
    {
        objectsAddends[data.playerStat] += data;
        UpdatePlayerStats();
    }

    public void RemoveObjectStat(StatData data)
    {
        objectsAddends[data.playerStat] -= data;
        UpdatePlayerStats();
    }

    public float GetStatValue(Stat playerStat, out int sign)
    {
        StatData statData = 
            playerStatsDictionnary[playerStat] + 
            addends[playerStat] + 
            objectsAddends[playerStat];

        sign = (int)Mathf.Sign(statData.value);

        if (statData.value == 0)
            sign = 0;

        return statData.value;
    }

    public float GetStatValue(Stat playerStat)
    {
        int sign;
        return GetStatValue(playerStat, out sign);
    }

    public void GameStateChangedCallback(GameState gameState)
    {
        UpdatePlayerStats();
    }
}