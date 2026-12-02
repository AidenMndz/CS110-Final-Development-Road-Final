using System;
using System.Numerics;

var game = new Delivery();
game.Activate();
Check(!game.GateOpen && game.Status.StartsWith("Out of range"), "Reject activation from spawn");
Walk(Delivery.Relay);
game.Activate();
Check(!game.GateOpen && game.Status.Contains("3 more"), "Require all cells");
for (int i = 0; i < game.TotalCells; i++)
{
    Walk(game.CellPosition(i));
    game.Move(Vector2.Zero, 0.05f);
    Check(game.CollectedCount == i + 1, $"Collect cell {i + 1} once");
}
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

void Walk(Vector2 target)
{
    for (int step = 0; step < 200; step++)
    {
        Vector2 remaining = target - game.Position;
        if (remaining.LengthSquared() < 0.01f || game.Complete)
            return;
        game.Move(Vector2.Normalize(remaining), Math.Min(0.05f, remaining.Length() / 240f));
    }
    throw new Exception($"Couldn't reach {target}");
}

void Check(bool condition, string label)
{
    if (!condition)
        throw new Exception(label);
    Console.WriteLine("PASS " + label);
}
