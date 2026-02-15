using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Tabsil.Sijil;
using UnityEngine.UI;
using System;

public class CharacterSelectionManager : MonoBehaviour, IWantToBeSaved
{
    [Header(" Components ")]
    [SerializeField] private CharacterInfoPanel infoPanel;
    [SerializeField] private Button purchaseCharacterButton;

    [Header(" Data ")]
    private CharacterDataSO[] characterDatas;
    private List<bool> unlockedStates = new List<bool>();
    private const string unlockedStatesKey = "unlockedStates";

    private int lastSelectedChar;
    private int selectedCharacterIndex;
    private const string lastSelectedCharKey = "lastSelectedChar";

    [Header(" Elements ")]
    [SerializeField] private Transform characterButtonsParent;
    [SerializeField] private CharacterSelectionButton characterButton;

    [Header(" Visuals ")]
    [SerializeField] private Image characterImage;

    [Header(" Player ")]
    [SerializeField] private SpriteRenderer playerRenderer;

    private void Awake()
    {
        UIManager.onCharacterSelectionOpened += OpenedCallback;
    }

    private void OnDestroy()
    {
        UIManager.onCharacterSelectionOpened -= OpenedCallback;
    }

    // Start is called before the first frame update
    void Start()
    {
        purchaseCharacterButton.onClick.AddListener(PurchaseSelectedCharacter);
    }

    private void Initialize()
    {
        for (int i = 0; i < characterDatas.Length; i++)
            CreateCharacterButton(i);

        CharacterSelectedCallback(lastSelectedChar);
    }

    private void CreateCharacterButton(int index)
    {
        CharacterDataSO data = characterDatas[index];

        bool unlocked = unlockedStates[index];

        CharacterSelectionButton characterButtonInstance = Instantiate(characterButton, characterButtonsParent);
        characterButtonInstance.Configure(data, unlocked, () => CharacterSelectedCallback(index));
    }

    public void CharacterSelectedCallback(int index)
    {
        selectedCharacterIndex = index;


        // If the character is locked it should not be set as the selected one
        // I also need to add a way to see which character we've selected, and save that !
        characterImage.sprite = characterDatas[index].Sprite;
        infoPanel.Configure(characterDatas[index], unlockedStates[index]);

        if (unlockedStates[index])
        {
            lastSelectedChar = index;
            playerRenderer.sprite = characterDatas[index].Sprite;
            purchaseCharacterButton.interactable = false;

            Save();
        }
        else
        {
            purchaseCharacterButton.interactable = CurrencyManager.instance.HasEnoughPremiumCurrency(characterDatas[index].PurchasePrice);
        }
    }

    public void PurchaseSelectedCharacter()
    {
        CurrencyManager.instance.UsePremiumCurrency(characterDatas[selectedCharacterIndex].PurchasePrice);

        unlockedStates[selectedCharacterIndex] = true;

        characterButtonsParent.GetChild(selectedCharacterIndex).GetComponent<CharacterSelectionButton>().Unlock();
        
        Save();

        CharacterSelectedCallback(selectedCharacterIndex);
    }

    public void Load()
    {
        characterDatas = ResourceManager.Characters;

        foreach (CharacterDataSO data in characterDatas)
            unlockedStates.Add(false);

        List<bool> loadedStates = new List<bool>();

        if (Sijil.TryLoad(this, unlockedStatesKey, out object _unlockedStates))
        {
            loadedStates = (List<bool>)_unlockedStates;

            for (int i = 0; i < loadedStates.Count; i++)
                unlockedStates[i] = loadedStates[i];
        }

        unlockedStates[0] = true;

        if (Sijil.TryLoad(this, lastSelectedCharKey, out object _lastSelectedChar))
            lastSelectedChar = (int)_lastSelectedChar;

        Initialize();
    }

    public void Save()
    {
        Sijil.Save(this, unlockedStatesKey, unlockedStates);
        Sijil.Save(this, lastSelectedCharKey, lastSelectedChar);
    }

    private void OpenedCallback()
    {
        CharacterSelectedCallback(lastSelectedChar);
    }
}
