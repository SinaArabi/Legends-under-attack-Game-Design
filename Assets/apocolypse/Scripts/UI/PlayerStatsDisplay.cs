using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerStatsDisplay : MonoBehaviour, IPlayerStatsDependency, IGameStateListener
{
    [Header(" Elements ")]
    [SerializeField] private Transform playerStatContainersParent;
    private PlayerStatsManager playerStatsManager;

    public void UpdateStats(PlayerStatsManager playerStatsManager)
    {
        this.playerStatsManager = playerStatsManager;

        int index = 0;
        foreach (Stat stat in Enum.GetValues(typeof(Stat)))
        {
            if (index >= playerStatContainersParent.childCount)
            {
                Debug.LogError("PlayerStat count is greater than the amount of playerStatsContainers... Fix that");
                break;
            }

            playerStatContainersParent.GetChild(index).gameObject.SetActive(true);
            StatContainer playerStatContainer = playerStatContainersParent.GetChild(index).GetComponent<StatContainer>();

            Sprite statIcon = ResourceManager.GetStatIcon(stat);
            string statName = Enums.FormatStatName(stat);

            int statValueSign;
            float statValue = playerStatsManager.GetStatValue(stat, out statValueSign);
            string valueString = Mathf.Abs(statValue).ToString("F2");

            playerStatContainer.Configure(statIcon, statName, valueString, statValueSign);

            index++;
        }

        for (int i = index; i < playerStatContainersParent.childCount; i++)
            playerStatContainersParent.GetChild(i).gameObject.SetActive(false);
    }

    public void GameStateChangedCallback(GameState gameState)
    {
        if (gameState == GameState.WAVETRANSITION)
            UpdateStats(playerStatsManager);
    }
}
