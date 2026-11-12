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
    //  PALYER SHOOTING MEACHANISM
    private Vector3 GetAimPosition()
    { 
        return InputManager.Instance.AimPosition;
    }
    public void TryShoot()
    {
        if(weapon == null) return;
        Debug.Log($"TRYING TO SHOOT");
        ChangeState(PlayerState.Shooting);
        if (weapon.TryFire(GetAimPosition()))
        {
            Debug.Log($"WEAPON FIRED");
            OnShotFired?.Invoke();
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