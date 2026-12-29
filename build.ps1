param(
    [ValidateSet("Release", "Debug")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$projectDir = $PSScriptRoot
$msbuild = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"

if (-not (Test-Path $msbuild)) {
    throw "MSBuild bulunamadi: $msbuild"
}

$logoPath = Join-Path $projectDir "assets\letab-logo.png"
$iconPath = Join-Path $projectDir "assets\letab.ico"
$regenIcon = (-not (Test-Path $iconPath)) -or ((Test-Path $logoPath) -and ((Get-Item $logoPath).LastWriteTime -gt (Get-Item $iconPath).LastWriteTime))
if ($regenIcon) {
    & (Join-Path $projectDir "generate-icon.ps1") -LogoPath $logoPath -OutputPath $iconPath
}

Write-Host "LeTab derleniyor ($Configuration)..."
& $msbuild (Join-Path $projectDir "LeTab.csproj") /p:Configuration=$Configuration /t:Rebuild /v:minimal /nologo

if ($LASTEXITCODE -ne 0) {
    throw "Derleme basarisiz oldu (kod: $LASTEXITCODE)."
}

$exe = Join-Path $projectDir "bin\$Configuration\LeTab.exe"
Write-Host "Derleme tamamlandi: $exe"
