using System;
using System.Collections.Generic;
using UnityEngine;


public class EnemyPirate : MonoBehaviour
{
    
    //  PIRATE ROLE: DRIVER + SHOOTER  || SHOOTER
    public PirateRole Role { get; private set; }
    public bool IsAlive { get; private set; } = true;


    // ————————————————————————————————————————————————————————————————————————
    // STATE MACHINE EVENT WILL CHANGE THE STATE OF PIRATE AND NOTIFY
    // COMPONENTS LIKE SHOOTER, ANIMATOR, ETC. TO CHANGE THEIR BEHAVIOR
    public event Action<PirateState> OnStateChanged;
    // ————————————————————————————————————————————————————————————————————————




    // ————————————————————————————————————————————————————————————————————————
    // COMPONENTS RELATED TO PIRATE
    private EnemyBoat boat;
    private Health health;
    // ————————————————————————————————————————————————————————————————————————




    // ————————————————————————————————————————————————————————————————————————
    // STATE MACHINE 
    private EnemyFSM stateMachince;
    private Dictionary<PirateState, IState> states; 
    [SerializeField] private PirateState currentPirateState = PirateState.Idle;
    // ————————————————————————————————————————————————————————————————————————




    void Awake()
    {
        health = GetComponent<Health>();
        states = new Dictionary<PirateState, IState>
        {
            {PirateState.Idle, new PirateIdleState(this)},
            {PirateState.Shooting, new PirateShootingState(this)},
            {PirateState.Dead, new PirateDeadState(this)},
        };

        stateMachince = new EnemyFSM();
        stateMachince.ChangeState(states[PirateState.Idle]); //INITILAS STATE
    }




    // ------------------------------------------------------------------------------------------------------------------------------------------------
    // EVENT SUBSCRIPTION CONTROL
    private void OnEnable()
    {
        if(health != null) health.OnDied += Die;
    }

    private void OnDisable()
    {
        if(health != null) health.OnDied -= Die;
    }
    // ------------------------------------------------------------------------------------------------------------------------------------------------


    private void Update()
    {
        if(stateMachince != null)
        {
            stateMachince.Update(Time.deltaTime);
        }
    }



    // WILL BE CALLED BY BOAT BASED ON BOAT CONFIG -----
    public void Init(EnemyBoat owner, PirateRole role)
    {
        boat = owner;
        Role = role;
    }


    public void OnBoatStateChanged(BoatState next)
    {
        EvaluateState(next);
    }




    // ————————————————————————————————————————————————————————————————————————
    // 
    private void EvaluateState(BoatState boatState)
    {
        PirateState next;
        if(!IsAlive) next = PirateState.Dead;
        else if(boatState == BoatState.Attack) next = PirateState.Shooting;
        else next = PirateState.Idle;

        ChangeState(next);
    }

    private void ChangeState(PirateState nextState)
    {
        if(nextState == currentPirateState) return;

        currentPirateState = nextState;
        stateMachince.ChangeState(states[nextState]);
        OnStateChanged?.Invoke(nextState);
    }
    // ————————————————————————————————————————————————————————————————————————




    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        if (boat != null) boat.OnPirateDied(this);
        EvaluateState(BoatState.Dead);
    }
}
