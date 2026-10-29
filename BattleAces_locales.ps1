param(
    [Parameter(Mandatory = $true)][int]$processId
)

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class BacLoc {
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
$codes = @('fr','en','de','es-419','es-ES','it','ja','ko','nl','pl','pt-BR','pt-PT','ru','sv','zh-CN','zh-HK')

function Focus {
    [BacLoc]::SetForegroundWindow($hwnd) | Out-Null
    Start-Sleep -Milliseconds 250
}

function ClickAt([int]$x, [int]$y) {
    Focus
    [BacLoc]::SetCursorPos($x, $y) | Out-Null
    Start-Sleep -Milliseconds 220
    [BacLoc]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 120
    [BacLoc]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 700
}

function Shot([string]$path) {
    Focus
    $r = New-Object BacLoc+RECT
    [BacLoc]::GetWindowRect($hwnd, [ref]$r) | Out-Null
    $w = $r.Right - $r.Left
    $h = $r.Bottom - $r.Top
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($r.Left, $r.Top, 0, 0, $bmp.Size)
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $bmp.Dispose()
}

function SendDelta([int]$delta) {
    if ($delta -gt 0) {
        for ($i = 0; $i -lt $delta; $i++) {
            [System.Windows.Forms.SendKeys]::SendWait('{DOWN}')
            Start-Sleep -Milliseconds 110
        }
    } elseif ($delta -lt 0) {
        for ($i = 0; $i -lt (-$delta); $i++) {
            [System.Windows.Forms.SendKeys]::SendWait('{UP}')
            Start-Sleep -Milliseconds 110
        }
    }
    Start-Sleep -Milliseconds 200
}

$current = 0
for ($target = 1; $target -lt $codes.Count; $target++) {
    ClickAt 593 636
    SendDelta ($target - $current)
    [System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
    Start-Sleep -Milliseconds 1700
    $current = $target
    $path = 'E:\BattleAces_loc_{0:D2}_{1}.png' -f $target, $codes[$target]
    Shot $path
    "locale $target $($codes[$target]) -> $path"
}

# Retour au francais (index 0).
ClickAt 593 636
SendDelta (-$current)
[System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
Start-Sleep -Milliseconds 1700
Shot 'E:\BattleAces_loc_00_fr.png'
'locale 0 fr restored'

