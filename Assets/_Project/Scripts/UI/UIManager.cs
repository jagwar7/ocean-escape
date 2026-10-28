using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("State panels (one per GameState)")]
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

    [Header("Menu screens (generic registry — core ships it EMPTY)")]
    [Tooltip("Home screen panels (Shop, Guns, Garage...). Core adds none; " +
             "each game registers its own here. Opened from Home only.")]
    [SerializeField] private List<GameObject> menuScreens = new List<GameObject>();

    [Header("Settings panel toggles (optional)")]
    [Tooltip("Core shows Music/Sound. Vibro / aim-assist are game settings — " +
             "a game adds its own toggles and its own wiring.")]
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle sfxToggle;

    private void Awake()
    {
        // Singleton guard: a second UIManager destroys itself.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }




    private void OnEnable()
    {
        EventBus.Subscribe<GameStateChanged>(OnGameStateChanged);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<GameStateChanged>(OnGameStateChanged);
    }





    //----------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// SWITCH UI PANELS BASED ON GAME STATE THROUGH EVENT BUS
    /// </summary>
    /// <param name="e"></param>
    private void OnGameStateChanged(GameStateChanged e)
    {
        // Popups and menu screens never survive a state change: close them
        // first, then show what this state owns. Idempotent — a duplicate 
        // event paints the same picture.                                   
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
                OpenSettingsPanel();
                break;

            case GameState.LevelComplete:
                ShowOnly(rewardPanel);
                SetChrome(currency: true, gear: false, badge: false);
                break;
            
            case GameState.LevelPreComplete:
                ShowOnly(preCompletePanel);
                SetChrome(currency: true, gear: false, badge: true);
                break;

            case GameState.LevelFail:
                ShowOnly(revivePanel != null ? revivePanel : failPanel);
                SetChrome(currency: true, gear: false, badge: false);
                break;
        }

        UpdateDim();
    }
    //----------------------------------------------------------------------------------------------------------------------







    //----------------------------------------------------------------------------------------------------------------------
    public void OnPlayPressed()    => LevelManager.Instance.PlayLatestLevel();
    public void OnPausePressed()   => GameManager.Instance.PauseGame();
    public void OnRestartPressed() => LevelManager.Instance.RestartLevel();
    public void OnNextPressed()    => LevelManager.Instance.LoadNextLevel();


    public void OnResumePressed()
    {
        if (GameManager.Instance != null) GameManager.Instance.ResumeGame();
        SetPopup(settingsPanel, false); // DISABLE SETTING PANEL
    }


    public void OnHomePressed()
    {
        if (LevelManager.Instance != null) LevelManager.Instance.QuitToMenu();
        SetPopup(settingsPanel, false);
    }

    public void OnSettingsOpened() => OpenSettingsPanel();
    public void OnSettingsClosed() => SetPopup(settingsPanel, false);


    public void OnRewardGet()      => ShowOnly(completePanel);
    public void OnRewardNoThanks() => ShowOnly(completePanel);


    public void OnReviveAccepted()
    {
        if (GameManager.Instance != null) GameManager.Instance.StartPlaying();
    }


    public void OnReviveDeclined() => ShowOnly(failPanel);


    public void OnSkipPressed()
    {
        Debug.LogWarning("[UIManager] SKIP pressed — rewarded-ad hook. " +
                         "Game layer implements this; core does nothing.");
    }



    //----------------------------------------------------------------------------------------------------------------------
    public void ShowMenuScreen(GameObject screen)
    {
        if (GameManager.Instance.CurrentState != GameState.MainMenu) return;
        if (screen == null || !menuScreens.Contains(screen)) return;

        CloseMenuScreens();                                     // CLOSE ALL THE MENU TABS
        if (homePanel != null) homePanel.SetActive(false);      // CLOSE THE HOME PANEL AS WELL,
        screen.SetActive(true);                                 // ONLY ENABLE TARGET TAB
    }


    // GET MENUS SCREEN FROM LIST OF SCREENS
    public GameObject GetMenuScreen(int index)
    {
        if (index < 0 || index >= menuScreens.Count) return null;
        return menuScreens[index];
    }


    // ON PRESSED BACK 
    public void OnMenuBackPressed()
    {
        CloseMenuScreens();
        if (GameManager.Instance.CurrentState == GameState.MainMenu && homePanel != null)
            homePanel.SetActive(true);
    }
    //----------------------------------------------------------------------------------------------------------------------






    //----------------------------------------------------------------------------------------------------------------------
    // ---  SOUND TOGGLE AREA ----
    public void OnMusicToggled(bool on)
    {
        if (AudioManager.Instance != null)
            Debug.Log($"ON MUSIC TOGGLE BOOL: {on}");
            AudioManager.Instance.SetMusicVolume(on ? 1f : 0f);
    }

    public void OnSfxToggled(bool on)
    {
        if (AudioManager.Instance != null)
            Debug.Log($"ON SFX TOGGLE BOOL: {on}");
            AudioManager.Instance.SetSfxVolume(on ? 1f : 0f);
    }
    //----------------------------------------------------------------------------------------------------------------------








    //----------------------------------------------------------------------------------------------------------------------
    /// --- PANEL MANAGEMENT ---
    /// <summary>
    /// First, disable all the finance, then enable the targeted panel only.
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
    //----------------------------------------------------------------------------------------------------------------------






    //----------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// Handle closings of UI elements.
    /// </summary>
    private void CloseActiveUIs()
    {
        SetPopup(settingsPanel, false);
        CloseMenuScreens();
    }

    
    /// <summary>
    /// This function will close all the menu screen such as weapon selection, 
    /// vehicle modification, or upgrade items
    /// </summary>
    private void CloseMenuScreens()
    {
        for (int i = 0; i < menuScreens.Count; i++)
            SetActiveIf(menuScreens[i], false);
    }


    //----------------------------------------------------------------------------------------------------------------------








    //----------------------------------------------------------------------------------------------------------------------
    /// --- SETTING PANEL AREA ---
    /// <summary>
    /// This function will toggle music and SFX based on the music volume value and SFX volume value.
    /// Then the panel will be activated.
    /// </summary>
    private void OpenSettingsPanel()
    {
        // --- PAUSE THE GAME PLAY ---
        GameManager.Instance.PauseGame();
        if (AudioManager.Instance != null)
        {
            if (musicToggle != null)
                musicToggle.SetIsOnWithoutNotify(AudioManager.Instance.MusicVolume > 0.001f);
            if (sfxToggle != null)
                sfxToggle.SetIsOnWithoutNotify(AudioManager.Instance.SFX_Volume > 0.001f);
        }
        
        bool isPaused = GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused;

        SetActiveIf(homeButton, isPaused);   // ENABLE HOME BUTTON
        SetActiveIf(resumeButton, isPaused); // ENABLE RESUME BUTTON
        SetPopup(settingsPanel, true);

        // HANDLE HOME AND RESUME BUTTON

    }


    public void OnSettingClosePressed()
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


    private void SetPopup(GameObject popup, bool open)
    {
        SetActiveIf(popup, open);
        UpdateDim();
    }
    //----------------------------------------------------------------------------------------------------------------------




    //----------------------------------------------------------------------------------------------------------------------
    /// --- UI TOP BAR CONTORL AREA ----
    /// <summary>
    /// This function will use the shuffle method to toggle the three 
    /// UI Elements such as currency bar, settings button and level badge.
    /// </summary>
    /// <param name="currency"></param>
    /// <param name="gear"></param>
    /// <param name="badge"></param>
    private void SetChrome(bool currency, bool gear, bool badge)
    {
        SetActiveIf(currencyBar, currency);
        SetActiveIf(settingsButton, gear);
        SetActiveIf(levelBadge, badge);
    }
    //----------------------------------------------------------------------------------------------------------------------





    //----------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// This functional wheel enables the half-opacity dark background 
    /// effect to highlight the card items such as settings card.
    /// For example, if sitting panel is active, then it will enable the team effect.
    /// If reward panel is active, then also it will enable the team effect,
    ///  and for fail state and other state as well.
    /// </summary>
    private void UpdateDim()
    {
        bool on = IsActive(settingsPanel) ||
                  IsActive(rewardPanel) || IsActive(completePanel) ||
                  IsActive(revivePanel) || IsActive(failPanel);
        SetActiveIf(dimLayer, on);
    }
    //----------------------------------------------------------------------------------------------------------------------






    //----------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// This function is static because it doesn't have any dependency on class property of UI Manager class.
    /// 
    /// </summary>
    /// <param name="go"></param>
    /// <param name="on"></param>
    private static void SetActiveIf(GameObject go, bool on)
    {
        if (go != null && go.activeSelf != on) go.SetActive(on);
    }

    private static bool IsActive(GameObject go)
    {
        return go != null && go.activeSelf;
    }
    //----------------------------------------------------------------------------------------------------------------------
}
