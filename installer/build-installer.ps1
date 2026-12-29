param(
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"
$installerDir = $PSScriptRoot
$projectDir = Split-Path -Parent $installerDir
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$appExe = Join-Path $projectDir "bin\Release\LeTab.exe"
$iconPath = Join-Path $projectDir "assets\letab.ico"
$logoPath = Join-Path $projectDir "assets\letab-logo.png"
$distDir = Join-Path $projectDir "dist"
$outExe = Join-Path $distDir "LeTab-Setup.exe"

if (-not (Test-Path $appExe)) {
    & (Join-Path $projectDir "build.ps1") -Configuration Release
}

if (-not (Test-Path $distDir)) {
    New-Item -ItemType Directory -Force -Path $distDir | Out-Null
}

Write-Host "LeTab-Setup.exe olusturuluyor..."
& $csc /target:winexe /platform:x64 /optimize+ /out:$outExe `
    /win32icon:"$iconPath" `
    /resource:"$appExe,LeTab.exe" `
    /resource:"$iconPath,letab.ico" `
    /resource:"$logoPath,letab-logo.png" `
    /r:"System.dll" `
    /r:"System.Drawing.dll" `
    /r:"System.Web.Extensions.dll" `
    /r:"System.Windows.Forms.dll" `
    (Join-Path $installerDir "LeTabSetup.cs")

if ($LASTEXITCODE -ne 0) {
    throw "Installer derlemesi basarisiz oldu (kod: $LASTEXITCODE)."
}

$sizeMb = [Math]::Round((Get-Item $outExe).Length / 1MB, 2)
Write-Host "Kurulum dosyasi hazir: $outExe ($sizeMb MB)"
