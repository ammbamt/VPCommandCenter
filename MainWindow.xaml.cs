using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace VisualPinball.CommandCenter;

public partial class MainWindow : Window
{
    private readonly DatabaseService _database = new();
    private readonly ObservableCollection<GameRecord> _games = new();
    private GameRecord? _selected;
    private string? _databasePath;
    private readonly DispatcherTimer _searchTimer;

    public MainWindow()
    {
        InitializeComponent();
        GamesGrid.ItemsSource = _games;
        _searchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(280) };
        _searchTimer.Tick += async (_, _) => { _searchTimer.Stop(); await RefreshGamesAsync(SearchBox.Text); };
        Loaded += async (_, _) =>
        {
            var candidates = new[] { @"D:\PinUPSystem\PUPDatabase.db", @"C:\PinUPSystem\PUPDatabase.db" };
            var found = candidates.FirstOrDefault(File.Exists);
            if (found != null) await OpenDatabaseAsync(found);
        };
    }

    private async Task OpenDatabaseAsync(string path)
    {
        try
        {
            _databasePath = path;
            DatabasePathText.Text = path;
            StatusText.Text = "Loading cabinet database…";
            await RefreshGamesAsync();
            StatusText.Text = "Database connected. Safe editing mode enabled.";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private async Task RefreshGamesAsync(string? search = null)
    {
        if (_databasePath is null) return;
        var loaded = await _database.LoadGamesAsync(_databasePath, search);
        _games.Clear();
        foreach (var game in loaded) _games.Add(game);
        GameCountText.Text = loaded.Count.ToString("N0");
    }

    private async void OpenDatabase_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "PinUP Popper Database|PUPDatabase.db;*.db|SQLite Database|*.db", Title = "Open PUPDatabase.db" };
        if (dialog.ShowDialog() == true) await OpenDatabaseAsync(dialog.FileName);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { _searchTimer.Stop(); _searchTimer.Start(); }

    private void GamesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = GamesGrid.SelectedItem as GameRecord;
        if (_selected is null) return;
        SelectedTitle.Text = _selected.GameDisplay;
        DisplayNameBox.Text = _selected.GameDisplay;
        FileNameBox.Text = _selected.GameFileName;
        YearBox.Text = _selected.GameYear?.ToString() ?? "";
        PlayersBox.Text = _selected.NumPlayers?.ToString() ?? "";
        ManufacturerBox.Text = _selected.Manufact;
        RomBox.Text = _selected.ROM;
        CategoryBox.Text = _selected.Category;
        ThemeBox.Text = _selected.GameTheme;
        DesignerBox.Text = _selected.DesignedBy;
        NotesBox.Text = _selected.Notes;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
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
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Save Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        try { StatusText.Text = $"Backup created: {_database.CreateBackup()}"; }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Backup Error", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
}
