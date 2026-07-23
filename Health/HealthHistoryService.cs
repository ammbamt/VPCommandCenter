using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace VisualPinball.CommandCenter;

public sealed class HealthHistoryService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    private string HistoryFolder =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "VisualPinball.net",
            "CommandCenter");

    private string HistoryPath =>
        Path.Combine(HistoryFolder, "health-history.json");

    public async Task<IReadOnlyList<HealthSnapshot>> LoadAsync()
    {
        try
        {
            if (!File.Exists(HistoryPath))
                return new List<HealthSnapshot>();

            await using var stream = File.OpenRead(HistoryPath);

            var history =
                await JsonSerializer.DeserializeAsync<List<HealthSnapshot>>(
                    stream,
                    Options);

            return history ?? new List<HealthSnapshot>();
        }
        catch
        {
            return new List<HealthSnapshot>();
        }
    }

    public async Task SaveAsync(HealthReport report)
    {
        Directory.CreateDirectory(HistoryFolder);

        var history = (await LoadAsync()).ToList();

        history.Add(new HealthSnapshot
        {
            ScanTimeUtc = report.ScanTimeUtc,
            Score = report.OverallScore,
            HealthyCount = report.HealthyCount,
            AttentionCount = report.AttentionCount
        });

        history = history
            .OrderByDescending(x => x.ScanTimeUtc)
            .Take(100)
            .OrderBy(x => x.ScanTimeUtc)
            .ToList();

        await using var stream = File.Create(HistoryPath);

        await JsonSerializer.SerializeAsync(
            stream,
            history,
            Options);
    }
}
