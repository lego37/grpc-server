param(
    [Parameter(Mandatory = $true)][string]$out,
    [int]$processId = 0,
    [switch]$noFocus
)

# Capture la zone cliente de la fenetre BattleAces (pas la barre de titre ni
# les bordures) et dessine le curseur OS a sa position reelle. Les marqueurs
# ClickDebug utilisent les coordonnees client (origine en bas a gauche), donc
# une capture plein cadre decalait visuellement la croix de la hauteur de la
# barre de titre.

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class BacShot {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out RECT rect);
    [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X; public int Y; }
}
"@

[BacShot]::SetProcessDPIAware() | Out-Null

if ($processId -le 0) {
    $p = Get-Process -Name 'BattleAces' -ErrorAction SilentlyContinue | Select-Object -First 1
} else {
    $p = Get-Process -Id $processId -ErrorAction SilentlyContinue
}
if (-not $p) { throw 'BattleAces introuvable' }
if (-not $noFocus) {
    [BacShot]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
    Start-Sleep -Milliseconds 400
}

$client = New-Object BacShot+RECT
[BacShot]::GetClientRect($p.MainWindowHandle, [ref]$client) | Out-Null
$origin = New-Object BacShot+POINT
$origin.X = 0
$origin.Y = 0
[BacShot]::ClientToScreen($p.MainWindowHandle, [ref]$origin) | Out-Null

$w = $client.Right - $client.Left
$h = $client.Bottom - $client.Top
if ($w -le 0 -or $h -le 0) { throw "zone cliente invalide : ${w}x${h}" }

$bmp = New-Object System.Drawing.Bitmap $w, $h
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen($origin.X, $origin.Y, 0, 0, $bmp.Size)

# Curseur OS reel, puis un reticule de calibration (les deux doivent se
# superposer au pixel pres sur une capture non redimensionnee).
$cursor = [System.Windows.Forms.Cursor]::Position
$cx = $cursor.X - $origin.X
$cy = $cursor.Y - $origin.Y
if ($cx -ge 0 -and $cy -ge 0 -and $cx -lt $w -and $cy -lt $h) {
    $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::Magenta), 1
    $g.DrawLine($pen, $cx - 24, $cy, $cx + 24, $cy)
    $g.DrawLine($pen, $cx, $cy - 24, $cx, $cy + 24)
    $g.DrawEllipse($pen, $cx - 6, $cy - 6, 12, 12)
    $pen.Dispose()
    try {
        $current = [System.Windows.Forms.Cursor]::Current
        $current.Draw($g, (New-Object System.Drawing.Rectangle $cx, $cy, $current.Size.Width, $current.Size.Height))
    } catch {
        # Le dessin du curseur est un bonus : la croix reste la reference.
    }
}

$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$bmp.Dispose()

"client=$($origin.X),$($origin.Y),${w},${h} cursor_screen=$($cursor.X),$($cursor.Y) cursor_client=$cx,$cy saved=$out"
