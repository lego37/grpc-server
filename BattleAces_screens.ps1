param(
    [Parameter(Mandatory = $true)][int]$processId
)

Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class BacScr {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int X, int Y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extra);
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
}
"@

$p = Get-Process -Id $processId
$hwnd = $p.MainWindowHandle

function Focus {
    [BacScr]::SetForegroundWindow($hwnd) | Out-Null
    Start-Sleep -Milliseconds 250
}

function ClickAt([int]$x, [int]$y, [int]$wait = 1200) {
    Focus
    [BacScr]::SetCursorPos($x, $y) | Out-Null
    Start-Sleep -Milliseconds 220
    [BacScr]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 120
    [BacScr]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds $wait
}

function Shot([string]$path) {
    Focus
    $r = New-Object BacScr+RECT
    [BacScr]::GetWindowRect($hwnd, [ref]$r) | Out-Null
    $w = $r.Right - $r.Left
    $h = $r.Bottom - $r.Top
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($r.Left, $r.Top, 0, 0, $bmp.Size)
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $bmp.Dispose()
}

$screens = @(
    @{ name = 'cosmetics'; x = 130; y = 539 },
    @{ name = 'friends';   x = 130; y = 574 },
    @{ name = 'shop';      x = 130; y = 621 },
    @{ name = 'battlepass';x = 130; y = 452 },
    @{ name = 'leaderboard';x = 1455; y = 191 },
    @{ name = 'collection';x = 1457; y = 653 },
    @{ name = 'profile';   x = 133; y = 180 },
    @{ name = 'uncapped';  x = 1449; y = 137 }
)

# Revenir au menu depuis l'ecran courant (Deck).
ClickAt 1497 872 1100

foreach ($s in $screens) {
    ClickAt $s.x $s.y 1600
    Shot ('E:\BattleAces_player14_' + $s.name + '.png')
    "opened $($s.name)"
    ClickAt 1497 872 1100
}

# Fin: menu principal.
Shot 'E:\BattleAces_player14_menu_end.png'
'done'
