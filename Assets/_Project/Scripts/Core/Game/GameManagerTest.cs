using UnityEngine;
using UnityEngine.InputSystem;

public class GameManagerTest : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus.Subscribe<GameStateChanged>(OnStateChanged);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<GameStateChanged>(OnStateChanged);
    }

    private void OnStateChanged(GameStateChanged e)
    {
        Debug.Log($"STATE CHANGED: from: {e.PreviousState} to --> : {e.CurrentState}");
    }

    private void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.hKey.wasPressedThisFrame) gm.GoToMainMenu();
        if (kb.pKey.wasPressedThisFrame) gm.StartPlaying();
        if (kb.rKey.wasPressedThisFrame) gm.PauseGame();
        if (kb.xKey.wasPressedThisFrame) gm.ResumeGame();
        if (kb.lKey.wasPressedThisFrame) gm.CompleteLevel();
    }
}
