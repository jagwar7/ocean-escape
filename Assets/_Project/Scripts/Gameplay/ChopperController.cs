using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody))]
public sealed class EnemyHelicopter : MonoBehaviour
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

    [Header("Visuals and Audio")]
    [SerializeField] private GameObject explosionVFX;
    [SerializeField] private AudioClip explosionSFX;

    [Header("Combat Configuration")]
    [SerializeField] private Transform muzzleLeft;
    [SerializeField] private Transform muzzleRight;
    [SerializeField] private WeaponConfig chopperWeaponConfig;
    [SerializeField] private IWeapon leftBarrelWeapon;
    [SerializeField] private IWeapon rightBarrelWeapon;

    


    public event Action OnExplosionTime;
    
    private Health health;
    private Rigidbody rb;
    private Transform playerBoat;
    public int Id{get; private set;} = -1;
    public HeliState CurrentState{get; private set;} = HeliState.Chase;


    void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        leftBarrelWeapon = leftBarrel.GetComponent<IWeapon>();
        rightBarrelWeapon = rightBarrel.GetComponent<IWeapon>();
        leftBarrelWeapon.AssignOwner(WeaponOwner.Enemy);
        rightBarrelWeapon.AssignOwner(WeaponOwner.Enemy);
    }

    void Start()
    {
        if(PlayerBoatMotor.Current != null)
        {
            playerBoat = PlayerBoatMotor.Current.transform;
        }
    }

    public void Init(int id)
    {
        Id = id;
    }

    void OnEnable()
    {
        if(health != null) health.OnDied += HandleDeath;
    }
    void OnDisable()
    {
        if(health != null) health.OnDied -= HandleDeath;
    }



    void Update()
    {
        if(CurrentState != HeliState.Dead)
        {
            SpinMotor();
        }

        switch (CurrentState)
        {
            case HeliState.Chase:
                UpdateChase();
                break;
            case HeliState.Attack:
                UpdateAttack();
                break;
            case HeliState.Dead:
                break;
            
        }
    }

    void UpdateChase(){
        MoveCloserToPlayer();
        if (HaveReached())
        {
            SetState(HeliState.Attack);
        }
    }

    void UpdateAttack()
    {
        SpinBarrel();
        MoveCloserToPlayer();
    }




    // =======================================================================================
    // HANDLE MOVEMENT
    private void MoveCloserToPlayer()
    {
        if(playerBoat == null)
        {
            if(PlayerBoatMotor.Current == null || PlayerController.Instance.IsAlive == false) return;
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
        if(playerBoat == null) return false;
        float targetZ = playerBoat.transform.position.z - distanceOffset;
        float distanceZ = targetZ - transform.position.z;
        if(distanceZ <= 0)
            return true;
        return false;
    }
    // =======================================================================================








    // =======================================================================================
    // MOTOR AND BARREL SPIN
    void SpinMotor()
    {
        if(bladeMotor != null)
        {
            bladeMotor.Rotate(transform.up * motorSpeed * Time.deltaTime, Space.World);
        }
    }
    void SpinBarrel()
    {
        if(leftBarrel != null)
            leftBarrel.Rotate(transform.forward * barrelMotorSpeed * Time.deltaTime, Space.World);

        if(rightBarrel != null)
            rightBarrel.Rotate(transform.forward * barrelMotorSpeed * Time.deltaTime, Space.World);

        TryShoot();
    }
    // =======================================================================================






    // =======================================================================================
    // HANDLE SHOOTING
    private void TryShoot()
    {
        if(leftBarrelWeapon != null)
        {
            if (leftBarrelWeapon.TryFire(GetTargetPosition()))
            {
                Debug.Log($"<color=red> LEFT SIDE BULLET SPAWNNED </color>");
            }
        }
        if(rightBarrelWeapon != null)
        {
            if (rightBarrelWeapon.TryFire(GetTargetPosition()))
            {
                Debug.Log($"<color=red> RIGHT SIDE BULLET SPAWNNED </color>");
            }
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
    // =======================================================================================





    // =======================================================================================
    // DEATH STATE HANDLE
    public void HandleDeath()
    {
        EnterDead();
    }
    void EnterDead()
    {
        if (CurrentState == HeliState.Dead) return;
        SetState(HeliState.Dead);
        EventBus.Broadcast(new OnEnemyBoatDestroyed(Id));
        StartCoroutine(DelayExplosionAndDestroy());
    }
    // =======================================================================================








    // =======================================================================================
    // DEATH VISUALS AND SFX
    private IEnumerator DelayExplosionAndDestroy()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.WakeUp();
        yield return new WaitForSeconds(0.7f);
        OnExplosionTime?.Invoke();
        HandleDeathEffect();
        Destroy(gameObject, 5f);
    }

    private void HandleDeathEffect()
    {
        if (explosionVFX != null)
        {
            Instantiate(explosionVFX, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        }
        if (explosionSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(explosionSFX);
        }
    }
    // =======================================================================================




    private void SetState(HeliState next)
    {
        if (CurrentState == HeliState.Dead) return;
        if (CurrentState == next) return;
        CurrentState = next;
    }



}


public enum HeliState
{
    Chase,
    Attack,
    Dead
}