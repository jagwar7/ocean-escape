using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("State Panels (one per GameState)")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private GameObject preCompletePanel;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private GameObject failPanel;

    [Header("Popup (floats over everything, never touches state)")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Chrome")]
    [SerializeField] private GameObject dimLayer;
    [SerializeField] private GameObject currencyBar;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private GameObject homeButton;
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject levelBadge;

    [Header("Menu Screens (generic registry — core ships it EMPTY)")]
    [Tooltip("Home screen panels (Shop, Guns, Garage...). Opened from Home only.")]
    [SerializeField] private List<GameObject> menuScreens = new List<GameObject>();

    [Header("Settings Panel Toggles (optional)")]
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle sfxToggle;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        EventBus.Subscribe<OnGameStateChanged>(OnGameStateChanged);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnGameStateChanged>(OnGameStateChanged);
    }

    // ======================================================================================================
    // STATE REACTION
    // ======================================================================================================
    private void OnGameStateChanged(OnGameStateChanged e)
    {
        CloseActiveUIs();

        switch (e.CurrentState)
        {
            case GameState.MainMenu:
                ShowOnly(homePanel);
                SetChrome(currency: true, gear: true, badge: true);
                break;

            case GameState.Playing:
                ShowOnly(hudPanel);
                SetChrome(currency: false, gear: false, badge: true);
                break;

            case GameState.Paused:
                ShowOnly(hudPanel);
                SetChrome(currency: false, gear: false, badge: true);
                ShowSettingsUI(isPausedState: true);
                break;

            case GameState.LevelPreComplete:
                ShowOnly(preCompletePanel);
                SetChrome(currency: true, gear: false, badge: true);
                break;

            case GameState.LevelComplete:
                ShowOnly(completePanel);
                SetChrome(currency: true, gear: false, badge: false);
                break;

            case GameState.LevelFail:
                ShowOnly(failPanel);
                SetChrome(currency: true, gear: false, badge: false);
                break;
        }

        UpdateDim();
    }
    // ======================================================================================================






    // ======================================================================================================
    // BUTTON HANDLERS
    // ======================================================================================================
    public void OnPlayPressed()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.PlayLatestLevel();
    }

    public void OnPausePressed()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PauseGame();
    }

    public void OnResumePressed()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ResumeGame();
    }


    public void OnRestartPressed() => ReturnToMainMenu();
    public void OnNextPressed()    => ReturnToMainMenu();
    public void OnHomePressed()    => ReturnToMainMenu();

    private void ReturnToMainMenu()
    {
        SetPopup(settingsPanel, false);
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.QuitToMenu();
        }
    }


    // --------------------------------------------------------------------------------
    /// <summary>
    /// ON SETTING PANEL OPENED, GAME STATE WILL BE IN PAUSED STATE
    /// </summary>
    public void OnSettingsOpened()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
        {
            GameManager.Instance.PauseGame();
        }
        else
        {
            // Opened from MainMenu (does not change GameState)
            ShowSettingsUI(isPausedState: false);
        }
    }
    // --------------------------------------------------------------------------------





    // --------------------------------------------------------------------------------
    /// <summary>
    /// ON SETTING CLOSED , RESUME GAME STATE
    /// </summary>
    public void OnSettingsClosed()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused)
        {
            GameManager.Instance.ResumeGame();
        }
        else
        {
            SetPopup(settingsPanel, false);
        }
    }
    // --------------------------------------------------------------------------------






    public void OnRewardGet()      => ShowOnly(completePanel);
    public void OnRewardNoThanks() => ShowOnly(completePanel);

    public void OnReviveAccepted()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.StartPlaying();
    }

    public void OnReviveDeclined() => ShowOnly(failPanel);

    public void OnSkipPressed()
    {
        Debug.LogWarning("[UIManager] SKIP pressed — rewarded-ad hook. Game layer implements this.");
    }

    // ======================================================================================================
    // MENU SCREENS (SHOP, GARAGE, UPGRADES)
    // ======================================================================================================

    public void ShowMenuScreen(GameObject screen)
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.MainMenu) return;
        if (screen == null || !menuScreens.Contains(screen)) return;

        CloseMenuScreens();
        SetActiveIf(homePanel, false);
        SetActiveIf(screen, true);
    }

    public GameObject GetMenuScreen(int index)
    {
        if (index < 0 || index >= menuScreens.Count) return null;
        return menuScreens[index];
    }

    public void OnMenuBackPressed()
    {
        CloseMenuScreens();
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.MainMenu)
        {
            SetActiveIf(homePanel, true);
        }
    }





    // ======================================================================================================
    // AUDIO SETTINGS
    // ======================================================================================================

    public void OnMusicToggled(bool on)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(on ? 1f : 0f);
        }
    }

    public void OnSfxToggled(bool on)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSfxVolume(on ? 1f : 0f);
        }
    }
    // ======================================================================================================






    // ======================================================================================================
    // AUDIO SETTINGS
    // ======================================================================================================

    public void OnVibarationToggled(bool on)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(on ? 1f : 0f);
        }
    }
    // ======================================================================================================











    // ======================================================================================================
    // INTERNAL UI HELPERS
    // ======================================================================================================
    /// <summary>
    /// This function will turn off all the panels and activate the target panel only.
    /// </summary>
    /// <param name="panel"></param>
    private void ShowOnly(GameObject panel)
    {
        SetActiveIf(homePanel, false);
        SetActiveIf(hudPanel, false);
        SetActiveIf(rewardPanel, false);
        SetActiveIf(preCompletePanel, false);
        SetActiveIf(completePanel, false);
        SetActiveIf(revivePanel, false);
        SetActiveIf(failPanel, false);
        SetActiveIf(panel, true);
    }

    private void CloseActiveUIs()
    {
        SetPopup(settingsPanel, false); // CLOSE SETTING PANEL
        CloseMenuScreens();             // CLOSE MAIN MENU SCREENS (SHOP, GARAGE)
    }


    // --------------------------------------------------------------------------------
    /// <summary>
    /// This function will close all the UI panels active in main menu screen.
    /// such as: Shop Panel, Garage Panel etc.
    /// </summary>
    private void CloseMenuScreens()
    {
        for (int i = 0; i < menuScreens.Count; i++)
        {
            SetActiveIf(menuScreens[i], false);
        }
    }

    private void ShowSettingsUI(bool isPausedState)
    {
        if (AudioManager.Instance != null)
        {
            if (musicToggle != null)
                musicToggle.SetIsOnWithoutNotify(AudioManager.Instance.MusicVolume > 0.001f);
            if (sfxToggle != null)
                sfxToggle.SetIsOnWithoutNotify(AudioManager.Instance.SFX_Volume > 0.001f);
        }

        SetActiveIf(homeButton, isPausedState);
        SetActiveIf(resumeButton, isPausedState);
        SetPopup(settingsPanel, true);
    }

    private void SetPopup(GameObject popup, bool open)
    {
        SetActiveIf(popup, open);
        UpdateDim();
    }

    private void SetChrome(bool currency, bool gear, bool badge)
    {
        SetActiveIf(currencyBar, currency);
        SetActiveIf(settingsButton, gear);
        SetActiveIf(levelBadge, badge);
    }


    // --------------------------------------------------------------------------------
    /// <summary>
    /// THIS FUNCTION WILL ENABLE THE BACKGROUND DIM PANEL IF ANY PANEL BELOW IS 
    /// ACTIVE
    /// </summary>
    private void UpdateDim()
    {
        bool on = IsActive(settingsPanel) ||
                  IsActive(rewardPanel) ||
                  IsActive(completePanel) ||
                  IsActive(revivePanel) ||
                  IsActive(failPanel);
        SetActiveIf(dimLayer, on);
    }

    private static void SetActiveIf(GameObject go, bool on)
    {
        if (go != null && go.activeSelf != on) go.SetActive(on);
    }

    private static bool IsActive(GameObject go)
    {
        return go != null && go.activeSelf;
    }
    // ======================================================================================================

}