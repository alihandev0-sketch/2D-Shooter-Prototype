using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Regular Enemy")]
    public GameObject enemyPrefab;
    public float spawnRate = 3f;
    public float spawnRadius = 5f;
    private float enemyTimer;

    [Header("Fast Enemy")]
    public GameObject fastEnemy;
    public float fastEnemySpawnRate = 5f;
    public float fastEnemySpawnRadius = 5f;
    private float fastEnemyTimer;

    void Update()
    {
        enemyTimer += Time.deltaTime;
        if (enemyTimer >= spawnRate)
        {
            SpawnEnemy();
            enemyTimer = 0f;
        }

        fastEnemyTimer += Time.deltaTime;
        if (fastEnemyTimer >= fastEnemySpawnRate)
        {
            SpawnFastEnemy();
            fastEnemyTimer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        Vector2 randomPos = (Vector2)transform.position + Random.insideUnitCircle * spawnRadius;
        Instantiate(enemyPrefab, randomPos, Quaternion.identity);
    }

    private void SpawnFastEnemy()
    {
        Vector2 randomPos = (Vector2)transform.position + Random.insideUnitCircle * fastEnemySpawnRadius;
        Instantiate(fastEnemy, randomPos, Quaternion.identity);
    }
}
