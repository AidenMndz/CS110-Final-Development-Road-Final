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
    private readonly Vector2[] podPoints;

    public int Deck { get; private set; }
    public int TopDeck => Level.Number >= 8 ? 2 : 1;
    public Vector2 Lift => new Vector2(62, 150);
    public Vector2 Desk => new Vector2(310, 180);
    public bool Near(Vector2 point) => Vector2.DistanceSquared(Position, point) < 32 * 32;
    public Vector2 SatelliteCenter => new Vector2(-460 - ((Level.Number-1) % 5)*28,180);
    public static readonly string[] Satellites = {
        "Seed Conservatory","Cryogenic Nursery","Weather Mast","Solar Forge","Echo Observatory",
        "Spore Library","Ice Core Bank","Storm Recorder","Prism Foundry","Pulsar Array",
        "Coral Incubator","Vaccine Coldroom","Aurora Monitor","Isotope Kiln","Transit Beacon",
        "Embryo Sanctuary","Witness Repository","Signal Observatory","Quarantine Furnace","First Contact Array"
    };
    public string Satellite => Satellites[Level.Number-1];
    public int ButtonCount => Level.Number < 7 ? 2 : 3;
    public int ButtonStep { get; private set; }
    public bool PodOnline => ButtonStep == ButtonCount;
    public int NextButton => (Level.Number + ButtonStep * (Level.Number % 2 == 0 ? 1 : -1) + 6) % ButtonCount;
    public Vector2 PodPoint(int index) => (uint)index < (uint)podPoints.Length
        ? podPoints[index] : CalculatePodPoint(Level.Number, index, ButtonCount, SatelliteCenter);

    private static Vector2 CalculatePodPoint(int number, int index, int count, Vector2 center)
    {
        double a = number * 0.31 + index * 2 * System.Math.PI / count;
        return center + new Vector2((float)System.Math.Cos(a),(float)System.Math.Sin(a))*73;
    }
    public int LiftFrom { get; private set; }
    public float LiftProgress { get; private set; } = 1;
    private bool OnCrewDeck(Vector2 point)
    {
        if (point.X >= 37 && point.X <= 388 && point.Y >= 125 && point.Y <= 235) return true;
        if (Deck != 1) return false;
        bool onBridge = point.X >= SatelliteCenter.X && point.X <= 37 && System.Math.Abs(point.Y - 180) <= 23;
        return onBridge || Vector2.DistanceSquared(point,SatelliteCenter) <= 96 * 96;
    }

    public int Notes { get; private set; }
    public bool Authorized { get; private set; }
    public bool Terminal { get; private set; }
    public int Digits { get; private set; }
    public int Stamp(int slot) => 1 + (Level.Number + slot * slot + slot / 2) % 3;
    public string Paper(int deck)
    {
        string[] names = { "sun", "moon", "comet" };
        string a = names[Stamp(0)-1], b = names[Stamp(1)-1], c = names[Stamp(2)-1];
        if (deck == 1) return $"Flight engineer's slip: first seal {a}, last seal {c}. "
            + (TopDeck == 1 ? $"The {b} seal belongs between them." : "Observation holds the middle seal.");
        return $"Observation carbon copy: the middle seal is the {b}. Send no specimen without consent.";
    }

    public void EnterSeal(int key)
    {
        if (!Terminal) return;
        if (key != Stamp(Digits)) { Digits = 0; Status = "Seal rejected. Sequence reset."; return; }
        if (++Digits == 3)
        {
            Authorized = true;
            Terminal = false;
            GateOpen = true;
            Status = "Crew authorization accepted. Exit open.";
        }
    }

    public bool Mirror { get; private set; }
    public void ToggleMirror()
    {
        if (LiftProgress >= 1 && Deck == 0 && !Terminal && Level.Twin && !Complete)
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
    public int TotalCells => Level.Cells.Length + (Level.Number >= 11 ? 2 : 1);
    public bool SatelliteCell(int index) => index >= Level.Cells.Length;
    public int CollectedCount { get; private set; }
    private readonly ArchiveRescue archive = new ArchiveRescue();
    public EscapeEnding Ending { get; private set; }
    public bool ArchiveAvailable => Level.Number == OutpostLevel.Count && GateOpen && ActiveRobot == 0 && InRange && !Complete;
    public string ArchiveProgress => archive.Progress;
    public bool ArchiveRecovered => archive.Recovered;

    public void TuneArchive(bool high)
    {
        if (!ArchiveAvailable) return;
        archive.Tune(high);
        Status = archive.Recovered ? "Archive recovered. Take the recording to the exit."
            : $"Archive signal {archive.Progress}. Tune with 1 and 2, or leave through the exit.";
    }

    public bool GateOpen { get; private set; }
    public bool Complete { get; private set; }
    public Vector2 Position => robots[ActiveRobot];
    public string Status { get; private set; } = "Collect berth cells, then press E at the crew lift to visit the satellite deck for more cells.";

    public Delivery(int level = 1)
    {
        Level = new OutpostLevel(level);
        podPoints = new Vector2[ButtonCount];
        for (int i = 0; i < podPoints.Length; i++)
            podPoints[i] = CalculatePodPoint(Level.Number, i, ButtonCount, SatelliteCenter);
        collected = new bool[TotalCells];
        robots = Level.Twin ? new[] { new Vector2(105, 215), new Vector2(105, 320) }
            : new[] { new Vector2(105, 260) };
        Lights = Level.InitialLights;
        if (Level.SwitchCount > 0)
            Status = Level.Twin ? "Tab switches robots. Panels A and B unlock the opposite chamber."
                : "Light every panel to unlock the security door.";
    }

    public Vector2 CellPosition(int index) => SatelliteCell(index) ? SatelliteCenter + new Vector2(0,index == Level.Cells.Length ? -33 : 33) : Level.Cells[index];
    public bool CellCollected(int index) => collected[index];
    public bool InRange => Vector2.DistanceSquared(Position, RelayPoint) <= RelayRange * RelayRange;

    public void SwitchRobot()
    {
        if (LiftProgress < 1 || Deck != 0 || Terminal || !Level.Twin || Complete)
            return;

        ActiveRobot = 1 - ActiveRobot;
        Status = ActiveRobot == 0 ? "Atlas online. Upper chamber." : "Ember online. Lower chamber.";
    }

    public void Jump()
    {
        if (Complete || LiftProgress < 1)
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

        if (LiftProgress < 1)
        {
            LiftProgress = System.Math.Min(1, LiftProgress + seconds / 1.15f);
            return;
        }
        if (Terminal) return;
        if (Deck > 0)
        {
            Vector2 next = Position + direction * (195f * seconds);
            Vector2 step = new Vector2(next.X, Position.Y);
            if (OnCrewDeck(step)) robots[0] = step;
            step = new Vector2(Position.X,next.Y);
            if (OnCrewDeck(step)) robots[0] = step;
            if (Deck == 1 && PodOnline)
                for (int i=Level.Cells.Length;i<TotalCells;i++)
                    if (!collected[i] && Vector2.DistanceSquared(Position,CellPosition(i)) < 24*24)
                    {
                        collected[i] = true;
                        CollectedCount++;
                        Status = $"{Satellite} cell secured. Return by the bridge.";
                    }
            return;
        }
        MoveRobot(ActiveRobot, direction, seconds);
        if (Mirror && !Complete)
            MoveRobot(1 - ActiveRobot, new Vector2(direction.X, -direction.Y), seconds);
    }

    private void MoveRobot(int robot, Vector2 direction, float seconds)
    {
        Vector2 position = robots[robot];
        Vector2 target = position + direction * (195f * seconds);
        target = Vector2.Clamp(target, new Vector2(37, 125), new Vector2(763, 407));
        // Check both axes separately so the courier slides along the barrier.
        float x = Blocked(robot, target.X, position.Y) ? position.X : target.X;
        float y = Blocked(robot, x, target.Y) ? position.Y : target.Y;
        robots[robot] = new Vector2(x, y);

        for (int index = 0; index < Level.Cells.Length; index++)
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
            if (Level.Number == OutpostLevel.Count) Ending = archive.Finish();
            Status = Level.Number == OutpostLevel.Count
                ? "All deliveries complete. Press R to replay the campaign."
                : "Sector clear. Press Enter to continue.";
        }
    }

    public void Activate()
    {
        if (Complete)
            return;

        if (LiftProgress < 1) return;
        if (Terminal) { Terminal = false; Digits = 0; return; }
        if (ActiveRobot == 0 && Near(Lift))
        {
            LiftFrom = Deck;
            LiftProgress = 0;
            Deck = (Deck + 1) % (TopDeck + 1);
            Mirror = false;
            Status = Deck == 0
                ? "Main deck. Missing cells? Press E at the lift to visit the satellite deck."
                : Deck == 1
                    ? "Satellite deck: follow the west bridge for the remaining cells. Press E at the lift to return."
                    : "Observation deck: inspect the crew desk. Press E at the lift to return.";
            return;
        }
        if (Deck > 0)
        {
            if (Deck == 1 && !PodOnline)
                for (int i=0;i<ButtonCount;i++)
                    if (Near(PodPoint(i)))
                    {
                        if (i == NextButton) ButtonStep++;
                        else ButtonStep = 0;
                        Status = PodOnline ? "Power rack open. Collect the satellite cells." : $"Trace the lit circuit to switch {(char)('A'+NextButton)}.";
                        return;
                    }
            if (Deck == 1 && Near(SatelliteCenter))
                Status = Level.Number != 1 ? $"{Satellite} register: reserve power is routed through the local switch bank." : "Seed vault: the last tray holds alien seeds. Ember quietly leaves the grow lights on.";
            if (Near(Desk)) { Notes |= 1 << (Deck - 1); Status = Paper(Deck); }
            return;
        }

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
        else if (Level.Number >= 3 && Notes != (1 << TopDeck) - 1)
            Status = "Missing crew slips. Take Atlas to the lift beside the berth.";
        else if (Level.Number >= 3 && !Authorized)
        {
            Terminal = true;
            Digits = 0;
            Status = "Enter the crew seals in order.";
        }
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
            int solution = FirstSolution(outstanding);
            for (int index = 0; index < Level.SwitchCount; index++)
            {
                if ((solution & (1 << index)) != 0)
                {
                    string robot = !Level.Twin ? "" : index % 2 == 0 ? " with Atlas" : " with Ember";
                    return $"Try panel {(char)('A' + index)}{robot}. Its label shows what it flips.";
                }
            }
        }

        if (CollectedCount < TotalCells)
            return CollectedCount >= Level.Cells.Length && !PodOnline ? "Take Atlas up one deck, then cross the west bridge and follow the lit switches." : Level.Twin ? "Check both chambers for cells. Space jumps over low rails."
                : "Walk over each floating power cell. Check both sides of the barriers.";
        return GateOpen ? "Take Atlas through the final gate to the exit." : "Bring Atlas to the relay and press E.";
    }

    private int FirstSolution(int outstanding)
    {
        for (int mask = 1; mask <= Level.Goal; mask++)
        {
            int changes = 0;
            for (int index = 0; index < Level.SwitchCount; index++)
                if ((mask & (1 << index)) != 0) changes ^= Level.Effect(index);
            if (changes == outstanding) return mask;
        }
        return 0;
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
