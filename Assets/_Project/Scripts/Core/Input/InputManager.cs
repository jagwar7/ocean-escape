using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
   public static InputManager Instance {get; private set;}

    [Header("Tuning")]
    private float bannerHeight = 50f;
    private float sensitivity = 1f;

    public Vector2 AimPosition {get; private set;}
    public bool IsTouching = false;

    public bool IsFiring => IsTouching && (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing);


    private bool _touchClaimed;

    // Mouse fallback state (editor).
    private bool _mouseHeld;
    private Vector2 _lastMousePos;


    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        AimPosition = new Vector2(Screen.width * 0.5f, Screen.height * 0.75f);
    }

    private void Update()
    {
        Debug.Log("Touchscreen present: " + (Touchscreen.current != null));

        if(Touchscreen.current != null)
            UpdateTouch();
        else
            UpdateMouse();
    }

    //----------------------------------------------------------------------------------------------------------------------
    // ---- TOUCH INPUT AREA ----
    /// <summary>
    /// PRIMARY TOUCH  = FIRST TOUCH
    /// PHASE = TOUCH STATE
    /// 
    /// </summary>
    void UpdateTouch()
    {
        var touch = Touchscreen.current.primaryTouch;
        var phase = touch.phase.ReadValue();

        if(phase == UnityEngine.InputSystem.TouchPhase.Began && !_touchClaimed){
            if(IsOverUI(touch.touchId.ReadValue())) // IF TOUCH IS ON UI ELEMENTS (Pause BTN etc.) -> IGNORE
                return;

            _touchClaimed = true;
            IsTouching = true;
        }
        else if(phase == UnityEngine.InputSystem.TouchPhase.Moved && _touchClaimed)
        {
            AimPosition += touch.delta.ReadValue() * sensitivity;
            AimPosition = ClampAim(AimPosition);
        }else if ((phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled) && _touchClaimed)
        {
            IsTouching = false;
            _touchClaimed = false;
        }

    }
    void UpdateMouse()
    {
        
    }

    //----------------------------------------------------------------------------------------------------------------------
    // ----- HELPER FUNCTIONS ------
    private static bool IsOverUI(int fingerId)
    {
        if(EventSystem.current == null)
            return false;
        return fingerId >= 0 
                ? EventSystem.current.IsPointerOverGameObject(fingerId)
                : EventSystem.current.IsPointerOverGameObject();
    }

    private Vector2 ClampAim(Vector2 aim)
    {
        Rect safeArea = Screen.safeArea;
        if(safeArea.width <= 0f || safeArea.height <= 0f)
        {
            safeArea = new Rect(0, 0, Screen.width, Screen.height);
        }

        float bannerPx = bannerHeight * Screen.height / 1920f;
        float halfScreen = Screen.height * 0.5f;
        float minY = Mathf.Max(safeArea.yMin + bannerPx, halfScreen);

        return new Vector2(
            Mathf.Clamp(aim.x, safeArea.xMin, safeArea.xMax),
            Mathf.Clamp(aim.y, minY, safeArea.yMax)
        );
    }
    //----------------------------------------------------------------------------------------------------------------------
}
