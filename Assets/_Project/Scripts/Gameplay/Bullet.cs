using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 movementDirection;
    private float moveSpeed;
    private float damageValue;
    private Rigidbody rb;
    private Transform target;
    private Collider targetCollider;
    // private Health cachedTargetHealth;
    private bool didHit;

    [SerializeField] private float maxTurnRate = 25f; 
    [SerializeField] private float lifeTime = 2.5f;

    
    [SerializeField] private float trailLength = 12f;
    [SerializeField] private GameObject bloodSplash;
    private TrailRenderer trail;
    

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Init(Vector3 targetPosition, float speed, float damage, Transform currentTarget)
    {
        moveSpeed = speed;
        movementDirection = (targetPosition - transform.position).normalized;
        Quaternion createdRotaion = Quaternion.LookRotation(movementDirection);
        transform.rotation = createdRotaion;
        damageValue = damage;
        Destroy(gameObject, lifeTime);
    }


    private Vector3 GetTargetAimPoint()
    {
        if (targetCollider != null && targetCollider.enabled)
            return targetCollider.bounds.center;

        return target.position + Vector3.up * 1.0f;
    }

    void FixedUpdate()
    {
        if (didHit || rb ==null) return;
        // rb.MovePosition(rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime);
        rb.linearVelocity = movementDirection * moveSpeed ;

        // if (target != null && target.gameObject.activeInHierarchy)
        // {
        //     Vector3 aimPoint = GetTargetAimPoint();
        //     Vector3 toTarget = aimPoint - rb.position;
        //     float distThisFrame = moveSpeed * Time.fixedDeltaTime;


        //     if (toTarget.sqrMagnitude <= distThisFrame * distThisFrame)
        //     {
        //         rb.MovePosition(aimPoint);
        //         ApplyHit(cachedTargetHealth);
        //         return;
        //     }

        //     Vector3 desiredDir = toTarget.normalized;
        //     movementDirection = Vector3.RotateTowards(
        //         movementDirection,
        //         desiredDir,
        //         maxTurnRate * Time.fixedDeltaTime,
        //         0f
        //     ).normalized;

        //     if (movementDirection != Vector3.zero)
        //         rb.MoveRotation(Quaternion.LookRotation(movementDirection));
        // }
        // Debug.Log("BULLET MOVING");

        // rb.MovePosition(rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime);
    }


    void OnTriggerEnter(Collider other)
    {
        if (didHit) return;

        Health targetHealth = other.GetComponentInParent<Health>();
        if (targetHealth != null)
        {
            ApplyHit(targetHealth);
        }
        didHit = true;
        Destroy(gameObject);
    }

    private void ApplyHit(Health targetHealth)
    {
        if (didHit) return;

        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damageValue);
            GameObject _bloodSplash = Instantiate(bloodSplash);
            _bloodSplash.transform.position = transform.position;
            _bloodSplash.transform.SetParent(targetHealth.transform);
            Debug.Log($"BLOOD SPASH COPY: {_bloodSplash.gameObject.name}");            
        }
    }
}