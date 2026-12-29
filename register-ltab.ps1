param(
    [switch]$Unregister
)

$ErrorActionPreference = "Stop"
$exePath = Join-Path $PSScriptRoot "bin\Release\LeTab.exe"
$iconPath = Join-Path $PSScriptRoot "assets\letab.ico"

if ($Unregister) {
    Remove-Item -Path "HKCU:\Software\Classes\.ltab" -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item -Path "HKCU:\Software\Classes\LeTab.Project" -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host ".ltab dosya iliskilendirmesi kaldirildi."
    exit 0
}

if (-not (Test-Path $exePath)) {
    throw "Once build.ps1 ile uygulamayi derleyin: $exePath bulunamadi."
}

New-Item -Path "HKCU:\Software\Classes\.ltab" -Force | Out-Null
Set-ItemProperty -Path "HKCU:\Software\Classes\.ltab" -Name "(Default)" -Value "LeTab.Project"

New-Item -Path "HKCU:\Software\Classes\LeTab.Project" -Force | Out-Null
Set-ItemProperty -Path "HKCU:\Software\Classes\LeTab.Project" -Name "(Default)" -Value "LeTab Proje Dosyası"

New-Item -Path "HKCU:\Software\Classes\LeTab.Project\DefaultIcon" -Force | Out-Null
if (Test-Path $iconPath) {
    Set-ItemProperty -Path "HKCU:\Software\Classes\LeTab.Project\DefaultIcon" -Name "(Default)" -Value "`"$iconPath`""
} else {
    Set-ItemProperty -Path "HKCU:\Software\Classes\LeTab.Project\DefaultIcon" -Name "(Default)" -Value "`"$exePath`",0"
}

New-Item -Path "HKCU:\Software\Classes\LeTab.Project\shell\open\command" -Force | Out-Null
Set-ItemProperty -Path "HKCU:\Software\Classes\LeTab.Project\shell\open\command" -Name "(Default)" -Value "`"$exePath`" `"%1`""

Write-Host ".ltab dosya iliskilendirmesi aktif kullanici (HKCU) icin kaydedildi."
