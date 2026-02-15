using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

[RequireComponent(typeof(WaveManagerUI))]
public class WaveManager : MonoBehaviour, IGameStateListener
{
    [Header(" Components ")]
    private WaveManagerUI ui;

    [Header(" Settings ")]
    [SerializeField] private float waveDuration;
    private int currentWaveIndex;
    private float timer;
    private bool timerIsOn;
    private Player player;

    [Header(" Waves ")]
    [SerializeField] private Transform enemiesParent;
    [SerializeField] private Wave[] waves;
    private List<float> localCounters = new List<float>();

    public void GameStateChangedCallback(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.GAME:
                StartNextWave();
                break;

            case GameState.GAMEOVER:
                timerIsOn = false;
                DefeatAllEnemies();
                break;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        ui = GetComponent<WaveManagerUI>();

        player = FindFirstObjectByType<Player>();

        foreach (WaveSegment segment in waves[0].segments)
            localCounters.Add(1);
    }

    // Update is called once per frame
    void Update()
    {
        if (!timerIsOn)
            return;

        if (timer < waveDuration)
        {
            ManageCurrentWave();
            int timeLeft = Mathf.RoundToInt(waveDuration - timer);
            ui.UpdateTimerText(timeLeft.ToString("D2"));
        }
        else
            StartWaveTransition();
    }

    public void StartWaves()
    {
        StartWave(0);
    }

    public void StartWave(int waveIndex)
    {
        currentWaveIndex = waveIndex;        
        timer = 0;

        InitSegmentCounters();

        ui.UpdateWaveText("Wave " + (currentWaveIndex + 1).ToString("D2") + "/" + waves.Length.ToString("D2"));

        timerIsOn = true;
    }

    private void InitSegmentCounters()
    {
        localCounters = new List<float>();
        foreach (WaveSegment segment in waves[currentWaveIndex].segments)
            localCounters.Add(1);
    }

    private void StartWaveTransition()
    {
        timerIsOn = false;
        timer = 0;

        currentWaveIndex++;

        DefeatAllEnemies();

        if (currentWaveIndex >= waves.Length)
            WavesCompleted();
        else
            GameManager.instance.WaveCompletedCallback();
    }

    private void StartNextWave()
    {
        StartWave(currentWaveIndex);
    }

    private void WavesCompleted()
    {
        ui.UpdateWaveText("Stage Complete !");
        ui.UpdateTimerText("");
    }

    private void ManageCurrentWave()
    {
        Wave currentWave = waves[currentWaveIndex];

        for (int i = 0; i < currentWave.segments.Count; i++)
        {
            WaveSegment segment = currentWave.segments[i];

            float tStart = segment.tStartEnd.x / 100 * waveDuration;
            float tEnd = segment.tStartEnd.y / 100 * waveDuration;

            // Segment time expired, no longer relevant
            if (timer < tStart || timer > tEnd)
                continue;

            float timeSinceSegmentStart = timer - tStart;

            if (timeSinceSegmentStart / (1f / segment.spawnFrequency) > localCounters[i])
            {
                localCounters[i]++;
                Instantiate(segment.enemyPrefab, GetSpawnPosition(), Quaternion.identity, enemiesParent);
            }
        }

        timer += Time.deltaTime;
    }

    private void DefeatAllEnemies()
    {
        enemiesParent.Clear();
    }

    private Vector3 GetSpawnPosition()
    {
        Vector2 direction = Random.onUnitSphere;
        Vector2 offset = direction.normalized * Random.Range(7, 10);
        Vector2 targetPosition = (Vector2)player.transform.position + offset;

        targetPosition.x = Mathf.Clamp(targetPosition.x, -18, 18);
        targetPosition.y = Mathf.Clamp(targetPosition.y, -11, 11);

        return targetPosition;
    }

    [Button]
    private void InitializeInspectorWaves()
    {
        for (int i = 0; i < waves.Length; i++)
            waves[i].name = "Wave " + i.ToString("D2");
    }
}


[System.Serializable]
struct Wave
{
    public string name;
    public List<WaveSegment> segments;
}

[System.Serializable]
struct WaveSegment
{
    [MinMaxSlider(0, 100)] public Vector2 tStartEnd;
    public float spawnFrequency;
    public GameObject enemyPrefab;
}
