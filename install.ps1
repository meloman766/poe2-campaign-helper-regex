# Installs the built CampaignRoute plugin into a GameHelper folder.
# Build first:  dotnet build Plugins\CampaignRoute\CampaignRoute.csproj -c Release
# Then:         powershell -ExecutionPolicy Bypass -File Plugins\CampaignRoute\install.ps1 -Target "D:\GameHelper"

param(
    [Parameter(Mandatory = $true)]
    [string]$Target
)

$ErrorActionPreference = "Stop"

$pluginName = "CampaignRoute"
$root = $PSScriptRoot
$built = Join-Path $root "bin\Release\net10.0-windows\win-x64\$pluginName.dll"

if (-not (Test-Path $built)) {
    throw "Не найден $built. Сначала: dotnet build Plugins\$pluginName\$pluginName.csproj -c Release"
}

if (-not (Test-Path $Target)) {
    throw "Нет папки $Target"
}

$pluginsDir = Join-Path $Target "Plugins"
if (-not (Test-Path $pluginsDir)) {
    New-Item -ItemType Directory -Path $pluginsDir | Out-Null
}

$destination = Join-Path $pluginsDir $pluginName
if (-not (Test-Path $destination)) {
    New-Item -ItemType Directory -Path $destination | Out-Null
}

Copy-Item $built (Join-Path $destination "$pluginName.dll") -Force
$pdb = [System.IO.Path]::ChangeExtension($built, ".pdb")
if (Test-Path $pdb) {
    Copy-Item $pdb (Join-Path $destination "$pluginName.pdb") -Force
}

Write-Host "Установлено: $destination\$pluginName.dll"
Write-Host "Включи плагин в GameHelper -> Plugins -> $pluginName"
