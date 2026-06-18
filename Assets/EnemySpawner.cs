using System.Threading;
using UnityEngine;

public class NewEmptyCSharpScript : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 3f;
    public float spawnRadius = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= spawnRate)
        {
            SpawnEnemy();
            timer = 0f;
        }
        void SpawnEnemy()
        {
            Vector2 randomPos = (Vector2)transform.position + Random.insideUnitCircle * spawnRadius;
            Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        }
    }
}
