using System;
using System.Numerics;

var game = new Delivery();
Check(game.Status.Contains("satellite deck") && game.Status.Contains("press E"), "First-time players are told the lift reaches the satellite deck");
game.Activate();
Check(!game.GateOpen && game.Status.StartsWith("Out of range"), "Reject activation from spawn");
Walk(Delivery.Relay);
game.Activate();
Check(!game.GateOpen && game.Status.Contains("4 more"), "Require all cells");
for (int i = 0; i < game.Level.Cells.Length; i++)
{
    Walk(game.CellPosition(i));
    game.Move(Vector2.Zero, 0.05f);
    Check(game.CollectedCount == i + 1, $"Collect cell {i + 1} once");
}
Walk(game.Lift);
game.Activate();
Check(game.Deck == 1 && game.Status.Contains("Satellite deck") && game.Status.Contains("remaining cells"), "Lift explains where to find remaining cells");
ServicePod();
Walk(game.Lift);
game.Activate();
Walk(new Vector2(595, 260));
for (int i = 0; i < 20; i++)
    game.Move(Vector2.UnitX, 0.05f);
Check(game.Position.X <= 612 && !game.Complete, "Closed gate blocks exit");
Walk(Delivery.Relay);
game.Activate();
Check(game.GateOpen, "Restored relay opens gate");
game.Activate();
Check(game.GateOpen && game.Status.Contains("already open"), "Repeat activation keeps gate open");
Walk(new Vector2(710, 260));
var finish = game.Position;
game.Move(Vector2.UnitX, 0.05f);
Check(game.Complete && game.Position == finish, "Exit ends delivery and stops movement");
game = new Delivery();
Check(game.CollectedCount == 0 && !game.Complete && !game.GateOpen, "Restart clears mission state");

void ServicePod()
{
    Walk(new Vector2(62,180));
    Walk(game.SatelliteCenter);
    Walk(game.CellPosition(game.Level.Cells.Length));
    Check(!game.CellCollected(game.Level.Cells.Length), "Satellite rack stays locked before switching");
    Walk(game.PodPoint((game.NextButton+1)%game.ButtonCount));
    game.Activate();
    for (int i=0;i<game.ButtonCount;i++)
    {
        Walk(game.PodPoint(game.NextButton));
        game.Activate();
    }
    Check(game.PodOnline, $"Sector {game.Level.Number} powers its satellite");
    for(int i=game.Level.Cells.Length;i<game.TotalCells;i++) Walk(game.CellPosition(i));
    Walk(game.SatelliteCenter);
    Walk(new Vector2(62,180));
}

void Walk(Vector2 target)
{
    for (int step = 0; step < 200; step++)
    {
        Vector2 remaining = target - game.Position;
        if (remaining.LengthSquared() < 0.01f || game.Complete)
            return;
        game.Move(Vector2.Normalize(remaining), Math.Min(0.05f, remaining.Length() / 195f));
    }
    throw new Exception($"Couldn't reach {target}");
}

var archive = new ArchiveRescue();
Check(archive.Finish() == EscapeEnding.Evacuated, "Leaving without decoding evacuates without the archive");
foreach (char tone in "011") archive.Tune(tone == '1');
Check(!archive.Recovered, "An incorrect tone does not recover the archive");
foreach (char tone in "010011") archive.Tune(tone == '1');
Check(archive.Recovered && archive.Finish() == EscapeEnding.ArchiveRecovered, "Decoding the six-tone signal produces the recovered archive ending");
archive.Tune(false);
Check(archive.Recovered, "Tuning after recovery preserves the archive");

void Check(bool condition, string label)
{
    if (!condition)
        throw new Exception(label);
    Console.WriteLine("PASS " + label);
}

for (int number = 2; number <= 10; number++)
{
    game = new Delivery(number);
    {
        Walk(game.Lift);
        for (int deck = 1; deck <= game.TopDeck; deck++)
        {
            game.Activate();
            Check(game.Deck == deck, $"Level {number} reaches deck {deck + 1}");
            if (deck == 1) ServicePod();
            Walk(game.Desk);
            game.Activate();
            Walk(game.Lift);
        }
        game.Activate();
    }
    var level = game.Level;
    Check(!game.SecurityOpen && game.Lights != level.Goal, $"Level {number} starts locked");

    Route(new Vector2(500, 260));
    for (int step = 0; step < 12; step++)
        game.Move(Vector2.UnitX, 0.05f);
    Check(game.Position.X <= 511, $"Level {number} blocks the secured cell");

    int solution = 0;
    for (int candidate = 1; candidate <= level.Goal; candidate++)
    {
        int lights = level.InitialLights;
        for (int panel = 0; panel < level.SwitchCount; panel++)
        {
            if ((candidate & (1 << panel)) != 0)
                lights ^= level.Effect(panel);
        }
        if (lights == level.Goal)
        {
            solution = candidate;
            break;
        }
    }
    Check(solution != 0, $"Level {number} has a valid switch solution");

    for (int panel = 0; panel < level.SwitchCount; panel++)
    {
        if ((solution & (1 << panel)) == 0)
            continue;
        Route(level.SwitchPosition(panel));
        int previousLights = game.Lights;
        game.Activate();
        Check(game.Lights == (previousLights ^ level.Effect(panel)), $"Level {number} panel {(char)('A' + panel)} has the displayed effect");
    }

    Check(game.SecurityOpen && game.Lights == level.Goal, $"Level {number} opens security after all lights turn on");
    Route(game.CellPosition(0));
    Route(game.CellPosition(1));
    Route(game.CellPosition(2));
    Route(Delivery.Relay);
    game.Activate();
    if (game.Terminal)
    {
        game.EnterSeal(game.Stamp(0) % 3 + 1);
        Check(game.Digits == 0, "Wrong seal resets terminal");
        for (int slot = 0; slot < 3; slot++) game.EnterSeal(game.Stamp(slot));
    }
    Check(game.GateOpen && game.CollectedCount == game.TotalCells, $"Level {number} powers the relay");
    Route(new Vector2(710, 260));
    Check(game.Complete, $"Level {number} is playable from spawn to exit");
}

