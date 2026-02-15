using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Tabsil.Sijil;
using System;

public class CurrencyManager : MonoBehaviour, IWantToBeSaved, IGameStateListener
{
    public static CurrencyManager instance;

    [Header(" Settings ")]
    private bool shouldSave;

    [SerializeField] public int Currency        { get; private set; }
    [SerializeField] public int PremiumCurrency { get; private set; }

    private const string premiumCurrencyKey = "premiumCurrency";

    [Header(" Actions ")]
    public static Action onUpdated;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        InvokeRepeating("SaveIfNeeded", 0, 1);

        Candy.onCollected   += CandyCollectedCallback;
        Cash.onCollected    += CashCollectedCallback;

    }
    private void OnDestroy()
    {
        Candy.onCollected   -= CandyCollectedCallback;
        Cash.onCollected    -= CashCollectedCallback;
    }

    public void Load()
    {
        if (Sijil.TryLoad(this, premiumCurrencyKey, out object _premiumCurrency))
            PremiumCurrency = (int)_premiumCurrency;

        UpdateTexts();
    }

    private void CandyCollectedCallback(GameObject candy)       => AddCurrency(1);
    private void CashCollectedCallback(GameObject cashObject)   => AddPremiumCurrency(5);


    [NaughtyAttributes.Button]
    public void Add500Currency()
    {
        Debug.Log("Here");    
        AddCurrency(500);    
    }

    [NaughtyAttributes.Button]
    public void Add500PremiumCurrency()
    {
        Debug.Log("Here");
        AddPremiumCurrency(500);
    }

    public void AddCurrency(int amount)
    {
        Currency += amount;
        SaveAndUpdateVisuals();
    }

    public void AddPremiumCurrency(int amount)
    {
        PremiumCurrency += amount;
        SaveAndUpdateVisuals();
    }

    private void SaveAndUpdateVisuals()
    {
        shouldSave = true;
        UpdateTexts();
        onUpdated?.Invoke();
    }

    public void UseCurrency(int amount) => AddCurrency(-amount);
    public void UsePremiumCurrency(int amount) => AddPremiumCurrency(-amount);

    public bool HasEnoughCurrency(int amount) => Currency >= amount;
    public bool HasEnoughPremiumCurrency(int amount) => PremiumCurrency >= amount;

    private void UpdateTexts()
    {
        // We can cache these if we want more performance
        CurrencyText[] currencyTexts = 
            FindObjectsByType<CurrencyText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        PremiumCurrencyText[] premiumCurrencyTexts = 
            FindObjectsByType<PremiumCurrencyText>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (CurrencyText ct in currencyTexts)
            ct.GetComponent<TextMeshProUGUI>().text = Currency.ToString();
        
        foreach (PremiumCurrencyText ct in premiumCurrencyTexts)
            ct.GetComponent<TextMeshProUGUI>().text = PremiumCurrency.ToString();
    }

    private void SaveIfNeeded()
    {
        if (!shouldSave)
            return;

        shouldSave = false;
        Save();
    }

    public void Save() => Sijil.Save(this, premiumCurrencyKey, PremiumCurrency);
    public void GameStateChangedCallback(GameState gameState) => UpdateTexts();
}
