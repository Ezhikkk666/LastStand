using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float horizontalLimit = 8f;

    [Header("Shooting")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float fireCooldown = 0.3f;

    private float nextFireTime;

    private void Update()
    {
        if (GameManager.Instance != null &&
            (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
            return;

        float input = 0f;
        if (Input.GetKey(KeyCode.A)) input -= 1f;
        if (Input.GetKey(KeyCode.D)) input += 1f;

        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + input * moveSpeed * Time.deltaTime,
                                 -horizontalLimit, horizontalLimit);
        transform.position = position;

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || muzzle == null) return;

        Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayShot();
    }
}
