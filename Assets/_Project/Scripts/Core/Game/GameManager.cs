using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    private void Start()
    {
        EventBus.Broadcast(new GameStateChanged(GameState.MainMenu, CurrentState));
    }

    public void GoToMainMenu() => SetState(GameState.MainMenu);


    public void StartPlaying()
    {
        if(CurrentState == GameState.MainMenu ||
            CurrentState == GameState.LevelFail
        )
        {
            SetState(GameState.Playing);
        }
    }

    public void PauseGame()
    {
        if(CurrentState == GameState.Playing)
        {
            SetState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if(CurrentState == GameState.Paused)
        {
            SetState(GameState.Playing);
        }
    }

    public void PreCompleteLevel()
    {
        if(CurrentState == GameState.Playing)
        {
            SetState(GameState.LevelPreComplete);
        }
    }

    public void CompleteLevel()
    {
        if(CurrentState == GameState.Playing || CurrentState == GameState.LevelPreComplete)
        {
            SetState(GameState.LevelComplete);
        }
    }

    public void FailLevel()
    {
        if(CurrentState == GameState.Playing)
        {
            SetState(GameState.LevelFail);
            Debug.Log($"GAME MANAGER: GAME STATED: {CurrentState}");
        }
    }


    private void SetState(GameState newState)
    {
        if(newState == CurrentState) return;
        GameState previous = CurrentState;
        CurrentState = newState;
        EventBus.Broadcast(new GameStateChanged(previous, newState));
    }
}