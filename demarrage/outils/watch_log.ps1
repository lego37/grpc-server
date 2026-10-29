# ============================================================
#  watch_log.ps1 - copie horodatee d'un journal qui n'a pas de timestamps
#
#  Pourquoi : Player.log (Unity) ecrit des lignes sans heure. Pour mesurer
#  la chronologie du demarrage, on relit le fichier en flux et on prefixe
#  chaque nouvelle ligne avec le temps ecoule depuis le debut de la capture.
#
#  Usage :
#    powershell -NoProfile -ExecutionPolicy Bypass -File watch_log.ps1 `
#      -Path "C:\...\ba_retail.log" -Out "E:\...\capture.log" -TimeoutSec 180
#
#  Le fichier source peut ne pas exister au demarrage (Unity le cree).
#  Le script ne modifie jamais le journal source.
# ============================================================
param(
    [Parameter(Mandatory = $true)][string]$Path,
    [Parameter(Mandatory = $true)][string]$Out,
    [int]$TimeoutSec = 180,
    [int]$PollMs = 100
)

$ErrorActionPreference = "Stop"
$start = Get-Date
$deadline = $start.AddSeconds($TimeoutSec)
$reader = $null
$stream = $null
$outDir = Split-Path -Parent $Out
if ($outDir -and -not (Test-Path $outDir)) {
    New-Item -ItemType Directory -Path $outDir -Force | Out-Null
}
$writer = [System.IO.StreamWriter]::new(
    $Out,
    $false,
    [System.Text.UTF8Encoding]::new($false)
)
$writer.AutoFlush = $true
$writer.WriteLine((
    "=== capture demarree {0:yyyy-MM-dd HH:mm:ss.fff} | source {1} ===" -f
    $start, $Path
))

function Stamp([string]$line) {
    $delta = (Get-Date) - $start
    return ("[+{0,7:N3}s] {1}" -f $delta.TotalSeconds, $line)
}

try {
    $ended = $false
    while ((Get-Date) -lt $deadline) {
        if ($null -eq $reader) {
            if (-not (Test-Path -LiteralPath $Path)) {
                Start-Sleep -Milliseconds $PollMs
                continue
            }
            # FileShare.ReadWrite|Delete : Unity garde le fichier ouvert en écriture.
            $stream = [System.IO.FileStream]::new(
                $Path,
                [System.IO.FileMode]::Open,
                [System.IO.FileAccess]::Read,
                [System.IO.FileShare]::ReadWrite -bor [System.IO.FileShare]::Delete
            )
            $reader = [System.IO.StreamReader]::new(
                $stream,
                [System.Text.Encoding]::UTF8,
                $true
            )
            $writer.WriteLine((Stamp ("=== ouverture de {0} ===" -f $Path)))
        }

        $line = $reader.ReadLine()
        if ($null -ne $line) {
            $writer.WriteLine((Stamp $line))
            continue
        }

        # Unity peut remplacer/renommer le fichier en fin de vie.
        if (-not (Test-Path -LiteralPath $Path)) {
            $writer.WriteLine((Stamp "=== fichier supprime/renomme, fin ==="))
            $ended = $true
            break
        }
        Start-Sleep -Milliseconds $PollMs
    }
    if (-not $ended) {
        $writer.WriteLine((Stamp ("=== fin de capture (timeout {0}s) ===" -f $TimeoutSec)))
    }
} finally {
    if ($reader) { $reader.Dispose() }
    elseif ($stream) { $stream.Dispose() }
    $writer.Dispose()
}
