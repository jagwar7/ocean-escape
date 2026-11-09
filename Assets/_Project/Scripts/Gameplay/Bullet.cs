using UnityEngine;



public class Bullet : MonoBehaviour
{

    private Vector3 movementDirection;
    private float moveSpeed;
    private float damageValue;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Init(Vector3 targetPosition, float speed, float damage)
    {
        movementDirection = (targetPosition - transform.position).normalized;
        if(movementDirection != Vector3.zero) transform.rotation = Quaternion.LookRotation(movementDirection);
        moveSpeed = speed;
        damageValue = damage;
    }


    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Health targetHealth = collision.gameObject.GetComponent<Health>();
        if(targetHealth == null) return;

        targetHealth.TakeDamage(damageValue);
    }

}