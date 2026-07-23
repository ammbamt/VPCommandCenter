using System.IO;
namespace VisualPinball.CommandCenter;
public sealed class CabinetDiscoveryService
{
 private static readonly string[] KnownRoots =
 [
  @"C:\PinUPSystem",@"D:\PinUPSystem",@"E:\PinUPSystem",
  @"C:\VisualPinball",@"D:\VisualPinball",@"E:\VisualPinball",
  @"C:\Visual Pinball",@"D:\Visual Pinball",@"E:\Visual Pinball",
  @"C:\vPinball",@"D:\vPinball",@"E:\vPinball"
 ];
 public Task<CabinetPaths> DiscoverAsync(CabinetPaths current,IProgress<string>? progress=null,CancellationToken token=default)
  => Task.Run(()=>Discover(current,progress,token),token);
 private static CabinetPaths Discover(CabinetPaths p,IProgress<string>? progress,CancellationToken token)
 {
  ValidateExisting(p);
  var roots=KnownRoots.Where(Directory.Exists).ToList();
  if(File.Exists(p.DatabasePath)==false)
  {
   progress?.Report("Searching for PUPDatabase.db...");
   p.DatabasePath=FindFile(roots,["PUPDatabase.db"],["PinUPSystem"],token)??"";
  }
  if(File.Exists(p.DatabasePath)) p.PinUpSystemFolder=Path.GetDirectoryName(p.DatabasePath)??"";
  if(!Directory.Exists(p.PinUpSystemFolder))
  {
   progress?.Report("Searching for PinUP Popper...");
   var f=FindFile(roots,["PinUpMenu.exe","PinUpDisplay.exe"],["PinUPSystem"],token);
   p.PinUpSystemFolder=f is null?"":Path.GetDirectoryName(f)??"";
  }
  if(Directory.Exists(p.PinUpSystemFolder))
  {
   var db=Path.Combine(p.PinUpSystemFolder,"PUPDatabase.db"); if(File.Exists(db))p.DatabasePath=db;
   var media=Path.Combine(p.PinUpSystemFolder,"POPMedia"); if(Directory.Exists(media))p.PopMediaFolder=media;
  }
  progress?.Report("Searching for Visual Pinball X...");
  if(!File.Exists(p.VpxExecutablePath))p.VpxExecutablePath=FindFile(roots,["VPinballX.exe","VPinballX_GL.exe"],["VisualPinball","Visual Pinball"],token)??"";
  if(File.Exists(p.VpxExecutablePath))
  {
   p.VisualPinballFolder=Path.GetDirectoryName(p.VpxExecutablePath)??"";
   var t=Path.Combine(p.VisualPinballFolder,"Tables"); if(Directory.Exists(t))p.TablesFolder=t;
  }
  progress?.Report("Checking cabinet support software...");
  if(!Directory.Exists(p.VPinMameFolder))
  {
   var f=FindFile(roots,["VPinMAME.dll"],["VPinMAME"],token);
   p.VPinMameFolder=f is null?"":Path.GetDirectoryName(f)??"";
  }
  if(!File.Exists(p.B2SPath))p.B2SPath=FindFile(roots,["B2SBackglassServer.dll","B2SBackglassServerEXE.exe"],["VisualPinball","Tables"],token)??"";
  if(!Directory.Exists(p.DofFolder))
  {
   var f=FindFile(roots,["DirectOutput.dll","DirectOutputConfigTester.exe"],["DirectOutput","DOF"],token);
   p.DofFolder=f is null?"":Path.GetDirectoryName(f)??"";
  }
  if(string.IsNullOrWhiteSpace(p.BackupFolder)&&File.Exists(p.DatabasePath))p.BackupFolder=Path.Combine(Path.GetDirectoryName(p.DatabasePath)!,"CommandCenterBackups");
  p.LastDiscoveryUtc=DateTime.UtcNow;
  progress?.Report("Discovery complete.");
  return p;
 }
 private static void ValidateExisting(CabinetPaths p)
 {
  if(!File.Exists(p.DatabasePath))p.DatabasePath="";
  if(!Directory.Exists(p.PinUpSystemFolder))p.PinUpSystemFolder="";
  if(!Directory.Exists(p.PopMediaFolder))p.PopMediaFolder="";
  if(!File.Exists(p.VpxExecutablePath))p.VpxExecutablePath="";
  if(!Directory.Exists(p.VisualPinballFolder))p.VisualPinballFolder="";
  if(!Directory.Exists(p.TablesFolder))p.TablesFolder="";
  if(!Directory.Exists(p.VPinMameFolder))p.VPinMameFolder="";
  if(!File.Exists(p.B2SPath))p.B2SPath="";
  if(!Directory.Exists(p.DofFolder))p.DofFolder="";
 }
 private static string? FindFile(IEnumerable<string> roots,string[] names,string[] preferred,CancellationToken token)
 {
  string? first=null;
  foreach(var root in roots)foreach(var name in names)foreach(var f in SafeFiles(root,name,5,token))
  {first??=f;if(preferred.Any(x=>f.Contains(x,StringComparison.OrdinalIgnoreCase)))return f;}
  return first;
 }
 private static IEnumerable<string> SafeFiles(string root,string pattern,int maxDepth,CancellationToken token)
 {
  var q=new Queue<(string,int)>();q.Enqueue((root,0));
  while(q.Count>0)
  {
   token.ThrowIfCancellationRequested();var(cur,d)=q.Dequeue();
   string[] fs;try{fs=Directory.GetFiles(cur,pattern,SearchOption.TopDirectoryOnly);}catch{fs=[];}
   foreach(var f in fs)yield return f;
   if(d>=maxDepth)continue;
   string[] ds;try{ds=Directory.GetDirectories(cur);}catch{ds=[];}
   foreach(var x in ds)if(!Skip(x))q.Enqueue((x,d+1));
  }
 }
 private static bool Skip(string p)=>new[]{"$Recycle.Bin","System Volume Information","\\Windows","node_modules",".git"}.Any(x=>p.Contains(x,StringComparison.OrdinalIgnoreCase));
}
