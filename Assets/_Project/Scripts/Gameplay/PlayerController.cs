using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    

    // ————————————————————————————————————————————————————————————————————————
    // COMPONENET FIELDS 
    private Health health;
    [SerializeField] private Transform playerBody;
    // ————————————————————————————————————————————————————————————————————————




    // ————————————————————————————————————————————————————————————————————————
    // STATE FILEDS
    private StateMachine stateMachine;
    private Dictionary<PlayerState, IState> states;
    public event Action<PlayerState> OnStateChanged;
    public PlayerState CurrentState= PlayerState.IdleCover;
    public static PlayerController Instance{get; private set;}
    // ————————————————————————————————————————————————————————————————————————




    // ————————————————————————————————————————————————————————————————————————
    // WEAPON SETUP AND CONFIGS
    private IWeapon weapon;
    public event Action OnShotFired;
    // ————————————————————————————————————————————————————————————————————————


    // ————————————————————————————————————————————————————————————————————————
    // FIELDS REALATED TO SHOOTING MECHANISM
    public Vector3 CurrentAimPosition{get; private set;}
    public Transform CurrentTarget{get; private set;}

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;

        weapon = GetComponentInChildren<IWeapon>();
        health = GetComponent<Health>();

        states = new Dictionary<PlayerState, IState>
        {
            {PlayerState.IdleCover, new PlayerIdleState(this)},
            {PlayerState.Shooting, new PlayerShootingState(this)},
            {PlayerState.Died, new PlayerDeadState(this)},
        };
        stateMachine = new StateMachine();
        stateMachine.ChangeState(states[PlayerState.IdleCover]);
    }



    // ————————————————————————————————————————————————————————————————————————
    // EVENT SUBSRIPTIONS
    void OnEnable()
    {
        if(health != null) health.OnDied += HandleDeath;
    }
    void OnDisable()
    {
        if(health != null) health.OnDied -= HandleDeath;
    }
    // ————————————————————————————————————————————————————————————————————————





    // ————————————————————————————————————————————————————————————————————————
    void Update()
    {
        if (InputManager.Instance.IsTouching)
        {
            ChangeState(PlayerState.Shooting);
        }
        else
        {
            ChangeState(PlayerState.IdleCover);
        }

        stateMachine.Update(Time.deltaTime);

    }






    // ————————————————————————————————————————————————————————————————————————
    // HANDLE PLAYER DEATH
    void ChangeState(PlayerState nextState)
    {
        if(nextState == CurrentState) return;   // EARLY EXIT
        CurrentState = nextState;
        stateMachine.ChangeState(states[nextState]);
        OnStateChanged?.Invoke(CurrentState);
    }
    // ————————————————————————————————————————————————————————————————————————




// ————————————————————————————————————————————————————————————————————————
    //  PLAYER SHOOTING MECHANISM
    private Vector3 GetAimPosition()
    {
        if (AimCursor.Instance != null)
        {
            Transform cursorTarget = AimCursor.Instance.CurrentTarget;

            // Validate that the detected collider belongs to an enemy with Health
            if (cursorTarget != null && cursorTarget.GetComponentInParent<Health>() != null)
            {
                CurrentTarget = cursorTarget;
                return AimCursor.Instance.AimWorldPoint;
            }

            CurrentTarget = null;
            return AimCursor.Instance.AimWorldPoint;
        }

        // Fallback if AimCursor is not in scene
        Vector3 currentAimPoint = Vector3.zero;
        Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.AimPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 200f))
        {
            currentAimPoint = hit.point;
            CurrentTarget = hit.collider.GetComponentInParent<Health>() != null ? hit.collider.transform : null;
        }
        else if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance))
        {
            currentAimPoint = ray.GetPoint(distance);
            CurrentTarget = null;
        }

        return currentAimPoint;
    }

    public void TryShoot()
    {
        if (weapon == null) return;
        ChangeState(PlayerState.Shooting);

        if (weapon.TryFire(GetAimPosition(), CurrentTarget))
        {
            OnShotFired?.Invoke();
        }else if(weapon.IsReloading)
        {
            ChangeState(PlayerState.IdleCover);
        }
    }
    // ————————————————————————————————————————————————————————————————————————





    // ————————————————————————————————————————————————————————————————————————
    // HANDLE PLAYER DEATH
    void HandleDeath()
    {
        
    }
    // ————————————————————————————————————————————————————————————————————————


}