# Builds the per-slot dev icons by tinting every frame in antinotepad.ico.
# With no -Color it writes all six. Each icon's page color equals its badge token in DevSlotTokens.
[CmdletBinding()]
param(
    [ValidateSet('All', 'Blue', 'Red', 'Green', 'Purple', 'Orange', 'Silver')]
    [string]$Color = 'All'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$sourcePath = Join-Path $PSScriptRoot '..\product\AntiNotepad\antinotepad.ico'
$outputDirectory = Join-Path $PSScriptRoot '..\product\AntiNotepad'
$sourceBytes = [System.IO.File]::ReadAllBytes($sourcePath)

if ($sourceBytes.Length -lt 6 -or
    [System.BitConverter]::ToUInt16($sourceBytes, 0) -ne 0 -or
    [System.BitConverter]::ToUInt16($sourceBytes, 2) -ne 1) {
    throw "Source is not a valid ICO file: $sourcePath"
}

$frameCount = [int][System.BitConverter]::ToUInt16($sourceBytes, 4)
$directoryEnd = 6 + (16 * $frameCount)
if ($frameCount -lt 1 -or $directoryEnd -gt $sourceBytes.Length) {
    throw "Source ICO has an invalid image directory: $sourcePath"
}

# Same hex values as product/AntiNotepad/Theme/DevSlotTokens.cs; the selftest fails if an icon drifts from its token.
$slotTokens = @{
    Blue = '#6fa8dc'; Red = '#e57f7f'; Green = '#7fc58f'; Purple = '#b39ddb'; Orange = '#ee7a24'; Silver = '#b6c0c8'
}
# The source icon's page color; every colored pixel moves by the page's offset to its token.
$basePage = '#F2B84B'

function ConvertTo-Hsl([double]$Red, [double]$Green, [double]$Blue) {
    $maximum = [Math]::Max($Red, [Math]::Max($Green, $Blue))
    $minimum = [Math]::Min($Red, [Math]::Min($Green, $Blue))
    $delta = $maximum - $minimum
    $lightness = ($maximum + $minimum) / 2.0
    if ($delta -eq 0.0) { return @(0.0, 0.0, $lightness) }
    $saturation = if ($lightness -le 0.5) { $delta / ($maximum + $minimum) } else { $delta / (2.0 - $maximum - $minimum) }
    $hue = if ($maximum -eq $Red) { (($Green - $Blue) / $delta) % 6.0 }
        elseif ($maximum -eq $Green) { (($Blue - $Red) / $delta) + 2.0 }
        else { (($Red - $Green) / $delta) + 4.0 }
    $hue *= 60.0
    if ($hue -lt 0.0) { $hue += 360.0 }
    @($hue, $saturation, $lightness)
}

function ConvertFrom-Hsl([double]$Hue, [double]$Saturation, [double]$Lightness) {
    $chroma = (1.0 - [Math]::Abs((2.0 * $Lightness) - 1.0)) * $Saturation
    $secondary = $chroma * (1.0 - [Math]::Abs((($Hue / 60.0) % 2.0) - 1.0))
    $match = $Lightness - ($chroma / 2.0)
    $rgb = switch ([int][Math]::Floor($Hue / 60.0) % 6) {
        0 { @($chroma, $secondary, 0.0) }
        1 { @($secondary, $chroma, 0.0) }
        2 { @(0.0, $chroma, $secondary) }
        3 { @(0.0, $secondary, $chroma) }
        4 { @($secondary, 0.0, $chroma) }
        default { @($chroma, 0.0, $secondary) }
    }
    $rgb | ForEach-Object {
        [int][Math]::Max(0.0, [Math]::Min(255.0, [Math]::Round(($_ + $match) * 255.0, [MidpointRounding]::AwayFromZero)))
    }
}

function ConvertFrom-Hex([string]$Hex) {
    ConvertTo-Hsl ([Convert]::ToInt32($Hex.Substring(1, 2), 16) / 255.0) ([Convert]::ToInt32($Hex.Substring(3, 2), 16) / 255.0) ([Convert]::ToInt32($Hex.Substring(5, 2), 16) / 255.0)
}

function Write-DevIcon([string]$SlotColor) {
    $token = ConvertFrom-Hex $slotTokens[$SlotColor]
    $base = ConvertFrom-Hex $basePage
    $saturationScale = $token[1] / $base[1]
    $lightnessShift = $token[2] - $base[2]
    $outputPath = Join-Path $outputDirectory ("antinotepad-dev-{0}.ico" -f $SlotColor.ToLowerInvariant())
    $frames = [System.Collections.Generic.List[object]]::new()

    for ($index = 0; $index -lt $frameCount; $index++) {
        $entryOffset = 6 + (16 * $index)
        $widthByte = [byte]$sourceBytes[$entryOffset]
        $heightByte = [byte]$sourceBytes[$entryOffset + 1]
        $frameLength = [int][System.BitConverter]::ToUInt32($sourceBytes, $entryOffset + 8)
        $frameOffset = [int][System.BitConverter]::ToUInt32($sourceBytes, $entryOffset + 12)

        if ($frameLength -lt 1 -or $frameOffset -lt $directoryEnd -or
            $frameOffset -gt ($sourceBytes.Length - $frameLength)) {
            throw "Source ICO entry $index points outside the file."
        }

        $frameBytes = [byte[]]::new($frameLength)
        [System.Array]::Copy($sourceBytes, $frameOffset, $frameBytes, 0, $frameLength)
        $sourceStream = [System.IO.MemoryStream]::new($frameBytes, $false)
        $sourceImage = $null
        $outputImage = $null
        $outputStream = $null
        try {
            $sourceImage = [System.Drawing.Bitmap]::new($sourceStream)
            $outputImage = [System.Drawing.Bitmap]::new(
                $sourceImage.Width,
                $sourceImage.Height,
                [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)

            for ($y = 0; $y -lt $sourceImage.Height; $y++) {
                for ($x = 0; $x -lt $sourceImage.Width; $x++) {
                    $pixel = $sourceImage.GetPixel($x, $y)
                    $hsl = ConvertTo-Hsl ($pixel.R / 255.0) ($pixel.G / 255.0) ($pixel.B / 255.0)

                    # Keep transparent pixels and near-neutral ink unchanged. Recolor the page and its edges toward the token.
                    if ($pixel.A -eq 0 -or $hsl[1] -lt 0.10) {
                        $outputImage.SetPixel($x, $y, $pixel)
                        continue
                    }

                    $saturation = [Math]::Min(1.0, $hsl[1] * $saturationScale)
                    $lightness = [Math]::Max(0.0, [Math]::Min(0.95, $hsl[2] + $lightnessShift))
                    $rgb = @(ConvertFrom-Hsl $token[0] $saturation $lightness)
                    $outputImage.SetPixel($x, $y, [System.Drawing.Color]::FromArgb($pixel.A, $rgb[0], $rgb[1], $rgb[2]))
                }
            }

            $outputStream = [System.IO.MemoryStream]::new()
            $outputImage.Save($outputStream, [System.Drawing.Imaging.ImageFormat]::Png)
            $frames.Add([pscustomobject]@{
                WidthByte  = $widthByte
                HeightByte = $heightByte
                Reserved   = [byte]$sourceBytes[$entryOffset + 3]
                ColorCount = [byte]$sourceBytes[$entryOffset + 2]
                Planes     = [System.BitConverter]::ToUInt16($sourceBytes, $entryOffset + 4)
                BitCount   = [System.BitConverter]::ToUInt16($sourceBytes, $entryOffset + 6)
                PngBytes   = $outputStream.ToArray()
                Width      = $sourceImage.Width
                Height     = $sourceImage.Height
            })
        }
        finally {
            if ($outputStream) { $outputStream.Dispose() }
            if ($outputImage) { $outputImage.Dispose() }
            if ($sourceImage) { $sourceImage.Dispose() }
            $sourceStream.Dispose()
        }
    }

    $icoStream = [System.IO.MemoryStream]::new()
    $writer = [System.IO.BinaryWriter]::new($icoStream)
    try {
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]$frames.Count)

        $nextImageOffset = 6 + (16 * $frames.Count)
        foreach ($frame in $frames) {
            $writer.Write([byte]$frame.WidthByte)
            $writer.Write([byte]$frame.HeightByte)
            $writer.Write([byte]$frame.ColorCount)
            $writer.Write([byte]$frame.Reserved)
            $writer.Write([uint16]$frame.Planes)
            $writer.Write([uint16]$frame.BitCount)
            $writer.Write([uint32]$frame.PngBytes.Length)
            $writer.Write([uint32]$nextImageOffset)
            $nextImageOffset += $frame.PngBytes.Length
        }

        foreach ($frame in $frames) { $writer.Write([byte[]]$frame.PngBytes) }
        [System.IO.File]::WriteAllBytes($outputPath, $icoStream.ToArray())
    }
    finally {
        $writer.Dispose()
        $icoStream.Dispose()
    }

    $dimensions = ($frames | ForEach-Object { '{0}x{1}' -f $_.Width, $_.Height }) -join ', '
    Write-Output ("Wrote {0} ({1} frames: {2}; page {3})." -f $outputPath, $frames.Count, $dimensions, $slotTokens[$SlotColor])
}

$colors = if ($Color -eq 'All') { @('Blue', 'Red', 'Green', 'Purple', 'Orange', 'Silver') } else { @($Color) }
foreach ($slotColor in $colors) { Write-DevIcon $slotColor }
