using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour, IResettable
{
    public static PlayerController Instance { get; private set; }

    [Header("Body & Mount References")]
    [SerializeField] public Transform PlayerBody;
    [SerializeField] private Transform playerSeat;
    [SerializeField] private GameObject playerModelPrefab;


    // ----------------------------------------------------------------
    // COMPONENTS REALTED TO PLAYER FUNCTIONALITY
    private Health health;
    private RagdollController ragdollController;
    private Animator animator;
    private IWeapon weapon;
    // ----------------------------------------------------------------




    private StateMachine stateMachine;
    private Dictionary<PlayerState, IState> states;
    public event Action<PlayerState> OnStateChanged;
    public PlayerState CurrentState = PlayerState.IdleCover;
    public bool IsTouching;

    public event Action OnShotFired;
    public event Action OnReloadStarted;
    public event Action<Transform> OnPlayerReset;
    public Vector3 CurrentAimPosition { get; private set; }
    public Transform CurrentTarget { get; private set; }
    public float ShootPositionX;
    public float DefaultPositionX = 0f;

    public bool IsAlive => health != null && !health.IsDead;

    public int ResetPriority => 10;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        weapon = GetComponentInChildren<IWeapon>(true);
        health = GetComponent<Health>();
        ragdollController = GetComponent<RagdollController>();
        animator = GetComponentInChildren<Animator>(true);
        DefaultPositionX = transform.position.x;


        weapon.AssignOwner(WeaponOwner.Player);


        states = new Dictionary<PlayerState, IState>
        {
            { PlayerState.IdleCover, new PlayerIdleState(this) },
            { PlayerState.Shooting,  new PlayerShootingState(this) },
            { PlayerState.Died,      new PlayerDeadState(this) },
        };

        stateMachine = new StateMachine();
        stateMachine.ChangeState(states[PlayerState.IdleCover]);

        if (ResetManager.Instance != null)
        {
            ResetManager.Instance.Register(this);
        }
    }

    private void OnEnable()
    {
        if (health != null) health.OnDied += HandleDeath;
        if (weapon != null) weapon.OnReloadStarted += OnWeaponReload;
    }

    private void OnDisable()
    {
        if (health != null) health.OnDied -= HandleDeath;
        if (weapon != null) weapon.OnReloadStarted -= OnWeaponReload;

    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (ResetManager.Instance != null)
        {
            ResetManager.Instance.Unregister(this);
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            return;

        if (!IsAlive || CurrentState == PlayerState.Died)
            return;
        IsTouching = InputManager.Instance != null && InputManager.Instance.IsTouching;

        if (InputManager.Instance != null && InputManager.Instance.IsTouching)
        {
            ChangeState(PlayerState.Shooting);
            MoveToPosition(ShootPositionX);
        }
        else
        {
            ChangeState(PlayerState.IdleCover);
            MoveToPosition(DefaultPositionX);
        }
        stateMachine.Update(Time.deltaTime);

    }



    // ----------------------------------------------------------------
    // --- CONTROL PLAYER STATE ------
    private void ChangeState(PlayerState nextState)
    {
        if (nextState == CurrentState) return;
        CurrentState = nextState;
        stateMachine.ChangeState(states[nextState]);
        OnStateChanged?.Invoke(CurrentState);
    }
    // ----------------------------------------------------------------





    // --------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// ---- HANDLE PLAYER SHOOTING LOGIC -----
    /// </summary>
    /// <returns></returns>
    private Vector3 GetAimPosition()
    {

        if(AimCrosshair.Instance != null)
        {
            return AimCrosshair.Instance.GetHitPoint();
        }
        return Vector3.zero;
    }

    public void TryShoot()
    {
        if (weapon == null || !IsAlive) return;
        if (weapon.TryFire(GetAimPosition()))
        {
            OnShotFired?.Invoke();
            EventBus.Broadcast(new OnBulletFired());
            VibrationHelper.Vibrate();
        }
    }

    public void OnWeaponReload()
    {
        OnReloadStarted?.Invoke();
        EventBus.Broadcast(new OnWeaponReload());
        
    }
    // --------------------------------------------------------------------------------------------------------------------------------







    // --------------------------------------------------------------------------------------------------------------------------------
    // THIS FUNTION WILL MOVE PLAYER POSITION TO SLIGHT RIGHT WHILE SHOOTIG
    public void MoveToPosition(float targetX)
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, targetX, 10f * Time.deltaTime);
        transform.position = pos;
    }
    // --------------------------------------------------------------------------------------------------------------------------------

    private void HandleDeath()
    {
        ChangeState(PlayerState.Died);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.FailLevel();
        }
    }

    public void ResetState()
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        if (PlayerBody != null && !PlayerBody.gameObject.activeSelf)
        {
            PlayerBody.gameObject.SetActive(true);
        }

        //  PASS PLAYER CONTROLLER TO PLAYERBOATMOTOR FOR RE-ATTACH
        if (PlayerBoatMotor.Current != null)
        {
            PlayerBoatMotor.Current.Init(gameObject);
        }

        // DISABLE PLAYER RAGDOLL CONTROLLER AND REVIVE PLAYER BODY
        if (ragdollController != null)
        {
            ragdollController.ReviveRagdoll();
        }

        // RESET PLAYER BODY TO PLAYER SEAT
        // if (PlayerBody != null && playerSeat != null)
        // {
        //     PlayerBody.SetParent(playerSeat, false);
        //     PlayerBody.localPosition = Vector3.zero;
        //     PlayerBody.localRotation = Quaternion.identity;
        // }

        // RESET ANIMATOR TO INITIAL STATE
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }

        // RESET PLAYER HEALTH AND TARGET
        CurrentTarget = null;
        if (health != null)
        {
            health.ResetHealth();
        }

        OnPlayerReset?.Invoke(PlayerBody);
        ChangeState(PlayerState.IdleCover);
    }
}