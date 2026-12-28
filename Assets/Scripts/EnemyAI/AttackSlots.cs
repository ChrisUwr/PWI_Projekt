using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class AttackSlots : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float attackRadius = 1.25f;
    [SerializeField, Range(1, 24)] private int attackPlaces = 6;
    [SerializeField, Min(0.1f)] private float spacing = 1.2f;
    [SerializeField, Range(0, 5)] private int waitingRings = 2;

    private struct Spot
    {
        public int ring;
        public int index;
        public Vector3 offset;
        public float radius;
        public bool holding;
    }

    private readonly Dictionary<NavMeshAgent, Spot> taken = new Dictionary<NavMeshAgent, Spot>();
    private NavMeshPath path;

    public float AttackRange => attackRadius + 0.15f;
    public float ApproachDistance => attackRadius + spacing * (waitingRings + 1);

    public void Hold(NavMeshAgent agent)
    {
        if (!taken.TryGetValue(agent, out Spot spot)) return;
        spot.holding = true;
        taken[agent] = spot;
    }

    private Vector3 CurrentOffset(NavMeshAgent agent, Spot spot)
    {
        return spot.holding ? agent.transform.position - transform.position : spot.offset;
    }

    public void Release(NavMeshAgent agent)
    {
        if (!ReferenceEquals(agent, null)) taken.Remove(agent);
    }

    private void OnDisable()
    {
        taken.Clear();
    }

    private int Count(int ring)
    {
        if (ring == 0) return attackPlaces;
        float radius = attackRadius + ring * spacing;
        return Mathf.Clamp(Mathf.FloorToInt(Mathf.PI / Mathf.Asin(spacing / (2f * radius))), 1, 48);
    }

    private Vector3 Offset(int ring, int index, int count)
    {
        float angle = (index + (ring % 2) * 0.5f) * 2f * Mathf.PI / count;
        return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * (attackRadius + ring * spacing);
    }

    public bool Reserve(NavMeshAgent agent, LayerMask walls, out Vector3 point, out bool front)
    {
        point = agent.nextPosition;
        front = false;
        if (!isActiveAndEnabled) return false;
        if (path == null) path = new NavMeshPath();

        Vector3 center = transform.position;
        center.z = agent.nextPosition.z;
        Vector2 from = agent.nextPosition - center;
        float angle = Mathf.Atan2(from.y, from.x);
        bool hasOld = taken.TryGetValue(agent, out Spot old);
        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };

        for (int ring = 0; ring <= waitingRings; ring++)
        {
            int count = Count(ring);
            int start = Mathf.RoundToInt(angle * count / (2f * Mathf.PI) - (ring % 2) * 0.5f);
            bool retain = hasOld && old.ring == ring && old.index < count &&
                Vector2.Dot(from, old.offset) >= 0f;
            for (int i = retain ? -1 : 0; i < count; i++)
            {
                int shift = (i + 1) / 2 * (i % 2 == 0 ? -1 : 1);
                int index = i < 0 ? old.index : (start + shift + count * 2) % count;
                if (i >= 0 && retain && index == old.index) continue;
                Vector3 target = center + Offset(ring, index, count);
                if (!NavMesh.SamplePosition(target, out NavMeshHit hit, 0.06f, filter)) continue;
                Vector3 offset = hit.position - center;
                if (!Free(agent, ring, index, offset)) continue;
                if (Physics2D.OverlapCircle(hit.position, agent.radius, walls) != null) continue;
                if (Physics2D.Linecast(center, hit.position, walls).collider != null) continue;
                bool atSpot = Vector2.Distance(agent.nextPosition, hit.position) <= 0.04f;
                bool sameRoute = i < 0 && agent.hasPath && !agent.pathPending && !agent.isPathStale &&
                    agent.pathStatus == NavMeshPathStatus.PathComplete &&
                    Vector2.Distance(agent.destination, hit.position) <= 0.01f;
                if (!atSpot && !sameRoute &&
                    (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)) continue;

                taken[agent] = new Spot { ring = ring, index = index, offset = offset, radius = agent.radius };
                point = hit.position;
                front = ring == 0;
                return true;
            }
        }
        Release(agent);
        return false;
    }

    private bool Free(NavMeshAgent agent, int ring, int index, Vector3 offset)
    {
        foreach (var pair in taken)
        {
            if (pair.Key == agent || pair.Key == null || !pair.Key.isActiveAndEnabled) continue;
            Spot other = pair.Value;
            if (other.ring == ring && other.index == index) return false;
            float limit = Mathf.Max(spacing, agent.radius + other.radius + 0.1f);
            if (Vector2.Distance(offset, CurrentOffset(pair.Key, other)) < limit - 0.0001f) return false;
        }
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        for (int ring = 0; ring <= waitingRings; ring++)
        {
            Gizmos.color = ring == 0 ? Color.yellow : Color.cyan;
            int count = Count(ring);
            for (int i = 0; i < count; i++)
                Gizmos.DrawWireSphere(transform.position + Offset(ring, i, count), 0.1f);
        }
        Gizmos.color = Color.green;
        foreach (var pair in taken)
            if (pair.Key != null) Gizmos.DrawSphere(transform.position + CurrentOffset(pair.Key, pair.Value), 0.09f);
    }
}
