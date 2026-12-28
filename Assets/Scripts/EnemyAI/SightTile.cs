using UnityEngine;

public sealed class SightTile
{
    public Vector3 Position { get; }

    public bool SeesPlayer { get; private set; }

    public int Steps { get; set; } = -1;

    internal readonly SightTile[] Neighbours = new SightTile[4];

     internal int Count;

    public SightTile(Vector3 position)
    {
        Position = position;
    }

    public void CheckLineOfSight(Vector2 playerPosition, LayerMask walls)
    {
        RaycastHit2D hit = Physics2D.Linecast(
            Position,
            playerPosition,
            walls
        );

        SeesPlayer = hit.collider == null;

        Steps = SeesPlayer ? 0 : -1;
    }

    public void Connect(SightTile other)
    {
        Neighbours[Count++] = other;
        other.Neighbours[other.Count++] = this;
    }
}