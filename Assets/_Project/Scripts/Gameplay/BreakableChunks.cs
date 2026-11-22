using System.Collections.Generic;
using UnityEngine;



public class BreakableChunks : MonoBehaviour
{
    [SerializeField] private List<Rigidbody> chunkRigids = new List<Rigidbody>();

    private Health health;

    void Awake()
    {
        health = GetComponentInParent<Health>();
    }



    void OnEnable()
    {
        if(health != null) health.OnDied += HandleExplosion;
    }
    void OnDisable()
    {
        if(health != null) health.OnDied -= HandleExplosion;
    }



    void HandleExplosion()
    {
        foreach(Rigidbody rb in chunkRigids)
        {
            rb.isKinematic = false;
            rb.WakeUp();

            Vector3 direction = rb.position - transform.position;
            if(direction != Vector3.zero)
            {
                direction = Random.onUnitSphere;
            }
            else
            {
                direction = direction.normalized;
            }
            rb.AddForce(direction * 5f + Vector3.up * 3f, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
        }
        Destroy(gameObject, 3f);
    }
}