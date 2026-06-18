using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 3f;
    private float timer;

    public void EnemyDied()
    {
        // пока пусто
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            Vector2 pos = (Vector2)transform.position + Random.insideUnitCircle * 5f;
            Instantiate(enemyPrefab, pos, Quaternion.identity);
            timer = 0f;
        }
    }
}