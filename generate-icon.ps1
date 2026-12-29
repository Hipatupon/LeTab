param(
    [string]$LogoPath = "$PSScriptRoot\assets\letab-logo.png",
    [string]$OutputPath = "$PSScriptRoot\assets\letab.ico"
)

Add-Type -AssemblyName System.Drawing

function New-IconPngBytesFromLogo([System.Drawing.Image]$SourceImage, [int]$Size) {
    $bmp = New-Object System.Drawing.Bitmap($Size, $Size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
    $g.Clear([System.Drawing.Color]::Transparent)

    $pad = if ($Size -le 24) { 0.0 } else { [Math]::Max(1.0, $Size * 0.03) }
    $rectSize = $Size - $pad * 2
    $radius = $rectSize * 0.18
    $d = $radius * 2

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc($pad, $pad, $d, $d, 180, 90)
    $path.AddArc($pad + $rectSize - $d, $pad, $d, $d, 270, 90)
    $path.AddArc($pad + $rectSize - $d, $pad + $rectSize - $d, $d, $d, 0, 90)
    $path.AddArc($pad, $pad + $rectSize - $d, $d, $d, 90, 90)
    $path.CloseFigure()

    $g.SetClip($path)

    # En-boy oranini koruyarak kare icini doldur (cover)
    $scale = [Math]::Max($rectSize / $SourceImage.Width, $rectSize / $SourceImage.Height)
    $drawW = $SourceImage.Width * $scale
    $drawH = $SourceImage.Height * $scale
    $drawX = $pad + ($rectSize - $drawW) * 0.5
    $drawY = $pad + ($rectSize - $drawH) * 0.5

    $wrap = New-Object System.Drawing.Imaging.ImageAttributes
    $wrap.SetWrapMode([System.Drawing.Drawing2D.WrapMode]::TileFlipXY)
    $destRect = New-Object System.Drawing.Rectangle([int][Math]::Round($drawX), [int][Math]::Round($drawY), [int][Math]::Round($drawW), [int][Math]::Round($drawH))
    $g.DrawImage($SourceImage, $destRect, 0, 0, $SourceImage.Width, $SourceImage.Height, [System.Drawing.GraphicsUnit]::Pixel, $wrap)
    $wrap.Dispose()
    $g.ResetClip()

    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bytes = $ms.ToArray()

    $ms.Dispose()
    $path.Dispose()
    $g.Dispose()
    $bmp.Dispose()
    return ,$bytes
}

if (-not (Test-Path $LogoPath)) {
    throw "Logo gorseli bulunamadi: $LogoPath"
}

$sourceImg = [System.Drawing.Image]::FromFile($LogoPath)
try {
    $sizes = @(16, 32, 48, 64, 128, 256)
    $images = @()
    foreach ($s in $sizes) {
        $images += ,@($s, (New-IconPngBytesFromLogo $sourceImg $s))
    }
}
finally {
    $sourceImg.Dispose()
}

$dir = [System.IO.Path]::GetDirectoryName($OutputPath)
if ($dir -and -not (Test-Path $dir)) {
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
}

$fs = New-Object System.IO.FileStream($OutputPath, [System.IO.FileMode]::Create)
$bw = New-Object System.IO.BinaryWriter($fs)

# ICONDIR header
$bw.Write([UInt16]0)
$bw.Write([UInt16]1)
$bw.Write([UInt16]$images.Count)

$offset = 6 + (16 * $images.Count)
foreach ($entry in $images) {
    $s = [int]$entry[0]
    $data = [byte[]]$entry[1]
    $w = if ($s -ge 256) { [byte]0 } else { [byte]$s }
    $h = if ($s -ge 256) { [byte]0 } else { [byte]$s }
    $bw.Write($w)
    $bw.Write($h)
    $bw.Write([byte]0)
    $bw.Write([byte]0)
    $bw.Write([UInt16]1)
    $bw.Write([UInt16]32)
    $bw.Write([UInt32]$data.Length)
    $bw.Write([UInt32]$offset)
    $offset += $data.Length
}

foreach ($entry in $images) {
    $data = [byte[]]$entry[1]
    $bw.Write($data)
}

$bw.Dispose()
$fs.Dispose()
Write-Host "Icon olusturuldu (logodan): $OutputPath"
