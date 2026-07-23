namespace VisualPinball.CommandCenter;

public sealed class PerformanceSessionSnapshot
{
    public DateTime TimestampUtc { get; init; }
    public TimeSpan Elapsed { get; init; }
    public double CpuPercent { get; init; }
    public double MemoryMegabytes { get; init; }
}
