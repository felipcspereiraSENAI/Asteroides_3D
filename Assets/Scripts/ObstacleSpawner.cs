using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnInterval = 1.0f;
    public float xRange = 12f; // Largura da área de spawn

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(-xRange, xRange);
        // Y fica fixo em 0 para colidir com a nave no mesmo plano
        Vector3 spawnPos = new Vector3(randomX, 0f, transform.position.z);

        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}