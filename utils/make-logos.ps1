<#
.SYNOPSIS
DS4Windows BR: draws the app logos and writes the .ico files.

.DESCRIPTION
Vector drawing (WPF) of the DS4Windows BR controller logo in five styles and
multi-size .ico output (16-256 px, PNG frames). Re-run after changing a color
or a shape; the files land in DS4Windows\ and DS4Windows\Resources\.

  DS4W.ico            A  Degradê (default: exe, window, tray, installer)
  DS4W - Neon.ico     B  Neon contorno
  DS4W - BR.ico       C  Monograma BR
  DS4W - White.ico       Branco (silhouette)
  DS4W - Black.ico       Preto (silhouette)

.EXAMPLE
powershell -ExecutionPolicy Bypass -File utils\make-logos.ps1 [-PreviewDir somewhere]
#>
param([string]$PreviewDir)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName PresentationCore, PresentationFramework, WindowsBase

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$appDir = Join-Path (Split-Path -Parent $scriptDir) "DS4Windows"

function C([string]$hex) { [Windows.Media.ColorConverter]::ConvertFromString($hex) }
function B([string]$hex) { $b = New-Object Windows.Media.SolidColorBrush (C $hex); $b.Freeze(); $b }
function Pen($brush, [double]$w) { $p = New-Object Windows.Media.Pen($brush, $w); $p.LineJoin = 'Round'; $p.StartLineCap = 'Round'; $p.EndLineCap = 'Round'; $p }

$teal = "#39C5BB"; $pink = "#E12885"; $amber = "#F2B84B"; $mint = "#5FD6CD"
$ink = "#08201D"; $dark = "#0F1618"; $card = "#172124"; $line = "#2A3B40"; $light = "#E6F4F2"

$grad = New-Object Windows.Media.LinearGradientBrush((C $teal), (C $pink), (New-Object Windows.Point 0, 0), (New-Object Windows.Point 1, 1))
$grad.Freeze()

# Controller in a 100x100 box (body spans x 15-85, y 29-74).
$bodyData = "M22,38 C22,33 26,30 31,30 L69,30 C74,30 78,33 78,38 L84,62 C86,70 80,76 74,72 L66,64 C64,62 62,61 59,61 L41,61 C38,61 36,62 34,64 L26,72 C20,76 14,70 16,62 Z"
$body = [Windows.Media.Geometry]::Parse($bodyData)
function Rect($x, $y, $w, $h, $r) { New-Object Windows.Media.RectangleGeometry((New-Object Windows.Rect $x, $y, $w, $h), $r, $r) }
function Circle($x, $y, $r) { New-Object Windows.Media.EllipseGeometry((New-Object Windows.Point $x, $y), $r, $r) }
$pad = Rect 41 33.5 18 10.5 2.5
$stickL = Circle 40.5 53.5 4.4
$stickR = Circle 59.5 53.5 4.4
$dBtn = Circle 50 50.6 3.3
$dpad = [Windows.Media.Geometry]::Parse("M29.6,40.8 h2.8 v2.8 h2.8 v2.8 h-2.8 v2.8 h-2.8 v-2.8 h-2.8 v-2.8 h2.8 Z")
$face = @(@(69, 41.2, $teal), @(65, 45.2, $pink), @(73, 45.2, $amber), @(69, 49.2, $mint))

function Text([Windows.Media.DrawingContext]$dc, [string]$s, $brush, [double]$size, [double]$cx, [double]$cy) {
    $tf = New-Object Windows.Media.Typeface((New-Object Windows.Media.FontFamily "Segoe UI"), 'Normal', 'Black', 'Normal')
    $ft = New-Object Windows.Media.FormattedText($s, [Globalization.CultureInfo]::InvariantCulture, 'LeftToRight', $tf, $size, $brush, 1.0)
    $dc.DrawText($ft, (New-Object Windows.Point ($cx - $ft.Width / 2), ($cy - $ft.Height / 2)))
}

