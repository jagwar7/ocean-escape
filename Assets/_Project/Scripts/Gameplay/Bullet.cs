using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 movementDirection;
    private float moveSpeed;
    private float damageValue;
    private Rigidbody rb;
    private Transform target;
    private Collider targetCollider;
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

        // --------- BULLET RAY CAST HIT -----------
        // BULLET WILL HIT RAY ON FORWARD DIRECTIN
        // TO DETECT ENEMY, TO PRENVENT MOVEMENT
        // TUNNELLING BY RB MOVEMENT

        // RAY LENGTH  = (500 * 0.02) 10m + 1m BUFFER = 11m 
        float distance = moveSpeed * Time.fixedDeltaTime + 1f;
        if(Physics.Raycast(transform.position, movementDirection, out RaycastHit hitInfo, distance))
        {
            Health targetHealth = hitInfo.collider.GetComponent<Health>();
            if(targetHealth == null)
            {
                targetHealth = hitInfo.collider.GetComponentInParent<Health>();
            }
            
            if(targetHealth != null)
                ApplyHit(targetHealth);
            
            didHit = true;
            Destroy(gameObject);
            return;
        }


        rb.linearVelocity = movementDirection * moveSpeed ;
    }



    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }

    private void ApplyHit(Health targetHealth)
    {
        if (didHit) return;

        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damageValue);
            
            if(bloodSplash == null) return;
            GameObject _bloodSplash = Instantiate(bloodSplash);
            _bloodSplash.transform.position = transform.position;
            _bloodSplash.transform.SetParent(targetHealth.transform);
            Debug.Log($"BLOOD SPASH COPY: {_bloodSplash.gameObject.name}");            
        }
    }
}