using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnLocation;
    public float spawnTime = 2f;
    private GameObject currentEnemy;

    void Start()
    {
        SpawnEnemy();
    }

    public void RespawnEnemy()
    {
        StartCoroutine(RespawnAfterDelay(spawnTime));
    }

    IEnumerator RespawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        Vector3 spawnPos = spawnLocation != null ? spawnLocation.position : transform.position;
        Quaternion spawnRot = spawnLocation != null ? spawnLocation.rotation : transform.rotation;

        currentEnemy = Instantiate(enemyPrefab, spawnPos, spawnRot);
        currentEnemy.GetComponent<Enemy>().spawner = this;
    }
}
