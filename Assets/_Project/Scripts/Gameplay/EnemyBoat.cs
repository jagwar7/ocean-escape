using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody))]
public sealed class EnemyBoat : MonoBehaviour
{
    [Header("Chase (set per boat by WaveManager at spawn)")]
    [Tooltip("How far behind the player this boat settles, metres.")]
    public float slotDistance = 16f;
    [Tooltip("Sideways lane of this boat relative to the player, metres (negative = left).")]
    public float laneOffset = 0f;
    [Tooltip("How close to the slot (metres) counts as settled - the boat then switches to Attack.")]
    public float settleDistance = 0.75f;

    [Header("Feel")]
    [Tooltip("Extra speed on top of the player's while catching up.")]
    public float catchUpBonus = 7f;
    [Tooltip("Gentle side-to-side sway while chasing.")]
    public float swayAmount = 0.6f;
    public float swaySpeed = 0.7f;

    [Header("Crew (built from BoatConfig at spawn)")]
    [Tooltip("Which pirates ride this boat, and their roles.")]
    public BoatType boatType = BoatType.Boat;
    public BoatConfig boatConfig;
    private Health health;
    private Rigidbody rb;

    [SerializeField] private GameObject FireVFX;
    [SerializeField] private GameObject ExplosionVFX;
    [SerializeField] private AudioClip ExplosionSFX;


    // SEAT POSITIONS
    [Tooltip("Seat anchors under Boat_Visuals, in the same order as the config's crew list.")]
    public Transform[] seats;
    private Transform _player;
    private float _swaySeed;
    public int Id { get; set; } = -1;
    
    // INTITIAL STATE OF BOAT
    public BoatState CurrentState  = BoatState.Chase;

    [Header("CREWS CONFIGURATOINS")]
    // LIST OF ENEMIES
    private readonly List<EnemyPirate> crews = new List<EnemyPirate>();
    private int aliveCrews;

    public event Action OnExplosionTime;
    private bool _boatJumpModeActive;

    private void Awake()
    {
        BuildCrew();
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        _boatJumpModeActive = false;
        aliveCrews = crews.Count;
    }

    private void Start()
    {
        if (PlayerBoatMotor.Current != null)
            _player = PlayerBoatMotor.Current.transform;
        _swaySeed = UnityEngine.Random.Range(0f, 100f);
    }

    public void Init(int id)
    {
        Id = id;
    }


    // ------------------------------------------------------------------------------------------------------------------------------------------------
    // EVENT SUBSCRIPTION CONTROL
    private void OnEnable()
    {
        if(health != null) {
            health.OnDied += HandleDeath;
            health.OnHealthChanged += HandleHealthChange;
        }
    }

    private void OnDisable()
    {
        if(health != null) {
            health.OnDied -= HandleDeath;
            health.OnHealthChanged -= HandleHealthChange;
        }
    }
    // ------------------------------------------------------------------------------------------------------------------------------------------------





    // ------------------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// This function will spawn pirate enemies based on boat configuration.
    /// </summary>
    private void BuildCrew()
    {
        if (boatConfig == null) return;
        if (seats == null || seats.Length == 0)
        {
            Debug.LogWarning(name + ": BoatConfig assigned but no seats set.", this);
            return;
        }

        // GET THE MINIMUM ENEMY BASED ON SEAT
        int count = Mathf.Min(boatConfig.crews.Count, seats.Length);

        if (boatConfig.crews.Count != seats.Length)
            Debug.LogWarning(name + ": crew (" + boatConfig.crews.Count + ") and seats (" + seats.Length + ") do not match - spawning " + count + ".", this);

        for (int i = 0; i < count; i++)
        {
            BoatConfig.Crew crew = boatConfig.crews[i];
            if (crew.piratePrefab == null) continue;


            // INSTANTIATE ENEMY AND ATTACH TO SEAT-----------------------
            GameObject pirateObj = Instantiate(crew.piratePrefab);
            bool IsRightSide = seats[i].localPosition.x > 0f;
            pirateObj.transform.SetParent(seats[i], false);
            pirateObj.transform.localPosition = Vector3.zero;
            pirateObj.transform.localRotation = Quaternion.identity;
            //------------------------------------------------------------

            EnemyPirate pirate = pirateObj.GetComponent<EnemyPirate>();
            if (pirate == null)
            {
                continue;
            }

            pirate.Init(this, crew.role, IsRightSide? HandState.Right : HandState.Left, boatType);
            crews.Add(pirate);
        }
    }
    // ------------------------------------------------------------------------------------------------------------------------------------------------







    public void OnPirateDied()
    {
        if (CurrentState == BoatState.Dead) return;

        aliveCrews--;
        // int alive = 0;
        // for (int i = 0; i < crews.Count; i++)
        //     if (crews[i].IsAlive) alive++;
        Debug.Log($"<color=yellow> ENEMY LEFT: {aliveCrews} </color>");

        if (aliveCrews <= 0) EnterDead();
    }





