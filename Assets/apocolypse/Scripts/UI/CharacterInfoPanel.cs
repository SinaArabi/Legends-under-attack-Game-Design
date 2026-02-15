using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterInfoPanel : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private GameObject priceContainer;
    [SerializeField] private Transform statsParent;

    public void Configure(CharacterDataSO data, bool unlocked)
    {
        nameText.text   = data.Name;
        priceText.text  = data.PurchasePrice.ToString();

        priceContainer.SetActive(!unlocked);

        statsParent.Clear();
        StatContainerManager.GenerateStatContainers(data.GetNonNeutralStats(), statsParent);
    }
}
