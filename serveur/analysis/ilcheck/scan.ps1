param(
    [Parameter(Mandatory = $true)][string]$Assembly,
    [string]$Filter = "",
    [int]$Chunk = 400
)

$ErrorActionPreference = 'Continue'
$mono = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\MonoBleedingEdge\bin\mono.exe'
$managed = 'E:\Battle Aces (Beta)\unity\MainProjectBuild2\BattleAces_Data\Managed'
$tool = Join-Path $PSScriptRoot 'ilcheck.exe'
$env:MONO_PATH = $managed
$env:MONO_ENV_OPTIONS = ''

$safe = ($Assembly -replace '[^A-Za-z0-9_.-]', '_')
$outPath = Join-Path $env:TEMP ("ba_ilcheck_{0}.txt" -f $safe)
$all = New-Object System.Collections.Generic.List[string]
$skip = 0
$guard = 0

while ($guard -lt 200) {
    $guard++
    $tmp = Join-Path $env:TEMP ("ba_ilchunk_{0}.txt" -f $safe)
    $a = @($managed, $Assembly)
    $a += $(if ($Filter.Length -gt 0) { $Filter } else { '-' })
    $a += $skip
    $a += $Chunk
    & $mono $tool @a *> $tmp
    $code = $LASTEXITCODE
    $lines = @(Get-Content $tmp)
    foreach ($line in $lines) { $all.Add($line) }

    $done = $false
    foreach ($line in $lines) {
        if ($line -match '^types=\d+ slice=\d+\.\.\d+ checked=') { $done = $true }
    }
    if ($done) { break }

    $lastIdx = -1
    foreach ($line in $lines) {
        if ($line -match '^TYPE (\d+) ') { $lastIdx = [int]$Matches[1] }
    }
    $all.Add(("[crash] exit={0} lastType={1} skip={2}" -f $code, $lastIdx, $skip))
    if ($lastIdx -lt 0) { break }
    $skip = $lastIdx + 1
}

$all | Set-Content -Path $outPath -Encoding UTF8
Write-Output ("written {0} ({1} lines)" -f $outPath, $all.Count)
Write-Output ("failures: {0}" -f (($all | Where-Object { $_ -like 'FAIL *' }).Count))
