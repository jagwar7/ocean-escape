using System;
using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public int CurrentLevel { get; private set; }
    public int HighestUnlocked { get; private set; }
    public int CompletedLevelCount => HighestUnlocked - 1;
    public int LevelCount => levelProvider != null ? levelProvider.LevelCount : 0;
    public bool HasNextLevel => CurrentLevel >= 1 && CurrentLevel < LevelCount;

    [Serializable]
    private class LevelProgress
    {
        public int highestUnlocked = 1;
    }

    private const string LevelProgressKey = "level.progress";

    private ILevelProvider levelProvider;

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

    public void RegisterProvider(ILevelProvider provider)
    {
        if (levelProvider != null && levelProvider != provider)
        {
            Debug.LogWarning("[LevelManager] Level provider replaced. Only one provider should register.");
        }
        levelProvider = provider;
    }

    private void OnGameStateChanged(OnGameStateChanged e)
    {
        // ON MAIN MENU ---> SETUP LEVEL
        if (e.CurrentState == GameState.MainMenu)
        {
            StageLevel(HighestUnlocked);
        }
    }







    // ————————————————————————————————————————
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
            Debug.LogWarning("[LevelManager] No level provider registered, or it has no levels.");
            return;
        }
        if (level > HighestUnlocked)
        {
            Debug.LogWarning($"[LevelManager] Level {level} is locked.");
            return;
        }

        if (CurrentLevel != level)
        {
            if (!StageLevel(level)) return;
        }

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (gm.CurrentState != GameState.Playing)
        {
            StartCoroutine(PlayCoroutine(gm, level));
        }
    }
    // ————————————————————————————————————————







    // ————————————————————————————————————————
    /// <summary>
    /// THIS FUNCTION WILL BROADCAST LEVEL COMPLETE, SAVE CURRENT UNCLOCKED LEVEL 
    /// </summary>
    public void CompleteCurrentLevel()
    {
        if (CurrentLevel == 0) return;
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;
        if (!TryGetProvider(out ILevelProvider provider)) return;

        int finished = CurrentLevel;
        int cashAmount = provider.GetCashReward(finished);
        int diamondAmount = provider.GetDiamondReward(finished);

        if (finished == HighestUnlocked)
        {
            HighestUnlocked = finished + 1;
            SaveSystem.Save(LevelProgressKey, new LevelProgress
            {
                highestUnlocked = HighestUnlocked
            });
        }
        EventBus.Broadcast(new OnLevelCompleted(finished, cashAmount, diamondAmount));
        CurrencyWallet.Instance.AddCash(cashAmount);
        CurrencyWallet.Instance.AddDiamond(diamondAmount);
        GameManager.Instance.CompleteLevel();
    }
    // ————————————————————————————————————————






    /// <summary>
    /// Universal exit from gameplay, win screen, or fail screen back to MainMenu.
    /// Triggers ResetManager via GameManager before staging the next/current level.
    /// </summary>
    public void QuitToMenu()
    {
        CurrentLevel = 0;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GoToMainMenu();
        }
    }

    /// <summary>
    /// SETUP LEVEL THROUGH THE REGISTERED PROVIDER
    /// </summary>
    private bool StageLevel(int level)
    {
        if (!TryGetProvider(out ILevelProvider provider)) return false;
        if (level < 1 || level > provider.LevelCount)
        {
            Debug.LogWarning($"[LevelManager] Level {level} is outside 1..{provider.LevelCount}.");
            return false;
        }

        provider.StageLevel(level);
        CurrentLevel = level;

        EventBus.Broadcast(new OnLevelLoaded(CurrentLevel));
        return true;
    }

    private bool TryGetProvider(out ILevelProvider provider)
    {
        provider = levelProvider;
        if (provider == null)
        {
            Debug.LogWarning("[LevelManager] No level provider registered. The game side must call RegisterProvider in Awake.");
        }
        return provider != null;
    }



    [ContextMenu("Reset Saved Progress")]
    public void ResetProgress()
    {
        HighestUnlocked = 1;
        SaveSystem.Save(LevelProgressKey, new LevelProgress { highestUnlocked = 1 });
        CurrentLevel = 0;

        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.MainMenu)
        {
            StageLevel(HighestUnlocked);
        }
        Debug.Log("[LevelManager] Progress reset to Level 1.");
    }


    private IEnumerator PlayCoroutine(GameManager gm, int level)
    {
        yield return new WaitForSecondsRealtime(0.25f);
        if (gm == null) yield break;
        if (CurrentLevel != level) yield break;
        if (gm.CurrentState == GameState.Playing) yield break;
        if (gm.CurrentState == GameState.Paused)
        {
            gm.ResumeGame();
        }
        else
        {
            gm.StartPlaying();
        }
    }
}
