using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    [SerializeField, Min(0f)] private float detectionRange = 15f;
    [SerializeField] private SightGrid grid;

    public SightGrid Grid => grid;
    public bool HasLineOfSight { get; private set; }

    private void Awake()
    {
        if (grid == null)
            grid = FindFirstObjectByType<SightGrid>();

        if (grid == null)
            Debug.LogError("FieldOfView: dodaj SightGrid do sceny.", this);
    }

    public bool IsInRange(Transform player)
    {
        if (player == null || !player.gameObject.activeInHierarchy)
            return false;

        Vector2 delta = player.position - transform.position;

        return delta.sqrMagnitude <= detectionRange * detectionRange;
    }

    public bool CanSeePlayer(Transform player)
    {
        HasLineOfSight = false;

        if (!isActiveAndEnabled || grid == null || !grid.isActiveAndEnabled ||
            grid.Walls.value == 0 || !IsInRange(player))
            return false;

        RaycastHit2D hit = Physics2D.Linecast(
            transform.position,
            player.position,
            grid.Walls
        );

        HasLineOfSight = hit.collider == null;

        if (HasLineOfSight)
            Debug.DrawLine(transform.position, player.position, Color.green);
        else
            Debug.DrawLine(transform.position, hit.point, Color.red);

        return HasLineOfSight;
    }

    private void OnDisable()
    {
        HasLineOfSight = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        const int segments = 90;

        Vector3 previous = transform.position;

        for (int i = 0; i <= segments; i++)
        {
            float angle = 360f * i / segments;

            Vector3 direction =
                Quaternion.Euler(0, 0, angle) * Vector3.right;

            Vector3 point = transform.position
                + direction * detectionRange;

            if (grid != null)
            {
                RaycastHit2D hit = Physics2D.Linecast(
                    transform.position,
                    point,
                    grid.Walls
                );

                if (hit.collider != null)
                    point = hit.point;
            }

            if (i > 0)
                Gizmos.DrawLine(previous, point);

            previous = point;
        }
    }
}