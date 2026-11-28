using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody))]
public sealed class EnemyHelicopter : MonoBehaviour
{
    [Header("Position")]
    public float hoverDistance = 18f;
    public float hoverHeight = 8f;
    public float arriveDistance = 1f;

    [Header("Strafe")]
    public float strafeRange = 5f;
    public float strafeSpeed = 0.8f;

    [Header("Feel")]
    public float catchUpBonus = 7f;

    [Header("Rotor")]
    [SerializeField] private Transform rotorBlade;
    [SerializeField] private float rotorSpeed = 720f;

    [Header("Weapon")]
    [SerializeField] private float fireRate = 1f;

    [Header("Death")]
    [SerializeField] private GameObject explosionVFX;
    [SerializeField] private AudioClip explosionSFX;

    private Health health;
    private Rigidbody rb;
    private IWeapon weapon;
    private Transform _player;
    private float _strafePhase;
    private float _fireTimer;
    public int Id { get; set; } = -1;
    public HeliState CurrentState = HeliState.Chase;
    public event Action OnExplosionTime;

    private void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        weapon = GetComponentInChildren<IWeapon>();
    }

    private void Start()
    {
        if (PlayerBoatMotor.Current != null)
            _player = PlayerBoatMotor.Current.transform;
        _strafePhase = UnityEngine.Random.Range(0f, 6.28f);
    }

    public void Init(int id)
    {
        Id = id;
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnDied -= HandleDeath;
    }

    private void Update()
    {
        if (CurrentState != HeliState.Dead)
            SpinRotor();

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

    private void SpinRotor()
    {
        if (rotorBlade != null)
            rotorBlade.Rotate(Vector3.up * rotorSpeed * Time.deltaTime, Space.World);
    }

    private void UpdateChase()
    {
        MoveToCenter();
        if (IsCentered())
            SetState(HeliState.Attack);
    }

    private void UpdateAttack()
    {
        StrafeAndFollow();
        _fireTimer += Time.deltaTime;
        if (_fireTimer >= fireRate)
        {
            _fireTimer = 0f;
            // TryShoot();
        }
    }

    private bool IsCentered()
    {
        if (_player == null) return false;
        Vector3 target = new Vector3(_player.position.x, hoverHeight, _player.position.z - hoverDistance);
        return Vector3.Distance(transform.position, target) <= arriveDistance;
    }

    private void MoveToCenter()
    {
        if (_player == null)
        {
            if (PlayerBoatMotor.Current == null || PlayerController.Instance.IsAlive == false) return;
            _player = PlayerBoatMotor.Current.transform;
        }

        float playerSpeed = PlayerBoatMotor.Current.CurrentSpeed;
        Vector3 myPos = transform.position;

        float targetX = _player.position.x;
        float targetZ = _player.position.z - hoverDistance;

        float dz = targetZ - myPos.z;
        float speed = playerSpeed + Mathf.Clamp(dz * 1.2f, -3f, catchUpBonus);
        speed = Mathf.Max(0f, speed);

        float newX = Mathf.Lerp(myPos.x, targetX, 1.5f * Time.deltaTime);
        float newZ = myPos.z + speed * Time.deltaTime;
        float newY = Mathf.Lerp(myPos.y, hoverHeight, 1.5f * Time.deltaTime);

        transform.position = new Vector3(newX, newY, newZ);
        transform.rotation = Quaternion.identity;
    }

    private void StrafeAndFollow()
    {
        if (_player == null)
        {
            if (PlayerBoatMotor.Current == null || PlayerController.Instance.IsAlive == false) return;
            _player = PlayerBoatMotor.Current.transform;
        }

        float playerSpeed = PlayerBoatMotor.Current.CurrentSpeed;
        Vector3 myPos = transform.position;

        float strafeX = _player.position.x + Mathf.Sin(Time.time * strafeSpeed + _strafePhase) * strafeRange;
        float targetZ = _player.position.z - hoverDistance;

        float dz = targetZ - myPos.z;
        float speed = playerSpeed + Mathf.Clamp(dz * 1.2f, -3f, catchUpBonus);
        speed = Mathf.Max(0f, speed);

        float newX = Mathf.Lerp(myPos.x, strafeX, 2f * Time.deltaTime);
        float newZ = myPos.z + speed * Time.deltaTime;
        float newY = Mathf.Lerp(myPos.y, hoverHeight, 1.5f * Time.deltaTime);

        transform.position = new Vector3(newX, newY, newZ);
        transform.rotation = Quaternion.identity;
    }

    // private void TryShoot()
    // {
    //     if (weapon == null || PlayerController.Instance == null) return;
    //     Vector3 targetPos = PlayerController.Instance.transform.position + Vector3.up * 1.5f;
    //     weapon.TryFire(targetPos, PlayerController.Instance.transform);
    // }

    private void SetState(HeliState next)
    {
        if (CurrentState == HeliState.Dead) return;
        if (CurrentState == next) return;
        CurrentState = next;
    }

    public void HandleDeath()
    {
        EnterDead();
    }

    private void EnterDead()
    {
        if (CurrentState == HeliState.Dead) return;
        SetState(HeliState.Dead);
        EventBus.Broadcast(new OnEnemyBoatDestroyed(Id));
        StartCoroutine(DelayExplosionAndDestroy());
    }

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
}

public enum HeliState
{
    Chase,
    Attack,
    Dead
}
