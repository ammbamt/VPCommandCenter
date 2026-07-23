# VisualPinball.net Command Center — v0.5.3

## Cabinet Health Visual Upgrade

This release preserves the v0.5.0 Cabinet Intelligence engine and replaces the
Cabinet Health page with the approved high-detail neon design.

### Visual changes

- Approved cabinet-health artwork embedded directly in the WPF assembly
- Corrected overall-health spacing
- VisualPinball cabinet-health styling locked
- Neon cyan, purple, green, and orange HUD panels
- Matching sidebar, header, health gauge, findings, history, and action panel
- No external image-path dependency

### Hover assistance

The Health page now includes hover tooltips for:

- Dashboard
- Games
- Media
- Music
- Cabinet Health
- Scanner & Tools
- Settings
- Run Health Scan
- Open Scanner & Tools

### Intelligence features retained

- weighted health engine
- health findings and recommendations
- health categories
- saved health history
- Popper/VPX/media/B2S/DOF checks
- game library and protected database editing
- automatic backups

### Version

`v0.5.3`

### Suggested Git commit

```text
v0.5.3: Apply approved Cabinet Health visual design and navigation tooltips
```

### Build

1. Extract the ZIP.
2. Open `VisualPinball.CommandCenter.csproj`.
3. Build > Clean Solution.
4. Build > Rebuild Solution.
5. Press F5.


## v0.5.3 fix

- Corrected malformed multiline C# string in `MainWindow.xaml.cs`
- Eliminates CS1039, CS1003, CS1001, and newline-in-constant errors


## v0.5.3 fix

- Corrected `HealthHistoryService.LoadAsync()`
- Replaced incompatible `List<HealthSnapshot> ?? HealthSnapshot[]` fallback
- Eliminates CS0019 operator `??` compile error
