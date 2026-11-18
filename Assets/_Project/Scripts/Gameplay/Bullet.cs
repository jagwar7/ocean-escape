using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 movementDirection;
    private float moveSpeed;
    private float damageValue;
    private Rigidbody rb;
    private Transform target;
    private Collider targetCollider;
    private Health cachedTargetHealth;
    private bool didHit;

    [SerializeField] private float maxTurnRate = 25f; 
    [SerializeField] private float lifeTime = 2.5f;

    
    [SerializeField] private float trailLength = 12f;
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


        // moveSpeed = speed;
        // damageValue = damage;
        // if (trail != null && moveSpeed > 0.01f)
        //     trail.time = trailLength / moveSpeed;
        // target = currentTarget;
        // didHit = false;

        // if (target != null)
        // {
        //     targetCollider = target.GetComponent<Collider>();
        //     cachedTargetHealth = target.GetComponentInParent<Health>();
        //     targetPosition = GetTargetAimPoint();
        // }
        // else
        // {
        //     targetCollider = null;
        //     cachedTargetHealth = null;
        // }

        // movementDirection = (targetPosition - transform.position).normalized;
        // if (movementDirection != Vector3.zero)
        //     transform.rotation = Quaternion.LookRotation(movementDirection);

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
        if (didHit) return;
        rb.MovePosition(rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime);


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

    // void Update()
    // {
    //     if (didHit) return;

    //     if (target != null && target.gameObject.activeInHierarchy)
    //     {
    //         Vector3 aimPoint = GetTargetAimPoint();
    //         Vector3 toTarget = aimPoint - transform.position;
    //         float distThisFrame = moveSpeed * Time.deltaTime;

    //         if (toTarget.sqrMagnitude <= distThisFrame * distThisFrame)
    //         {
    //             transform.position = aimPoint;
    //             ApplyHit(cachedTargetHealth);
    //             return;
    //         }

    //         Vector3 desiredDir = toTarget.normalized;
    //         movementDirection = Vector3.RotateTowards(
    //             movementDirection,
    //             desiredDir,
    //             maxTurnRate * Time.deltaTime,
    //             0f
    //         ).normalized;

    //         if (movementDirection != Vector3.zero)
    //             transform.rotation = Quaternion.LookRotation(movementDirection);
    //     }

    //     float step = moveSpeed * Time.deltaTime;
    //     if (Physics.Raycast(transform.position, movementDirection, out RaycastHit hit, step))
    //     {
    //         Health targetHealth = hit.collider.GetComponentInParent<Health>();
    //         if (targetHealth != null)
    //         {
    //             transform.position = hit.point;
    //             ApplyHit(targetHealth);
    //             return;
    //         }
    //     }

    //     transform.position += movementDirection * step;
    // }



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
        }

    }
}