using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Button))]
public class CharacterSelectionButton : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Image icon;
    [SerializeField] private GameObject lockObject;
    public CharacterDataSO Data { get; private set; }
    private Button button;

    [Header(" Settings ")]
    [SerializeField] private Color containerLockedColor;

    public void Configure(CharacterDataSO data, bool unlocked, Action buttonCallback)
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => buttonCallback?.Invoke());

        Data = data; 
        icon.sprite = data.Sprite;

        icon.color = unlocked ? Color.white : containerLockedColor;
        lockObject.SetActive(!unlocked);
    }

    public void Unlock()
    {
        icon.color = Color.white;
        lockObject.SetActive(false);
    }
}
