using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float attackDistance = 2.5f;
    [SerializeField] private float fallDuration = 1.2f;

    private Transform target;
    private bool isDying;
    private Collider[] colliders;
    private Rigidbody rb;

    public void Initialize(Transform player)
    {
        target = player;
    }

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (isDying || target == null) return;
        if (GameManager.Instance != null &&
            (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= attackDistance)
        {
            isDying = true;
            if (GameManager.Instance != null) GameManager.Instance.LoseLife();
            Destroy(gameObject);
            return;
        }

        if (direction.sqrMagnitude > 0.01f)
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    public void Die()
    {
        if (isDying) return;
        isDying = true;

        foreach (Collider col in colliders)
            col.enabled = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayEnemyDeath();

        if (AudioManager.Instance != null)
            AudioManager.Instance.TriggerMusicDistortion();

        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;
        Destroy(gameObject, fallDuration);
    }
}
