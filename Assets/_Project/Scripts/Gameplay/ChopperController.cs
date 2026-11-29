using UnityEngine;

public sealed class ChopperController : EnemyVehicle
{
    [Header("Chopper Properties")]
    [SerializeField] private Transform bladeMotor;
    [SerializeField] private Transform leftBarrel;
    [SerializeField] private Transform rightBarrel;
    [SerializeField] private Transform currentTarget;

    [SerializeField] private float motorSpeed;
    [SerializeField] private float barrelMotorSpeed;
    [SerializeField] private float heightOffset;
    [SerializeField] private float distanceOffset;
    [SerializeField] private float catchUpBonus;
    [SerializeField] private float swaySpeed;
    [SerializeField] private float swayDistance;

    [Header("Combat Configuration")]
    [SerializeField] private IWeapon leftBarrelWeapon;
    [SerializeField] private IWeapon rightBarrelWeapon;

    private Transform playerBoat;

    protected override void Awake()
    {
        base.Awake();

        leftBarrelWeapon = leftBarrel != null ? leftBarrel.GetComponent<IWeapon>() : null;
        rightBarrelWeapon = rightBarrel != null ? rightBarrel.GetComponent<IWeapon>() : null;
        if (leftBarrelWeapon != null) leftBarrelWeapon.AssignOwner(WeaponOwner.Enemy);
        if (rightBarrelWeapon != null) rightBarrelWeapon.AssignOwner(WeaponOwner.Enemy);
    }

    private void Start()
    {
        if (PlayerBoatMotor.Current != null)
        {
            playerBoat = PlayerBoatMotor.Current.transform;
        }
    }

    protected override void Update()
    {
        if (CurrentState != EnemyVehicleState.Dead)
        {
            SpinMotor();
        }
        base.Update();
    }

    protected override void UpdateChase()
    {
        MoveCloserToPlayer();
        if (HaveReached())
        {
            SetState(EnemyVehicleState.Attack);
        }
    }

    protected override void UpdateAttack()
    {
        SpinBarrel();
        MoveCloserToPlayer();
    }


    public override void AssignSlot(float laneOffset, float slotDistance)
    {
        // this.laneOffset = laneOffset;
        // this.slotDistance = slotDistance;
    }




    // =======================================================================================
    // HANDLE MOVEMENT
    private void MoveCloserToPlayer()
    {
        if (playerBoat == null)
        {
            if (PlayerBoatMotor.Current == null || PlayerController.Instance.IsAlive == false) return;
            playerBoat = PlayerBoatMotor.Current.transform;
        }

        // PLAYER BOAT SPEED
        float playerBoatSpeed = PlayerBoatMotor.Current.CurrentSpeed;
        Vector3 chopperPosition = transform.position;

        // TARGET DISTANCE TO MAINTAIN
        float targetZ = playerBoat.transform.position.z - distanceOffset;
        float distanceZ = targetZ - chopperPosition.z;

        // TARGET SPEED TO CATCH
        float speed = playerBoatSpeed + Mathf.Clamp(distanceZ * 1.2f, -3f, catchUpBonus);
        speed = Mathf.Max(0, speed);

        float wave = Mathf.Sin(Time.time * swaySpeed);
        float newX = wave * swayDistance;

        float newY = Mathf.Lerp(chopperPosition.y, heightOffset, 1.5f * Time.deltaTime);

        float newZ = chopperPosition.z + speed * Time.deltaTime;
        transform.position = new Vector3(newX, newY, newZ);
        transform.LookAt(playerBoat.transform);
    }

    private bool HaveReached()
    {
        if (playerBoat == null) return false;
        float targetZ = playerBoat.transform.position.z - distanceOffset;
        float distanceZ = targetZ - transform.position.z;
        if (distanceZ <= 0)
            return true;
        return false;
    }
    // =======================================================================================







    // =======================================================================================
    // MOTOR AND BARREL SPIN
    void SpinMotor()
    {
        if (bladeMotor != null)
        {
            bladeMotor.Rotate(transform.up * motorSpeed * Time.deltaTime, Space.World);
        }
    }

    void SpinBarrel()
    {
        if (leftBarrel != null)
            leftBarrel.Rotate(transform.forward * barrelMotorSpeed * Time.deltaTime, Space.World);

        if (rightBarrel != null)
            rightBarrel.Rotate(transform.forward * barrelMotorSpeed * Time.deltaTime, Space.World);

        TryShoot();
    }
    // =======================================================================================







    // =======================================================================================
    // HANDLE SHOOTING
    private void TryShoot()
    {
        if (leftBarrelWeapon != null)
        {
            if (leftBarrelWeapon.TryFire(GetTargetPosition()))
            {
                Debug.Log($"<color=red> LEFT SIDE BULLET SPAWNNED </color>");
            }
        }
        if (rightBarrelWeapon != null)
        {
            if (rightBarrelWeapon.TryFire(GetTargetPosition()))
            {
                Debug.Log($"<color=red> RIGHT SIDE BULLET SPAWNNED </color>");
            }
        }
    }

    private Vector3 GetTargetPosition()
    {
        if (PlayerController.Instance == null) return Vector3.zero;
        currentTarget = PlayerController.Instance.transform;
        Vector3 aimPosition = currentTarget.position;
        if (PlayerController.Instance.CurrentState == PlayerState.Shooting)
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
    // =======================================================================================







    // =======================================================================================
    // DEATH PHYSICS — the chopper falls out of the sky
    protected override void ApplyDeathPhysics()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.WakeUp();
    }
    // =======================================================================================
}