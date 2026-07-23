using System.IO;

namespace VisualPinball.CommandCenter;

public sealed class CabinetScannerService
{
    public Task<CabinetScanReport> ScanAsync(
        CabinetPaths paths,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            bool databaseFound = File.Exists(paths.DatabasePath);
            bool popperFound = Directory.Exists(paths.PinUpSystemFolder);
            bool vpxFound = File.Exists(paths.VpxExecutablePath);
            bool tablesFound = Directory.Exists(paths.TablesFolder);
            bool mediaFound = Directory.Exists(paths.PopMediaFolder);
            bool vPinMameFound = Directory.Exists(paths.VPinMameFolder);
            bool b2SFound = File.Exists(paths.B2SPath);
            bool dofFound = Directory.Exists(paths.DofFolder);

            var checks = new List<(string Name, bool Found, bool Required)>();

            void Add(string name, bool found, bool required)
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report($"Checking {name}...");
                checks.Add((name, found, required));
            }

            Add("PUPDatabase.db", databaseFound, true);
            Add("PinUP Popper", popperFound, true);
            Add("Visual Pinball X", vpxFound, true);
            Add("Tables folder", tablesFound, true);
            Add("POPMedia folder", mediaFound, true);
            Add("VPinMAME", vPinMameFound, false);
            Add("B2S Server", b2SFound, false);
            Add("DOF", dofFound, false);

            int requiredTotal = checks.Count(x => x.Required);
            int requiredFound = checks.Count(x => x.Required && x.Found);
            int optionalTotal = checks.Count(x => !x.Required);
            int optionalFound = checks.Count(x => !x.Required && x.Found);

            int score = (int)Math.Round(
                (requiredTotal == 0 ? 0 : requiredFound / (double)requiredTotal * 85) +
                (optionalTotal == 0 ? 15 : optionalFound / (double)optionalTotal * 15));

            return new CabinetScanReport
            {
                FoundComponentCount = checks.Count(x => x.Found),
                TotalComponentCount = checks.Count,
                HealthScore = Math.Clamp(score, 0, 100),
                DatabaseFound = databaseFound,
                PopperFound = popperFound,
                VpxFound = vpxFound,
                TablesFound = tablesFound,
                MediaFound = mediaFound,
                VPinMameFound = vPinMameFound,
                B2SFound = b2SFound,
                DofFound = dofFound,
                Messages = checks.Select(x =>
                    x.Found
                        ? $"✓ {x.Name} found"
                        : x.Required
                            ? $"⚠ {x.Name} not found"
                            : $"○ {x.Name} optional component not found").ToArray()
            };
        }, cancellationToken);
    }
}
