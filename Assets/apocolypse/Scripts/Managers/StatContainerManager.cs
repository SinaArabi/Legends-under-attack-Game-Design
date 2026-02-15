using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatContainerManager : MonoBehaviour
{
    public static StatContainerManager instance;

    [Header(" Elements ")]
    [SerializeField] private StatContainer statContainer;

    private void GenerateContainers(StatData[] stats, Transform parent)
    {
        foreach (StatData statData in stats)
        {
            StatContainer statContainerInstance =
                Instantiate(statContainer, parent);

            Sprite icon = ResourceManager.GetStatIcon(statData.playerStat);
            string statName = Enums.FormatStatName(statData.playerStat);

            statContainerInstance.Configure(icon, statName, statData.value.ToString("F2"), 0);
        }

        LeanTween.delayedCall(Time.deltaTime * 2, () => ResizeTexts(parent));
    }

    private void ResizeTexts(Transform parent)
    {
        float minFontSize = 5000;

        for (int i = 0; i < parent.childCount; i++)
        {
            StatContainer psc = parent.GetChild(i).GetComponent<StatContainer>();

            if (psc.GetFontSize() < minFontSize)
                minFontSize = psc.GetFontSize();
        }

        for (int i = 0; i < parent.childCount; i++)
        {
            StatContainer psc = parent.GetChild(i).GetComponent<StatContainer>();
            psc.SetFontSize(minFontSize);
        }
    }

    public static void GenerateStatContainers(StatData[] stats, Transform parent)
    {
        if (instance == null)
            instance = FindAnyObjectByType<StatContainerManager>();

        instance.GenerateContainers(stats, parent);
    }
}
