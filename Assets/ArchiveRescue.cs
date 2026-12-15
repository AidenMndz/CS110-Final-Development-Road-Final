public enum EscapeEnding { InProgress, Evacuated, ArchiveRecovered }

public sealed class ArchiveRescue
{
    private const string Signal = "010011";
    private int decoded;
    public bool Recovered => decoded == Signal.Length;
    public string Progress => $"{decoded}/{Signal.Length}";

    public void Tune(bool high)
    {
        if (Recovered) return;
        decoded = Signal[decoded] == (high ? '1' : '0') ? decoded + 1 : high ? 0 : 1;
    }

    public EscapeEnding Finish() => Recovered ? EscapeEnding.ArchiveRecovered : EscapeEnding.Evacuated;
}
