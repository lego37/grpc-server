param(
    [string]$Player = 'E:\BattleAcesPlayer\BattleAces.exe',
    [int]$Width = 1600,
    [int]$Height = 900,
    # Suffixe des captures/journaux : un par build verifie
    # (ex. -Tag verify5 pour le build #25, -Tag verify6 pour le build #26).
    [string]$Tag = 'verify5'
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
$log = "E:\BattleAces_${Tag}_menu.log"
$proc = Start-Process $exe -ArgumentList "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -logFile `"$log`"" -PassThru
$proc = Wait-Client 40
Start-Sleep -Seconds 9
$out = "E:\BattleAces_${Tag}_menu.png"
$info = & "$work\BattleAces_shot.ps1" -out $out -processId $proc.Id
$captures += "menu: $out | $info"
Stop-Player

# --- 2. Navigateur de replays ---
$env:BA_START_LOCALE = 'fr'
$env:BA_START_SCREEN = 'ReplayBrowser'
$log = "E:\BattleAces_${Tag}_browser.log"
$proc = Start-Process $exe -ArgumentList "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -logFile `"$log`"" -PassThru
$proc = Wait-Client 40
Start-Sleep -Seconds 10
$out = "E:\BattleAces_${Tag}_browser.png"
$info = & "$work\BattleAces_shot.ps1" -out $out -processId $proc.Id
$captures += "browser: $out | $info"

# --- 3. VOIR EN SOLO -> lecteur replay ---
# Le premier clic apres lancement peut atterrir decale sur ce poste. On vise
# (731,687) : le journal a montre un HIT sur ActionBar/SoloButton a cette
# position. Verifier ensuite la ligne [ClickDebug] dans $log ; si elle dit
# dessus=ActionBar (sans /SoloButton), relancer la capture.
& "$work\BattleAces_click.ps1" -x 731 -y 687 -processId $proc.Id -space client -wait 3000 | Out-Null
Start-Sleep -Seconds 9
$out = "E:\BattleAces_${Tag}_solo.png"
$info = & "$work\BattleAces_shot.ps1" -out $out -processId $proc.Id
$captures += "solo: $out | $info"
Stop-Player

$captures | ForEach-Object { Write-Output $_ }
Write-Output "--- dernier clic (ClickDebug) ---"
Select-String -Path "E:\BattleAces_${Tag}_browser.log" -Pattern '\[ClickDebug\] clic' -ErrorAction SilentlyContinue | Select-Object -Last 1 | ForEach-Object { $_.Line }