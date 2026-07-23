namespace VisualPinball.CommandCenter;

public sealed class HealthCategoryResult
{
    public string Name { get; init; } = string.Empty;
    public int Score { get; init; }
    public int Weight { get; init; }
    public string Summary { get; init; } = string.Empty;
}
