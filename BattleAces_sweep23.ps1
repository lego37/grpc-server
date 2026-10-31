param(
    [string[]]$locales = @('ja','fr','ko','zh-HK','ru','en','de','es-419','es-ES','it','nl','pl','pt-BR','pt-PT','sv'),
    [int]$waitSeconds = 16,
    [switch]$solo
)

$exe = 'E:\BattleAcesPlayer\BattleAces.exe'
$shot = 'E:\Battle Aces (Beta)\work\BattleAces_shot.ps1'
$click = 'E:\Battle Aces (Beta)\work\BattleAces_click.ps1'

foreach ($loc in $locales) {
    $env:BA_START_LOCALE = $loc
    $env:BA_START_SCREEN = 'ReplayBrowser'
    $log = "E:\BattleAces_player23_$loc.log"
    $p = Start-Process -FilePath $exe -ArgumentList '-screen-width','1600','-screen-height','900','-screen-fullscreen','0','-logFile',$log -PassThru
    Start-Sleep -Seconds $waitSeconds
    if ($p.HasExited) {
        "LOCALE $loc : EXITED code=$($p.ExitCode)"
        continue
    }
    powershell -ExecutionPolicy Bypass -File $shot -out "E:\BattleAces_p23_${loc}_browser.png" -processId $p.Id | Out-Null
    if ($solo -and ($loc -eq 'ja' -or $loc -eq 'fr')) {
        powershell -ExecutionPolicy Bypass -File $click -x 656 -y 713 -processId $p.Id -wait 4000 -space client | Out-Null
        powershell -ExecutionPolicy Bypass -File $shot -out "E:\BattleAces_p23_${loc}_solo.png" -processId $p.Id | Out-Null
    }
    "LOCALE $loc : captured (pid=$($p.Id))"
    Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
}
'SWEEP DONE'
