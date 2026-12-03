using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Application.targetFrameRate = 60;
        // SaveSystem.DeleteAll();
    }

    private void Start()
    {
        EventBus.Broadcast(new OnGameStateChanged(GameState.MainMenu, GameState.MainMenu));
    }

    public void GoToMainMenu()
    {
        if (ResetManager.Instance != null)
        {
            ResetManager.Instance.ResetAll();
        }
        SetState(GameState.MainMenu);
    }

    public void StartPlaying()
    {
        if (CurrentState == GameState.MainMenu)
        {
            SetState(GameState.Playing);
        }
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
        {
            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }
    }

    public void PreCompleteLevel()
    {
        if (CurrentState == GameState.Playing)
        {
            SetState(GameState.LevelPreComplete);
        }
    }

    public void CompleteLevel()
    {
        if (CurrentState == GameState.Playing || CurrentState == GameState.LevelPreComplete)
        {
            Debug.Log($"<color=green> LEVEL COMPLETED AND SET STATE</color>");
            SetState(GameState.LevelComplete);
        }
    }

    public void FailLevel()
    {
        if (CurrentState == GameState.Playing)
        {
            SetState(GameState.LevelFail);
        }
    }

    private void SetState(GameState newState)
    {
        if (newState == CurrentState) return;
        GameState previous = CurrentState;
        CurrentState = newState;
        EventBus.Broadcast(new OnGameStateChanged(previous, newState));
    }
}