using UnityEngine;

public class PlayerBoatMotor : MonoBehaviour
{
    public static PlayerBoatMotor Current {get; private set;}
    [Header("Speed Settings")]
    public float cruiseSpeed = 12f;
    public float acceleration = 5f;

    public float CurrentSpeed {get; private set;}
    public float Speed01 => cruiseSpeed > 0f ? CurrentSpeed / cruiseSpeed : 0f;


    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        if(Current == this)
        {
            Current = null;
        }
    }

    private void Update()
    {
        float target = 0f;
        if(GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
        {
            target = cruiseSpeed;
        }
        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, target, acceleration * Time.deltaTime);
        if(CurrentSpeed > 0)
        {
            transform.position += transform.forward * CurrentSpeed * Time.deltaTime;
        }
    }

    public void ResetToStart()
    {
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        CurrentSpeed = 0f;
    }

    
}
