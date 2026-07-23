using Microsoft.Data.Sqlite;
using System.IO;
namespace VisualPinball.CommandCenter;
public sealed class DatabaseService
{
 private string? _path;
 public async Task<IReadOnlyList<GameRecord>> LoadGamesAsync(string path,string? search=null)
 {
  Ensure(path);_path=path;var list=new List<GameRecord>();
  await using var c=Connect(path);await c.OpenAsync();var cols=await Columns(c,"Games");
  string C(string n)=>cols.Contains(n)?Q(n):$"NULL AS {Q(n)}";
  string display=cols.Contains("GameDisplay")?Q("GameDisplay"):cols.Contains("GameName")?$"{Q("GameName")} AS {Q("GameDisplay")}":$"'' AS {Q("GameDisplay")}";
  await using var cmd=c.CreateCommand();
  cmd.CommandText=$"SELECT {C("GameID")},{display},{C("GameFileName")},{C("GameYear")},{C("NumPlayers")},{C("Manufact")},{C("ROM")},{C("Category")},{C("GameTheme")},{C("DesignedBy")},{C("Notes")},{C("EMUID")},{C("Visible")} FROM {Q("Games")} WHERE $s='' OR COALESCE({Safe(cols,"GameDisplay")},'') LIKE $p OR COALESCE({Safe(cols,"GameFileName")},'') LIKE $p OR COALESCE({Safe(cols,"ROM")},'') LIKE $p OR COALESCE({Safe(cols,"Manufact")},'') LIKE $p ORDER BY COALESCE({Safe(cols,"GameDisplay")},{Safe(cols,"GameFileName")},'') LIMIT 10000";
  var s=search?.Trim()??"";cmd.Parameters.AddWithValue("$s",s);cmd.Parameters.AddWithValue("$p",$"%{s}%");
  await using var r=await cmd.ExecuteReaderAsync();while(await r.ReadAsync())list.Add(new GameRecord{GameID=L(r,"GameID")??0,GameDisplay=S(r,"GameDisplay"),GameFileName=S(r,"GameFileName"),GameYear=I(r,"GameYear"),NumPlayers=I(r,"NumPlayers"),Manufact=S(r,"Manufact"),ROM=S(r,"ROM"),Category=S(r,"Category"),GameTheme=S(r,"GameTheme"),DesignedBy=S(r,"DesignedBy"),Notes=S(r,"Notes"),EMUID=L(r,"EMUID"),Visible=I(r,"Visible")});
  return list;
 }
 public async Task<DashboardStats> LoadDashboardStatsAsync(string path)
 {
  Ensure(path);_path=path;await using var c=Connect(path);await c.OpenAsync();var cols=await Columns(c,"Games");
  int games=await Count(c,"Games"),playlists=await Count(c,"Playlists"),visible=games,emus=0;
  if(cols.Contains("Visible"))visible=await Scalar(c,$"SELECT COUNT(*) FROM {Q("Games")} WHERE COALESCE({Q("Visible")},1)<>0");
  if(await Exists(c,"Emulators"))emus=await Count(c,"Emulators");else if(cols.Contains("EMUID"))emus=await Scalar(c,$"SELECT COUNT(DISTINCT {Q("EMUID")}) FROM {Q("Games")} WHERE {Q("EMUID")} IS NOT NULL");
  return new DashboardStats{GameCount=games,VisibleGameCount=visible,EmulatorCount=emus,PlaylistCount=playlists};
 }
 public async Task SaveGameAsync(GameRecord g)
 {
  if(string.IsNullOrWhiteSpace(_path))throw new InvalidOperationException("No database is open.");
  await using var c=Connect(_path);await c.OpenAsync();var cols=await Columns(c,"Games");var set=new List<string>();await using var cmd=c.CreateCommand();
  Add(cmd,cols,set,"GameDisplay",g.GameDisplay);Add(cmd,cols,set,"GameFileName",g.GameFileName);Add(cmd,cols,set,"GameYear",g.GameYear);Add(cmd,cols,set,"NumPlayers",g.NumPlayers);Add(cmd,cols,set,"Manufact",g.Manufact);Add(cmd,cols,set,"ROM",g.ROM);Add(cmd,cols,set,"Category",g.Category);Add(cmd,cols,set,"GameTheme",g.GameTheme);Add(cmd,cols,set,"DesignedBy",g.DesignedBy);Add(cmd,cols,set,"Notes",g.Notes);
  cmd.CommandText=$"UPDATE {Q("Games")} SET {string.Join(",",set)} WHERE {Q("GameID")}=$id";cmd.Parameters.AddWithValue("$id",g.GameID);if(await cmd.ExecuteNonQueryAsync()!=1)throw new InvalidOperationException("The selected game was not updated.");
 }
 public string CreateBackup()
 {
  if(string.IsNullOrWhiteSpace(_path))throw new InvalidOperationException("Open a database first.");Ensure(_path);var dir=Path.Combine(Path.GetDirectoryName(_path)!,"CommandCenterBackups");Directory.CreateDirectory(dir);var dest=Path.Combine(dir,$"PUPDatabase_{DateTime.Now:yyyyMMdd_HHmmss_fff}.db");File.Copy(_path,dest);return dest;
 }
 private static SqliteConnection Connect(string p)=>new(new SqliteConnectionStringBuilder{DataSource=p,Mode=SqliteOpenMode.ReadWrite,Cache=SqliteCacheMode.Shared,ForeignKeys=true,DefaultTimeout=15}.ToString());
 private static void Ensure(string p){if(!File.Exists(p))throw new FileNotFoundException("The selected database was not found.",p);}
 private static string Q(string s)=>"\""+s.Replace("\"","\"\"")+"\"";
 private static string Safe(HashSet<string> c,string n)=>c.Contains(n)?Q(n):"NULL";
 private static async Task<HashSet<string>> Columns(SqliteConnection c,string t){var x=new HashSet<string>(StringComparer.OrdinalIgnoreCase);await using var cmd=c.CreateCommand();cmd.CommandText=$"PRAGMA table_info({Q(t)})";await using var r=await cmd.ExecuteReaderAsync();while(await r.ReadAsync())x.Add(r.GetString(r.GetOrdinal("name")));if(x.Count==0)throw new InvalidOperationException($"Table {t} was not found.");return x;}
 private static async Task<bool> Exists(SqliteConnection c,string t){await using var cmd=c.CreateCommand();cmd.CommandText="SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=$n";cmd.Parameters.AddWithValue("$n",t);return Convert.ToInt32(await cmd.ExecuteScalarAsync())>0;}
 private static async Task<int> Count(SqliteConnection c,string t)=>await Exists(c,t)?await Scalar(c,$"SELECT COUNT(*) FROM {Q(t)}"):0;
 private static async Task<int> Scalar(SqliteConnection c,string s){await using var cmd=c.CreateCommand();cmd.CommandText=s;return Convert.ToInt32(await cmd.ExecuteScalarAsync()??0);}
 private static void Add(SqliteCommand cmd,HashSet<string> cols,List<string> set,string n,object? v){if(!cols.Contains(n))return;var p="$"+n;set.Add($"{Q(n)}={p}");cmd.Parameters.AddWithValue(p,v??DBNull.Value);}
 private static string S(SqliteDataReader r,string n){int o=r.GetOrdinal(n);return r.IsDBNull(o)?"":Convert.ToString(r.GetValue(o))??"";}
 private static int? I(SqliteDataReader r,string n){int o=r.GetOrdinal(n);return r.IsDBNull(o)?null:int.TryParse(Convert.ToString(r.GetValue(o)),out var v)?v:null;}
 private static long? L(SqliteDataReader r,string n){int o=r.GetOrdinal(n);return r.IsDBNull(o)?null:long.TryParse(Convert.ToString(r.GetValue(o)),out var v)?v:null;}
}
