using UnityEngine;
using System.Collections;
using System;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
public abstract class EnemyVehicle : MonoBehaviour
{
    [Header("Death Visauls and Audio")]
    [SerializeField] protected GameObject explosionVFX;
    [SerializeField] protected AudioClip explosionSFX;


    protected Health health;
    protected Rigidbody rb;
    public int Id{get; private set;} = -1;
    public EnemyVehicleState CurrentState{get; private set;} = EnemyVehicleState.Chase;
    public event Action OnExplosionTime;

    protected virtual void Awake()
    {
        health  = GetComponent<Health>();
        rb      = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }



    protected virtual void Update()
    {
        switch (CurrentState)
        {
            case EnemyVehicleState.Chase:
                UpdateChase();
                break;
            case EnemyVehicleState.Attack:
                UpdateAttack();
                break;
            case EnemyVehicleState.Dead:
                break;
        }
    }




    // =======================================================================================
    protected virtual void OnEnable()
    {
        if(health != null)
            health.OnDied += HandleDeath;
    }
    protected virtual void OnDisable()
    {
        if(health != null)
            health.OnDied -= HandleDeath;
    }
    // =======================================================================================






    public void Init(int id)
    {
        Id = id;
    }
    public virtual void AssignSlot(float laneOffset, float slotDistance) { }



    // MUST BE IMPLEMENTED BY CHILD
    protected abstract void UpdateChase();
    protected abstract void UpdateAttack();





    // =======================================================================================
    // HANDLE DEATH
    public void HandleDeath()
    {
        EnterDead();
    }
    protected virtual void EnterDead()
    {
        if (CurrentState == EnemyVehicleState.Dead) return;
        SetState(EnemyVehicleState.Dead);
        ApplyDeathPhysics();
        EventBus.Broadcast(new OnEnemyVehicleDestroyed(Id));
        StartCoroutine(DelayExplosionAndDestroy());
    }

    protected abstract void ApplyDeathPhysics();

    private IEnumerator DelayExplosionAndDestroy()
    {
        yield return new WaitForSeconds(0.35f);
        OnExplosionTime?.Invoke();
        HandleDeathEffect();
        Destroy(gameObject, 5f);
    }
    // =======================================================================================







    // =======================================================================================
    // DEATH VISUALS AND AUDIO
    protected virtual void HandleDeathEffect()
    {
        if(explosionVFX != null)
        {
            GameObject blastEffect = Instantiate(explosionVFX, transform);
            blastEffect.transform.position = new Vector3(transform.position.x, 
                                                        transform.position.y + 1.5f, 
                                                        transform.position.z);
            
            Destroy(blastEffect, 1f);
        }
        if(explosionSFX != null)
        {
            if(AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(explosionSFX);
            }
        }
    }
    // =======================================================================================


    protected virtual void SetState(EnemyVehicleState state)
    {
        if(CurrentState == EnemyVehicleState.Dead)return;
        if(CurrentState == state) return;
        CurrentState = state;
    }

}