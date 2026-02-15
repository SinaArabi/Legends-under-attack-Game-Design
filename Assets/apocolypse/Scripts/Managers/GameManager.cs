using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header(" Actions ")]
    public static Action onGamePaused;
    public static Action onGameResumed;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        SetGameState(GameState.MENU);
    }

    public void SetGameState(GameState gameState)
    {
        // We can cache these, if they don't change over time
        IEnumerable<IGameStateListener> gameStateDependencies =
            FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IGameStateListener>();

        foreach (IGameStateListener dependency in gameStateDependencies)
            dependency.GameStateChangedCallback(gameState);
    }

    public void StartWeaponSelection()  => SetGameState(GameState.WEAPONSELECTION);
    public void StartGame()             => SetGameState(GameState.GAME);

    public void BonusSelectedCallback() => WaveCompletedCallback(false);

    public void WaveCompletedCallback(bool addDelay = true)
    {
        // Has the player leveled up ? 
        if (Player.instance.ShouldGetBonus() || WaveTransitionManager.HasCollectedChest())
        {
            if (addDelay)
                LeanTween.delayedCall(gameObject, 1, () => SetGameState(GameState.WAVETRANSITION));
            else
                SetGameState(GameState.WAVETRANSITION);
        }
        else
            SetGameState(GameState.SHOP);
    }

    public void GameoverContinueButton()
    {
        Time.timeScale = 1;

        // I had an issue when exiting from the pause menu, some damage texts where still active
        LeanTween.cancelAll();

        SceneManager.LoadScene(0);
    }

    public void PauseButton()
    {
        Time.timeScale = 0;
        onGamePaused?.Invoke();
    }

    public void ResumeButton()
    {
        Time.timeScale = 1;
        onGameResumed?.Invoke();
    }
}