# Draws one style into a 100x100 space.
function Draw-Logo([Windows.Media.DrawingContext]$dc, [string]$style) {
    $tile = Rect 2 2 96 96 22
    switch ($style) {
        "A" {
            $dc.DrawGeometry($grad, $null, $tile)
            $dc.PushTransform((New-Object Windows.Media.TranslateTransform 0, -1))
            $dc.PushTransform((New-Object Windows.Media.ScaleTransform 1.32, 1.32, 50, 51))
            $dc.DrawGeometry((B $ink), $null, $body)
            $dc.DrawGeometry((B $teal), $null, $pad)
            $dc.DrawGeometry((B $light), $null, $dpad)
            foreach ($f in $face) { $dc.DrawGeometry((B $f[2]), $null, (Circle $f[0] $f[1] 1.75)) }
            foreach ($s in @($stickL, $stickR)) { $dc.DrawGeometry((B $line), (Pen (B $teal) 1.1), $s) }
            $dc.DrawGeometry((B $pink), $null, $dBtn)
            Text $dc "D" (B $light) 4.6 50 50.5
            $dc.Pop(); $dc.Pop()
        }
        "B" {
            $dc.DrawGeometry((B $dark), (Pen (B $line) 1.6), $tile)
            $dc.PushTransform((New-Object Windows.Media.ScaleTransform 1.32, 1.32, 50, 51))
            $dc.DrawGeometry($null, (Pen $grad 2.6), $body)
            $dc.DrawGeometry($null, (Pen (B $mint) 1.3), $pad)
            $dc.DrawGeometry($null, (Pen (B $teal) 1.3), $stickL)
            $dc.DrawGeometry($null, (Pen (B $pink) 1.3), $stickR)
            $dc.DrawGeometry($null, (Pen (B "#8FB0AC") 1.0), $dpad)
            foreach ($f in $face) { $dc.DrawGeometry((B $f[2]), $null, (Circle $f[0] $f[1] 1.5)) }
            Text $dc "D" (B $pink) 7.2 50 50.2
            $dc.Pop()
        }
        "C" {
            $dc.DrawGeometry((B $card), (Pen (B $line) 1.2), $tile)
            $dc.PushTransform((New-Object Windows.Media.ScaleTransform 1.32, 1.32, 50, 51))
            $dc.DrawGeometry($grad, $null, $body)
            $dc.DrawGeometry((B $dark), $null, (Rect 38.5 32.5 23 12.5 3))
            Text $dc "BR" (B $light) 8.4 50 38.6
            $dc.DrawGeometry((B $dark), $null, $dpad)
            foreach ($f in $face) { $dc.DrawGeometry((B $dark), $null, (Circle $f[0] $f[1] 1.6)) }
            foreach ($s in @($stickL, $stickR)) { $dc.DrawGeometry((B $dark), (Pen (B $light) 0.9), $s) }
            $dc.DrawGeometry((B $light), $null, $dBtn)
            Text $dc "D" (B $dark) 4.6 50 50.5
            $dc.Pop()
        }
        { $_ -in "White", "Black" } {
            $fill = if ($style -eq "White") { B "#FFFFFF" } else { B "#101010" }
            $holes = New-Object Windows.Media.GeometryGroup
            foreach ($g in @($pad, $stickL, $stickR, $dBtn, $dpad)) { $holes.Children.Add($g) }
            foreach ($f in $face) { $holes.Children.Add((Circle $f[0] $f[1] 1.75)) }
            $shape = [Windows.Media.Geometry]::Combine($body, $holes, 'Exclude', $null)
            $dc.PushTransform((New-Object Windows.Media.ScaleTransform 1.3, 1.3, 50, 51))
            $dc.DrawGeometry($fill, $null, $shape)
            $dc.Pop()
        }
    }
}

# Tray/taskbar sizes (32 px and below). Like the classic DS4Windows tray icon:
# one bold, flat shape that fills the whole icon, with only the details that
# survive at 16-32 px (touchpad, sticks, "D" button). No tile behind it, so
# the controller gets every pixel.
function Draw-Small([Windows.Media.DrawingContext]$dc, [string]$style) {
    # Body spans x 15-85 / y 29-74 in the 100 box; stretch it to the edges.
    $dc.PushTransform((New-Object Windows.Media.TranslateTransform 0, -2))
    $dc.PushTransform((New-Object Windows.Media.ScaleTransform 1.40, 1.40, 50, 52))
    $padS = Rect 41 33.5 18 9.5 2.5
    $sticksS = @((Circle 38.5 53 5.2), (Circle 61.5 53 5.2))
    $dS = Circle 50 50.5 3.4
    switch ($style) {
        "A" {
            $dc.DrawGeometry($grad, $null, $body)
            $dc.DrawGeometry((B $ink), $null, $padS)
            foreach ($s in $sticksS) { $dc.DrawGeometry((B $ink), $null, $s) }
            $dc.DrawGeometry((B $light), $null, $dS)
        }
        "B" {
            $dc.DrawGeometry((B $dark), (Pen $grad 5.5), $body)
            $dc.DrawGeometry((B $teal), $null, $sticksS[0])
            $dc.DrawGeometry((B $pink), $null, $sticksS[1])
            $dc.DrawGeometry((B $mint), $null, $padS)
        }
        "C" {
            $dc.DrawGeometry($grad, $null, $body)
            $dc.DrawGeometry((B $dark), $null, (Rect 38.5 32.5 23 11.5 3))
            foreach ($s in $sticksS) { $dc.DrawGeometry((B $dark), $null, $s) }
            $dc.DrawGeometry((B $light), $null, $dS)
        }
        { $_ -in "White", "Black" } {
            $fill = if ($style -eq "White") { B "#FFFFFF" } else { B "#101010" }
            $holes = New-Object Windows.Media.GeometryGroup
            foreach ($g in @($padS, $sticksS[0], $sticksS[1], $dS)) { $holes.Children.Add($g) }
            $shape = [Windows.Media.Geometry]::Combine($body, $holes, 'Exclude', $null)
            $dc.DrawGeometry($fill, $null, $shape)
        }
    }
    $dc.Pop(); $dc.Pop()
}

