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
    public PirateConfig pirateConfig;
    public HandState handState{get; private set;}
    public int HandValue => handState == HandState.Right ? 1 : 0;
    [SerializeField] private Texture2D bodyTexture1;
    [SerializeField] private Texture2D bodyTexture2;
    // ————————————————————————————————————————————————————————————————————————




    // ————————————————————————————————————————————————————————————————————————
    // STATE MACHINE 
    private StateMachine stateMachince;
    private Dictionary<PirateState, IState> states; 
    [SerializeField] public PirateState currentPirateState = PirateState.Idle;
    // ————————————————————————————————————————————————————————————————————————



    // ————————————————————————————————————————————————————————————————————————
    // SHOOTING INFROMAITONS
    public event Action OnShotFired;
    [SerializeField] private Transform weaponSocketL;
    [SerializeField] private Transform weaponSocketR;
    private IWeapon weapon;
    // ————————————————————————————————————————————————————————————————————————



    void Awake()
    {
        health = GetComponent<Health>();
        states = new Dictionary<PirateState, IState>
        {
            {PirateState.Idle, new PirateIdleState(this, pirateConfig)},
            {PirateState.Shooting, new PirateShootingState(this, pirateConfig)},
            {PirateState.Dead, new PirateDeadState(this)},
        };

        stateMachince = new StateMachine();
        stateMachince.ChangeState(states[PirateState.Idle]); //INITILAS STATE
        int randomVal = UnityEngine.Random.Range(0,2);
        SkinnedMeshRenderer skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        skinnedMeshRenderer.material.SetTexture("_BaseMap", randomVal == 0? bodyTexture1 : bodyTexture2);
    }




    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
    // EVENT SUBSCRIPTION CONTROL
    private void OnEnable()
    {
        if(health != null) health.OnDied += Die;
    }

    private void OnDisable()
    {
        if(health != null) health.OnDied -= Die;
    }
    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————


    private void Update()
    {
        if(stateMachince != null)
        {
            stateMachince.Update(Time.deltaTime);
        }
    }


    // ————————————————————————————————————————————————————————————————————————
    // WILL BE CALLED BY BOAT BASED ON BOAT CONFIG -----
    public void Init(EnemyBoat owner, PirateRole role, HandState handState)
    {
        boat = owner;
        Role = role;
        this.handState = handState;
        SpawnWeapon();
    }
    // ————————————————————————————————————————————————————————————————————————


    public void OnBoatStateChanged(BoatState next)
    {
        EvaluateState(next);
    }



    public bool IsBoatAttacking()
    {
        return boat != null && boat.CurrentState == BoatState.Attack;
    }





    // ————————————————————————————————————————————————————————————————————————
    // —————— STATE MANAGEMENT ——————
    private void EvaluateState(BoatState boatState)
    {
        PirateState next;
        if(!IsAlive) next = PirateState.Dead;
        else if(boatState == BoatState.Attack) next = PirateState.Shooting;
        else next = PirateState.Idle;

        ChangeState(next);
    }

    public void ChangeState(PirateState nextState)
    {
        if(nextState == currentPirateState) return;

        currentPirateState = nextState;
        stateMachince.ChangeState(states[nextState]);
        OnStateChanged?.Invoke(nextState);
    }
    // ————————————————————————————————————————————————————————————————————————






    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
    // CHARACTER SHOOTING FUNCTIONALITIES
    /// <summary>
    /// THIS BLOCK OF CODE CONTAINING SHOOTING LOGIC...
    /// </summary>
    private void SpawnWeapon()
    {
        if(handState == HandState.None || pirateConfig.WeaponPrefab == null) return;
        GameObject enemyWeapon = Instantiate(pirateConfig.WeaponPrefab);
        Transform socket = handState == HandState.Left ? weaponSocketL : weaponSocketR;

        enemyWeapon.transform.SetParent(socket);
        enemyWeapon.transform.localPosition = Vector3.zero;
        enemyWeapon.transform.localRotation = Quaternion.identity;
        weapon = enemyWeapon.GetComponent<IWeapon>();
    }

    public void TryShoot()
    {
        if(!IsAlive || weapon == null) return;
        // if(weapon.TryFire())
        // OnShotFired?.Invoke();
    }

    private Vector3 GetTargetPosition()
    {
        return new Vector3(0,0,0);
    }
    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————





    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        if (boat != null) boat.OnPirateDied(this);
        EvaluateState(BoatState.Dead);  // SET BOAT AS DEAD
        ChangeState(PirateState.Dead); // SET PIRATE DEAD
    }
}
