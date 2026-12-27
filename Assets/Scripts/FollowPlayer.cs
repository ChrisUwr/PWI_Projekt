using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(FieldOfView))]
public class FollowPlayer : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float speed = 3f;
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

    [Header("Diagnostyka")]
    [SerializeField] private bool logMotion;
    private Vector2 previousPosition;
    private bool sampled;
    private float duration;
    private int samples, stationary, jumps, flips, routes;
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
        agent = GetComponent<NavMeshAgent>();
        vision = GetComponent<FieldOfView>();
        if (spriteRenderer == null)
        {
            foreach (SpriteRenderer candidate in GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (!candidate.enabled) continue;
                spriteRenderer = candidate;
                break;
            }
        }

        if (spriteRenderer != null)
            flipX = spriteRenderer.flipX;
        else
            Debug.LogWarning("W Follow Player przypisz Sprite Renderer zombie.", this);

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = speed;
        agent.stoppingDistance = stoppingDistance;
    }

    private void OnEnable()
    {
        turnTime = 0f;
        sampled = false;
        ResetStats();
        trackedPlayer = null;
        ResetMemory();
    }

    private void Update()
    {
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
            // Tylko przy kontakcie wzrokowym aktualizujemy cel na bieżąco.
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
            MoveTo(lastKnown, stoppingDistance, !wasVisible, "Widzę gracza.");
            wasVisible = true;
            return;
        }

        bool justLostSight = wasVisible;
        wasVisible = false;

        // Jedno zgłoszenie przy wejściu w zasięg. Bez aktualizacji za ścianą.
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
            // Po utracie widoku idziemy do ostatniej obserwacji, także zza rogu.
            MoveTo(lastKnown, 0.03f, true, "Idę do ostatniej widzianej pozycji.");
            return;
        }

        if (agent.pathPending) return;
        if (Vector2.Distance(agent.nextPosition, destination) > Arrival)
        {
            if (!agent.hasPath || agent.pathStatus == NavMeshPathStatus.PathInvalid)
                StopChasing("Brak drogi do zapamiętanego punktu.");
            else if (agent.isStopped)
                agent.isStopped = false;
            return;
        }

        // Po dojściu do rogu można wykonać najwyżej jeden krótki krok.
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

    private void LateUpdate()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            sampled = false;
            turnTime = 0f;
            return;
        }

        Vector2 velocity = agent.velocity;
        if (spriteRenderer != null)
        {
            // Pomijamy drobne ruchy na boki podczas marszu w pionie.
            float threshold = Mathf.Max(0.01f, velocity.magnitude * 0.1f);
            bool desired = velocity.x > 0f ? !facingRight : facingRight;
            if (Mathf.Abs(velocity.x) <= threshold || desired == flipX)
                turnTime = 0f;
            else
            {
                turnTime += Time.deltaTime;
                if (turnTime >= flipDelay)
                {
                    flipX = desired;
                    turnTime = 0f;
                    if (logMotion) flips++;
                }
            }
            if (spriteRenderer.flipX != flipX)
                spriteRenderer.flipX = flipX;
        }

        if (logMotion)
            MeasureMotion(velocity.magnitude);
        else if (sampled)
        {
            sampled = false;
            ResetStats();
        }
    }

    private void MeasureMotion(float currentSpeed)
    {
        Vector2 position = transform.position;
        float dt = Time.deltaTime;
        if (sampled && dt > 0f && currentSpeed > 0.1f)
        {
            float distance = Vector2.Distance(position, previousPosition);
            float expected = currentSpeed * dt;
            samples++;
            if (distance < expected * 0.1f) stationary++;
            if (distance > expected * 2f) jumps++;
        }
        previousPosition = position;
        sampled = true;
        duration += Time.unscaledDeltaTime;
        if (duration < 3f) return;
        if (samples > 0)
            Debug.Log($"[Ruch] {name} | klatki ruchu: {samples} | poniżej 10% kroku: {stationary} | ponad 200% kroku: {jumps} | zmiany Flip X: {flips} | wysłane cele: {routes}", this);
        ResetStats();
    }

    private void ResetStats()
    {
        duration = 0f;
        samples = stationary = jumps = flips = routes = 0;
    }

    private void MoveTo(Vector3 point, float stopAt, bool newTarget, string message)
    {
        if (agent.stoppingDistance != stopAt)
            agent.stoppingDistance = stopAt;
        if (agent.isStopped) agent.isStopped = false;

        bool changed = Vector2.Distance(destination, point) > 0.01f;
        bool needsPath = !agent.hasPath && !agent.pathPending &&
            Vector2.Distance(agent.nextPosition, point) > stopAt;
        bool refresh = !agent.pathPending && Time.time >= nextRepath &&
            (changed || needsPath || (agent.hasPath && agent.isPathStale));

        if (!IsChasing || (newTarget && (changed || needsPath)) || refresh)
        {
            if (!agent.SetDestination(point))
            {
                StopChasing("NavMesh nie przyjął celu.");
                return;
            }
            if (logMotion) routes++;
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