# Supersampling: draw at 8x, then shrink with a high-quality filter. Small
# icons come out much cleaner than drawing straight at 16-32 px.
Add-Type -AssemblyName System.Drawing
# In-app badges (about 32-48 px on screen): same logo, but with a big "D"
# button and chunkier sticks/buttons so the D and the controller read clearly.
function Draw-Medium([Windows.Media.DrawingContext]$dc, [string]$style) {
    $tile = Rect 0 0 100 100 22
    $padM = Rect 40 32.5 20 8.5 2.5
    $sticksM = @((Circle 35.5 53 5), (Circle 64.5 53 5))
    $dM = Circle 50 51 6.2
    $dpadM = [Windows.Media.Geometry]::Parse("M27.6,38.6 h3.6 v3.6 h3.6 v3.6 h-3.6 v3.6 h-3.6 v-3.6 h-3.6 v-3.6 h3.6 Z")
    $faceM = @(@(71, 38.6, $teal), @(66.4, 43.4, $pink), @(75.6, 43.4, $amber), @(71, 48.2, $mint))
    $scale = New-Object Windows.Media.ScaleTransform 1.36, 1.36, 50, 50
    switch ($style) {
        "B" {
            $dc.DrawGeometry((B $dark), $null, $tile)
            $dc.PushTransform($scale)
            $dc.DrawGeometry($null, (Pen $grad 3.4), $body)
            $dc.DrawGeometry($null, (Pen (B $mint) 1.8), $padM)
            $dc.DrawGeometry($null, (Pen (B $teal) 1.8), $sticksM[0])
            $dc.DrawGeometry($null, (Pen (B $pink) 1.8), $sticksM[1])
            Text $dc "D" (B $pink) 11 50 50.6
        }
        "C" {
            $dc.DrawGeometry((B $card), $null, $tile)
            $dc.PushTransform($scale)
            $dc.DrawGeometry($grad, $null, $body)
            $dc.DrawGeometry((B $dark), $null, (Rect 38 31.5 24 11 3))
            Text $dc "BR" (B $light) 8.6 50 36.9
            foreach ($s in $sticksM) { $dc.DrawGeometry((B $dark), $null, $s) }
            $dc.DrawGeometry((B $light), $null, $dM)
            Text $dc "D" (B $dark) 8.6 50 50.9
        }
        default {
            $dc.DrawGeometry($grad, $null, $tile)
            $dc.PushTransform($scale)
            $dc.DrawGeometry((B $ink), $null, $body)
            $dc.DrawGeometry((B $teal), $null, $padM)
            $dc.DrawGeometry((B $light), $null, $dpadM)
            foreach ($f in $faceM) { $dc.DrawGeometry((B $f[2]), $null, (Circle $f[0] $f[1] 2.3)) }
            foreach ($s in $sticksM) { $dc.DrawGeometry((B $line), (Pen (B $teal) 1.6), $s) }
            $dc.DrawGeometry((B $pink), $null, $dM)
            Text $dc "D" (B "#FFFFFF") 8.6 50 50.9
        }
    }
    $dc.Pop()
}

