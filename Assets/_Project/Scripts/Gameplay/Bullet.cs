using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 movementDirection;
    private float moveSpeed;
    private float damageValue;
    private Rigidbody rb;
    private bool didHit;
    private TrailRenderer bulletTrail;
    
    [Header("Bullet Hit Configurations")]
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private GameObject bloodSplash;
    [SerializeField] private AudioClip objectHitClip1;
    [SerializeField] private AudioClip objectHitClip2;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bulletTrail = GetComponent<TrailRenderer>();
    }

    public void Init(Vector3 targetPosition, float speed, float damage, LayerMask layerMask)
    {
        moveSpeed = speed;
        movementDirection = (targetPosition - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(movementDirection);
        damageValue = damage;
        didHit = false;
        this.layerMask = layerMask;

        if (rb != null)
            rb.linearVelocity = Vector3.zero;

        if (bulletTrail != null)
            bulletTrail.Clear();
    }



    void FixedUpdate()
    {
        if (didHit || rb == null) return;

        // RAY LENGTH  =    (500 * 0.02) 10m + 1m BUFFER = 11m
        float distance = moveSpeed * Time.fixedDeltaTime + 1f;

        if (Physics.Raycast(transform.position, movementDirection, out RaycastHit hitInfo, distance, layerMask))
        {
            Health targetHealth = hitInfo.collider.GetComponent<Health>();

            if (targetHealth == null)
                targetHealth = hitInfo.collider.GetComponentInParent<Health>();
                
            bool isHeadshot = hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Head");
            // bool isObjectHit = hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("HitObject");
            if (targetHealth != null)
                ApplyHit(targetHealth, isHeadshot);



            // -----------------------------------------------------
            // ON HIT TARGET HEALTH HIT ---> BACK TO POOL
            // IF DONT ---> ON COLLISION ENTER WILL PUSH THE BULLET
            // TO POOL
            BackToQueue();
            // -----------------------------------------------------

            return;
        }

        rb.linearVelocity = movementDirection * moveSpeed;
    }



    // -----------------------------------------------------------
    // BACK BULLET TO QUEUE ON COLLISION
    void OnCollisionEnter(Collision collision)
    {
        // IF BULLET ALREADY HIT HEALTH TARGET 
        // THEN IT MOVED TO THE QUEUE
        // ---> NO NEED TO MOVE BACK AGAIN
        if (didHit) return;
        // PlayBulletHitAudio();
        BackToQueue();
    }
    // -----------------------------------------------------------






    // -----------------------------------------------------------
    // APPLY BULLET DAMAGE TO TARGET HEALTH
    private bool ApplyHit(Health targetHealth, bool isHeadshot = false, bool isHitObject=false)
    {
        if (didHit) return false;
        if (targetHealth == null) return false;

        if(isHeadshot)
        {
            Debug.Log($"<color=red>HEADSHOT</color>");
            EventBus.Broadcast(new OnHeadshot(true));
        }

        targetHealth.TakeDamage(isHeadshot? 999f : damageValue);
        TrySpawnBloodSplash(targetHealth);
        // if(isHitObject) PlayBulletHitAudio();
        return true;
    }
    // -----------------------------------------------------------







    // -----------------------------------------------------------
    // SPAWN BLOOD SPLASH PARTICLE EFFECT
    private void TrySpawnBloodSplash(Health targetHealth)
    {
        if (bloodSplash == null) return;
        GameObject splash = Instantiate(bloodSplash);
        splash.transform.position = transform.position;
        splash.transform.SetParent(targetHealth.transform);
    }
    // -----------------------------------------------------------







    // -----------------------------------------------------------
    // BACK BULLET TO OBJECT POOL
    private void BackToQueue()
    {
        if (didHit) return;

        didHit = true;
        moveSpeed = 0f;

        if (rb != null)
            rb.linearVelocity = Vector3.zero;

        if (PoolManager.Instance == null) return;
        PoolManager.Instance.ReturnBullet(this);
    }
    // -----------------------------------------------------------




    // -----------------------------------------------------------
    // PLAY BULLET HIT AUDIO CLIP
    private bool PlayBulletHitAudio()
    {
        if(objectHitClip1 == null || objectHitClip2 == null) return false;
        if(AudioManager.Instance == null) return false;

        int randomAudioVal = Random.Range(0,2);

        AudioManager.Instance.PlaySFX(randomAudioVal == 0 ? objectHitClip1 : objectHitClip2);
        return true;
    }
}
