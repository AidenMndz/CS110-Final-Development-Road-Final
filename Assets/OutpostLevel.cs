using System;
using System.Numerics;

public sealed class OutpostLevel
{
    public const int Count = 20;
    private static readonly string[] Names =
    {
        "First Delivery", "Security Checkpoint", "Maintenance Passage", "Split Circuit",
        "Crossed Wires", "Cargo Maze", "Signal Junction", "Power Grid",
        "Security Override", "Blackout Protocol", "Second Signal", "Remote Access",
        "Maintenance Hop", "Mutual Interlock", "Signal Echo", "Twin Vaults",
        "Crossfeed", "Double Back", "Cascade Lock", "Final Handshake"
    };

    private static readonly Vector2[] Switches =
    {
        new Vector2(135, 175), new Vector2(291, 335), new Vector2(435, 165),
        new Vector2(291, 175), new Vector2(435, 348)
    };

    private static readonly Vector2[] TwinPanels =
    {
        new Vector2(150, 167), new Vector2(150, 350),
        new Vector2(390, 155), new Vector2(390, 350),
        new Vector2(445, 212), new Vector2(445, 395),
        new Vector2(445, 145), new Vector2(445, 300)
    };

    public bool Twin => Number >= 11;
    public Barrier[] RemoteDoors { get; } = Array.Empty<Barrier>();
    public Barrier[] Hurdles { get; } = Array.Empty<Barrier>();
    public Vector2 RelayPoint => Twin ? new Vector2(487, 225) : Delivery.Relay;
    public int Number { get; }
    public string Name => Names[Number - 1];
    public int SwitchCount { get; }
    public int Goal => (1 << SwitchCount) - 1;
    public int InitialLights { get; }
    public Vector2[] Cells { get; }
    public Barrier[] Walls { get; }
    public Barrier[] SecurityDoor { get; }
    private readonly int[] effects;

    public OutpostLevel(int number)
    {
        if (number < 1 || number > Count)
            throw new ArgumentOutOfRangeException(nameof(number));

        Number = number;
        if (number == 1)
        {
            Cells = new[] { new Vector2(195, 165), new Vector2(309, 355), new Vector2(434, 175) };
            Walls = Array.Empty<Barrier>();
            SecurityDoor = Array.Empty<Barrier>();
            effects = Array.Empty<int>();
            return;
        }

        if (Twin)
        {
            SwitchCount = number <= 12 ? 2 : number <= 14 ? 4 : number <= 16 ? 5
                : number <= 18 ? 6 : number == 19 ? 7 : 8;
            effects = new int[SwitchCount];
            for (int index = 0; index < SwitchCount; index++)
            {
                effects[index] = 1 << index;
                if (number >= 14 && index + 2 < SwitchCount)
                    effects[index] |= 1 << (index + 2);
                int crossLink = 3 + (number % 3);
                if (number >= 17 && index + crossLink < SwitchCount)
                    effects[index] |= 1 << (index + crossLink);
            }

            InitialLights = number == 12 ? 0 : Goal;
            if (number != 12)
            {
                for (int index = 0; index < SwitchCount; index++)
                    InitialLights ^= effects[index];
            }
            Cells = new[]
            {
                new Vector2(244, number % 2 == 0 ? 145 : 222),
                new Vector2(607, 166),
                new Vector2(607, number % 2 == 0 ? 385 : 320)
            };
            Walls = new[] { new Barrier(24, 251, 752, 18) };
            RemoteDoors = new[] { new Barrier(318, 110, 16, 141), new Barrier(318, 269, 16, 152) };
            SecurityDoor = new[] { new Barrier(524, 110, 16, 0), new Barrier(524, 110, 16, 311) };
            Hurdles = number < 13 ? Array.Empty<Barrier>() : number < 16
                ? new[] { new Barrier(207, 110, 14, 141) }
                : number < 19 ? new[] { new Barrier(207, 110, 14, 141), new Barrier(207, 269, 14, 152) }
                : new[] { new Barrier(207, 110, 14, 141), new Barrier(207, 269, 14, 152), new Barrier(575, 269, 14, 152) };
            return;
        }

        SwitchCount = number == 2 ? 1 : number <= 4 ? 2 : number <= 6 ? 3 : number <= 8 ? 4 : 5;
        effects = new int[SwitchCount];
        for (int index = 0; index < SwitchCount; index++)
        {
            effects[index] = 1 << index;
            if (number >= 4 && index + 1 < SwitchCount)
                effects[index] |= 1 << (index + 1);
            if (number >= 7 && index + 2 < SwitchCount)
                effects[index] |= 1 << (index + 2);
        }

        // Start from all lights on and apply a chosen set of switches in reverse.
        // Each switch toggles itself, so reversing the same set restores the goal.
        int scramble = number <= 3 ? Goal : number == 5 || number == 7 ? Goal - 2 : Goal;
        InitialLights = Goal;
        for (int index = 0; index < SwitchCount; index++)
        {
            if ((scramble & (1 << index)) != 0)
                InitialLights ^= effects[index];
        }

        Cells = new[]
        {
            new Vector2(169, number % 2 == 0 ? 355 : 223),
            new Vector2(313, number >= 5 ? 221 : 375),
            new Vector2(572, number % 2 == 0 ? 175 : 345)
        };

        float firstEnd = number >= 8 ? 357 : number >= 5 ? 332 : 291;
        float secondStart = number >= 9 ? 181 : number >= 6 ? 204 : 245;
        Walls = number == 2
            ? new[] { new Barrier(230, 110, 18, 181) }
            : new[]
            {
                new Barrier(230, 110, 18, firstEnd - 110),
                new Barrier(360, secondStart, 18, 421 - secondStart)
            };

        float doorTop = number >= 8 ? 235 : 212;
        float doorBottom = number >= 8 ? 285 : 308;
        SecurityDoor = new[]
        {
            new Barrier(524, 110, 16, doorTop - 110),
            new Barrier(524, doorTop, 16, doorBottom - doorTop),
            new Barrier(524, doorBottom, 16, 421 - doorBottom)
        };
    }

    public Vector2 SwitchPosition(int index) => Twin ? TwinPanels[index] : Switches[index];
    public int Effect(int index) => effects[index];
}

public readonly struct Barrier
{
    public readonly float X;
    public readonly float Y;
    public readonly float Width;
    public readonly float Height;

    public Barrier(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public bool Blocks(float x, float y, float margin)
    {
        return x > X - margin && x < X + Width + margin
            && y > Y - margin && y < Y + Height + margin;
    }
}
