param(
    [string]$Player = 'E:\BattleAcesPlayer\BattleAces.exe',
    [int]$Width = 1600,
    [int]$Height = 900
)

$ErrorActionPreference = 'Stop'
$work = 'E:\Battle Aces (Beta)\work'
$exe  = $Player

function Stop-Player {
    Get-Process -Name 'BattleAces' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
}

function Wait-Client([int]$timeoutSec = 30) {
    $deadline = (Get-Date).AddSeconds($timeoutSec)
    while ((Get-Date) -lt $deadline) {
        $p = Get-Process -Name 'BattleAces' -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($p) {
            Start-Sleep -Seconds 2
            return $p
        }
        Start-Sleep -Milliseconds 500
    }
    throw 'BattleAces ne demarre pas'
}

$captures = @()

# --- 1. Menu principal (fr) ---
Stop-Player
$env:BA_START_LOCALE = 'fr'
Remove-Item Env:\BA_START_SCREEN -ErrorAction SilentlyContinue
$log = 'E:\BattleAces_verify5_menu.log'
$proc = Start-Process $exe -ArgumentList "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -logFile `"$log`"" -PassThru
$proc = Wait-Client 40
Start-Sleep -Seconds 9
$out = 'E:\BattleAces_verify5_menu.png'
$info = & "$work\BattleAces_shot.ps1" -out $out -processId $proc.Id
$captures += "menu: $out | $info"
Stop-Player

# --- 2. Navigateur de replays ---
$env:BA_START_LOCALE = 'fr'
$env:BA_START_SCREEN = 'ReplayBrowser'
$log = 'E:\BattleAces_verify5_browser.log'
$proc = Start-Process $exe -ArgumentList "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -logFile `"$log`"" -PassThru
$proc = Wait-Client 40
Start-Sleep -Seconds 10
$out = 'E:\BattleAces_verify5_browser.png'
$info = & "$work\BattleAces_shot.ps1" -out $out -processId $proc.Id
$captures += "browser: $out | $info"

# --- 3. VOIR EN SOLO -> lecteur replay ---
# Le premier clic apres lancement peut atterrir decale sur ce poste. On vise
# (731,687) : le journal a montre un HIT sur ActionBar/SoloButton a cette
# position. Verifier ensuite la ligne [ClickDebug] dans $log ; si elle dit
# dessus=ActionBar (sans /SoloButton), relancer la capture.
& "$work\BattleAces_click.ps1" -x 731 -y 687 -processId $proc.Id -space client -wait 3000 | Out-Null
Start-Sleep -Seconds 9
$out = 'E:\BattleAces_verify5_solo.png'
$info = & "$work\BattleAces_shot.ps1" -out $out -processId $proc.Id
$captures += "solo: $out | $info"
Stop-Player

$captures | ForEach-Object { Write-Output $_ }
Write-Output "--- dernier clic (ClickDebug) ---"
Select-String -Path 'E:\BattleAces_verify5_browser.log' -Pattern '\[ClickDebug\] clic' -ErrorAction SilentlyContinue | Select-Object -Last 1 | ForEach-Object { $_.Line }