function Render-Png([string]$style, [int]$size, [string]$mode = "full") {
    $big = [Math]::Min(1024, $size * 8)
    $visual = New-Object Windows.Media.DrawingVisual
    $dc = $visual.RenderOpen()
    $dc.PushTransform((New-Object Windows.Media.ScaleTransform ($big / 100.0), ($big / 100.0)))
    switch ($mode) {
        "small" { Draw-Small $dc $style }
        "medium" { Draw-Medium $dc $style }
        default { Draw-Logo $dc $style }
    }
    $dc.Pop()
    $dc.Close()
    $bmp = New-Object Windows.Media.Imaging.RenderTargetBitmap($big, $big, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
    $bmp.Render($visual)
    $enc = New-Object Windows.Media.Imaging.PngBitmapEncoder
    $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bmp))
    $bigStream = New-Object IO.MemoryStream
    $enc.Save($bigStream)
    $bigStream.Position = 0
    $src = [System.Drawing.Image]::FromStream($bigStream)
    $dst = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($dst)
    $g.CompositingMode = 'SourceCopy'
    $g.CompositingQuality = 'HighQuality'
    $g.InterpolationMode = 'HighQualityBicubic'
    $g.PixelOffsetMode = 'HighQuality'
    $g.SmoothingMode = 'HighQuality'
    $attr = New-Object System.Drawing.Imaging.ImageAttributes
    $attr.SetWrapMode([System.Drawing.Drawing2D.WrapMode]::TileFlipXY)
    $g.DrawImage($src, (New-Object System.Drawing.Rectangle 0, 0, $size, $size), 0, 0, $big, $big, [System.Drawing.GraphicsUnit]::Pixel, $attr)
    $g.Dispose(); $src.Dispose()
    $ms = New-Object IO.MemoryStream
    $dst.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $dst.Dispose()
    , $ms.ToArray()
}

function Write-Ico([string]$style, [string[]]$targets) {
    # Largest first: WPF Image/BitmapFrame uses the first frame.
    $sizes = 256, 128, 64, 48, 40, 32, 24, 20, 16
    $frames = foreach ($s in $sizes) { , (Render-Png $style $s) }
    $ms = New-Object IO.MemoryStream
    $w = New-Object IO.BinaryWriter($ms)
    $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count)
    $offset = 6 + 16 * $sizes.Count
    for ($i = 0; $i -lt $sizes.Count; $i++) {
        $s = $sizes[$i]; $len = $frames[$i].Length
        $w.Write([byte]($s % 256)); $w.Write([byte]($s % 256)); $w.Write([byte]0); $w.Write([byte]0)
        $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$len); $w.Write([uint32]$offset)
        $offset += $len
    }
    foreach ($f in $frames) { $w.Write($f) }
    $w.Flush()
    foreach ($t in $targets) {
        [IO.File]::WriteAllBytes($t, $ms.ToArray())
        # Sharp 256 px PNG next to each Resources icon, for logos shown inside the app.
        if ($t -like "*\Resources\*" -and $style -in "A", "B", "C") {
            [IO.File]::WriteAllBytes([IO.Path]::ChangeExtension($t, ".png"), $frames[0])
            # 128 px "medium" version for the small in-app badges (title bar, status bar).
            [IO.File]::WriteAllBytes(($t -replace "\.ico$", " small.png"), (Render-Png $style 128 "medium"))
        }
    }
    if ($PreviewDir) {
        New-Item -ItemType Directory -Force $PreviewDir | Out-Null
        [IO.File]::WriteAllBytes((Join-Path $PreviewDir "logo-$style-256.png"), $frames[0])
        [IO.File]::WriteAllBytes((Join-Path $PreviewDir "logo-$style-32.png"), $frames[5])
        [IO.File]::WriteAllBytes((Join-Path $PreviewDir "logo-$style-16.png"), $frames[-1])
    }
}

$res = Join-Path $appDir "Resources"
Write-Ico "A" @((Join-Path $appDir "DS4W.ico"), (Join-Path $res "DS4W.ico"))
Write-Ico "B" @((Join-Path $res "DS4W - Neon.ico"))
Write-Ico "C" @((Join-Path $res "DS4W - BR.ico"))
Write-Ico "White" @((Join-Path $res "DS4W - White.ico"))
Write-Ico "Black" @((Join-Path $res "DS4W - Black.ico"))
# Big copies for the README, GitHub and mod pages (Nexus etc.).
$docs = Join-Path (Split-Path $appDir) "docs\images"
New-Item -ItemType Directory -Force $docs | Out-Null
[IO.File]::WriteAllBytes((Join-Path $docs "logo.png"), (Render-Png "A" 1024))
[IO.File]::WriteAllBytes((Join-Path $docs "logo-neon.png"), (Render-Png "B" 1024))
[IO.File]::WriteAllBytes((Join-Path $docs "logo-br.png"), (Render-Png "C" 1024))
Write-Host "Logos prontas em $res e $docs"
