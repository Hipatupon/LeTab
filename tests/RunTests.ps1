$ErrorActionPreference = "Stop"
$projectDir = Split-Path -Parent $PSScriptRoot
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$wpfDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
$appExe = Join-Path $projectDir "bin\Release\LeTab.exe"
$testExe = Join-Path $PSScriptRoot "LeTabTests.exe"
$shotDir = Join-Path $PSScriptRoot "screenshots"

if (-not (Test-Path $appExe)) {
    throw "Once build.ps1 ile uygulamayi derleyin."
}

New-Item -ItemType Directory -Force -Path $shotDir | Out-Null

# App config kopyala (WPF / .NET 4.8)
& $csc /target:exe /platform:x64 /out:$testExe `
    /r:"$appExe" `
    /r:"$wpfDir\PresentationFramework.dll" `
    /r:"$wpfDir\PresentationCore.dll" `
    /r:"$wpfDir\WindowsBase.dll" `
    /r:"System.Xaml.dll" `
    /r:"System.Drawing.dll" `
    /r:"System.IO.Compression.dll" `
    /r:"System.IO.Compression.FileSystem.dll" `
    /r:"System.Runtime.Serialization.dll" `
    (Join-Path $PSScriptRoot "LeTabTests.cs")

if ($LASTEXITCODE -ne 0) {
    throw "Test derlemesi basarisiz oldu."
}

# Test exe'nin LeTab.exe'yi ayni klasorden yukleyebilmesi icin kopyala
Copy-Item $appExe (Join-Path $PSScriptRoot "LeTab.exe") -Force
& $testExe $shotDir
$exitCode = $LASTEXITCODE
Remove-Item (Join-Path $PSScriptRoot "LeTab.exe") -Force -ErrorAction SilentlyContinue
if ($exitCode -ne 0) {
    throw "Bazi testler basarisiz oldu."
}
