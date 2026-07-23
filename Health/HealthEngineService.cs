using System.IO;

namespace VisualPinball.CommandCenter;

public sealed class HealthEngineService
{
    public HealthReport Evaluate(
        CabinetPaths paths,
        CabinetScanReport scan,
        DashboardStats? stats)
    {
        var findings = new List<HealthFinding>();

        AddComponentFinding(
            findings,
            "DATABASE",
            "Popper database",
            scan.DatabaseFound,
            true,
            scan.DatabaseFound
                ? $"Connected to {Path.GetFileName(paths.DatabasePath)}."
                : "PUPDatabase.db was not found.",
            "Select the active PUPDatabase.db file in the Game Library.");

        AddComponentFinding(
            findings,
            "SOFTWARE",
            "PinUP Popper",
            scan.PopperFound,
            true,
            scan.PopperFound
                ? "PinUPSystem folder detected."
                : "PinUP Popper was not detected.",
            "Locate the PinUPSystem folder in Scanner & Tools.");

        AddComponentFinding(
            findings,
            "SOFTWARE",
            "Visual Pinball X",
            scan.VpxFound,
            true,
            scan.VpxFound
                ? "Visual Pinball X executable detected."
                : "VPinballX.exe was not detected.",
            "Locate the Visual Pinball installation or install VPX.");

        AddComponentFinding(
            findings,
            "CONTENT",
            "Tables folder",
            scan.TablesFound,
            true,
            scan.TablesFound
                ? "The Visual Pinball Tables folder is available."
                : "The Tables folder was not detected.",
            "Set the active Tables folder in Scanner & Tools.");

        AddComponentFinding(
            findings,
            "MEDIA",
            "Popper media",
            scan.MediaFound,
            true,
            scan.MediaFound
                ? "POPMedia folder detected."
                : "The POPMedia folder was not detected.",
            "Locate the POPMedia folder before running media audits.");

        AddComponentFinding(
            findings,
            "SOFTWARE",
            "VPinMAME",
            scan.VPinMameFound,
            false,
            scan.VPinMameFound
                ? "VPinMAME folder detected."
                : "VPinMAME was not detected.",
            "Locate VPinMAME if this cabinet uses ROM-based VPX tables.");

        AddComponentFinding(
            findings,
            "DISPLAY",
            "B2S Server",
            scan.B2SFound,
            false,
            scan.B2SFound
                ? "B2S Server detected."
                : "B2S Server was not detected.",
            "Locate or install B2S Server for backglass support.");

        AddComponentFinding(
            findings,
            "CONTROLLERS",
            "DirectOutput Framework",
            scan.DofFound,
            false,
            scan.DofFound
                ? "DOF detected."
                : "DOF was not detected.",
            "Locate DOF if the cabinet uses contactors, lights, or toys.");

        if (stats is not null)
        {
            findings.Add(new HealthFinding
            {
                Category = "DATABASE",
                Title = "Game library",
                Detail = stats.GameCount > 0
                    ? $"{stats.GameCount:N0} games are available; {stats.VisibleGameCount:N0} are visible."
                    : "The Games table contains no entries.",
                Recommendation = stats.GameCount > 0
                    ? "No action required."
                    : "Verify that the selected database is the active Popper database.",
                Severity = stats.GameCount > 0
                    ? HealthSeverity.Healthy
                    : HealthSeverity.Critical,
                ScoreImpact = stats.GameCount > 0 ? 0 : 12
            });

            findings.Add(new HealthFinding
            {
                Category = "DATABASE",
                Title = "Emulator configuration",
                Detail = stats.EmulatorCount > 0
                    ? $"{stats.EmulatorCount:N0} emulator configurations detected."
                    : "No emulator configuration was detected.",
                Recommendation = stats.EmulatorCount > 0
                    ? "No action required."
                    : "Review Popper emulator configuration.",
                Severity = stats.EmulatorCount > 0
                    ? HealthSeverity.Healthy
                    : HealthSeverity.Warning,
                ScoreImpact = stats.EmulatorCount > 0 ? 0 : 5
            });
        }

        var categories = BuildCategories(findings);
        int weightedScore = CalculateWeightedScore(categories);

        return new HealthReport
        {
            ScanTimeUtc = DateTime.UtcNow,
            OverallScore = weightedScore,
            Status = GetStatus(weightedScore),
            Categories = categories,
            Findings = findings
                .OrderByDescending(f => f.Severity)
                .ThenBy(f => f.Category)
                .ThenBy(f => f.Title)
                .ToArray()
        };
    }

    private static void AddComponentFinding(
        ICollection<HealthFinding> findings,
        string category,
        string title,
        bool found,
        bool required,
        string detail,
        string recommendation)
    {
        findings.Add(new HealthFinding
        {
            Category = category,
            Title = title,
            Detail = detail,
            Recommendation = found ? "No action required." : recommendation,
            Severity = found
                ? HealthSeverity.Healthy
                : required
                    ? HealthSeverity.Critical
                    : HealthSeverity.Warning,
            ScoreImpact = found ? 0 : required ? 12 : 4
        });
    }

    private static IReadOnlyList<HealthCategoryResult> BuildCategories(
        IReadOnlyCollection<HealthFinding> findings)
    {
        var definitions = new[]
        {
            new { Name = "SOFTWARE", Weight = 22 },
            new { Name = "DATABASE", Weight = 20 },
            new { Name = "CONTENT", Weight = 15 },
            new { Name = "MEDIA", Weight = 18 },
            new { Name = "DISPLAY", Weight = 10 },
            new { Name = "CONTROLLERS", Weight = 10 },
            new { Name = "PERFORMANCE", Weight = 5 }
        };

        return definitions.Select(definition =>
        {
            var categoryFindings = findings
                .Where(f => f.Category == definition.Name)
                .ToArray();

            int deduction = categoryFindings.Sum(f => f.ScoreImpact);
            int score = categoryFindings.Length == 0
                ? 100
                : Math.Clamp(100 - deduction, 0, 100);

            string summary = categoryFindings.Length == 0
                ? "No checks are available in this category yet."
                : $"{categoryFindings.Count(f => f.Severity == HealthSeverity.Healthy)} healthy, " +
                  $"{categoryFindings.Count(f => f.Severity is HealthSeverity.Warning or HealthSeverity.Critical)} need attention";

            return new HealthCategoryResult
            {
                Name = definition.Name,
                Weight = definition.Weight,
                Score = score,
                Summary = summary
            };
        }).ToArray();
    }

    private static int CalculateWeightedScore(
        IReadOnlyCollection<HealthCategoryResult> categories)
    {
        int totalWeight = categories.Sum(c => c.Weight);
        if (totalWeight == 0)
            return 0;

        double score = categories.Sum(c => c.Score * c.Weight) /
                       (double)totalWeight;

        return Math.Clamp((int)Math.Round(score), 0, 100);
    }

    private static string GetStatus(int score) => score switch
    {
        >= 95 => "EXCELLENT",
        >= 85 => "VERY GOOD",
        >= 70 => "GOOD",
        >= 50 => "NEEDS ATTENTION",
        _ => "CRITICAL"
    };
}
