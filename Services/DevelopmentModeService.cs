using System.IO;

namespace VisualPinball.CommandCenter;

public sealed class DevelopmentModeService
{
#if DEBUG
    public bool IsEnabled => true;
#else
    public bool IsEnabled => false;
#endif

    private string SettingsFolder =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "VisualPinball.net",
            "CommandCenter",
            "Development");

    private string LastModulePath =>
        Path.Combine(SettingsFolder, "last-module.txt");

    public string LoadLastModule()
    {
        if (!IsEnabled || !File.Exists(LastModulePath))
            return "Dashboard";

        try
        {
            string module = File.ReadAllText(LastModulePath).Trim();
            return string.IsNullOrWhiteSpace(module)
                ? "Dashboard"
                : module;
        }
        catch
        {
            return "Dashboard";
        }
    }

    public void SaveLastModule(string module)
    {
        if (!IsEnabled || string.IsNullOrWhiteSpace(module))
            return;

        try
        {
            Directory.CreateDirectory(SettingsFolder);
            File.WriteAllText(LastModulePath, module);
        }
        catch
        {
            // Development convenience must never prevent the application from running.
        }
    }
}
