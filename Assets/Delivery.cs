using System.Numerics;

public sealed class Delivery
{
    public static readonly Vector2 Relay = new Vector2(486, 260);
    public const float RelayRange = 86f;
    public const float SwitchRange = 38f;
    private readonly bool[] collected;
    private bool securityOpen;
    private int remoteOpen;
    private readonly Vector2[] robots;
    private readonly float[] heights = new float[2];
    private readonly float[] verticalSpeeds = new float[2];

    public bool Mirror { get; private set; }
    public void ToggleMirror()
    {
        if (Level.Twin && !Complete)
        {
            Mirror = !Mirror;
            Status = Mirror ? "Mirror on. Both robots move across their own chambers." : "Mirror off. Only the active robot moves.";
        }
    }

    public int ActiveRobot { get; private set; }
    public Vector2 RobotPosition(int robot) => robots[robot];
    public float RobotHeight(int robot) => heights[robot];
    public bool RemoteOpen(int door) => (remoteOpen & (1 << door)) != 0;
    public Vector2 RelayPoint => Level.RelayPoint;

    public OutpostLevel Level { get; }
    public int Lights { get; private set; }
    public bool SecurityOpen => Level.SwitchCount == 0 || securityOpen;
    public int TotalCells => Level.Cells.Length;
    public int CollectedCount { get; private set; }
    public bool GateOpen { get; private set; }
    public bool Complete { get; private set; }
    public Vector2 Position => robots[ActiveRobot];
    public string Status { get; private set; } = "Collect all three power cells.";

    public Delivery(int level = 1)
    {
        Level = new OutpostLevel(level);
        collected = new bool[TotalCells];
        robots = Level.Twin ? new[] { new Vector2(105, 215), new Vector2(105, 320) }
            : new[] { new Vector2(105, 260) };
        Lights = Level.InitialLights;
        if (Level.SwitchCount > 0)
            Status = Level.Twin ? "Tab switches robots. Panels A and B unlock the opposite chamber."
                : "Light every panel to unlock the security door.";
    }

    public Vector2 CellPosition(int index) => Level.Cells[index];
    public bool CellCollected(int index) => collected[index];
    public bool InRange => Vector2.DistanceSquared(Position, RelayPoint) <= RelayRange * RelayRange;

    public void SwitchRobot()
    {
        if (!Level.Twin || Complete)
            return;

        ActiveRobot = 1 - ActiveRobot;
        Status = ActiveRobot == 0 ? "Atlas online. Upper chamber." : "Ember online. Lower chamber.";
    }

    public void Jump()
    {
        if (Complete)
            return;
        for (int robot = 0; robot < robots.Length; robot++)
        {
            if ((robot == ActiveRobot || Mirror) && heights[robot] == 0 && verticalSpeeds[robot] == 0)
                verticalSpeeds[robot] = 4.8f;
        }
    }

    public void Move(Vector2 direction, float seconds)
    {
        if (Complete)
            return;

        seconds = System.Math.Clamp(seconds, 0f, 0.05f);
        for (int robot = 0; robot < robots.Length; robot++)
        {
            if (heights[robot] == 0 && verticalSpeeds[robot] == 0)
                continue;
            heights[robot] = System.Math.Max(0, heights[robot] + verticalSpeeds[robot] * seconds);
            verticalSpeeds[robot] = heights[robot] > 0 ? verticalSpeeds[robot] - 12f * seconds : 0;
        }

        if (direction.LengthSquared() > 1f)
            direction = Vector2.Normalize(direction);

        MoveRobot(ActiveRobot, direction, seconds);
        if (Mirror && !Complete)
            MoveRobot(1 - ActiveRobot, new Vector2(direction.X, -direction.Y), seconds);
    }

