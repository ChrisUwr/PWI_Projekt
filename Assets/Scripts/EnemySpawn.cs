using UnityEngine;
using UnityEngine.AI;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField, Min(0.1f)] private float spawnInterval = 5f;
    [SerializeField, Min(1)] private int maxSpawns = 5;
    [SerializeField, Min(0.01f)] private float searchRadius = 0.5f;

    private int spawnedCount;
    private float nextSpawnTime;
    private NavMeshQueryFilter filter;

    public void Configure(GameObject prefab, float interval, int limit, float radius)
    {
        enemyPrefab = prefab;
        spawnInterval = Mathf.Max(0.1f, interval);
        maxSpawns = Mathf.Max(1, limit);
        searchRadius = Mathf.Max(0.01f, radius);
    }

    private void OnEnable()
    {
        if (enemyPrefab == null || !enemyPrefab.TryGetComponent(out NavMeshAgent agent))
        {
            Debug.LogError("Przypisz prefab zombie z NavMeshAgent na głównym obiekcie.", this);
            enabled = false;
            return;
        }

        filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        nextSpawnTime = Time.time + spawnInterval;
    }

    private void Update()
    {
        if (spawnedCount >= maxSpawns)
        {
            Destroy(gameObject);
            return;
        }

        if (Time.time < nextSpawnTime) return;

        nextSpawnTime = Time.time + spawnInterval;
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit hit, searchRadius, filter))
        {
            Debug.LogWarning("Brak NavMesh w pobliżu punktu spawnu.", this);
            return;
        }

        Instantiate(enemyPrefab, hit.position, Quaternion.identity);
        spawnedCount++;

        if (spawnedCount >= maxSpawns)
            Destroy(gameObject);
    }
}
