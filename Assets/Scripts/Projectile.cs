using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 18f;
    [SerializeField] private float lifeTime = 4f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayImpact();

        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy != null)
            enemy.Die();

        Destroy(gameObject);
    }
}
