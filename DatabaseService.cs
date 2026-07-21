using Microsoft.Data.Sqlite;
using System.IO;

namespace VisualPinball.CommandCenter;

public sealed class DatabaseService
{
    public string? DatabasePath { get; private set; }

    public async Task<List<GameRecord>> LoadGamesAsync(string path, string? search = null)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("PUPDatabase.db was not found.", path);
        DatabasePath = path;
        var games = new List<GameRecord>();
        await using var con = new SqliteConnection($"Data Source={path};Mode=ReadWrite");
        await con.OpenAsync();
        var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT GameID, COALESCE(EMUID,0), GameName, GameFileName, GameDisplay,
       COALESCE(Visible,1), GameYear, COALESCE(ROM,''), COALESCE(Manufact,''),
       NumPlayers, COALESCE(GameType,''), COALESCE(Category,''),
       COALESCE(GameTheme,''), COALESCE(Author,''), COALESCE(DesignedBy,''),
       COALESCE(MediaSearch,''), COALESCE(Notes,'')
FROM Games
WHERE $search = '' OR GameDisplay LIKE $like OR GameName LIKE $like OR ROM LIKE $like
ORDER BY GameDisplay COLLATE NOCASE";
        cmd.Parameters.AddWithValue("$search", search ?? "");
        cmd.Parameters.AddWithValue("$like", $"%{search ?? ""}%");
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            games.Add(new GameRecord {
                GameID = reader.GetInt64(0), EMUID = reader.GetInt64(1), GameName = reader.GetString(2),
                GameFileName = reader.GetString(3), GameDisplay = reader.GetString(4), Visible = reader.GetInt32(5),
                GameYear = reader.IsDBNull(6) ? null : reader.GetInt32(6), ROM = reader.GetString(7),
                Manufact = reader.GetString(8), NumPlayers = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                GameType = reader.GetString(10), Category = reader.GetString(11), GameTheme = reader.GetString(12),
                Author = reader.GetString(13), DesignedBy = reader.GetString(14), MediaSearch = reader.GetString(15),
                Notes = reader.GetString(16)
            });
        }
        return games;
    }

    public string CreateBackup()
    {
        if (DatabasePath is null) throw new InvalidOperationException("No database is open.");
        var dir = Path.Combine(Path.GetDirectoryName(DatabasePath)!, "VPCommandCenter_Backups");
        Directory.CreateDirectory(dir);
        var destination = Path.Combine(dir, $"PUPDatabase_{DateTime.Now:yyyyMMdd_HHmmss}.db");
        File.Copy(DatabasePath, destination, false);
        return destination;
    }

    public async Task SaveGameAsync(GameRecord game)
    {
        if (DatabasePath is null) throw new InvalidOperationException("No database is open.");
        await using var con = new SqliteConnection($"Data Source={DatabasePath};Mode=ReadWrite");
        await con.OpenAsync();
        using var tx = con.BeginTransaction();
        var cmd = con.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
UPDATE Games SET GameName=$name, GameFileName=$file, GameDisplay=$display,
Visible=$visible, GameYear=$year, ROM=$rom, Manufact=$maker, NumPlayers=$players,
GameType=$type, Category=$category, GameTheme=$theme, Author=$author,
DesignedBy=$designer, MediaSearch=$media, Notes=$notes, DateUpdated=CURRENT_TIMESTAMP
WHERE GameID=$id";
        cmd.Parameters.AddWithValue("$name", game.GameName);
        cmd.Parameters.AddWithValue("$file", game.GameFileName);
        cmd.Parameters.AddWithValue("$display", game.GameDisplay);
        cmd.Parameters.AddWithValue("$visible", game.Visible);
        cmd.Parameters.AddWithValue("$year", (object?)game.GameYear ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$rom", game.ROM);
        cmd.Parameters.AddWithValue("$maker", game.Manufact);
        cmd.Parameters.AddWithValue("$players", (object?)game.NumPlayers ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$type", game.GameType);
        cmd.Parameters.AddWithValue("$category", game.Category);
        cmd.Parameters.AddWithValue("$theme", game.GameTheme);
        cmd.Parameters.AddWithValue("$author", game.Author);
        cmd.Parameters.AddWithValue("$designer", game.DesignedBy);
        cmd.Parameters.AddWithValue("$media", game.MediaSearch);
        cmd.Parameters.AddWithValue("$notes", game.Notes);
        cmd.Parameters.AddWithValue("$id", game.GameID);
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
    }
}
