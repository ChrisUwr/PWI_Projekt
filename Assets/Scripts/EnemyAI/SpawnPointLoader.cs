using System;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public class SpawnPointLoader : MonoBehaviour
{
    [Serializable]
    private class SpawnData
    {
        public Vector2[] spawnPoints = Array.Empty<Vector2>();
    }

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField, Min(0.1f)] private float spawnInterval = 5f;
    [SerializeField, Min(1)] private int maxSpawns = 5;
    [SerializeField, Min(0.01f)] private float searchRadius = 0.5f;

    private void Start()
    {
        if (enemyPrefab == null || !enemyPrefab.TryGetComponent(out NavMeshAgent agent))
        {
            Debug.LogError("Przypisz prefab zombie z NavMeshAgent.", this);
            return;
        }

        string path = Path.Combine(Application.streamingAssetsPath, "spawn_points.json");
        SpawnData data;

        try
        {
            data = JsonUtility.FromJson<SpawnData>(File.ReadAllText(path));
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
        {
            Debug.LogError($"Błąd odczytu {path} — {error.Message}", this);
            return;
        }

        if (data == null || data.spawnPoints == null || data.spawnPoints.Length == 0)
        {
            Debug.LogWarning("Brak punktów w tablicy spawnPoints.", this);
            return;
        }

        var filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        for (int i = 0; i < data.spawnPoints.Length; i++)
        {
            Vector2 point = data.spawnPoints[i];
            Vector3 position = new Vector3(point.x, point.y, 0f);

            if (!NavMesh.SamplePosition(position, out NavMeshHit hit, searchRadius, filter))
            {
                Debug.LogWarning($"Pomijam punkt {i + 1} {point} – brak NavMesh w pobliżu.", this);
                continue;
            }

            GameObject spawn = new GameObject($"EnemySpawn_{i + 1}");
            spawn.SetActive(false);
            spawn.transform.position = hit.position;
            spawn.AddComponent<EnemySpawn>().Configure(enemyPrefab, spawnInterval, maxSpawns, searchRadius);
            spawn.SetActive(true);
        }
    }
}
