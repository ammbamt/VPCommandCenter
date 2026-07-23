using System.Diagnostics;
using System.IO;

namespace VisualPinball.CommandCenter;

public sealed class PerformanceSessionService
{
    private static readonly string[] VpxNames =
    [
        "VPinballX",
        "VPinballX_GL",
        "VPinballX64",
        "VPinballX_GL64"
    ];

    public event EventHandler<string>? StatusChanged;
    public event EventHandler<PerformanceSessionSnapshot>? SampleAvailable;

    public bool IsMonitoring { get; private set; }

    public async Task<Process> LaunchPopperAndWaitAsync(
        CabinetPaths paths,
        CancellationToken cancellationToken)
    {
        string? executable = FindPopperExecutable(paths);
        if (executable is null)
            throw new FileNotFoundException(
                "PinUP Popper could not be found in the detected PinUPSystem folder.");

        StatusChanged?.Invoke(this, "Launching PinUP Popper...");
        Process.Start(new ProcessStartInfo
        {
            FileName = executable,
            WorkingDirectory = Path.GetDirectoryName(executable) ?? string.Empty,
            UseShellExecute = true
        });

        StatusChanged?.Invoke(
            this,
            "Popper is open. Launch a table normally; Command Center is waiting for VPX.");

        return await WaitForVpxAsync(TimeSpan.FromMinutes(10), cancellationToken);
    }

    public async Task<Process> LaunchTableAsync(
        CabinetPaths paths,
        GameRecord game,
        CancellationToken cancellationToken)
    {
        if (!File.Exists(paths.VpxExecutablePath))
            throw new FileNotFoundException("The detected VPX executable was not found.");

        string? tablePath = ResolveTablePath(paths, game);
        if (tablePath is null)
            throw new FileNotFoundException(
                $"The VPX file for '{game.GameDisplay}' could not be found.");

        StatusChanged?.Invoke(this, $"Launching {game.GameDisplay}...");

        Process.Start(new ProcessStartInfo
        {
            FileName = paths.VpxExecutablePath,
            Arguments = $"-play \"{tablePath}\"",
            WorkingDirectory = Path.GetDirectoryName(paths.VpxExecutablePath) ?? string.Empty,
            UseShellExecute = true
        });

        return await WaitForVpxAsync(TimeSpan.FromMinutes(2), cancellationToken);
    }

    public Task<Process> AttachAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var process = FindVpx();
        if (process is null)
            throw new InvalidOperationException("No running VPX game was detected.");

        return Task.FromResult(process);
    }

    public async Task<PerformanceSessionResult> MonitorAsync(
        Process process,
        string mode,
        string tableName,
        CancellationToken cancellationToken)
    {
        if (IsMonitoring)
            throw new InvalidOperationException("A performance session is already running.");

        IsMonitoring = true;
        var started = DateTime.UtcNow;
        var samples = new List<PerformanceSessionSnapshot>();

        process.Refresh();
        DateTime priorTime = DateTime.UtcNow;
        TimeSpan priorCpu = process.TotalProcessorTime;

        StatusChanged?.Invoke(
            this,
            $"Monitoring {process.ProcessName}. Close VPX to finish the session.");

        try
        {
            while (!process.HasExited)
            {
                await Task.Delay(1000, cancellationToken);
                process.Refresh();

                DateTime now = DateTime.UtcNow;
                TimeSpan cpuNow = process.TotalProcessorTime;
                TimeSpan wall = now - priorTime;
                TimeSpan cpu = cpuNow - priorCpu;

                double percentage = wall.TotalMilliseconds <= 0
                    ? 0
                    : cpu.TotalMilliseconds /
                      (wall.TotalMilliseconds * Environment.ProcessorCount) * 100;

                var sample = new PerformanceSessionSnapshot
                {
                    TimestampUtc = now,
                    Elapsed = now - started,
                    CpuPercent = Math.Clamp(percentage, 0, 100),
                    MemoryMegabytes = process.WorkingSet64 / 1024d / 1024d
                };

                samples.Add(sample);
                SampleAvailable?.Invoke(this, sample);

                priorTime = now;
                priorCpu = cpuNow;
            }
        }
        finally
        {
            IsMonitoring = false;
        }

        return new PerformanceSessionResult
        {
            Mode = mode,
            TableName = tableName,
            ProcessName = process.ProcessName,
            StartedUtc = started,
            EndedUtc = DateTime.UtcNow,
            Samples = samples
        };
    }

    private static string? FindPopperExecutable(CabinetPaths paths)
    {
        if (!Directory.Exists(paths.PinUpSystemFolder))
            return null;

        string[] names =
        [
            "PinUpMenu.exe",
            "PinUPMenu.exe",
            "PinUpPopper.exe",
            "PinUPPopper.exe"
        ];

        return names
            .Select(name => Path.Combine(paths.PinUpSystemFolder, name))
            .FirstOrDefault(File.Exists);
    }

    private static string? ResolveTablePath(CabinetPaths paths, GameRecord game)
    {
        if (string.IsNullOrWhiteSpace(game.GameFileName) ||
            !Directory.Exists(paths.TablesFolder))
            return null;

        string filename = game.GameFileName.Trim();
        if (!Path.HasExtension(filename))
            filename += ".vpx";

        string direct = Path.Combine(paths.TablesFolder, filename);
        if (File.Exists(direct))
            return direct;

        try
        {
            return Directory
                .EnumerateFiles(
                    paths.TablesFolder,
                    Path.GetFileName(filename),
                    SearchOption.AllDirectories)
                .FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }

    private static async Task<Process> WaitForVpxAsync(
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        DateTime end = DateTime.UtcNow + timeout;

        while (DateTime.UtcNow < end)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var process = FindVpx();
            if (process is not null)
                return process;

            await Task.Delay(500, cancellationToken);
        }

        throw new TimeoutException("VPX did not start before the monitoring timeout expired.");
    }

    private static Process? FindVpx()
    {
        return VpxNames
            .SelectMany(Process.GetProcessesByName)
            .Where(process =>
            {
                try { return !process.HasExited; }
                catch { return false; }
            })
            .OrderByDescending(process =>
            {
                try { return process.StartTime; }
                catch { return DateTime.MinValue; }
            })
            .FirstOrDefault();
    }
}