void Route(Vector2 target)
{
    int currentZone = Zone(game.Position.X);
    int targetZone = Zone(target.X);
    float[] crossings = { 240, 369, 532 };
    float[] lanes = { 391, 150, 260 };
    while (currentZone != targetZone)
    {
        int direction = Math.Sign(targetZone - currentZone);
        int crossing = direction > 0 ? currentZone : currentZone - 1;
        float boundary = crossings[crossing];
        float lane = lanes[crossing];
        Walk(new Vector2(game.Position.X, lane));
        Walk(new Vector2(boundary + 32 * direction, lane));
        currentZone += direction;
    }
    Walk(target);
}

int Zone(float x) => x < 240 ? 0 : x < 369 ? 1 : x < 532 ? 2 : 3;

for (int number = 11; number <= OutpostLevel.Count; number++)
{
    PlayTwin(number, false);
}
PlayTwin(OutpostLevel.Count, true);

void PlayTwin(int number, bool recoverArchive)
{
    game = new Delivery(number);
    {
        Walk(game.Lift);
        for (int deck = 1; deck <= game.TopDeck; deck++)
        {
            game.Activate();
            Check(game.Deck == deck, $"Level {number} reaches deck {deck + 1}");
            if (deck == 1) ServicePod();
            Walk(game.Desk);
            game.Activate();
            Walk(game.Lift);
        }
        game.Activate();
    }
    var level = game.Level;
    Check(level.Twin && !game.RemoteOpen(0) && !game.RemoteOpen(1), $"Level {number}: two sealed chambers");
    Vector2 otherStart = game.RobotPosition(1);
    for (int i = 0; i < 15; i++)
        game.Move(Vector2.UnitY, 0.05f);
    Check(game.Position.Y <= 238 && game.RobotPosition(1) == otherStart, $"Level {number}: partition blocks crossover");

    Walk(level.SwitchPosition(0));
    game.Activate();
    Check(game.RemoteOpen(1) && !game.RemoteOpen(0), $"Level {number}: Atlas opens Ember's door");
    var atlasPosition = game.Position;
    game.SwitchRobot();
    Check(game.Position == otherStart && game.RobotPosition(0) == atlasPosition, $"Level {number}: robot switch preserves position");
    Walk(level.SwitchPosition(1));
    game.Activate();
    Check(game.RemoteOpen(0), $"Level {number}: Ember opens Atlas's door");

    if (level.Hurdles.Length > 0)
    {
        game.SwitchRobot();
        Walk(new Vector2(193, game.Position.Y));
        game.Move(Vector2.UnitX, 0.05f);
        Check(game.Position.X <= 194, $"Level {number}: upper rail blocks a grounded robot");
    }

    for (int panel = 2; panel < level.SwitchCount; panel++)
    {
        Select(panel % 2);
        AcrossChamber(level.SwitchPosition(panel));
        game.Activate();
    }
    Check(game.SecurityOpen && game.Lights == level.Goal, $"Level {number}: all linked lights unlock the vault");

    for (int cell = 0; cell < game.Level.Cells.Length; cell++)
    {
        Vector2 position = game.CellPosition(cell);
        Select(position.Y < 260 ? 0 : 1);
        AcrossChamber(position);
    }
    Check(game.CollectedCount == game.TotalCells, $"Level {number}: recover cells from both rooms");

    Select(0);
    AcrossChamber(game.RelayPoint);
    game.Activate();
    if (game.Terminal)
    {
        game.EnterSeal(game.Stamp(0) % 3 + 1);
        Check(game.Digits == 0, "Wrong seal resets terminal");
        for (int slot = 0; slot < 3; slot++) game.EnterSeal(game.Stamp(slot));
    }
    Check(game.GateOpen, $"Level {number}: Atlas powers the exit");
    if (number == OutpostLevel.Count)
    {
        Check(game.ArchiveAvailable, "Final relay enables archive tuning");
        if (recoverArchive)
            foreach (char tone in "010011") game.TuneArchive(tone == '1');
    }
    AcrossChamber(new Vector2(710, 235));
    if (number == OutpostLevel.Count)
        Check(game.Ending == (recoverArchive ? EscapeEnding.ArchiveRecovered : EscapeEnding.Evacuated),
            recoverArchive ? "Final exit records archive recovery" : "Final exit records evacuation without archive");
    Check(game.Complete, $"Level {number}: campaign puzzle clears");
}

