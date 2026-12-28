using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(FieldOfView))]
public class FollowPlayer : MonoBehaviour
{
    private EnemyStats stats;
    [SerializeField, Min(0f)] private float stoppingDistance = 1f;
    [SerializeField, Min(0.05f)] private float repathInterval = 0.15f;

    [Tooltip("Wyłączone pozwala zareagować raz na wejście gracza w zasięg, nawet gdy zasłania go ściana.")]
    [SerializeField] private bool requireFirstSight = false;
    [SerializeField, Min(0f)] private float memoryTime = 3f;
    [SerializeField, Range(0f, 1f)] private float predictionTime = 0.3f;
    [SerializeField, Min(0f)] private float maxPredictionDistance = 1f;

    [Header("Wygląd zombie")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool facingRight = true;
    [SerializeField, Min(0f)] private float flipDelay = 0.06f;
    private bool flipX;
    private float turnTime;
    private ZombieSteps steps;
    private bool heldForStep;
    private AttackSlots slots;
    private float nextSlotCheck;
    private Vector3 slotPoint;
    private bool reserved;
    private bool front;
    private bool holding;
    private float holdRadius;
    private Vector3 slotOffset;
    private const float SlotStop = 0.04f;
    public bool IsInAttackPosition { get; private set; }

    [SerializeField, TextArea] private string status;
    public bool IsChasing { get; private set; }

    private NavMeshAgent agent;
    private FieldOfView vision;
    private Transform trackedPlayer;
    private Vector3 lastKnown;
    private Vector3 destination;
    private Vector2 observedVelocity;
    private float lastContact;
    private float nextRepath;
    private bool wasInRange;
    private bool wasVisible;
    private bool checkingDirection;
    private const float Arrival = 0.1f;

    private void Awake()
    {
        stats =  GetComponent<EnemyStats>();
        agent = GetComponent<NavMeshAgent>();
        vision = GetComponent<FieldOfView>();
        steps = GetComponentInChildren<ZombieSteps>(true);
        if (spriteRenderer == null)
        {
            foreach (var candidate in GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (!candidate.enabled) continue;
                spriteRenderer = candidate;
                break;
            }
        }
        if (spriteRenderer != null) flipX = spriteRenderer.flipX;
        if (agent.obstacleAvoidanceType == ObstacleAvoidanceType.NoObstacleAvoidance)
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.GoodQualityObstacleAvoidance;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = stats.Data.MoveSpeed;
        agent.stoppingDistance = stoppingDistance;
    }

    private void OnEnable()
    {
        trackedPlayer = null;
        ResetMemory();
    }

    private void Update()
    {
        IsInAttackPosition = false;
        SightGrid grid = vision != null ? vision.Grid : null;
        Transform player = grid != null ? grid.Player : null;
        bool visible = vision != null && vision.CanSeePlayer(player);

        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            ResetMemory();
            status = "Agent nieaktywny lub poza NavMesh.";
            return;
        }

        if (grid == null || !grid.isActiveAndEnabled || !vision.isActiveAndEnabled ||
            player == null || !player.gameObject.activeInHierarchy || player == transform)
        {
            StopChasing("Brak aktywnego gracza, SightGrid lub Field Of View.");
            ResetMemory();
            return;
        }

        if (trackedPlayer != player)
        {
            if (IsChasing) StopChasing("Zmiana gracza.");
            trackedPlayer = player;
            ResetMemory();
        }

        bool inRange = visible || vision.IsInRange(player);
        bool enteredRange = inRange && !wasInRange;
        wasInRange = inRange;

        if (visible)
        {
            Vector3 position = player.position;
            position.z = agent.nextPosition.z;
            float elapsed = Time.time - lastContact;
            if (wasVisible && elapsed > 0f)
            {
                Vector2 delta = position - lastKnown;
                observedVelocity = Vector2.Lerp(observedVelocity, delta / elapsed,
                    1f - Mathf.Exp(-elapsed / 0.08f));
            }
            else if (!wasVisible)
                observedVelocity = Vector2.zero;

            lastKnown = position;
            lastContact = Time.time;
            checkingDirection = false;
            Approach(player, grid.Walls);
            wasVisible = true;
            return;
        }

        ReleaseSlot();
        bool justLostSight = wasVisible;
        wasVisible = false;

        if (enteredRange && !requireFirstSight && !IsChasing && memoryTime > 0f)
        {
            lastKnown = player.position;
            lastKnown.z = agent.nextPosition.z;
            observedVelocity = Vector2.zero;
            lastContact = Time.time;
            checkingDirection = false;
            MoveTo(lastKnown, 0.03f, true, "Sprawdzam punkt wejścia w zasięg.");
            return;
        }

        if (!IsChasing)
        {
            status = !inRange ? "Gracz poza zasięgiem." :
                requireFirstSight ? "Czekam na kontakt wzrokowy." : "Brak nowego kontaktu.";
            return;
        }

        if (Time.time - lastContact >= memoryTime)
        {
            StopChasing("Minął czas poszukiwania.");
            return;
        }

        if (justLostSight)
        {
            MoveTo(lastKnown, 0.03f, true, "Idę do ostatniej widzianej pozycji.");
            return;
        }

        if (agent.pathPending) return;
        if (Vector2.Distance(agent.nextPosition, destination) > Arrival)
        {
            if (!agent.hasPath || agent.pathStatus == NavMeshPathStatus.PathInvalid)
                StopChasing("Brak drogi do zapamiętanego punktu.");
            else if (!UsesSteps && agent.isStopped)
                agent.isStopped = false;
            return;
        }

        Vector2 step = Vector2.ClampMagnitude(observedVelocity * predictionTime, maxPredictionDistance);
        if (!checkingDirection && step.sqrMagnitude > Arrival * Arrival)
        {
            Vector3 guess = lastKnown + (Vector3)step;
            if (!agent.Raycast(guess, out _) &&
                Physics2D.Linecast(lastKnown, guess, grid.Walls).collider == null)
            {
                checkingDirection = true;
                MoveTo(guess, 0.03f, true, "Sprawdzam ostatni kierunek ruchu.");
                return;
            }
        }

        StopChasing("Zgubiłem gracza.");
    }

