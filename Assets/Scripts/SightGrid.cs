using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public sealed class SightGrid : MonoBehaviour
{
    [Header("Scena")]
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private NavMeshSurface surface;

    [Header("Siatka na płaszczyźnie XY")]
    [SerializeField, Range(1, 200)] private int columns = 41;
    [SerializeField, Range(1, 200)] private int rows = 25;
    [SerializeField, Min(0.1f)] private float cellSize = 0.5f;
    [SerializeField, Min(0.05f)] private float refreshInterval = 0.2f;
    [SerializeField] private bool drawTiles = true;

    public Transform Player => player;
    public LayerMask Walls => obstacleMask;
    public bool Ready { get; private set; }

    private NavMeshQueryFilter filter;
    private SightTile[,] tiles;
    private SightTile[] queue;
    private int reachableCount;
    private float nextScan;
    private Transform scannedPlayer;

    private void Start()
    {
        if (surface == null)
            surface = FindFirstObjectByType<NavMeshSurface>();

        if (surface == null || obstacleMask.value == 0)
        {
            Debug.LogError("SightGrid: przypisz NavMesh Surface i warstwę ścian w Obstacle Mask.", this);
            return;
        }

        if (player == null)
            Debug.LogWarning("SightGrid: przypisz Player w Inspectorze.", this);

        filter = new NavMeshQueryFilter
        {
            agentTypeID = surface.agentTypeID,
            areaMask = NavMesh.AllAreas
        };

        BuildGrid();
        RefreshIfNeeded();
    }

    private void BuildGrid()
    {
        tiles = new SightTile[columns, rows];
        queue = new SightTile[columns * rows];
        Vector3 center = transform.position;
        float maxOffset = cellSize * 0.35f;
        int validCount = 0;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                Vector3 point = center + new Vector3(
                    (x - (columns - 1) * 0.5f) * cellSize,
                    (y - (rows - 1) * 0.5f) * cellSize, 0f);

                if (Physics2D.OverlapPoint(point, obstacleMask) != null)
                    continue;

                if (!NavMesh.SamplePosition(point, out NavMeshHit hit,
                    Mathf.Max(0.25f, maxOffset), filter))
                    continue;

                if (Vector2.Distance(point, hit.position) > maxOffset ||
                    Physics2D.Linecast(point, hit.position, obstacleMask).collider != null)
                    continue;

                SightTile tile = new SightTile(hit.position);
                tiles[x, y] = tile;
                validCount++;

                if (x > 0) TryConnect(tile, tiles[x - 1, y]);
                if (y > 0) TryConnect(tile, tiles[x, y - 1]);
            }
        }

        Ready = validCount > 0;
        if (!Ready)
            Debug.LogError("SightGrid: brak pól na NavMesh. Sprawdź położenie siatki, maskę ścian i Bake.", this);
    }

    private void TryConnect(SightTile a, SightTile b)
    {
        if (b == null) return;
        if (Physics2D.Linecast(a.Position, b.Position, obstacleMask).collider != null) return;
        if (NavMesh.Raycast(a.Position, b.Position, out _, filter)) return;
        a.Connect(b);
    }

    private void Update()
    {
        RefreshIfNeeded();
    }

    private void RefreshIfNeeded()
    {
        if (!Ready || player == null || !player.gameObject.activeInHierarchy)
        {
            reachableCount = 0;
            scannedPlayer = null;
            return;
        }

        if (scannedPlayer == player && Time.time < nextScan) return;
        nextScan = Time.time + refreshInterval;
        scannedPlayer = player;
        Vector2 target = player.position;
        reachableCount = 0;

        foreach (SightTile tile in tiles)
        {
            if (tile == null) continue;
            tile.CheckLineOfSight(target, obstacleMask);
            if (tile.SeesPlayer)
                queue[reachableCount++] = tile;
        }

        for (int i = 0; i < reachableCount; i++)
        {
            SightTile tile = queue[i];
            for (int n = 0; n < tile.Count; n++)
            {
                SightTile neighbour = tile.Neighbours[n];
                if (neighbour.Steps != -1) continue;

                neighbour.Steps = tile.Steps + 1;
                queue[reachableCount++] = neighbour;
            }
        }
    }

    public bool TryChooseTile(NavMeshAgent agent, out SightTile best)
    {
        best = null;
        RefreshIfNeeded();
        if (reachableCount == 0 || !agent.isOnNavMesh ||
            agent.agentTypeID != filter.agentTypeID) return false;

        Vector2 origin = agent.nextPosition;
        float bestDistance = float.PositiveInfinity;

        for (int i = 0; i < reachableCount; i++)
        {
            SightTile tile = queue[i];

            if (best != null && tile.Steps > best.Steps) break;

            float distance = ((Vector2)tile.Position - origin).sqrMagnitude;
            if (distance >= bestDistance) continue;

            if (Physics2D.Linecast(origin, tile.Position, obstacleMask).collider != null)
                continue;
            if (agent.Raycast(tile.Position, out _)) continue;

            best = tile;
            bestDistance = distance;
        }

        return best != null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position,
            new Vector3(columns * cellSize, rows * cellSize, 0.02f));
    }

    private void OnDrawGizmos()
    {
        if (!drawTiles || !Application.isPlaying || tiles == null || scannedPlayer == null)
            return;

        float s = cellSize * 0.45f;
        foreach (SightTile tile in tiles)
        {
            if (tile == null) continue;
            Gizmos.color = tile.SeesPlayer ? new Color(0.1f, 0.9f, 0.4f, 0.65f)
                : tile.Steps > 0 ? new Color(1f, 0.55f, 0.1f, 0.6f)
                : new Color(0.9f, 0.12f, 0.2f, 0.55f);
            Gizmos.DrawCube(tile.Position, new Vector3(s, s, 0.02f));
        }
    }
}
