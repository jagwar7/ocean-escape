
using System.Collections.Generic;
using UnityEngine;



public class RagdollController : MonoBehaviour
{
    public float destroyAfterSecond = 5f;
    public List<Rigidbody> ragdollBodies = new List<Rigidbody>();
    public List<Collider> ragdollColliders = new List<Collider>();
    public bool IsRagdollActive{get; private set;}

    private Animator animator;
    private Health health;



    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        health = GetComponent<Health>();
        SetRagdollActive(false); // DECATIVATED RAGDOLL ON SPAWN
    }

    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
    void OnEnable()
    {
        if(health != null) health.OnDied += ActivateRagdoll;
    }
    void OnDisable()
    {
        if(health != null) health.OnDied -= ActivateRagdoll;
    }
    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————




    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
    private void ActivateRagdoll()
    {
        if(IsRagdollActive) return;
        IsRagdollActive = true;

        if(animator != null)
        {
            animator.enabled = false;                 // DISBALE ANIMATION...
            animator.transform.SetParent(null, true); // DETACH ANIMATIOR GAMEOBEJCT FROM PARENT BOAT OBJECT
        }
        SetRagdollActive(true);
        if(animator != null) Destroy(animator.gameObject, destroyAfterSecond);
    }

    private void SetRagdollActive(bool active)
    {
        for(int i = 0; i<ragdollBodies.Count; i++)
        {
            if(ragdollBodies[i] == null) continue;
            ragdollBodies[i].isKinematic = !active;

            if(i < ragdollColliders.Count && ragdollColliders[i] != null)
            {
                ragdollColliders[i].enabled = true;
            }
        }
    }
    // ————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
}