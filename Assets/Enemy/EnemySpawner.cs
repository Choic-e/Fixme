using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float initialInterval = 2f;
    public float minInterval = 0.5f;
    public float difficultyRate = 0.05f;

    public float spawnRangeX = 8f;
    public float spawnY = 6f;

    private float currentInterval;

    void Start()
    {
        currentInterval = initialInterval;
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            Vector3 pos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnY, 0);
            Instantiate(enemyPrefab, pos, Quaternion.identity);

            currentInterval -= difficultyRate;
            if (currentInterval < minInterval)
                currentInterval = minInterval;

            yield return new WaitForSeconds(currentInterval);
        }
    }
}
