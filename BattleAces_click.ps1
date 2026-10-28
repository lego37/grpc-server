param(
    [Parameter(Mandatory = $true)][int]$x,
    [Parameter(Mandatory = $true)][int]$y,
    [int]$processId = 55436,
    [int]$wait = 1500
)

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class BacClick {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int X, int Y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extra);
  public const uint LEFTDOWN = 0x0002;
  public const uint LEFTUP = 0x0004;
}
"@

$p = Get-Process -Id $processId -ErrorAction Stop
[BacClick]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
Start-Sleep -Milliseconds 400
[BacClick]::SetCursorPos($x, $y) | Out-Null
Start-Sleep -Milliseconds 300
[BacClick]::mouse_event([BacClick]::LEFTDOWN, 0, 0, 0, [UIntPtr]::Zero)
Start-Sleep -Milliseconds 150
[BacClick]::mouse_event([BacClick]::LEFTUP, 0, 0, 0, [UIntPtr]::Zero)
Start-Sleep -Milliseconds $wait

"clicked $x,$y"
