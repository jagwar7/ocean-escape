using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(EnemyBoat))]
public class BreakableChunks : MonoBehaviour
{
    [SerializeField] private List<Rigidbody> chunkRigids = new List<Rigidbody>();

    // private Health health;
    private EnemyBoat boatRef;
    void Awake()
    {
        boatRef = GetComponent<EnemyBoat>();
    }



    void OnEnable()
    {
        if(boatRef != null) boatRef.OnExplosionTime += HandleExplosion;
    }
    void OnDisable()
    {
        if(boatRef != null) boatRef.OnExplosionTime -= HandleExplosion;
    }



    void HandleExplosion()
    {
        foreach(Rigidbody rb in chunkRigids)
        {
            rb.transform.SetParent(null);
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
            Destroy(rb, 6f);
        }
    }
}