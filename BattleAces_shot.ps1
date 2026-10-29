param(
    [Parameter(Mandatory = $true)][string]$out,
    [int]$processId = 0,
    [switch]$noFocus
)

Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class BacShot {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
}
"@

if ($processId -eq 0) {
    $p = Get-Process -Name 'BattleAces' | Select-Object -First 1
} else {
    $p = Get-Process -Id $processId
}
if (-not $p) { throw 'BattleAces introuvable' }
if (-not $noFocus) {
    [BacShot]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
    Start-Sleep -Milliseconds 400
}
$r = New-Object BacShot+RECT
[BacShot]::GetWindowRect($p.MainWindowHandle, [ref]$r) | Out-Null
$w = $r.Right - $r.Left
$h = $r.Bottom - $r.Top
$bmp = New-Object System.Drawing.Bitmap $w, $h
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen($r.Left, $r.Top, 0, 0, $bmp.Size)
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$bmp.Dispose()
"rect=$($r.Left),$($r.Top),$($r.Right),$($r.Bottom) saved=$out"