void Select(int robot)
{
    if (game.ActiveRobot != robot)
        game.SwitchRobot();
}

void AcrossChamber(Vector2 target)
{
    float currentY = game.Position.Y;
    foreach (Barrier hurdle in game.Level.Hurdles)
    {
        if (currentY < hurdle.Y || currentY > hurdle.Y + hurdle.Height)
            continue;
        bool east = game.Position.X <= hurdle.X - 13 && target.X >= hurdle.X + hurdle.Width + 13;
        bool west = game.Position.X >= hurdle.X + hurdle.Width + 13 && target.X <= hurdle.X - 13;
        if (!east && !west)
            continue;
        float low = hurdle.X - 14;
        float high = hurdle.X + hurdle.Width + 14;
        Walk(new Vector2(east ? low : high, currentY));
        game.Jump();
        for (int step = 0; step < 3; step++)
            game.Move(Vector2.Zero, 0.05f);
        Walk(new Vector2(east ? high : low, currentY));
        for (int step = 0; step < 18; step++)
            game.Move(Vector2.Zero, 0.05f);
    }

    // Align with the main gate before crossing it.
    if (target.X >= 675)
        Walk(new Vector2(game.Position.X, target.Y));
    Walk(target);
}

game = new Delivery(12);
Vector2 atlasStart = game.RobotPosition(0);
Vector2 emberStart = game.RobotPosition(1);
game.ToggleMirror();
game.Move(new Vector2(0.6f, -0.8f), 0.05f);
Vector2 atlasMoved = game.RobotPosition(0) - atlasStart;
Vector2 emberMoved = game.RobotPosition(1) - emberStart;
Check(Math.Abs(atlasMoved.X - emberMoved.X) < 0.001f && Math.Abs(atlasMoved.Y + emberMoved.Y) < 0.001f,
    "Mirror reflects movement across the partition");
game.Jump();
game.Move(Vector2.Zero, 0.05f);
Check(game.RobotHeight(0) > 0 && game.RobotHeight(1) > 0, "Mirror sends the jump command to both robots");
game.ToggleMirror();
emberStart = game.RobotPosition(1);
game.Move(Vector2.UnitX, 0.05f);
Check(game.RobotPosition(1) == emberStart, "Mirror off stops steering the inactive robot");

game = new Delivery(1);
Walk(game.Lift);
game.Activate();
Walk(new Vector2(62,180));
Walk(new Vector2(-160,180));
for (int i=0; i<20; i++) game.Move(Vector2.UnitY,0.05f);
Check(game.Position.Y <= 203, "Skybridge glazing contains Atlas");
Walk(new Vector2(-160,180));
Walk(game.SatelliteCenter);
game.Activate();
Check(game.Status.Contains("alien seeds"), "Seed vault register can be inspected");
Walk(new Vector2(62,180));
Walk(game.Lift);
game.Activate();
Check(game.Deck == 0, "Return from the satellite to the main deck");

Check(ProfileValidation.Range(-7, 0, OutpostLevel.Count) == 0, "Invalid negative progress clamps to zero");
Check(ProfileValidation.Range(999, 0, OutpostLevel.Count) == OutpostLevel.Count, "Excess progress clamps to campaign length");
Check(ProfileValidation.Range(-1, 0, 3) == 0 && ProfileValidation.Range(99, 0, 3) == 3, "Invalid cosmetic indexes clamp");
Check(ProfileValidation.Unit(float.NaN, 0.75f) == 0.75f, "NaN preference uses safe default");
Check(ProfileValidation.Unit(float.PositiveInfinity, 0.5f) == 0.5f && ProfileValidation.Unit(float.NegativeInfinity, 0.5f) == 0.5f, "Infinite preferences use safe default");
Check(ProfileValidation.Unit(-2, 0.5f) == 0 && ProfileValidation.Unit(2, 0.5f) == 1, "Out-of-range color values clamp");

for (int level = 1; level <= OutpostLevel.Count; level++)
{
    var delivery = new Delivery(level);
    for (int index = 0; index < delivery.ButtonCount; index++)
    {
        double angle = level * 0.31 + index * 2 * Math.PI / delivery.ButtonCount;
        var expected = delivery.SatelliteCenter + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 73;
        Check(delivery.PodPoint(index) == expected, $"Level {level} cached satellite button {index} matches geometry");
    }
}
