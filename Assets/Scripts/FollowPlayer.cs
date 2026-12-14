using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stoppingDistance = 1f;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = speed;
        agent.stoppingDistance = stoppingDistance;

        transform.rotation = Quaternion.identity;
    }

    private void Update()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        if (player == null)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            agent.isStopped = false;

            Vector3 target = player.position;
            target.z = 0f;

            agent.SetDestination(target);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    private void LateUpdate()
    {
        transform.rotation = Quaternion.identity;

        Vector3 position = transform.position;
        position.z = 0f;
        transform.position = position;
    }
}