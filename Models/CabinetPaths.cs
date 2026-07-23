namespace VisualPinball.CommandCenter;
public sealed class CabinetPaths
{
 public string DatabasePath { get; set; } = "";
 public string PinUpSystemFolder { get; set; } = "";
 public string PopMediaFolder { get; set; } = "";
 public string VpxExecutablePath { get; set; } = "";
 public string VisualPinballFolder { get; set; } = "";
 public string TablesFolder { get; set; } = "";
 public string VPinMameFolder { get; set; } = "";
 public string B2SPath { get; set; } = "";
 public string DofFolder { get; set; } = "";
 public string MusicFolder { get; set; } = "";
 public string BackupFolder { get; set; } = "";
 public DateTime LastDiscoveryUtc { get; set; }
}
