using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public sealed class EnemyBoat : EnemyVehicle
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

    [SerializeField] private GameObject FireVFX;

    // SEAT POSITIONS
    [Tooltip("Seat anchors under Boat_Visuals, in the same order as the config's crew list.")]
    public Transform[] seats;
    private Transform _player;
    private float _swaySeed;

    [Header("CREWS CONFIGURATIONS")]
    // LIST OF ENEMIES
    private readonly List<EnemyPirate> crews = new List<EnemyPirate>();
    private int aliveCrews;

    private bool _boatJumpModeActive;

    protected override void Awake()
    {
        base.Awake();
        BuildCrew();
        _boatJumpModeActive = false;
        aliveCrews = crews.Count;
    }

    private void Start()
    {
        if (PlayerBoatMotor.Current != null)
            _player = PlayerBoatMotor.Current.transform;
        _swaySeed = UnityEngine.Random.Range(0f, 100f);
    }

    public override void AssignSlot(float laneOffset, float slotDistance)
    {
        this.laneOffset = laneOffset;
        this.slotDistance = slotDistance;
    }



    // ————————————————————————————————————————————————————————————————————————
    // EVENT SUBSCRIPTION CONTROL
    protected override void OnEnable()
    {
        base.OnEnable();
        if (health != null)
            health.OnHealthChanged += HandleHealthChange;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (health != null)
            health.OnHealthChanged -= HandleHealthChange;
    }
    // ————————————————————————————————————————————————————————————————————————






    // ————————————————————————————————————————————————————————————————————————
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

            // INSTANTIATE ENEMY AND ATTACH TO SEAT———————————
            GameObject pirateObj = Instantiate(crew.piratePrefab);
            bool IsRightSide = seats[i].localPosition.x > 0f;
            pirateObj.transform.SetParent(seats[i], false);
            pirateObj.transform.localPosition = Vector3.zero;
            pirateObj.transform.localRotation = Quaternion.identity;
            //——————————————————————————————

            EnemyPirate pirate = pirateObj.GetComponent<EnemyPirate>();
            if (pirate == null)
            {
                continue;
            }

            pirate.Init(this, crew.role, IsRightSide ? HandState.Right : HandState.Left, boatType, crew.pirateConfig);
            crews.Add(pirate);
        }
    }
    // ————————————————————————————————————————————————————————————————————————







    public void OnPirateDied()
    {
        if (CurrentState == EnemyVehicleState.Dead) return;

        aliveCrews--;
        Debug.Log($"<color=yellow> ENEMY LEFT: {aliveCrews} </color>");

        if (aliveCrews <= 0) EnterDead();
    }






    // ————————————————————————————————————————————————
    // ----- SWITCH STATE ———
    protected override void SetState(EnemyVehicleState next)
    {
        EnemyVehicleState previous = CurrentState;
        base.SetState(next);
        if (CurrentState == previous) return;

        for (int i = 0; i < crews.Count; i++)
            crews[i].OnBoatStateChanged(next);
    }
    // ————————————————————————————————————————————————






    // ————————————————————————————————————————————————
    // ======== HANDLE DEATH ========
    protected override void EnterDead()
    {
        _boatJumpModeActive = true;
        Destroy(FireVFX, 1f);
        GetComponent<BoatSplash>().enabled = false;
        base.EnterDead();
    }

    protected override void ApplyDeathPhysics()
    {
        rb.isKinematic = false;
        // rb.AddForce(Vector3.up * 6f, ForceMode.Impulse);
        // rb.AddTorque(transform.right * 5f, ForceMode.Impulse);
    }


    // ===== HANDLE FIRE EFFECT ON HEALTH CHANGE ======
    private void HandleHealthChange(float currentHealth, float maxHealth)
    {
        if (FireVFX == null) return;

        float healthPercentage = currentHealth / maxHealth * 100f;
        if (healthPercentage <= 35)
        {
            FireVFX.transform.localScale = new Vector3(3, 3, 3);
        }
        else if (healthPercentage <= 55)
        {
            FireVFX.transform.localScale = new Vector3(2, 2, 2);
        }
        else if (healthPercentage <= 80)
        {
            FireVFX.SetActive(true);
        }
    }
    // ————————————————————————————————————————————————






    // ————————————————————————————————————————————————
    // ----- CONTROL STATE UPDATE ——
    protected override void Update()
    {
        if (_boatJumpModeActive)
        {
            transform.position += transform.up * 8f * Time.deltaTime;
        }
        base.Update();
    }
    // ————————————————————————————————————————————————




    protected override void UpdateChase()
    {
        ChasePlayer();

        if (IsSettledInSlot())
            SetState(EnemyVehicleState.Attack);
    }

    protected override void UpdateAttack()
    {
        ChasePlayer();
    }




    private bool IsSettledInSlot()
    {
        if (_player == null) return false;

        float dz = (_player.position.z - slotDistance) - transform.position.z;
        return Mathf.Abs(dz) <= settleDistance;
    }





    //————————————————————————————————————————————————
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
    // ————————————————————————————————————————————————
}