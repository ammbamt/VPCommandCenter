namespace VisualPinball.CommandCenter;

public sealed class HealthFinding
{
    public string Category { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public string Recommendation { get; init; } = string.Empty;
    public HealthSeverity Severity { get; init; }
    public int ScoreImpact { get; init; }

    public string StatusIcon => Severity switch
    {
        HealthSeverity.Healthy => "✓",
        HealthSeverity.Information => "i",
        HealthSeverity.Warning => "!",
        HealthSeverity.Critical => "×",
        _ => "•"
    };

    public string StatusText => Severity switch
    {
        HealthSeverity.Healthy => "HEALTHY",
        HealthSeverity.Information => "INFORMATION",
        HealthSeverity.Warning => "ATTENTION",
        HealthSeverity.Critical => "CRITICAL",
        _ => "UNKNOWN"
    };
}
