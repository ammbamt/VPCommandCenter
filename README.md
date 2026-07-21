# VisualPinball.net Command Center — Windows Prototype

A native Windows 10/11 WPF application scaffold built for PinUP Popper's SQLite database.

## Included now
- Dark, high-impact dashboard UI
- Automatic detection of common `PUPDatabase.db` locations
- Manual database picker
- Fast searchable game grid
- Emulator-aware data model
- Game detail inspector/editor
- Automatic timestamped backup before every save
- Transaction-based SQLite updates
- Placeholder navigation for Media Manager, Cabinet Health, Scanner, and Music Center

## Build on Windows
1. Install the .NET 8 SDK.
2. Extract this folder.
3. Open a terminal in the folder.
4. Run: `dotnet restore`
5. Run: `dotnet run`

To publish a self-contained Windows executable:
`dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true`

## Safety
Test against a copy of `PUPDatabase.db` first. The app creates a backup under `VPCommandCenter_Backups` before each save.

## Next build targets
- Integrated first-run scanner with visible progress and cancellation
- Media indexing database and previews
- Playlist editing
- Batch edit and undo history
- Cabinet health diagnostics
- Installer, updater, licensing, and VisualPinball.net branding assets
