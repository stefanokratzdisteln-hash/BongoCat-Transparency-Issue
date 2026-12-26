#requires -Version 5.1
# Draw original, scale-independent artwork for the package, Store and Win32 shell.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Stage,
    [Parameter(Mandatory)][string]$Marketing
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName System.Drawing

foreach ($path in $Stage,$Marketing) {
    if ($path -notmatch '^(?:[A-Za-z]:[\\/]|\\\\[^\\]+\\[^\\]+)') {
        throw 'Use absolute paths for both Stage and Marketing.'
    }
}
$package = [IO.Path]::GetFullPath($Stage).TrimEnd('\') + '\'
$output = [IO.Path]::GetFullPath($Marketing).TrimEnd('\') + '\'
if ($output.StartsWith($package,[StringComparison]::OrdinalIgnoreCase)) {
    throw 'Marketing assets must stay outside the package.'
}
$assets = [IO.Directory]::CreateDirectory((Join-Path $package 'Assets')).FullName
$null = [IO.Directory]::CreateDirectory($output)

function New-HoverArtwork([int]$Width,[int]$Height) {
    # Render on a 1000-unit square and center it in the wide tile without stretching.
    $factor = if ($Height -lt 64) { 8 } else { 4 }
    $side = $Height * $factor
    $high = [Drawing.Bitmap]::new($side,$side,[Drawing.Imaging.PixelFormat]::Format32bppPArgb)
    $g = [Drawing.Graphics]::FromImage($high)
    $shape = [Drawing.Drawing2D.GraphicsPath]::new()
    $cursor = [Drawing.Drawing2D.GraphicsPath]::new()
    $tile = [Drawing.Drawing2D.LinearGradientBrush]::new(
        [Drawing.Point]::new(160,0),[Drawing.Point]::new(820,1000),
        [Drawing.Color]::FromArgb(25,54,95),[Drawing.Color]::FromArgb(6,19,47))
    $mint = [Drawing.Drawing2D.LinearGradientBrush]::new(
        [Drawing.Point]::new(325,136),[Drawing.Point]::new(457,628),
        [Drawing.Color]::FromArgb(240,141,255,221),[Drawing.Color]::FromArgb(217,10,210,171))
    $teal = [Drawing.Drawing2D.LinearGradientBrush]::new(
        [Drawing.Point]::new(488,245),[Drawing.Point]::new(684,749),
        [Drawing.Color]::FromArgb(190,74,241,231),[Drawing.Color]::FromArgb(228,5,151,202))
    $overlap = [Drawing.Drawing2D.LinearGradientBrush]::new(
        [Drawing.Point]::new(453,265),[Drawing.Point]::new(515,621),
        [Drawing.Color]::FromArgb(228,196,255,239),[Drawing.Color]::FromArgb(170,77,243,218))
    $line = if ($Height -le 24) { 58 } elseif ($Height -le 48) { 47 } else { 38 }
    $outline = [Drawing.Pen]::new([Drawing.Color]::FromArgb(11,32,64),[single]$line)
    $rim = [Drawing.Pen]::new([Drawing.Color]::White,[single]17)
    $shadow = [Drawing.Pen]::new([Drawing.Color]::FromArgb(65,2,16,39),[single]($line+14))
    try {
        $g.SmoothingMode = 'AntiAlias'
        $g.PixelOffsetMode = 'HighQuality'
        $g.ScaleTransform(($side / 1000.0),($side / 1000.0))
        $shape.AddArc(8,8,432,432,180,90)
        $shape.AddArc(560,8,432,432,270,90)
        $shape.AddArc(560,560,432,432,0,90)
        $shape.AddArc(8,560,432,432,90,90)
        $shape.CloseFigure()
        $g.FillPath($tile,$shape)
        $shape.Reset()
        $shape.AddEllipse(138,139,474,474)
        $g.FillPath($mint,$shape)
        $g.FillEllipse($teal,376,272,474,474)
        $g.SetClip($shape)
        $g.FillEllipse($overlap,376,272,474,474)
        $g.ResetClip()
        $cursor.AddPolygon([Drawing.Point[]]@(
            [Drawing.Point]::new(369,339),[Drawing.Point]::new(797,572),
            [Drawing.Point]::new(621,619),[Drawing.Point]::new(752,796),
            [Drawing.Point]::new(648,872),[Drawing.Point]::new(519,694),
            [Drawing.Point]::new(419,844)))
        $outline.LineJoin = $rim.LineJoin = $shadow.LineJoin = 'Round'
        $state = $g.Save()
        $g.TranslateTransform(1,12)
        $g.DrawPath($shadow,$cursor)
        $g.Restore($state)
        $g.DrawPath($outline,$cursor)
        $g.FillPath([Drawing.Brushes]::White,$cursor)
        $g.DrawPath($rim,$cursor)
        $g.Flush()

        $image = [Drawing.Bitmap]::new($Width,$Height,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $dest = [Drawing.Graphics]::FromImage($image)
        $stream = [IO.MemoryStream]::new()
        try {
            $dest.InterpolationMode = 'HighQualityBicubic'
            $dest.PixelOffsetMode = 'HighQuality'
            $bounds = [Drawing.Rectangle]::new((($Width-$Height)/2),0,$Height,$Height)
            $dest.DrawImage($high,$bounds,0,0,$side,$side,[Drawing.GraphicsUnit]::Pixel)
            $image.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
            return ,$stream.ToArray()
        } finally {
            $stream.Dispose()
            $dest.Dispose()
            $image.Dispose()
        }
    } finally {
        foreach ($o in $shadow,$rim,$outline,$overlap,$teal,$mint,$tile,$cursor,$shape,$g,$high) {
            $o.Dispose()
        }
    }
}

foreach ($spec in @(
    @('StoreLogo',50,50), @('Square44x44Logo',44,44),
    @('Square150x150Logo',150,150), @('Wide310x150Logo',310,150)
)) {
    foreach ($scale in 1,2,4) {
        $suffix = if ($scale -eq 1) { '' } else { '.scale-' + ($scale*100) }
        $file = Join-Path $assets ($spec[0]+$suffix+'.png')
        $bytes = New-HoverArtwork ($spec[1]*$scale) ($spec[2]*$scale)
        [IO.File]::WriteAllBytes($file,$bytes)
    }
}
foreach ($size in 300,1080) {
    $bytes = New-HoverArtwork $size $size
    [IO.File]::WriteAllBytes((Join-Path $output "StoreIcon-$size.png"),$bytes)
}

# Windows supports PNG-compressed 32-bit ICO entries. A zero dimension means 256.
$sizes = @(16,24,32,48,64,128,256)
$entries = @()
foreach ($size in $sizes) {
    $entries += ,(New-HoverArtwork $size $size)
}
$writer = [IO.BinaryWriter]::new([IO.File]::Create((Join-Path $output 'Hover.ico')))
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Count)
    $offset = 6 + 16*$sizes.Count
    for ($i = 0; $i -lt $sizes.Count; $i++) {
        $dimension = [byte]($sizes[$i] % 256)
        $writer.Write($dimension)
        $writer.Write($dimension)
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([uint32]$entries[$i].Length)
        $writer.Write([uint32]$offset)
        $offset += $entries[$i].Length
    }
    foreach ($entry in $entries) { $writer.Write([byte[]]$entry) }
} finally { $writer.Dispose() }
