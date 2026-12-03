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
    public BoatType boatType;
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
    private Transform currentTarget;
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
    public void Init(EnemyBoat owner, PirateRole role, HandState handState, BoatType boatType, PirateConfig pirateConfig)
    {
        boat = owner;
        Role = role;
        this.boatType = boatType;
        this.handState = handState;
        this.pirateConfig = pirateConfig;
        SpawnWeapon();
    }
    // ————————————————————————————————————————————————————————————————————————


    public void OnBoatStateChanged(EnemyVehicleState next)
    {
        EvaluateState(next);
    }



    public bool IsBoatAttacking()
    {
        return boat != null && boat.CurrentState == EnemyVehicleState.Attack;
    }





    // ————————————————————————————————————————————————————————————————————————
    // —————— STATE MANAGEMENT ——————
    /// <summary>
    /// THIS FUNCTION WILL SET ENEMY-PIRATE STATE BASED ON BOAT STATE
    /// THEN, BASED ON ENEMY PIRATE STATE THE ENEMY WILL TAKE DECISIONS
    /// SUCH AS : ATTACK, DEAD, OR IDLE
    /// </summary>
    /// <param name="boatState"></param>
    private void EvaluateState(EnemyVehicleState boatState)
    {
        PirateState next;
        if(!IsAlive) next = PirateState.Dead;
        else if(boatState == EnemyVehicleState.Attack) next = PirateState.Shooting;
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
        weapon.AssignOwner(WeaponOwner.Enemy);
    }

    public void TryShoot()
    {
        if(!IsAlive || weapon == null || PlayerController.Instance == null || !PlayerController.Instance.IsAlive) return;
        if(weapon.TryFire(GetTargetPosition()))
        {
            OnShotFired?.Invoke();
        }
    }

    private Vector3 GetTargetPosition()
    {
        if(PlayerController.Instance == null)return Vector3.zero;
        currentTarget = PlayerController.Instance.transform;
        Vector3 aimPosition = currentTarget.position;
        if(PlayerController.Instance.CurrentState == PlayerState.Shooting)
        {
            // PROPAR AIM
            aimPosition.y += UnityEngine.Random.Range(0, 2);
            // aimPosition.x +=
        }
        else
        {
            // FALSE AIM
            aimPosition.y += UnityEngine.Random.Range(-1, 3);
            aimPosition.x += UnityEngine.Random.Range(-1, 2);
        }

        return aimPosition;
    }
    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————





    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        if (boat != null) boat.OnPirateDied();
        EvaluateState(EnemyVehicleState.Dead);  // SET BOAT AS DEAD
        ChangeState(PirateState.Dead); // SET PIRATE DEAD
        if(AudioManager.Instance != null && pirateConfig._deathSFX != null)
        {
            // AudioManager.Instance.PlaySFX(pirateConfig._deathSFX, 0.3f);
        }

        Destroy(gameObject, 4f);
    }
}
