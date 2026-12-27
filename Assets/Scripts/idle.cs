using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class Idle : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite idleSprite;
    [SerializeField, Min(0f)] private float idleDelay = 0.12f;

    private NavMeshAgent agent;
    private Vector2 previousPosition;
    private float stillTime;
    private bool pausedByIdle;

    private void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (spriteRenderer == null && animator != null)
            spriteRenderer = animator.GetComponentInChildren<SpriteRenderer>(true);

        if (agent == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Idle wymaga NavMeshAgent, Animator i SpriteRenderer.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        stillTime = 0f;
        if (agent != null)
            previousPosition = agent.transform.position;
    }

    private void Update()
    {
        if (agent == null || animator == null || spriteRenderer == null)
            return;

        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        Vector2 position = agent.transform.position;
        bool moved = (position - previousPosition).sqrMagnitude > 0.0001f * dt * dt;
        previousPosition = position;

        bool ready = agent.isActiveAndEnabled && agent.isOnNavMesh;
        bool moving = moved || (ready && agent.velocity.sqrMagnitude > 0.0001f);
        bool hasRoute = ready && (agent.pathPending ||
            (agent.hasPath && agent.remainingDistance > agent.stoppingDistance + 0.001f));
        if (moving || hasRoute)
        {
            stillTime = 0f;
            ResumeWalking();
            return;
        }

        stillTime += dt;
        if (stillTime < idleDelay || pausedByIdle) return;

        if (animator.enabled)
        {
            animator.enabled = false;
            pausedByIdle = true;
        }

        if (idleSprite != null)
            spriteRenderer.sprite = idleSprite;
    }

    private void ResumeWalking()
    {
        if (!pausedByIdle) return;

        if (animator != null)
            animator.enabled = true;

        pausedByIdle = false;
    }

    private void OnDisable()
    {
        ResumeWalking();
    }
}
