namespace VisualPinball.CommandCenter;

public sealed class PerformanceSessionResult
{
    public string Mode { get; init; } = string.Empty;
    public string TableName { get; init; } = string.Empty;
    public string ProcessName { get; init; } = string.Empty;
    public DateTime StartedUtc { get; init; }
    public DateTime EndedUtc { get; init; }
    public IReadOnlyList<PerformanceSessionSnapshot> Samples { get; init; } =
        Array.Empty<PerformanceSessionSnapshot>();

    public TimeSpan Duration => EndedUtc - StartedUtc;
    public double AverageCpu =>
        Samples.Count == 0 ? 0 : Samples.Average(x => x.CpuPercent);
    public double PeakCpu =>
        Samples.Count == 0 ? 0 : Samples.Max(x => x.CpuPercent);
    public double AverageMemory =>
        Samples.Count == 0 ? 0 : Samples.Average(x => x.MemoryMegabytes);
    public double PeakMemory =>
        Samples.Count == 0 ? 0 : Samples.Max(x => x.MemoryMegabytes);
}
