$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $PSScriptRoot
$projectFile = Join-Path $projectRoot "VisualPinball.CommandCenter.csproj"

Push-Location $projectRoot
try {
    dotnet build $projectFile -c Debug
}
finally {
    Pop-Location
}
