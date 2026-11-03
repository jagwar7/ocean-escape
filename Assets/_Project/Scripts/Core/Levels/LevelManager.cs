using System;
using System.Collections.Generic;
using UnityEngine;



public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    // [Header("Assign in Inspector")]
    [SerializeField] private List<LevelConfig> levelConfigs = new List<LevelConfig>();

    public int CurrentLevel { get; private set; }
    public int HighestUnlocked { get; private set; }
    public int CompletedLevelCount => HighestUnlocked - 1;
    public int LevelCount => levelConfigs.Count;
    public bool HasNextLevel => CurrentLevel >= 1 && LevelCount > 0;

    // The config of the level currently applied in the scene.
    // WaveManager reads its waves from here during Playing.
    public LevelConfig CurrentConfig { get; private set; }


    [Serializable]
    private class LevelProgress
    {
        public int highestUnlocked = 1;
    }

    private const string LevelProgressKey = "level.progress";


    void Awake()
    {
        ResetProgress();
        // SINGLTON LEVEL MANAGER
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // TRY GET SAVED LEVEL OR SAVE NEW PROGRESS
        LevelProgress savedProgess = SaveSystem.Load(LevelProgressKey, new LevelProgress());
        HighestUnlocked = Mathf.Max(1, savedProgess.highestUnlocked);

    }

    private void OnEnable()
    {
        EventBus.Subscribe<GameStateChanged>(OnGameStateChanged);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe<GameStateChanged>(OnGameStateChanged);
    }

    private void OnGameStateChanged(GameStateChanged e)
    {
        if (e.CurrentState == GameState.MainMenu)
        {
            ClearLevel();
            ApplyLevel(HighestUnlocked);
        }
    }

    public void PlayLatestLevel()
    {
        StartLevel(HighestUnlocked);
    }

    public void StartLevel(int level)
    {
        Debug.Log($"LEVEL MANAGER: starting level = {level}");
        if (level < 1)
        {
            Debug.LogWarning($"Level Manger: level {level} is not a valid number");
            return;
        }
        if (LevelCount == 0)
        {
            Debug.LogWarning($"Level Manger: no level configs assigned in the inspector");
        }
        if (level > HighestUnlocked)
        {
            Debug.LogWarning($"Level Manger: level is locked");
        }
        BeginLevel(level);
    }


    public void RestartLevel()
    {
        if (CurrentLevel == 0) return;
        BeginLevel(CurrentLevel);
    }
    public void LoadNextLevel()
    {
        if (!HasNextLevel) return;
        BeginLevel(CurrentLevel + 1);
    }


    /// <summary>
    /// complete the current level, save progress, and broadcast the event for the listeners...
    /// </summary>
    public void CompleteCurrentLevel()
    {
        if (CurrentLevel == 0) return;
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;

        int finished = CurrentLevel;

        if (finished == HighestUnlocked)
        {
            HighestUnlocked = finished + 1;
            SaveSystem.Save(LevelProgressKey, new LevelProgress
            {
                highestUnlocked = HighestUnlocked
            });
        }

        EventBus.Broadcast(new LevelCompleted(finished));
        GameManager.Instance.CompleteLevel();
    }

    // Home button: unload the level, back to the menu state.
    public void QuitToMenu()
    {
        ClearLevel();
        CurrentLevel = 0;
        if (GameManager.Instance != null) GameManager.Instance.GoToMainMenu();
    }

    // FOR TESTING RESET IN EDITOR PLAY MODE
    public void ResetProgress()
    {
        HighestUnlocked = 1;
        SaveSystem.Save(LevelProgressKey, new LevelProgress { highestUnlocked = 1 });
    }

    private void BeginLevel(int level)
    {
        if (!ApplyLevel(level)) return;

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        switch (gm.CurrentState)
        {
            case GameState.Paused:
                gm.ResumeGame();
                break;
            case GameState.Playing:
                break;
            default:
                gm.StartPlaying();
                break;
        }
    }


    /// <summary>
    /// apply the config of the given level via SpawnManager and broadcast for the listeners
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    ///
    private bool ApplyLevel(int level)
    {
        if (LevelCount == 0)
        {
            Debug.LogWarning("LevelManager: no level configs assigned in the Inspector.");
            return false;
        }

        LevelConfig config = levelConfigs[(level - 1) % LevelCount];
        if (config == null)
        {
            Debug.LogWarning($"LevelManager: config slot for level {level} is empty.");
            return false;
        }
        if (SpawnManager.Instance == null)
        {
            Debug.LogWarning("LevelManager: SpawnManager is missing from the scene.");
            return false;
        }

        ClearLevel();   // CLEAR EXISTING LEVEL
        SpawnManager.Instance.Apply(config);
        CurrentConfig = config;
        CurrentLevel = level;
        EventBus.Broadcast(new LevelLoaded(level));
        return true;
    }


    /// <summary>
    /// clear everything the current level spawned (via SpawnManager)
    /// </summary>
    private void ClearLevel()
    {
        if (SpawnManager.Instance != null)
            SpawnManager.Instance.Clear();
        CurrentConfig = null;
    }


}
