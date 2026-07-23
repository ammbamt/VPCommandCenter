namespace VisualPinball.CommandCenter;

public sealed class HealthSnapshot
{
    public DateTime ScanTimeUtc { get; init; }
    public int Score { get; init; }
    public int HealthyCount { get; init; }
    public int AttentionCount { get; init; }
}
