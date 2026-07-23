namespace VisualPinball.CommandCenter;

public sealed class HealthReport
{
    public DateTime ScanTimeUtc { get; init; }
    public int OverallScore { get; init; }
    public string Status { get; init; } = string.Empty;
    public IReadOnlyList<HealthCategoryResult> Categories { get; init; } =
        Array.Empty<HealthCategoryResult>();
    public IReadOnlyList<HealthFinding> Findings { get; init; } =
        Array.Empty<HealthFinding>();

    public int HealthyCount =>
        Findings.Count(f => f.Severity == HealthSeverity.Healthy);

    public int AttentionCount =>
        Findings.Count(f =>
            f.Severity is HealthSeverity.Warning or HealthSeverity.Critical);
}
