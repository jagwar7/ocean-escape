using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance {get; private set;}

    [Header("Banner Height")]
    [SerializeField] private float bannerHeight = 50f;
    [SerializeField] private float sensitivity = 1f;

    public Vector2 CrosshairPosition {get; private set;}

    public bool IsTouching {get;private set;}
    public bool IsTouchAndHold ;
    public bool IsFiring => IsTouching && GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing;


    private bool touchClaimed;
    private int claimedTouchId = -1;

    [SerializeField] private float holdTimer = 0.2f;
    private float currentTime;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        currentTime = 0f;

        // DEFAULT CROSSHAIR POSITION
        CrosshairPosition = new Vector2(Screen.width * 0.5f , Screen.height * 0.5f);
    }


    private void Update()
    {
        //  CHECK IF TOUCH SCREEN SUPPORTED
        if(Touchscreen.current != null)
        {
            UpdateTouch();
        }

        if (IsTouching)
        {
            currentTime += Time.deltaTime;
            if(currentTime >= holdTimer)
            {
                IsTouchAndHold = true;
            }
        }
        else
        {
            IsTouchAndHold = false;
            currentTime = 0f;
        }

    }

    private void UpdateTouch()
    {
        var touchscreen = Touchscreen.current;
        if (touchscreen == null)
            return;


        // IF TOUCH CLAIMED
        if (touchClaimed)
        {
            foreach (var touch in touchscreen.touches)
            {
                if (touch.touchId.ReadValue() != claimedTouchId)
                    continue;

                var touchState = touch.phase.ReadValue();

                // IF TOUCH REMOVED --> RESET TOUCH ID
                if (touchState == UnityEngine.InputSystem.TouchPhase.Ended ||
                    touchState == UnityEngine.InputSystem.TouchPhase.Canceled)
                {
                    touchClaimed = false;
                    IsTouching = false;
                    claimedTouchId = -1;
                }
                else if (touchState == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    CrosshairPosition += touch.delta.ReadValue() * sensitivity;
                    CrosshairPosition = ClampCrosshair(CrosshairPosition);
                }

                return;
            }

            // RESET TOUCH ID, TOUCH CLAIM
            touchClaimed = false;
            IsTouching = false;
            claimedTouchId = -1;
            return;
        }

        // CLAIM TOUCH AND TOUCH ID
        foreach (var touch in touchscreen.touches)
        {
            var touchState = touch.phase.ReadValue();

            if (touchState == UnityEngine.InputSystem.TouchPhase.Began ||
                touchState == UnityEngine.InputSystem.TouchPhase.Moved ||
                touchState == UnityEngine.InputSystem.TouchPhase.Stationary)
            {
                touchClaimed = true;
                IsTouching = true;
                // currentTime += Time.deltaTime;
                // Debug.Log($"<color=orange> CURRENT TIME: {currentTime}</color>");
                // if(currentTime >= holdTimer)
                // {
                //     IsTouchAndHold = true;
                // }
                claimedTouchId = touch.touchId.ReadValue();
                break;
            }
        }
    }


    private Vector2 ClampCrosshair(Vector2 currentPosition)
    {
        Rect safeArea = Screen.safeArea;
        if(safeArea.width <= 0f || safeArea.height == 0f)
        {
            safeArea = new Rect(0,0, Screen.width, Screen.height);
        }

        float bannerPx = bannerHeight * Screen.height / 1920f;
        float halfScreen = Screen.height * 0.5f;

        // START WILL BE SCREEN Y / 2;
        float yBottom = Mathf.Max(safeArea.yMin + bannerPx, halfScreen);

        return new Vector2(
            // BOUNDARY ( CROSSHAIR  X    , SCREEN LEFT,     SCREEN RIGHT)
            Mathf.Clamp(currentPosition.x, safeArea.xMin, safeArea.xMax),

            // BOUNDARY ( CROSSHAIR Y    , SCREEN HALF,    SCREEN TOP)
            Mathf.Clamp(currentPosition.y,   yBottom,   safeArea.yMax)
        );
    }

    public void SetCrosshairPosition(Vector2 screenPosition)
    {
        CrosshairPosition = screenPosition;
    }

}