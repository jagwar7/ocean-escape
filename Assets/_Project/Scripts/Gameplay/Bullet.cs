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

    // Bullet trail (2026-11-16, Rage Road reference): a long, thin, pale
    // grey streak behind the bullet. Built in code (same pattern as
    // BoatSplash) so the prefab needs no TrailRenderer asset. The streak
    // stays a constant length in metres no matter the bullet speed
    // (trail time = length / speed).
    [SerializeField] private float trailLength = 12f;
    private TrailRenderer trail;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        BuildTrail();
    }

    public void Init(Vector3 targetPosition, float speed, float damage, Transform currentTarget)
    {
        moveSpeed = speed;
        damageValue = damage;
        if (trail != null && moveSpeed > 0.01f)
            trail.time = trailLength / moveSpeed;
        target = currentTarget;
        didHit = false;

        if (target != null)
        {
            targetCollider = target.GetComponent<Collider>();
            cachedTargetHealth = target.GetComponentInParent<Health>();
            targetPosition = GetTargetAimPoint();
        }
        else
        {
            targetCollider = null;
            cachedTargetHealth = null;
        }

        movementDirection = (targetPosition - transform.position).normalized;
        if (movementDirection != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(movementDirection);

        Destroy(gameObject, lifeTime);
    }

    // ----------------------------------------------------------------
    // BULLET TRAIL — a long, thin, pale grey streak behind the bullet
    // (Rage Road reference). The TrailRenderer is built here in code
    // (it is not in the prefab). The ribbon faces the camera, is thin
    // (about a third of the bullet width), and fades from pale grey at
    // the bullet to transparent at the tail.
    // ----------------------------------------------------------------
    private void BuildTrail()
    {
        trail = gameObject.AddComponent<TrailRenderer>();
        trail.time = 0.05f; // replaced by trailLength / moveSpeed in Init
        trail.minVertexDistance = 0.1f;
        // Thin at the bullet (about a third of the bullet width), tapering
        // to a fine point at the tail: the width curve runs 0 = tail
        // (oldest) to 1 = head (at the bullet).
        trail.widthMultiplier = 0.1f;
        trail.widthCurve = new AnimationCurve(
            new Keyframe(0f, 0.05f),
            new Keyframe(1f, 1f));
        trail.emitting = true;
        trail.alignment = LineAlignment.View;
        trail.material = TrailMaterial();

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 1f)
            });
        trail.colorGradient = gradient;
    }

    // One shared trail material for every bullet. Pale grey, slightly
    // transparent, Unlit so it is always full bright, transparent so the
    // gradient can fade the tail out. Made in code so no material asset
    // is needed.
    private static Material sharedTrailMaterial;

    private static Material TrailMaterial()
    {
        if (sharedTrailMaterial != null) return sharedTrailMaterial;
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        sharedTrailMaterial = new Material(shader);
        sharedTrailMaterial.SetColor("_BaseColor", new Color(0.82f, 0.83f, 0.85f, 0.85f));
        sharedTrailMaterial.SetFloat("_Surface", 1f);
        sharedTrailMaterial.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        sharedTrailMaterial.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        sharedTrailMaterial.SetFloat("_ZWrite", 0f);
        sharedTrailMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        sharedTrailMaterial.SetOverrideTag("RenderType", "Transparent");
        sharedTrailMaterial.renderQueue = 3000;
        return sharedTrailMaterial;
    }

    private Vector3 GetTargetAimPoint()
    {
        if (targetCollider != null && targetCollider.enabled)
            return targetCollider.bounds.center;

        return target.position + Vector3.up * 1.0f;
    }

    // void FixedUpdate()
    // {
    //     if (didHit) return;


    //     if (target != null && target.gameObject.activeInHierarchy)
    //     {
    //         Vector3 aimPoint = GetTargetAimPoint();
    //         Vector3 toTarget = aimPoint - rb.position;
    //         float distThisFrame = moveSpeed * Time.fixedDeltaTime;


    //         if (toTarget.sqrMagnitude <= distThisFrame * distThisFrame)
    //         {
    //             rb.MovePosition(aimPoint);
    //             ApplyHit(cachedTargetHealth);
    //             return;
    //         }

    //         Vector3 desiredDir = toTarget.normalized;
    //         movementDirection = Vector3.RotateTowards(
    //             movementDirection,
    //             desiredDir,
    //             maxTurnRate * Time.fixedDeltaTime,
    //             0f
    //         ).normalized;

    //         if (movementDirection != Vector3.zero)
    //             rb.MoveRotation(Quaternion.LookRotation(movementDirection));
    //     }
    //     Debug.Log("BULLET MOVING");

    //     rb.MovePosition(rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime);
    // }

    void Update()
    {
        if (didHit) return;

        if (target != null && target.gameObject.activeInHierarchy)
        {
            Vector3 aimPoint = GetTargetAimPoint();
            Vector3 toTarget = aimPoint - transform.position;
            float distThisFrame = moveSpeed * Time.deltaTime;

            if (toTarget.sqrMagnitude <= distThisFrame * distThisFrame)
            {
                transform.position = aimPoint;
                ApplyHit(cachedTargetHealth);
                return;
            }

            Vector3 desiredDir = toTarget.normalized;
            movementDirection = Vector3.RotateTowards(
                movementDirection,
                desiredDir,
                maxTurnRate * Time.deltaTime,
                0f
            ).normalized;

            if (movementDirection != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(movementDirection);
        }

        float step = moveSpeed * Time.deltaTime;
        if (Physics.Raycast(transform.position, movementDirection, out RaycastHit hit, step))
        {
            Health targetHealth = hit.collider.GetComponentInParent<Health>();
            if (targetHealth != null)
            {
                transform.position = hit.point;
                ApplyHit(targetHealth);
                return;
            }
        }

        transform.position += movementDirection * step;
    }



    void OnTriggerEnter(Collider other)
    {
        if (didHit) return;

        Health targetHealth = other.GetComponentInParent<Health>();
        if (targetHealth != null)
        {
            ApplyHit(targetHealth);
        }
    }

    private void ApplyHit(Health targetHealth)
    {
        if (didHit) return;
        didHit = true;

        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damageValue);
        }

        Destroy(gameObject);
    }
}