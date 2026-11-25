using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Collider))]
public sealed class WindshieldController : MonoBehaviour
{
    
    private Health health;
    [SerializeField] private List<Rigidbody> glassRB = new List<Rigidbody>();
    [SerializeField] private List<MeshRenderer> meshRenderers = new List<MeshRenderer>();


    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Collider mainCollider;

    [SerializeField] private AudioClip glassBreakAudioClip;

    void Awake()
    {
        health = GetComponent<Health>();
        meshRenderer = GetComponent<MeshRenderer>();
        mainCollider = GetComponent<Collider>();
    }
    

    void OnEnable()
    {
        if(health != null) health.OnDied += HandleBreak;
    }
    void OnDisable()
    {
        if(health != null) health.OnDied -= HandleBreak;
    }


    void HandleBreak()
    {
        // TURN OF VISIBILITY OF MAIN GLAS
        Debug.Log($"ATTEMPTING GLASS BREAK");
        meshRenderer.enabled = false;
        mainCollider.enabled = false;

        foreach(MeshRenderer meshRenderer in meshRenderers)
        {
            meshRenderer.enabled = false;
        }

        if(AudioManager.Instance == null || glassBreakAudioClip == null) return;
        AudioManager.Instance.PlaySFX(glassBreakAudioClip, 0.25f);
        foreach(Rigidbody rb in glassRB)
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
            rb.AddTorque(Random.insideUnitSphere * 8f, ForceMode.Impulse);
        }

        Destroy(gameObject, 5f);
    }


}