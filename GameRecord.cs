namespace VisualPinball.CommandCenter;
public sealed class GameRecord
{
    public long GameID { get; set; }
    public long EMUID { get; set; }
    public string GameName { get; set; } = "";
    public string GameFileName { get; set; } = "";
    public string GameDisplay { get; set; } = "";
    public int Visible { get; set; }
    public int? GameYear { get; set; }
    public string ROM { get; set; } = "";
    public string Manufact { get; set; } = "";
    public int? NumPlayers { get; set; }
    public string GameType { get; set; } = "";
    public string Category { get; set; } = "";
    public string GameTheme { get; set; } = "";
    public string Author { get; set; } = "";
    public string DesignedBy { get; set; } = "";
    public string MediaSearch { get; set; } = "";
    public string Notes { get; set; } = "";
}
