using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnInterval = 2.5f;
    [SerializeField] private float spawnXRange = 8f;
    [SerializeField] private float spawnZ = 12f;

    private float timer;

    private void Update()
    {
        if (GameManager.Instance != null &&
            (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
            return;

        if (enemyPrefab == null || player == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Spawn();
        }
    }

    private void Spawn()
    {
        Vector3 position = new Vector3(Random.Range(-spawnXRange, spawnXRange),
                                       0.6f, spawnZ);
        Enemy enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        enemy.Initialize(player);
    }
}
