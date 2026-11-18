using System.Collections.Generic;
using UnityEngine;

public class RagdollController : MonoBehaviour
{
    [Header("Ragdoll References")]
    public List<Rigidbody> ragdollBodies = new List<Rigidbody>();
    public List<Collider> ragdollColliders = new List<Collider>();

    [Tooltip("If true, ragdoll colliders stay enabled as triggers for bullet hit detection while alive.")]
    [SerializeField] private bool keepCollidersAsHitboxesWhenAlive = true;

    public bool IsRagdollActive { get; private set; }

    private Animator animator;
    private Health health;

    private Vector3[] _initialLocalPositions;
    private Quaternion[] _initialLocalRotations;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
        health = GetComponent<Health>();

        CacheInitialBoneTransforms();
        SetRagdollActive(false);
    }

    private void OnEnable()
    {
        if (health != null) health.OnDied += ActivateRagdoll;
    }

    private void OnDisable()
    {
        if (health != null) health.OnDied -= ActivateRagdoll;
    }

    private void CacheInitialBoneTransforms()
    {
        int count = ragdollBodies.Count;
        _initialLocalPositions = new Vector3[count];
        _initialLocalRotations = new Quaternion[count];

        for (int i = 0; i < count; i++)
        {
            if (ragdollBodies[i] == null) continue;
            _initialLocalPositions[i] = ragdollBodies[i].transform.localPosition;
            _initialLocalRotations[i] = ragdollBodies[i].transform.localRotation;
        }
    }

    private void ActivateRagdoll()
    {
        if (IsRagdollActive) return;
        IsRagdollActive = true;

        if (animator != null)
        {
            animator.enabled = false;
        }

        // Detach from boat so player ragdolls into the water
        transform.SetParent(null, true);

        SetRagdollActive(true);
    }

    public void ReviveRagdoll()
    {
        IsRagdollActive = false;

        // 1. Disable physics FIRST
        SetRagdollActive(false);

        // 2. Restore every bone (hips, spine, limbs) back to initial bind pose
        for (int i = 0; i < ragdollBodies.Count; i++)
        {
            if (ragdollBodies[i] == null) continue;
            ragdollBodies[i].transform.localPosition = _initialLocalPositions[i];
            ragdollBodies[i].transform.localRotation = _initialLocalRotations[i];
        }

        // 3. Re-enable Animator AFTER physics is kinematic and bones are reset
        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);
        }
    }

    private void SetRagdollActive(bool active)
    {
        for (int i = 0; i < ragdollBodies.Count; i++)
        {
            Rigidbody rb = ragdollBodies[i];
            if (rb == null) continue;

            if (!active)
            {
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
                rb.isKinematic = true;
            }
            else
            {
                rb.isKinematic = false;
            }
        }

        for (int i = 0; i < ragdollColliders.Count; i++)
        {
            Collider col = ragdollColliders[i];
            if (col == null) continue;

            if (keepCollidersAsHitboxesWhenAlive)
            {
                col.enabled = true;
                col.isTrigger = !active;
            }
            else
            {
                col.enabled = active;
                col.isTrigger = false;
            }
        }
    }
}