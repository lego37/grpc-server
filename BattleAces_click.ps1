param(
    [int]$x = 0,
    [int]$y = 0,
    [int]$processId = 0,
    [int]$wait = 1500,
    [ValidateSet('client', 'reference', 'screen')][string]$space = 'client',
    [int]$referenceWidth = 1920,
    [int]$referenceHeight = 1080
)

# Envoie un clic a BattleAces.
#
#   -space client    : x,y dans la zone cliente (origine haut-gauche), defaut
#   -space reference : x,y dans la resolution de reference 1920x1080
#   -space screen    : x,y en coordonnees ecran absolues (ancien comportement)
#
# La fenetre est detectee automatiquement si -processId n'est pas fourni.

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class BacClick {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int X, int Y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extra);
  [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out RECT rect);
  [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  public const uint LEFTDOWN = 0x0002;
  public const uint LEFTUP = 0x0004;
  [StructLayout(LayoutKind.Sequential)]
  public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
  [StructLayout(LayoutKind.Sequential)]
  public struct POINT { public int X; public int Y; }
}
"@

[BacClick]::SetProcessDPIAware() | Out-Null

if ($processId -le 0) {
    $p = Get-Process -Name 'BattleAces' -ErrorAction SilentlyContinue | Select-Object -First 1
} else {
    $p = Get-Process -Id $processId -ErrorAction SilentlyContinue
}
if (-not $p) { throw 'BattleAces introuvable' }

$client = New-Object BacClick+RECT
[BacClick]::GetClientRect($p.MainWindowHandle, [ref]$client) | Out-Null
$origin = New-Object BacClick+POINT
$origin.X = 0
$origin.Y = 0
[BacClick]::ClientToScreen($p.MainWindowHandle, [ref]$origin) | Out-Null
$cw = $client.Right - $client.Left
$ch = $client.Bottom - $client.Top

$localX = 0
$localY = 0
switch ($space) {
    'client' {
        $localX = $x
        $localY = $y
    }
    'reference' {
        if ($referenceWidth -le 0 -or $referenceHeight -le 0) { throw 'reference invalide' }
        $localX = [int][Math]::Round($x * $cw / $referenceWidth)
        $localY = [int][Math]::Round($y * $ch / $referenceHeight)
    }
    'screen' {
        $localX = $x - $origin.X
        $localY = $y - $origin.Y
    }
}

$screenX = $origin.X + $localX
$screenY = $origin.Y + $localY

[BacClick]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
Start-Sleep -Milliseconds 400
[BacClick]::SetCursorPos($screenX, $screenY) | Out-Null
Start-Sleep -Milliseconds 300
[BacClick]::mouse_event([BacClick]::LEFTDOWN, 0, 0, 0, [UIntPtr]::Zero)
Start-Sleep -Milliseconds 150
[BacClick]::mouse_event([BacClick]::LEFTUP, 0, 0, 0, [UIntPtr]::Zero)
Start-Sleep -Milliseconds $wait

"clicked space=$space client=$localX,$localY screen=$screenX,$screenY client_size=${cw}x${ch} pid=$($p.Id)"