    private void Approach(Transform player, LayerMask walls)
    {
        if (slots == null)
        {
            slots = player.GetComponent<AttackSlots>();
            if (slots == null) slots = player.gameObject.AddComponent<AttackSlots>();
        }

        if (Vector2.Distance(agent.nextPosition, lastKnown) > slots.ApproachDistance)
        {
            bool leaving = reserved;
            ReleaseSlot();
            MoveTo(lastKnown, Mathf.Min(stoppingDistance, slots.ApproachDistance * 0.5f),
                leaving || !wasVisible, "Zbliżam się do gracza.");
            return;
        }

        float distance = Vector2.Distance(agent.nextPosition, lastKnown);
        if (holding && distance > holdRadius + 0.15f)
        {
            ReleaseSlot();
        }

        if (holding && front && slots.isActiveAndEnabled)
        {
            HoldPosition();
            return;
        }

        if (Time.time >= nextSlotCheck || !wasVisible)
        {
            nextSlotCheck = Time.time + Mathf.Max(0.15f, repathInterval);
            bool hadSpot = reserved;
            Vector3 oldPoint = slotPoint;
            reserved = slots.Reserve(agent, walls, out slotPoint, out front);
            if (!reserved)
            {
                StopChasing("Czekam na wolne miejsce.");
                nextSlotCheck = Time.time + 0.35f;
                return;
            }
            slotOffset = slotPoint - lastKnown;
            float radius = ((Vector2)slotOffset).magnitude;
            if (holding && distance > radius + 0.15f) holding = false;
            holdRadius = radius;
            if (ShouldHold(distance))
            {
                HoldPosition();
                return;
            }
            bool changed = !hadSpot || (!agent.hasPath && !agent.pathPending && distance > radius + SlotStop) ||
                Vector2.Distance(oldPoint, slotPoint) > 0.01f;
            MoveTo(slotPoint, SlotStop, changed, front ? "Zajmuję miejsce przy graczu." : "Czekam w drugim szeregu.");
        }
        else if (reserved && ShouldHold(distance))
        {
            HoldPosition();
            return;
        }

        IsInAttackPosition = reserved && front && !agent.pathPending &&
            Vector2.Distance(agent.nextPosition, slotPoint) <= SlotStop + 0.06f &&
            Vector2.Distance(agent.nextPosition, lastKnown) <= slots.AttackRange;
    }

    private bool ShouldHold(float distance)
    {
        if (holding) return true;
        Vector2 towardZombie = agent.nextPosition - lastKnown;
        bool approaching = Vector2.Dot(observedVelocity, towardZombie.normalized) > 0.01f;
        bool nearSpot = Vector2.Distance(agent.nextPosition, lastKnown + slotOffset) <= SlotStop + 0.06f;
        bool behind = Vector2.Dot((Vector2)slotOffset - towardZombie, towardZombie) > 0f;
        return distance <= holdRadius + SlotStop &&
            (approaching || nearSpot || behind || distance <= 0.001f);
    }

