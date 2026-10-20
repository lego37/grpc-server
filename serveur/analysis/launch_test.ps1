param([string]$Cmd = "-frontoverride 127.0.0.1:10148", [int]$Wait = 35, [switch]$Keep)
$dir = 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\SmartSteamEmu'
$log = 'C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\Player.log'
Get-Process -Name 'Battle Aces','SmartSteamLoader_x64' -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 2
$ini = Get-Content "$dir\SmartSteamEmu.ini" -Raw -Encoding UTF8
$ini = $ini -replace '(?m)^CommandLine = .*$', "CommandLine = $Cmd"
[System.IO.File]::WriteAllText("$dir\SmartSteamEmu.ini", $ini, (New-Object System.Text.UTF8Encoding($false)))
Remove-Item $log -ErrorAction SilentlyContinue
Start-Process -FilePath "$dir\SmartSteamLoader_x64.exe" -WorkingDirectory $dir | Out-Null
Start-Sleep -Seconds $Wait
$g = Get-Process -Name 'Battle Aces' -ErrorAction SilentlyContinue
"game pid: $($g.Id)"
if (Test-Path $log) {
    Select-String -Path $log -Pattern 'Command Line Args|Steam Initialized|Steam Failed|replay|Replay|Marker|smoke' |
        ForEach-Object { $_.Line.Substring(0, [Math]::Min(230, $_.Line.Length)) }
} else { 'pas de Player.log' }
if (-not $Keep) {
    Get-Process -Name 'Battle Aces','SmartSteamLoader_x64' -ErrorAction SilentlyContinue | Stop-Process -Force
    'jeu ferme'
}
