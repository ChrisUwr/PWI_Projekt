using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyAwareness : MonoBehaviour
{
    [Header("Informacje o przeciwniku")]
    [Tooltip("etykiety")]
    [SerializeField] private string[] extraTags = new string[0];
    [SerializeField, Min(0f)] private float awarenessRadius = 4f;
    [SerializeField, Min(0f)] private float scanInterval = 0.1f;
    [Tooltip("Puste pole korzysta z Obstacle Mask w SightGrid. Jeśli obie maski są puste, liczy się tylko odległość.")]
    [SerializeField] private LayerMask wallMask;

    private static readonly List<EnemyAwareness> active = new List<EnemyAwareness>();
    private readonly List<EnemyAwareness> nearby = new List<EnemyAwareness>();
    private FieldOfView vision;
    private float nextScan;
    private int scanFrame = -1;

    public Vector2 Position => transform.position;
    public string UnityTag => gameObject.tag;

    public IEnumerable<EnemyAwareness> OtherEnemies
    {
        get
        {
            foreach (EnemyAwareness other in active)
            {
                if (other != null && other != this && other.isActiveAndEnabled)
                    yield return other;
            }
        }
    }

    public IEnumerable<string> Tags
    {
        get
        {
            string primary = UnityTag;
            yield return primary;

            for (int i = 0; i < extraTags.Length; i++)
            {
                string label = extraTags[i];
                if (string.IsNullOrWhiteSpace(label) || label == primary) continue;
                if (System.Array.IndexOf(extraTags, label) == i) yield return label;
            }
        }
    }

    public bool HasTag(string label)
    {
        if (string.IsNullOrWhiteSpace(label)) return false;
        return UnityTag == label || System.Array.IndexOf(extraTags, label) >= 0;
    }

    public IReadOnlyList<EnemyAwareness> Nearby
    {
        get
        {
            RefreshIfNeeded();
            return nearby;
        }
    }

    private void Awake()
    {
        vision = GetComponent<FieldOfView>();
    }

    private void OnEnable()
    {
        active.Add(this);
        nextScan = 0f;
        scanFrame = -1;
    }

    private void OnDisable()
    {
        active.Remove(this);
        nearby.Clear();

        foreach (EnemyAwareness other in active)
        {
            if (other != null) other.nearby.Remove(this);
        }
    }

    private void RefreshIfNeeded()
    {
        if (!isActiveAndEnabled || scanFrame == Time.frameCount || Time.time < nextScan)
            return;

        scanFrame = Time.frameCount;
        nextScan = Time.time + scanInterval;
        nearby.Clear();

        LayerMask walls = wallMask;
        if (walls.value == 0 && vision != null)
        {
            SightGrid grid = vision.Grid;
            if (grid != null) walls = grid.Walls;
        }

        float radiusSquared = awarenessRadius * awarenessRadius;
        Vector2 origin = Position;
        foreach (EnemyAwareness other in active)
        {
            if (other == null || other == this || !other.isActiveAndEnabled) continue;
            if ((other.Position - origin).sqrMagnitude > radiusSquared) continue;
            if (FieldOfView.HasWallBetween(transform, other.transform, walls)) continue;
            nearby.Add(other);
        }
    }

    public float DistanceTo(EnemyAwareness other)
    {
        return Vector2.Distance(Position, other.Position);
    }

    public Vector2 DirectionTo(EnemyAwareness other)
    {
        return (other.Position - Position).normalized;
    }

    public Vector2 GetSeparation(float spacing, string onlyTag = null)
    {
        if (spacing <= 0f) return Vector2.zero;
        RefreshIfNeeded();
        Vector2 result = Vector2.zero;

        foreach (EnemyAwareness other in nearby)
        {
            if (other == null || !other.isActiveAndEnabled) continue;
            if (onlyTag != null && !other.HasTag(onlyTag)) continue;

            Vector2 away = Position - other.Position;
            float distance = away.magnitude;
            if (distance >= spacing) continue;


            if (distance < 0.0001f)
                result += active.IndexOf(this) < active.IndexOf(other) ? Vector2.left : Vector2.right;
            else
                result += (away / distance) * (1f - distance / spacing);
        }

        return Vector2.ClampMagnitude(result, 1f);
    }

    [ContextMenu("Pokaż przeciwników i tagi")]
    private void ReportEnemies()
    {
        if (!Application.isPlaying || !isActiveAndEnabled)
        {
            Debug.Log("Włącz Play i wybierz aktywnego przeciwnika.", this);
            return;
        }

        RefreshIfNeeded();
        int count = 0;
        foreach (EnemyAwareness other in OtherEnemies)
        {
            string labels = string.Join(", ", other.Tags);
            string location = nearby.Contains(other) ? "w pobliżu" : "poza otoczeniem";
            Debug.Log($"{name} → {other.name} | {labels} | XY {other.Position} | dystans {DistanceTo(other):F2} | {location}", other);
            count++;
        }

        if (count == 0) Debug.Log("Brak innych aktywnych obiektów z EnemyAwareness.", this);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, awarenessRadius);
        if (!Application.isPlaying || !isActiveAndEnabled) return;

        Gizmos.color = Color.cyan;
        foreach (EnemyAwareness other in Nearby)
        {
            if (other != null) Gizmos.DrawLine(transform.position, other.transform.position);
        }
    }
}
