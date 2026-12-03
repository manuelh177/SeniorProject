using UnityEngine;

public class spawnEnemy : MonoBehaviour
{
    public GameObject[] enemiesToSpawn;
    public Transform playerTransform;

    public void SpawnEnemy()
    {
        if (enemiesToSpawn == null)
        {
            Debug.Log("Spawner: no enemies in the list!");
            return;
        }

        if (playerTransform == null)
        {
            Debug.Log("Spawner: Player Transform is empty!");
            return;
        }

        //Pick a random enemy from the list
        GameObject enemyToSpawn = enemiesToSpawn[Random.Range(0, enemiesToSpawn.Length)];

        if (enemyToSpawn == null) return;

        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        float randomDistance = Random.Range(2.5f, 4f);

        Vector3 spawnPosition = playerTransform.position + (Vector3)(randomDirection * randomDistance);

        GameObject newEnemy = Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);
        newEnemy.SetActive(true);

        EnemyAI ai = newEnemy.GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.player = playerTransform;
        }
    }
}
