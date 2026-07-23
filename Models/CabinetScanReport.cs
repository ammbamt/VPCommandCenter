namespace VisualPinball.CommandCenter;

public sealed class CabinetScanReport
{
    public int FoundComponentCount { get; init; }
    public int TotalComponentCount { get; init; }
    public int HealthScore { get; init; }

    public bool DatabaseFound { get; init; }
    public bool PopperFound { get; init; }
    public bool VpxFound { get; init; }
    public bool TablesFound { get; init; }
    public bool MediaFound { get; init; }
    public bool VPinMameFound { get; init; }
    public bool B2SFound { get; init; }
    public bool DofFound { get; init; }

    public IReadOnlyList<string> Messages { get; init; } = Array.Empty<string>();
}
