
using System;
using System.Collections.Generic;
using UnityEngine;



public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance {get; private set;}

    // [Header("Assign in Inspector")]
    [SerializeField] private Transform levelRoot;
    [SerializeField] private List<GameObject> levelPrefabs = new List<GameObject>();

    public int CurrentLevel {get; private set;}
    public int HighestUnlocked {get; private set;}
    public int CompletedLevelCount => HighestUnlocked - 1;
    public int LevelCount => levelPrefabs.Count;
    public bool HasNextLevel => CurrentLevel >= 1 && LevelCount > 0;


    private GameObject _currentInstance;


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
        if(Instance != null && Instance != this)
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
        if(e.CurrentState == GameState.MainMenu)
        {
            ClearLevel();
            SpawnLevel(HighestUnlocked);
        }
    }

    public void PlayLatestLevel()
    {
        StartLevel(HighestUnlocked);
    }

    public void StartLevel(int level)
    {
        Debug.Log($"LEVEL MANAGER: starting level = {level}");
        if(level < 1)
        {
            Debug.LogWarning($"Level Manger: level {level} is not a valid number");
            return;
        }
        if(LevelCount == 0)
        {
            Debug.LogWarning($"Level Manger: no level prefab assigned in the inspector");
        }
        if(level > HighestUnlocked)
        {
            Debug.LogWarning($"Level Manger: level is locked");
        }
        BeginLevel(level);
    }


    public void RestartLevel()
    {
        if(CurrentLevel == 0) return;
        BeginLevel(CurrentLevel);
    }
    public void LoadNextLevel()
    {
        if(!HasNextLevel) return;
        BeginLevel(CurrentLevel + 1);
    }


    /// <summary>
    /// complete the current level, save progress, and broadcast the event for the listeners...
    /// </summary>
    public void CompleteCurrentLevel()
    {
        if(CurrentLevel == 0) return;
        if(GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;

        int finished = CurrentLevel;

        if(finished == HighestUnlocked)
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
        if (!SpawnLevel(level)) return;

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
    /// spawn current level and broadcast for the listeners
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    /// 
    private bool SpawnLevel(int level)
    {
        GameObject prefab = levelPrefabs[(level - 1) % LevelCount];
        if (prefab == null)
        {
            Debug.LogWarning($"LevelManager: prefab slot for level {level} is empty.");
            return false;
        }
        if (levelRoot == null)
        {
            Debug.LogWarning("LevelManager: LevelRoot is not assigned in the Inspector.");
            return false;
        }

        ClearLevel();   // CLEAR EXISTING LEVEL
        _currentInstance = Instantiate(prefab, levelRoot);
        CurrentLevel = level;
        EventBus.Broadcast(new LevelLoaded(level));
        return true;
    }


    /// <summary>
    /// it will destroy current level, which is definitely necessary to move to another level
    /// </summary>
    private void ClearLevel()
    {
        if (_currentInstance != null)
        {
            Destroy(_currentInstance);
            _currentInstance = null;
        }
    }


}