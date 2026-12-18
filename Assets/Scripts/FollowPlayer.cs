using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(FieldOfView))]
public class FollowPlayer : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float speed = 3f;
    [SerializeField, Min(0f)] private float stoppingDistance = 1f;

    [Header("Wykrywanie")]
    [Tooltip("Włącz, jeśli wróg musi najpierw osobiście zobaczyć gracza.")]
    [SerializeField] private bool requireFirstSight = false;
    [Tooltip("Obowiązuje tylko po włączeniu Require First Sight.")]
    [SerializeField, Min(0f)] private float memoryTime = 4f;
    [SerializeField, Min(0.05f)] private float repathInterval = 0.15f;

    public bool IsChasing { get; private set; }

    private NavMeshAgent agent;
    private FieldOfView vision;
    private SightTile chosenTile;
    private float lastSeenTime;
    private float nextDecision;
    private bool wasVisible;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        vision = GetComponent<FieldOfView>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = speed;
        agent.stoppingDistance = stoppingDistance;
    }

    private void OnEnable()
    {
        lastSeenTime = float.NegativeInfinity;
        nextDecision = 0f;
        wasVisible = false;
    }

    private void Update()
    {
        SightGrid grid = vision.Grid;
        Transform player = grid != null ? grid.Player : null;
        bool visible = vision.CanSeePlayer(player);

        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        if (grid == null || !grid.isActiveAndEnabled || (!visible && !grid.Ready) ||
            !vision.isActiveAndEnabled || !vision.IsInRange(player))
        {
            StopChasing();
            return;
        }

        if (visible) lastSeenTime = Time.time;

        if (!visible && requireFirstSight && Time.time - lastSeenTime >= memoryTime)
        {
            StopChasing();
            return;
        }

        if (visible == wasVisible && Time.time < nextDecision) return;
        wasVisible = visible;
        nextDecision = Time.time + repathInterval;

        if (visible)
        {
            chosenTile = null;
            Vector3 target = player.position;
            target.z = 0f;
            MoveTo(target, stoppingDistance);
        }
        else if (grid.TryChooseTile(agent, out chosenTile))
        {
            MoveTo(chosenTile.Position, 0f);
        }
        else
        {
            StopChasing();
        }
    }

    private void MoveTo(Vector3 point, float stopAt)
    {
        agent.stoppingDistance = stopAt;
        agent.isStopped = false;

        if (!IsChasing || (!agent.hasPath && !agent.pathPending) ||
            ((Vector2)(agent.destination - point)).sqrMagnitude > 0.0001f)
        {
            if (!agent.SetDestination(point))
            {
                StopChasing();
                return;
            }
        }
        IsChasing = true;
    }

    private void StopChasing()
    {
        chosenTile = null;
        IsChasing = false;
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        agent.isStopped = true;
        if (agent.hasPath || agent.pathPending) agent.ResetPath();
    }

    private void OnDisable()
    {
        if (agent != null) StopChasing();
    }

    private void OnDrawGizmos()
    {
        if (chosenTile == null || !Application.isPlaying) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, chosenTile.Position);
        Gizmos.DrawWireSphere(chosenTile.Position, 0.15f);
    }
}
