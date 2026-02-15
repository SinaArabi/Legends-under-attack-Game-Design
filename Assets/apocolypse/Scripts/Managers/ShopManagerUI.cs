using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class ShopManagerUI : MonoBehaviour
{
    [Header(" Player Stats Elements ")]
    [SerializeField] private GameObject playerStatsPanel;
    [SerializeField] private RectTransform playerStatsSlidePanel;
    private RectTransform playerStatsPanelRT;

    [Header(" Player Stats Settings ")]
    [SerializeField] private LeanTweenType playerStatsOpenEasing;
    [SerializeField] private LeanTweenType playerStatsCloseEasing;
    private Vector2 slidePanelOpenedPos;
    private Vector2 slidePanelClosedPos;

    [Header(" Inventory Elements ")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private RectTransform inventorySlidePanel;
    private RectTransform inventoryPanelRT;

    [Header(" Inventory Settings ")]
    private Vector2 inventorySlidePanelOpenedPos;
    private Vector2 inventorySlidePanelClosedPos;

    [Header(" Item Info Panel ")]
    [SerializeField] private RectTransform itemInfoSlidePanel;
    private Vector2 itemSlidePanelOpenedPos;
    private Vector2 itemSlidePanelClosedPos;

    [Header(" Actions ")]
    public static Action onStatsPanelOpened;

    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return null;

        ConfigurePlayerStatsSlidePanel();
        ConfigureInventorySlidePanel();
        ConfigureItemSlidePanel();
    }

    private void ConfigurePlayerStatsSlidePanel()
    {
        float width = Screen.width / (4 * playerStatsSlidePanel.lossyScale.x);
        playerStatsSlidePanel.offsetMax = playerStatsSlidePanel.offsetMax.With(x: width);

        slidePanelOpenedPos = playerStatsSlidePanel.anchoredPosition;
        slidePanelClosedPos = playerStatsSlidePanel.anchoredPosition + Vector2.left * width;

        playerStatsSlidePanel.anchoredPosition = slidePanelClosedPos;

        playerStatsPanelRT = playerStatsPanel.GetComponent<RectTransform>();
        playerStatsPanelRT.GetComponent<Image>().color = Color.clear;
        playerStatsPanel.SetActive(false);
    }   
    
    private void ConfigureInventorySlidePanel()
    {
        float width = Screen.width / (3 * inventorySlidePanel.lossyScale.x);
        inventorySlidePanel.offsetMin = inventorySlidePanel.offsetMin.With(x: -width);

        inventorySlidePanelOpenedPos = inventorySlidePanel.anchoredPosition;
        // Adding 20 to account for the shadow here
        inventorySlidePanelClosedPos = inventorySlidePanel.anchoredPosition + Vector2.right * (width + 20);

        inventorySlidePanel.anchoredPosition = inventorySlidePanelClosedPos;

        inventoryPanelRT = inventoryPanel.GetComponent<RectTransform>();
        inventoryPanelRT.GetComponent<Image>().color = Color.clear;
        inventoryPanel.SetActive(false);
    }

    private void ConfigureItemSlidePanel()
    {
        float height = Screen.height / (2 * itemInfoSlidePanel.lossyScale.y);
        itemInfoSlidePanel.offsetMax = itemInfoSlidePanel.offsetMax.With(y: height);

        itemSlidePanelOpenedPos = itemInfoSlidePanel.anchoredPosition;
        // 50 px to account for the item overflow
        itemSlidePanelClosedPos = itemInfoSlidePanel.anchoredPosition + Vector2.down * (height + 50);

        itemInfoSlidePanel.anchoredPosition = itemSlidePanelClosedPos;
    }

    public void ShowPlayerStats()
    {
        playerStatsPanel.SetActive(true);

        playerStatsPanelRT.LeanAlpha(.8f, .3f).setRecursive(false);

        playerStatsSlidePanel.LeanCancel();
        playerStatsSlidePanel.LeanMove((Vector3)slidePanelOpenedPos, .5f).setEase(playerStatsOpenEasing);

        onStatsPanelOpened?.Invoke();
    }

    public void HidePlayerStats()
    {
        playerStatsSlidePanel.LeanCancel();
        playerStatsSlidePanel.LeanMove((Vector3)slidePanelClosedPos, .3f).setEase(playerStatsCloseEasing).
            setOnComplete(() => playerStatsPanel.SetActive(false));

        playerStatsPanelRT.LeanAlpha(0, .3f).setRecursive(false);
    }

    public void ShowInventory()
    {
        inventoryPanel.SetActive(true);

        inventoryPanelRT.LeanAlpha(.8f, .3f).setRecursive(false);

        inventorySlidePanel.LeanCancel();
        inventorySlidePanel.LeanAlpha(1, 0.01f).setRecursive(false);
        inventorySlidePanel.LeanMove((Vector3)inventorySlidePanelOpenedPos, .5f).setEase(playerStatsOpenEasing);
    }

    public void HideInventory()
    {
        inventorySlidePanel.LeanCancel();
        inventorySlidePanel.LeanMove((Vector3)inventorySlidePanelClosedPos, .3f).setEase(playerStatsCloseEasing).
            setOnComplete(() => inventoryPanel.SetActive(false));

        inventoryPanelRT.LeanAlpha(0, .3f).setRecursive(false);
    }

    [NaughtyAttributes.Button]
    public void ShowItemInfo()
    {
        itemInfoSlidePanel.LeanCancel();
        itemInfoSlidePanel.LeanMove((Vector3)itemSlidePanelOpenedPos, .3f).setEase(playerStatsOpenEasing);
    }

    [NaughtyAttributes.Button]
    public void HideItemInfo()
    {
        itemInfoSlidePanel.LeanCancel();
        itemInfoSlidePanel.LeanMove((Vector3)itemSlidePanelClosedPos, .3f).setEase(playerStatsCloseEasing);
    }
}
