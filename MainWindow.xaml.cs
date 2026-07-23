using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace VisualPinball.CommandCenter;

public partial class MainWindow : Window
{
    private readonly DatabaseService _database = new();
    private readonly SettingsService _settings = new();
    private readonly CabinetDiscoveryService _discovery = new();
    private readonly CabinetScannerService _scanner = new();
    private readonly HealthEngineService _healthEngine = new();
    private readonly HealthHistoryService _healthHistory = new();
    private readonly ObservableCollection<GameRecord> _games = new();
    private readonly DispatcherTimer _searchTimer;
    private readonly DispatcherTimer _clockTimer;
    private GameRecord? _selected;
    private string? _databasePath;
    private CabinetPaths _paths = new();
    private DashboardStats? _dashboardStats;
    private HealthReport? _lastHealthReport;

    public MainWindow()
    {
        InitializeComponent();
        GamesGrid.ItemsSource = _games;

        _searchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(280) };
        _searchTimer.Tick += async (_, _) =>
        {
            _searchTimer.Stop();
            await RefreshGamesAsync(SearchBox.Text);
        };

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
        UpdateClock();

        Loaded += async (_, _) => await InitializeAsync();
    }

    private void UpdateClock()
    {
        ClockText.Text = DateTime.Now.ToString("h:mm tt");
        DateText.Text = DateTime.Now.ToString("MMM d, yyyy").ToUpperInvariant();
    }

    private async Task InitializeAsync()
    {
        SetActivity(
            "Command Center started",
            "Discovering cabinet software",
            "Protected database access ready",
            "Quick Scan available");

        _paths = await _settings.LoadAsync();

        if (File.Exists(_paths.DatabasePath))
        {
            await OpenDatabaseAsync(_paths.DatabasePath);
            await RunDashboardScanAsync(showDialog: false);
            return;
        }

        StatusText.Text = "Discovering cabinet software...";
        var progress = new Progress<string>(s =>
        {
            StatusText.Text = s;
        });

        _paths = await _discovery.DiscoverAsync(_paths, progress);
        await _settings.SaveAsync(_paths);

        if (File.Exists(_paths.DatabasePath))
        {
            await OpenDatabaseAsync(_paths.DatabasePath);
            await RunDashboardScanAsync(showDialog: false);
        }
        else
        {
            DatabaseStateText.Text = "OFFLINE";
            DatabaseSizeText.Text = "SELECT DATABASE";
            HealthScoreText.Text = "42";
            HealthStatusText.Text = "SETUP NEEDED";
            StatusText.Text = "No Popper database found. Open the Games page and select PUPDatabase.db.";
        }
    }

    private async Task OpenDatabaseAsync(string path)
    {
        try
        {
            _databasePath = path;
            _paths.DatabasePath = path;
            _paths.PinUpSystemFolder = Path.GetDirectoryName(path) ?? string.Empty;
            await _settings.SaveAsync(_paths);

            DatabasePathText.Text = path;
            StatusText.Text = "Loading cabinet database...";

            await RefreshGamesAsync();
            var stats = await _database.LoadDashboardStatsAsync(path);
            _dashboardStats = stats;
            UpdateDashboard(stats, path);

            StatusText.Text = "Database connected. Safe editing mode enabled.";
            ActivityDatabaseText.Text = "Popper database connected";
            SetActivity(
                "Popper database connected",
                $"{stats.GameCount:N0} games loaded",
                $"{stats.EmulatorCount:N0} emulators configured",
                "Protected editing mode enabled");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusText.Text = "Database connection failed.";
            DatabaseStateText.Text = "ERROR";
            DatabaseSizeText.Text = "CONNECTION FAILED";
            HealthStatusText.Text = "ATTENTION";
        }
    }

    private void UpdateDashboard(DashboardStats stats, string path)
    {
        GameCountText.Text = stats.GameCount.ToString("N0");
        EmulatorCountText.Text = stats.EmulatorCount.ToString("N0");
        PlaylistCountText.Text = stats.PlaylistCount.ToString("N0");
        VisibleGamesText.Text = $"{stats.VisibleGameCount:N0} VISIBLE";
        DatabaseStateText.Text = "CONNECTED";

        var file = new FileInfo(path);
        DatabaseSizeText.Text = $"{file.Length / 1024d / 1024d:0.00} MB";

        HealthHeadlineText.Text = "Cabinet Foundation Connected";
        HealthDescriptionText.Text =
            $"{stats.GameCount:N0} games across {stats.EmulatorCount:N0} emulators are connected.";
    }

    private async Task RefreshGamesAsync(string? search = null)
    {
        if (_databasePath is null) return;

        var loaded = await _database.LoadGamesAsync(_databasePath, search);
        _games.Clear();
        foreach (var game in loaded) _games.Add(game);
    }

    private async void OpenDatabase_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "PinUP Popper Database|PUPDatabase.db;*.db|SQLite Database|*.db",
            Title = "Open PUPDatabase.db"
        };

        if (dialog.ShowDialog() == true)
        {
            await OpenDatabaseAsync(dialog.FileName);
            await RunDashboardScanAsync(showDialog: false);
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _searchTimer.Stop();
        _searchTimer.Start();
    }

    private void GamesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = GamesGrid.SelectedItem as GameRecord;
        if (_selected is null) return;

        SelectedTitle.Text = _selected.GameDisplay;
        DisplayNameBox.Text = _selected.GameDisplay;
        FileNameBox.Text = _selected.GameFileName;
        YearBox.Text = _selected.GameYear?.ToString() ?? string.Empty;
        PlayersBox.Text = _selected.NumPlayers?.ToString() ?? string.Empty;
        ManufacturerBox.Text = _selected.Manufact;
        RomBox.Text = _selected.ROM;
        CategoryBox.Text = _selected.Category;
        ThemeBox.Text = _selected.GameTheme;
        DesignerBox.Text = _selected.DesignedBy;
        NotesBox.Text = _selected.Notes;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null)
        {
            MessageBox.Show(
                "Select a game before saving.",
                "No Game Selected",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        try
        {
            var backup = _database.CreateBackup();

            _selected.GameDisplay = DisplayNameBox.Text.Trim();
            _selected.GameFileName = FileNameBox.Text.Trim();
            _selected.GameYear = int.TryParse(YearBox.Text, out var year) ? year : null;
            _selected.NumPlayers = int.TryParse(PlayersBox.Text, out var players) ? players : null;
            _selected.Manufact = ManufacturerBox.Text.Trim();
            _selected.ROM = RomBox.Text.Trim();
            _selected.Category = CategoryBox.Text.Trim();
            _selected.GameTheme = ThemeBox.Text.Trim();
            _selected.DesignedBy = DesignerBox.Text.Trim();
            _selected.Notes = NotesBox.Text;

            await _database.SaveGameAsync(_selected);
            GamesGrid.Items.Refresh();

            StatusText.Text = $"Saved GameID {_selected.GameID}. Backup: {backup}";
            SetActivity(
                $"{_selected.GameDisplay} updated",
                "Automatic database backup created",
                "Database changes saved safely",
                "Dashboard statistics remain connected");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var backup = _database.CreateBackup();
            StatusText.Text = $"Backup created: {backup}";
            SetActivity(
                "Database backup completed",
                Path.GetFileName(backup),
                "Original database unchanged",
                "Recovery point ready");

            MessageBox.Show(
                $"Backup created successfully:\n\n{backup}",
                "Backup Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Backup Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DashboardNav_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(DashboardPage);
        StatusText.Text = "Dashboard ready.";
    }

    private void LibraryNav_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(LibraryPage);
        StatusText.Text = _databasePath is null
            ? "Open a PUPDatabase.db to populate the library."
            : "Game Library connected.";
    }

    private async void HealthNav_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(HealthPage);
        HealthStatusBarText.Text = "Cabinet Intelligence ready.";

        var history = await _healthHistory.LoadAsync();
        HealthHistoryList.ItemsSource = history
            .OrderByDescending(x => x.ScanTimeUtc)
            .Take(6)
            .ToArray();

        if (_lastHealthReport is not null)
            DisplayHealthReport(_lastHealthReport);
    }

    private void ShowPage(UIElement page)
    {
        DashboardPage.Visibility = page == DashboardPage
            ? Visibility.Visible
            : Visibility.Collapsed;
        LibraryPage.Visibility = page == LibraryPage
            ? Visibility.Visible
            : Visibility.Collapsed;
        HealthPage.Visibility = page == HealthPage
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void ComingSoon_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
            return;

        string moduleName =
            button.Tag?.ToString()
            ?? button.Content?.ToString()
            ?? "This module";

        MessageBox.Show(
            $"{moduleName}\n\nThis module will use the same approved Command Center HUD style.",
            "Module Preview",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private async Task RunDashboardScanAsync(bool showDialog)
    {
        try
        {
            StatusText.Text = "Discovering cabinet paths...";
            HealthStatusText.Text = "SCANNING";

            var progress = new Progress<string>(s =>
            {
                StatusText.Text = s;
            });

            _paths = await _discovery.DiscoverAsync(_paths, progress);
            await _settings.SaveAsync(_paths);

            if (_databasePath is null && File.Exists(_paths.DatabasePath))
                await OpenDatabaseAsync(_paths.DatabasePath);

            var report = await _scanner.ScanAsync(_paths, progress);
            var health = _healthEngine.Evaluate(_paths, report, _dashboardStats);
            _lastHealthReport = health;
            await _healthHistory.SaveAsync(health);

            HealthScoreText.Text = health.OverallScore.ToString();
            HealthStatusText.Text = health.Status;
            HealthHeadlineText.Text = health.Status;
            HealthDescriptionText.Text =
                $"{health.HealthyCount} checks healthy; {health.AttentionCount} need attention.";

            DisplayHealthReport(health);

            SetActivity(
                $"Health scan completed — {health.OverallScore}%",
                $"{health.HealthyCount} checks healthy",
                $"{health.AttentionCount} items need attention",
                report.DatabaseFound
                    ? "Popper database verified"
                    : "Popper database needs attention");

            StatusText.Text =
                $"Health scan complete: {health.OverallScore}% — {health.Status}.";
            HealthStatusBarText.Text = StatusText.Text;

            if (showDialog)
            {
                var attention = health.Findings
                    .Where(f => f.Severity is HealthSeverity.Warning or HealthSeverity.Critical)
                    .Take(8)
                    .Select(f => $"{f.StatusIcon} {f.Title}: {f.Detail}")
                    .ToArray();

                string body = attention.Length == 0
                    ? "All evaluated cabinet checks passed."
                    : string.Join("\n\n", attention);

                MessageBox.Show(
                    body,
                    $"Cabinet Health — {health.OverallScore}% {health.Status}",
                    MessageBoxButton.OK,
                    health.OverallScore >= 70
                        ? MessageBoxImage.Information
                        : MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            HealthStatusText.Text = "SCAN ERROR";
            MessageBox.Show(
                ex.Message,
                "Quick Scan Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            StatusText.Text = "Quick Scan failed.";
        }
    }
    private async void HealthScan_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(HealthPage);
        HealthStatusBarText.Text = "Running Cabinet Intelligence scan...";
        await RunDashboardScanAsync(showDialog: false);
    }

    private async void QuickScan_Click(object sender, RoutedEventArgs e)
    {
        await RunDashboardScanAsync(showDialog: true);
    }

    private void DisplayHealthReport(HealthReport report)
    {
        HealthPageScoreText.Text = report.OverallScore.ToString();
        HealthPageStatusText.Text = report.Status;
        HealthPageSummaryText.Text =
            $"{report.HealthyCount} checks healthy • {report.AttentionCount} need attention";
        HealthPageTimeText.Text =
            $"LAST SCAN: {report.ScanTimeUtc.ToLocalTime():MMM d, yyyy h:mm tt}".ToUpperInvariant();

        HealthCategoriesList.ItemsSource = report.Categories;
        HealthFindingsList.ItemsSource = report.Findings;
        FindingCountText.Text = $"{report.Findings.Count} FINDINGS";

        var priority = report.Findings.FirstOrDefault(
            finding => finding.Severity == HealthSeverity.Critical)
            ?? report.Findings.FirstOrDefault(
                finding => finding.Severity == HealthSeverity.Warning);

        if (priority is null)
        {
            RecommendationTitleText.Text = "CABINET HEALTHY";
            RecommendationDetailText.Text =
                "All evaluated checks passed. No immediate action is required.";
        }
        else
        {
            RecommendationTitleText.Text = priority.Title.ToUpperInvariant();
            RecommendationDetailText.Text = priority.Recommendation;
        }

        _ = RefreshHealthHistoryAsync();
    }

    private async Task RefreshHealthHistoryAsync()
    {
        var history = await _healthHistory.LoadAsync();
        HealthHistoryList.ItemsSource = history
            .OrderByDescending(x => x.ScanTimeUtc)
            .Take(6)
            .ToArray();
    }

    private void SetActivity(string first, string second, string third, string fourth)
    {
        ActivityDatabaseText.Text = first;
    }
}
