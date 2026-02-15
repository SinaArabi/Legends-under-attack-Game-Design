using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Tabsil.Sijil;
using TMPro;
using System;
using UnityEngine.Networking;

public class SettingsManager : MonoBehaviour, IWantToBeSaved
{
    [Header(" Elements ")]
    [SerializeField] private Button sfxButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button privacyPolicyButton;
    [SerializeField] private Button helpSupportButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private GameObject creditsPanel;

    [Header(" Settings ")]
    [SerializeField] private Color onColor;
    [SerializeField] private Color offColor;
    private bool sfxON;
    private bool musicON;

    [Header(" Actions ")]
    public static Action<bool> onSfxStateChanged;
    public static Action<bool> onMusicStateChanged;

    private void Awake()
    {
        HideCredits();

        sfxButton.onClick.AddListener(SFXButtonCallback);
        musicButton.onClick.AddListener(MusicButtonCallback);

        privacyPolicyButton.onClick.AddListener(PrivacyPolicyButtonCallback);
        helpSupportButton.onClick.AddListener(HelpButtonCallback);
        creditsButton.onClick.AddListener(CreditsButtonCallback);
    }



    // Start is called before the first frame update
    void Start()
    {
        Load();
    }

    private void SFXButtonCallback()
    {
        sfxON = !sfxON;

        UpdateSFXVisuals();
        
        onSfxStateChanged?.Invoke(sfxON);

        Save();
    }    
    
    private void MusicButtonCallback()
    {
        musicON = !musicON;

        UpdateMusicVisuals();
        
        onMusicStateChanged?.Invoke(musicON);

        Save();
    }

    private void CreditsButtonCallback()
    {
        creditsPanel.SetActive(true);
    }

    public void HideCredits()
    {
        creditsPanel.SetActive(false);
    }
    
    private void PrivacyPolicyButtonCallback()
    {
        Application.OpenURL("https://www.tabsil.com");
    }

    private void UpdateSFXVisuals()
    {
        if (sfxON)
        {
            sfxButton.image.color = onColor;
            sfxButton.GetComponentInChildren<TextMeshProUGUI>().text = "ON";
        }
        else
        {
            sfxButton.image.color = offColor;
            sfxButton.GetComponentInChildren<TextMeshProUGUI>().text = "OFF";
        }
    }    
    
    private void UpdateMusicVisuals()
    {
        if (musicON)
        {
            musicButton.image.color = onColor;
            musicButton.GetComponentInChildren<TextMeshProUGUI>().text = "ON";
        }
        else
        {
            musicButton.image.color = offColor;
            musicButton.GetComponentInChildren<TextMeshProUGUI>().text = "OFF";
        }
    }

    public void Load()
    {
        sfxON = true;
        musicON = true;

        if (Sijil.TryLoad(this, "sfx", out object _sfxON))
            sfxON = (bool)_sfxON;        
        
        if (Sijil.TryLoad(this, "music", out object _musicON))
            musicON = (bool)_musicON;

        UpdateSFXVisuals();
        UpdateMusicVisuals();
    }

    public void Save()
    {
        Sijil.Save(this, "sfx", sfxON);
        Sijil.Save(this, "music", musicON);
    }

    private void HelpButtonCallback()
    {
        string email = "tabsilgames@gmail.com";
        string subject = MyEscapeURL("Help");
        string body = MyEscapeURL("Hey Tabsil," +
            "I need some help with ...");       

        Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    }

    string MyEscapeURL(string url)
    {
        return UnityWebRequest.EscapeURL(url).Replace("+", "%20");
    }
}