    // ------------------------------------------------------------------------------------------------
    // ----- SWITCH STATE ------
    private void SetBoatState(BoatState next)
    {
        if (CurrentState == BoatState.Dead) return; // CANT SWITCH FROM DEAD STATE
        if (CurrentState == next) return;           // IGNORE SAME STATE

        CurrentState = next;

        for (int i = 0; i < crews.Count; i++)
            crews[i].OnBoatStateChanged(next);
    }
    // ------------------------------------------------------------------------------------------------






    // ------------------------------------------------------------------------------------------------
    // ======== HANDLE DEATH ========
    public void HandleDeath()
    {
        _boatJumpModeActive = true;

        EnterDead();
    }
    private void EnterDead()
    {
        if (CurrentState == BoatState.Dead) return;
        AddExplosionForce();
        StartCoroutine(DelayExplosionAndDestroy());
        SetBoatState(BoatState.Dead);
        EventBus.Broadcast(new OnEnemyBoatDestroyed(Id));

        // DelayExplosionAndDestroy();
    }

    // ===== HANDLE FIRE EFFECT ON HEALTH CHANGE ======
    private void HandleHealthChange(float currentHealth, float maxHealth)
    {
        if(FireVFX == null) return;

        float healthPercentage = currentHealth / maxHealth * 100f;
        if(healthPercentage <= 35)
        {
            FireVFX.transform.localScale = new Vector3(3, 3, 3);
        }else if(healthPercentage <= 55)
        {
            FireVFX.transform.localScale = new Vector3(2, 2, 2);
        }else if(healthPercentage <= 80)
        {
            FireVFX.SetActive(true);
        }
    }

    
    // ===== HANDLE DEATH VISALS & AUDIO =====
    private void AddExplosionForce()
    {
        rb.isKinematic = false;
        // rb.AddForce(Vector3.up * 6f, ForceMode.Impulse);
        // rb.AddTorque(transform.right * 5f, ForceMode.Impulse);  
    }
    private void HandleDeathEffect()
    {
        if(ExplosionVFX != null)
        {
            GameObject blastEffect = Instantiate(ExplosionVFX, transform);
            blastEffect.transform.position = new Vector3(transform.position.x, 
                                                        transform.position.y + 1.5f, 
                                                        transform.position.z);
        }
        if(ExplosionSFX != null)
        {
            if(AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(ExplosionSFX);
            }
        }
    }

    private IEnumerator DelayExplosionAndDestroy()
    {
        yield return new WaitForSeconds(.35f);
        OnExplosionTime?.Invoke();
        HandleDeathEffect();
        Destroy(gameObject, 5f);
    }
    // ------------------------------------------------------------------------------------------------







    // ------------------------------------------------------------------------------------------------
    // ----- CONTROL STATE UPDATE -----
    private void Update()
    {
        switch (CurrentState)
        {
            case BoatState.Chase:
                UpdateChase();
                break;

            case BoatState.Attack:
                UpdateAttack();
                break;

            case BoatState.Dead:
                break;
        }

        if (_boatJumpModeActive)
        {
            transform.position += transform.up * 10f * Time.deltaTime;
        }
    }
    // ------------------------------------------------------------------------------------------------





    private void UpdateChase()
    {
        ChasePlayer();

        if (IsSettledInSlot())
            SetBoatState(BoatState.Attack);
    }

    private void UpdateAttack()
    {
        ChasePlayer(); 
    }

    private bool IsSettledInSlot()
    {
        if (_player == null) return false;

        float dz = (_player.position.z - slotDistance) - transform.position.z;
        return Mathf.Abs(dz) <= settleDistance;
    }








    //------------------------------------------------------------------------------------------------
    // DURING CHASE STATE
    private void ChasePlayer()
    {
        if (_player == null)
        {
            if (PlayerBoatMotor.Current == null || PlayerController.Instance.IsAlive == false) return;
            _player = PlayerBoatMotor.Current.transform;
        }

        float playerSpeed = PlayerBoatMotor.Current.CurrentSpeed;
        Vector3 myPos = transform.position;


        float sway = Mathf.Sin(Time.time * swaySpeed + _swaySeed) * swayAmount; // LEFT RIGHT SWING
        float targetX = _player.position.x + laneOffset + sway;
        float targetZ = _player.position.z - slotDistance;

        float dz = targetZ - myPos.z;                                           // DISTANCE - Z
        float speed = playerSpeed + Mathf.Clamp(dz * 1.2f, -3f, catchUpBonus);  
        speed = Mathf.Max(0f, speed);


        float newX = Mathf.Lerp(myPos.x, targetX, 1.5f * Time.deltaTime);

        transform.position = new Vector3(newX, 0f, myPos.z + speed * Time.deltaTime);
        transform.rotation = Quaternion.identity;
    }
    // ------------------------------------------------------------------------------------------------
}
