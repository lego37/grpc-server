param(
    [string]$Player = 'E:\BattleAcesPlayer\BattleAces.exe',
    [int]$Width = 1600,
    [int]$Height = 900,
    [string]$Tag = 'verify30'
)

# Verifie sur le player : fond anime (2 captures espacees), navigation vers la
# boutique et ouverture d'un dialogue retail (OUVRIR). Les clics sont valides
# par le journal [ClickDebug] du player.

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
        if ($p) { Start-Sleep -Seconds 2; return $p }
        Start-Sleep -Milliseconds 500
    }
    throw 'BattleAces ne demarre pas'
}

Stop-Player
$env:BA_START_LOCALE = 'fr'
Remove-Item Env:\BA_START_SCREEN -ErrorAction SilentlyContinue
$log = "E:\BattleAces_${Tag}_dialog.log"
$proc = Start-Process $exe -ArgumentList "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -logFile `"$log`"" -PassThru
$proc = Wait-Client 40

# 1. fond anime : deux captures espacees de 6 s
Start-Sleep -Seconds 5
$out1 = "E:\BattleAces_${Tag}_anim1.png"
& "$work\BattleAces_shot.ps1" -out $out1 -processId $proc.Id | Out-Null
Start-Sleep -Seconds 6
$out2 = "E:\BattleAces_${Tag}_anim2.png"
& "$work\BattleAces_shot.ps1" -out $out2 -processId $proc.Id | Out-Null
Write-Output "anim: $out1 $out2"

# 2. boutique (BOUTIQUE, colonne gauche) puis OUVRIR (bouton de caisse).
& "$work\BattleAces_click.ps1" -x 150 -y 585 -processId $proc.Id -space client -wait 2500 | Out-Null
Start-Sleep -Seconds 3
$out3 = "E:\BattleAces_${Tag}_shop.png"
& "$work\BattleAces_shot.ps1" -out $out3 -processId $proc.Id | Out-Null
& "$work\BattleAces_click.ps1" -x 625 -y 731 -processId $proc.Id -space client -wait 2500 | Out-Null
Start-Sleep -Seconds 3
$out4 = "E:\BattleAces_${Tag}_dialog.png"
& "$work\BattleAces_shot.ps1" -out $out4 -processId $proc.Id | Out-Null
Write-Output "shop: $out3 dialog: $out4"
Stop-Player

Write-Output "--- clics (ClickDebug) ---"
Select-String -Path $log -Pattern '\[ClickDebug\] clic' -ErrorAction SilentlyContinue | Select-Object -Last 2 | ForEach-Object { $_.Line }