    private void HoldPosition()
    {
        holding = true;
        slots.Hold(agent);
        if (agent.hasPath || agent.pathPending) agent.ResetPath();
        if (!agent.isStopped) agent.isStopped = true;
        heldForStep = true;
        IsChasing = true;
        IsInAttackPosition = front && Vector2.Distance(agent.nextPosition, lastKnown) <= slots.AttackRange;
        status = front ? "Trzymam pozycję przy graczu." : "Czekam na miejsce bez cofania.";
    }

    private void ReleaseSlot()
    {
        if (slots != null && reserved) slots.Release(agent);
        holding = false;
        reserved = false;
        front = false;
        IsInAttackPosition = false;
        nextSlotCheck = 0f;
    }

    private bool UsesSteps => steps != null && steps.isActiveAndEnabled;

    private void ReleaseStep()
    {
        if (heldForStep && agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            agent.isStopped = false;
        heldForStep = false;
    }

    private void LateUpdate()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        if (holding)
        {
            if (steps != null) steps.ClearStep();
        }
        else if (UsesSteps && IsChasing)
        {
            heldForStep = !steps.CanAdvance(agent.hasPath);
            if (agent.isStopped != heldForStep) agent.isStopped = heldForStep;
        }
        else
        {
            ReleaseStep();
            if (steps != null) steps.ClearStep();
        }

        if (spriteRenderer == null) return;
        Vector2 v = agent.velocity;
        if (holding || IsInAttackPosition) v = lastKnown - agent.nextPosition;
        bool desired = v.x > 0f ? !facingRight : facingRight;
        if (Mathf.Abs(v.x) <= Mathf.Max(0.01f, v.magnitude * 0.1f) || desired == flipX)
            turnTime = 0f;
        else
        {
            turnTime += Time.deltaTime;
            if (turnTime >= flipDelay)
            {
                flipX = desired;
                turnTime = 0f;
            }
        }
        spriteRenderer.flipX = flipX;
    }

    private void MoveTo(Vector3 point, float stopAt, bool newTarget, string message)
    {
        if (agent.stoppingDistance != stopAt) agent.stoppingDistance = stopAt;
        if (!UsesSteps && agent.isStopped) agent.isStopped = false;

        if (newTarget || !IsChasing || (!agent.pathPending && Time.time >= nextRepath &&
            ((!agent.hasPath && Vector2.Distance(agent.nextPosition, point) > stopAt) || (agent.hasPath && agent.isPathStale) || Vector2.Distance(destination, point) > 0.01f)))
        {
            if (!agent.SetDestination(point))
            {
                StopChasing("NavMesh nie przyjął celu.");
                return;
            }
            destination = point;
            nextRepath = Time.time + repathInterval;
        }

        IsChasing = true;
        status = message;
        if (!agent.updatePosition) status = "Agent ma wyłączone updatePosition.";
        else if (agent.speed <= 0f || agent.acceleration <= 0f) status = "Speed lub Acceleration wynosi zero.";
        else if (Vector2.Distance(agent.nextPosition, point) <= stopAt) status = "Cel w granicy Stopping Distance.";
        else if (!agent.pathPending && agent.pathStatus == NavMeshPathStatus.PathPartial)
            status = "Dostępna jest tylko część drogi do celu.";
    }

    private void StopChasing(string reason)
    {
        ReleaseSlot();
        if (IsChasing && agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            if (agent.hasPath || agent.pathPending) agent.ResetPath();
            agent.stoppingDistance = stoppingDistance;
        }
        IsChasing = false;
        status = reason;
    }

    private void ResetMemory()
    {
        ReleaseSlot();
        slots = null;
        IsChasing = false;
        wasVisible = false;
        wasInRange = false;
        checkingDirection = false;
        observedVelocity = Vector2.zero;
        lastContact = float.NegativeInfinity;
        nextRepath = 0f;
    }

    private void OnDisable()
    {
        StopChasing("Skrypt wyłączony.");
        ReleaseStep();
        if (steps != null) steps.ClearStep();
    }

    [ContextMenu("Sprawdź pościg")]
    private void Report()
    {
        if (!Application.isPlaying) return;
        string details = agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh
            ? $" | isStopped = {agent.isStopped} | trasa = {agent.pathStatus} | prędkość = {agent.velocity.magnitude:F2}"
            : "";
        Debug.Log($"[FollowPlayer] {name} | {status}{details}", this);
    }
}
