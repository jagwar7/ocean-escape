using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("LEVEL CONFIG SETUP")]
    [Tooltip("Drag and drop LevelConfig scriptable objects here in the order you want them to be played.")]
    [SerializeField] private List<LevelConfig> levelConfigs = new List<LevelConfig>();

    public int CurrentLevel { get; private set; }
    public int HighestUnlocked { get; private set; }
    public int CompletedLevelCount => HighestUnlocked - 1;
    public int LevelCount => levelConfigs.Count;
    public bool HasNextLevel => CurrentLevel >= 1 && LevelCount > 0;
    public LevelConfig LevelConfig { get; private set; }

    [Serializable]
    private class LevelProgress
    {
        public int highestUnlocked = 1;
    }

    private const string LevelProgressKey = "level.progress";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        LevelProgress savedProgress = SaveSystem.Load(LevelProgressKey, new LevelProgress());
        HighestUnlocked = Mathf.Max(1, savedProgress.highestUnlocked);
    }

    private void OnEnable()
    {
        EventBus.Subscribe<OnGameStateChanged>(OnGameStateChanged);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnGameStateChanged>(OnGameStateChanged);
    }

    private void OnGameStateChanged(OnGameStateChanged e)
    {
        // Whenever we enter MainMenu (on boot, after Win->Next, after Fail->Retry, or Pause->Home),
        // stage the current HighestUnlocked level in the background.
        if (e.CurrentState == GameState.MainMenu)
        {
            StageLevel(HighestUnlocked);
        }
    }







    // --------------------------------------------------------------------------------
    /// <summary>
    /// This function will be called by the Play button on the Home screen.
    /// </summary>
    public void PlayLatestLevel()
    {
        StartLevel(HighestUnlocked);
    }

    public void StartLevel(int level)
    {
        if (level < 1)
        {
            Debug.LogWarning($"[LevelManager] Level {level} is not a valid number.");
            return;
        }
        if (LevelCount == 0)
        {
            Debug.LogWarning("[LevelManager] No LevelConfigs assigned in the Inspector.");
            return;
        }
        if (level > HighestUnlocked)
        {
            Debug.LogWarning($"[LevelManager] Level {level} is locked.");
            return;
        }

        if (CurrentLevel != level || LevelConfig == null)
        {
            if (!StageLevel(level)) return;
        }

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (gm.CurrentState == GameState.Paused)
        {
            gm.ResumeGame();
        }
        else if (gm.CurrentState != GameState.Playing)
        {
            StartCoroutine(PlayCoroutine(gm));
        }
    }
    // --------------------------------------------------------------------------------







    // --------------------------------------------------------------------------------
    /// <summary>
    /// THIS FUNCTION WILL BROADCAST LEVEL COMPLETE, SAVE CURRENT UNCLOCKED LEVEL 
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

        EventBus.Broadcast(new OnLevelCompleted(finished));
        GameManager.Instance.CompleteLevel();
    }
    // --------------------------------------------------------------------------------






    /// <summary>
    /// Universal exit from gameplay, win screen, or fail screen back to MainMenu.
    /// Triggers ResetManager via GameManager before staging the next/current level.
    /// </summary>
    public void QuitToMenu()
    {
        ClearLevel();
        CurrentLevel = 0;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GoToMainMenu();
        }
    }

    /// <summary>
    /// Clears old spawned entities and spawns the target level's config without starting gameplay yet.
    /// </summary>
    private bool StageLevel(int level)
    {
        if (LevelCount == 0)
        {
            Debug.LogWarning("[LevelManager] No LevelConfigs assigned in the Inspector.");
            return false;
        }

        LevelConfig config = levelConfigs[(level - 1) % LevelCount];
        if (config == null)
        {
            Debug.LogWarning($"[LevelManager] Config slot for level {level} is empty.");
            return false;
        }

        if (SpawnManager.Instance == null)
        {
            Debug.LogWarning("[LevelManager] SpawnManager is missing from the scene.");
            return false;
        }

        ClearLevel();
        SpawnManager.Instance.Apply(config);
        LevelConfig = config;
        CurrentLevel = level;

        EventBus.Broadcast(new OnLevelLoaded(level));
        return true;
    }

    private void ClearLevel()
    {
        if (SpawnManager.Instance != null)
        {
            SpawnManager.Instance.ClearSpawnnedItems();
        }
        LevelConfig = null;
    }

    [ContextMenu("Reset Saved Progress")]
    public void ResetProgress()
    {
        HighestUnlocked = 1;
        SaveSystem.Save(LevelProgressKey, new LevelProgress { highestUnlocked = 1 });
        Debug.Log("[LevelManager] Progress reset to Level 1.");
    }


    private IEnumerator PlayCoroutine(GameManager gm)
    {
        
        yield return new WaitForSeconds(0.25f);
        gm.StartPlaying();
    }
}