    private void MoveRobot(int robot, Vector2 direction, float seconds)
    {
        Vector2 position = robots[robot];
        Vector2 target = position + direction * (240f * seconds);
        target = Vector2.Clamp(target, new Vector2(37, 125), new Vector2(763, 407));
        // Check both axes separately so the courier slides along the barrier.
        float x = Blocked(robot, target.X, position.Y) ? position.X : target.X;
        float y = Blocked(robot, x, target.Y) ? position.Y : target.Y;
        robots[robot] = new Vector2(x, y);

        for (int index = 0; index < TotalCells; index++)
        {
            if (collected[index] || (Level.Twin && (CellPosition(index).Y > 260 ? 1 : 0) != robot) || Vector2.DistanceSquared(robots[robot], CellPosition(index)) > 24f * 24f)
                continue;

            collected[index] = true;
            CollectedCount++;
            Status = CollectedCount == TotalCells
                ? "All cells collected. Approach the relay and press E."
                : $"Power cells collected: {CollectedCount} / {TotalCells}.";
        }

        if (GateOpen && robot == 0 && x >= 675 && x <= 754 && y >= 230 && y <= 287)
        {
            Complete = true;
            Status = Level.Number == OutpostLevel.Count
                ? "All deliveries complete. Press R to replay the campaign."
                : "Sector clear. Press Enter to continue.";
        }
    }

    public void Activate()
    {
        if (Complete)
            return;

        for (int index = 0; index < Level.SwitchCount; index++)
        {
            if ((Level.Twin && index % 2 != ActiveRobot) || Vector2.DistanceSquared(Position, Level.SwitchPosition(index)) > SwitchRange * SwitchRange)
                continue;

            if (securityOpen)
            {
                Status = "Security door is already unlocked.";
                return;
            }

            Lights ^= Level.Effect(index);
            securityOpen = Lights == Level.Goal;
            if (Level.Twin)
            {
                if ((Lights & 1) != 0)
                    remoteOpen |= 2;
                if ((Lights & 2) != 0)
                    remoteOpen |= 1;
            }
            Status = securityOpen ? "All lights on. Security door unlocked."
                : $"Panel {(char)('A' + index)} toggled. Light every panel.";
            return;
        }

        if (!InRange || (Level.Twin && ActiveRobot != 0))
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

    public string Hint()
    {
        if (Complete)
            return Status;
        if (Level.Twin && !RemoteOpen(1))
            return "Atlas: press panel A to open Ember's chamber door.";
        if (Level.Twin && !RemoteOpen(0))
            return "Switch to Ember and press panel B to open Atlas's door.";
        if (!SecurityOpen)
        {
            int outstanding = Lights ^ Level.Goal;
            for (int index = 0; index < Level.SwitchCount; index++)
            {
                if ((outstanding & (1 << index)) != 0)
                {
                    string robot = !Level.Twin ? "" : index % 2 == 0 ? " with Atlas" : " with Ember";
                    return $"Try panel {(char)('A' + index)}{robot}. Its label shows what it flips.";
                }
            }
        }

        if (CollectedCount < TotalCells)
            return Level.Twin ? "Check both chambers for cells. Space jumps over low rails."
                : "Walk over each floating power cell. Check both sides of the barriers.";
        return GateOpen ? "Take Atlas through the final gate to the exit." : "Bring Atlas to the relay and press E.";
    }

    private bool Blocked(int robot, float x, float y)
    {
        const float radius = 13f;
        for (int index = 0; index < Level.RemoteDoors.Length; index++)
        {
            if (!RemoteOpen(index) && Level.RemoteDoors[index].Blocks(x, y, radius))
                return true;
        }

        foreach (Barrier hurdle in Level.Hurdles)
        {
            if (heights[robot] < 0.30f && hurdle.Blocks(x, y, radius))
                return true;
        }

        foreach (Barrier wall in Level.Walls)
        {
            if (wall.Blocks(x, y, radius))
                return true;
        }

        for (int index = 0; index < Level.SecurityDoor.Length; index++)
        {
            if (Level.SecurityDoor[index].Height > 0 && (index != 1 || !SecurityOpen) && Level.SecurityDoor[index].Blocks(x, y, radius))
                return true;
        }

        return x > 625 - radius && x < 645 + radius
            && (!GateOpen || y < 214 + radius || y > 306 - radius);
    }
}
