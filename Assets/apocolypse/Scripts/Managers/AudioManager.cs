using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header(" Parents ")]
    [SerializeField] private GameObject sfxParent;
    [SerializeField] private GameObject musicParent;

    [Header(" SFX ")]
    [SerializeField] private AudioSource gunShotSource;
    [SerializeField] private AudioSource meleeAttackSource;

    [Header(" Musics ")]
    [SerializeField] private AudioSource menuMusic;
    [SerializeField] private AudioSource battleMusic;

    private void Awake()
    {
        RangeWeapon.onBulletShot    += BulletShotCallback;
        MeleeWeapon.onAttack        += MeleeAttackCallback;

        SettingsManager.onSfxStateChanged   += SFXStateChangedCallback;
        SettingsManager.onMusicStateChanged += MusicStateChangedCallback;
    }


    private void OnDestroy()
    {
        RangeWeapon.onBulletShot    -= BulletShotCallback;
        MeleeWeapon.onAttack        -= MeleeAttackCallback;

        SettingsManager.onSfxStateChanged   -= SFXStateChangedCallback;
        SettingsManager.onMusicStateChanged -= MusicStateChangedCallback;
    }

    private void BulletShotCallback()
    {
        gunShotSource.pitch = Random.Range(.95f, 1.05f);
        gunShotSource.Play();
    }

    private void MeleeAttackCallback(AudioClip clip)
    {
        meleeAttackSource.clip = clip;
        meleeAttackSource.pitch = Random.Range(.95f, 1.05f);
        meleeAttackSource.Play();
    }

    private void SFXStateChangedCallback(bool sfxON)
    {
        sfxParent.SetActive(sfxON);
    }

    private void MusicStateChangedCallback(bool musicON)
    {
        musicParent.SetActive(musicON);
    }
}
