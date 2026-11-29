using UnityEngine;

public class PlayerBoatMotor : MonoBehaviour, IResettable
{
    public static PlayerBoatMotor Current { get; private set; }

    [Header("Speed Settings")]
    public float cruiseSpeed = 12f;
    public float acceleration = 5f;

    [Header("Mount Points")]
    [SerializeField] private Transform playerPositionSocket;

    public float CurrentSpeed { get; private set; }
    public float Speed01 => cruiseSpeed > 0f ? CurrentSpeed / cruiseSpeed : 0f;
    public Transform PlayerSocket => playerPositionSocket;


    public int ResetPriority => 0;

    private Vector3 _initialPosition;
    private Quaternion _initialRotation;
    [SerializeField] private AudioClip engineSound;
    private bool _isEngineSoundPlaying = false;

    private void Awake()
    {
        if (Current != null && Current != this)
        {
            Destroy(gameObject);
            return;
        }
        Current = this;

        _initialPosition = transform.position;
        _initialRotation = transform.rotation;

        if (ResetManager.Instance != null)
        {
            ResetManager.Instance.Register(this);
        }
    }

    private void Update()
    {
        float target = 0f;
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
        {
            target = cruiseSpeed;
        }

        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, target, acceleration * Time.deltaTime);
        if (CurrentSpeed > 0f)
        {
            transform.position += transform.forward * CurrentSpeed * Time.deltaTime;
        }

        if(AudioManager.Instance != null)
        {
            if(CurrentSpeed > 0.1f)
            {
                AudioManager.Instance.PlayLoop(engineSound, 0.25f);
            }
            else
            {
                AudioManager.Instance.StopLoop();
            }
        }
    }



    private void OnDestroy()
    {
        if (Current == this) Current = null;
        if (ResetManager.Instance != null)
        {
            ResetManager.Instance.Unregister(this);
        }
    }





    // --------------------------------------------------------------------------------
    /// <summary>
    /// THIS FUNCTION WILL BE CALLED BY PLAYER CONTROLLER TO PASS THE PLAYER GAME 
    /// OBJECT TO THE BOAT CONTROLLER TO MAKE THE PLAYER AS CHILD
    /// </summary>
    /// <param name="playerController"></param>
    public void Init(GameObject playerController)
    {
        if (playerPositionSocket == null || playerController == null) return;
        playerController.transform.SetParent(playerPositionSocket, false);
        playerController.transform.localPosition = Vector3.zero;
        playerController.transform.localRotation = Quaternion.identity;
    }
    // --------------------------------------------------------------------------------





    // --------------------------------------------------------------------------------
    /// <summary>
    /// THIS FUNCTINO WILL RESET BOAT POSITION AND SPEED TO DEFAULT
    /// </summary>
    public void ResetState()
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        CurrentSpeed = 0f;
        transform.SetPositionAndRotation(_initialPosition, _initialRotation);
    }
    // --------------------------------------------------------------------------------

}