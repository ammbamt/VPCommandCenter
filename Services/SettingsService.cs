using System.IO;
using System.Text.Json;
namespace VisualPinball.CommandCenter;
public sealed class SettingsService
{
 private static readonly JsonSerializerOptions Options = new(){WriteIndented=true,PropertyNameCaseInsensitive=true};
 public string FolderPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VisualPinball.net","CommandCenter");
 public string FilePath => Path.Combine(FolderPath,"cabinetsettings.json");
 public async Task<CabinetPaths> LoadAsync()
 {
  try
  {
   if(!File.Exists(FilePath)) return new CabinetPaths();
   await using var s=File.OpenRead(FilePath);
   return await JsonSerializer.DeserializeAsync<CabinetPaths>(s,Options) ?? new CabinetPaths();
  }
  catch{return new CabinetPaths();}
 }
 public async Task SaveAsync(CabinetPaths value)
 {
  Directory.CreateDirectory(FolderPath);
  var temp=FilePath+".tmp";
  await using(var s=File.Create(temp)) await JsonSerializer.SerializeAsync(s,value,Options);
  File.Move(temp,FilePath,true);
 }
}
