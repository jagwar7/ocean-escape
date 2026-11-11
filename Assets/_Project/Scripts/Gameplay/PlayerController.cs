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
    public PlayerState CurrentState{get; private set;} = PlayerState.IdleCover;
    // ————————————————————————————————————————————————————————————————————————



    void Awake()
    {
        states = new Dictionary<PlayerState, IState>
        {
            {PlayerState.IdleCover, new PlayerIdleState(this)},
            {PlayerState.Shooting, new PlayerShootingState(this)},
            {PlayerState.IdleCover, new PlayerDeadState(this)},
        };
        stateMachine = new StateMachine();
        stateMachine.ChangeState(states[PlayerState.IdleCover]);
        health = GetComponent<Health>();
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
    // HANDLE PLAYER DEATH
    void HandleDeath()
    {
        
    }
    // ————————————————————————————————————————————————————————————————————————


}