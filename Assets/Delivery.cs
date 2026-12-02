using System.Numerics;

public sealed class Delivery
{
    private static readonly Vector2[] Cells =
    {
        new Vector2(195, 165), new Vector2(309, 355), new Vector2(434, 175)
    };

    public static readonly Vector2 Relay = new Vector2(486, 260);
    public const float RelayRange = 86f;
    private readonly bool[] collected = new bool[Cells.Length];

    public int TotalCells => Cells.Length;
    public int CollectedCount { get; private set; }
    public bool GateOpen { get; private set; }
    public bool Complete { get; private set; }
    public Vector2 Position { get; private set; } = new Vector2(105, 260);
    public string Status { get; private set; } = "Collect all three power cells.";

    public Vector2 CellPosition(int index) => Cells[index];
    public bool CellCollected(int index) => collected[index];
    public bool InRange => Vector2.DistanceSquared(Position, Relay) <= RelayRange * RelayRange;

    public void Move(Vector2 direction, float seconds)
    {
        if (Complete)
            return;

        if (direction.LengthSquared() > 1f)
            direction = Vector2.Normalize(direction);

        Vector2 target = Position + direction * (240f * seconds);
        target = Vector2.Clamp(target, new Vector2(37, 125), new Vector2(763, 407));
        // Check both axes separately so the courier slides along the barrier.
        float x = Blocked(target.X, Position.Y) ? Position.X : target.X;
        float y = Blocked(x, target.Y) ? Position.Y : target.Y;
        Position = new Vector2(x, y);

        for (int index = 0; index < Cells.Length; index++)
        {
            if (collected[index] || Vector2.DistanceSquared(Position, Cells[index]) > 24f * 24f)
                continue;

            collected[index] = true;
            CollectedCount++;
            Status = CollectedCount == TotalCells
                ? "All cells collected. Approach the relay and press E."
                : $"Power cells collected: {CollectedCount} / {TotalCells}.";
        }

        if (GateOpen && x >= 675 && x <= 754 && y >= 230 && y <= 287)
        {
            Complete = true;
            Status = "Delivery complete. Press R to replay.";
        }
    }

    public void Activate()
    {
        if (Complete)
            return;

        if (!InRange)
            Status = "Out of range. Move closer to the relay.";
        else if (GateOpen)
            Status = "Relay online. The gate is already open.";
        else if (CollectedCount < TotalCells)
            Status = $"Relay needs {TotalCells - CollectedCount} more power cells.";
        else
        {
            GateOpen = true;
            Status = "Relay online. Head through the gate to the exit.";
        }
    }

    private bool Blocked(float x, float y)
    {
        const float radius = 13f;
        return x > 625 - radius && x < 645 + radius
            && (!GateOpen || y < 214 + radius || y > 306 - radius);
    }
}
