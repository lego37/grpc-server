# ============================================================
#  Lanceur unifie Battle Aces (client retail + FrontEmu + Steam reel)
#
#  Pourquoi ce lanceur ?
#  ---------------------
#  SmartSteamLoader (SmartSteamEmu) ecrivait dans le registre :
#      HKCU\Software\Valve\Steam\ActiveProcess\SteamClientDll(64)
#  des chemins vers SmartSteamEmu.dll / SmartSteamEmu64.dll. Ce reglage
#  detourne TOUTE l'API Steam, meme la vraie steam_api64_o.dll de Valve :
#  le jeu recevait alors l'identite SSE (76561200028960933 / "lego37")
#  au lieu du compte Steam connecte, et aucun ticket d'authentification
#  reel n'etait disponible. Il suffit de remettre les DLL de Steam pour
#  retrouver la vraie identite (76561198090297144 / "ilego37").
#
#  Ce script verifie et repare ce reglage AVANT chaque lancement, demarre
#  FrontEmu si besoin, puis lance Battle Aces.exe en direct (sans
#  SmartSteamLoader) avec -frontoverride.
#
#  Usage :
#    lancer_battle_aces.bat                     partie normale
#    lancer_battle_aces.bat -ServeurSeul        FrontEmu seulement
#    lancer_battle_aces.bat -Replay dernier     dernier replay AutoSaveReplays
#    lancer_battle_aces.bat -Replay "C:\...\mon.rep"
#    lancer_battle_aces.bat -Stop               ferme le jeu (et FrontEmu si
#                                               ce lanceur l'avait demarre)
#    lancer_battle_aces.bat -Force              ferme un client deja lance
#
#  Options : -Port 10148, -FeatureFlags 15, -LogFile <chemin sans espaces>
#
#  Le lanceur n'arrete JAMAIS Steam et ne touche pas aux autres comptes.
#  Sauvegarde du registre avant reparation :
#      %TEMP%\steam_activeprocess_backup_<horodatage>.txt
#  Etat du lancement (PIDs) :
#      %TEMP%\battle_aces_launcher.json
# ============================================================

[CmdletBinding()]
param(
    [switch]$Stop,
    [switch]$ServeurSeul,
    [string]$Replay = "",
    [int]$Port = 10148,
    [int]$FeatureFlags = 15,
    [switch]$Force,
    [string]$LogFile = ""
)

$ErrorActionPreference = "Stop"

$FrontDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$GameDir = "E:\Battle Aces (Beta)\Battle Aces (Beta) - free"
$GameExe = Join-Path $GameDir "Battle Aces.exe"
$PluginDir = Join-Path $GameDir "Battle Aces_Data\Plugins\x86_64"
$SteamDir = "C:\Program Files (x86)\Steam"
$StateFile = Join-Path $env:TEMP "battle_aces_launcher.json"
$Python = "C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe"
$AutoSave = Join-Path $env:USERPROFILE "AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays"
$SmokeDir = Join-Path $GameDir "Battle Aces_Data\StreamingAssets\SmokeTestReplay"

if (-not $LogFile) {
    $LogFile = Join-Path $env:TEMP "ba_retail.log"
}

function Write-Step([string]$Message) {
    Write-Host ("[{0}] {1}" -f (Get-Date -Format "HH:mm:ss"), $Message)
}

function Fail([string]$Message) {
    Write-Host ("ERREUR : " + $Message) -ForegroundColor Red
    exit 1
}

function Test-Port([int]$Number) {
    $client = New-Object System.Net.Sockets.TcpClient
    try {
        $client.Connect("127.0.0.1", $Number)
        return $true
    } catch {
        return $false
    } finally {
        $client.Dispose()
    }
}

function Get-GameProcess {
    Get-Process -Name "Battle Aces" -ErrorAction SilentlyContinue | Select-Object -First 1
}

function Stop-GameProcess([int]$Seconds = 8) {
    $game = Get-GameProcess
    if (-not $game) {
        Write-Step "Battle Aces n'est pas lance."
        return
    }
    Write-Step ("Fermeture de Battle Aces (PID {0})..." -f $game.Id)
    $game.CloseMainWindow() | Out-Null
    for ($i = 0; $i -lt $Seconds; $i++) {
        Start-Sleep -Seconds 1
        $game.Refresh()
        if ($game.HasExited) {
            Write-Step "Battle Aces ferme proprement."
            return
        }
    }
    Write-Step "Le client ne repond pas : arret force."
    Stop-Process -Id $game.Id -Force
}

function Read-LauncherState {
    if (-not (Test-Path $StateFile)) { return $null }
    try {
        return (Get-Content $StateFile -Raw | ConvertFrom-Json)
    } catch {
        return $null
    }
}

function Save-LauncherState($State) {
    $State | ConvertTo-Json | Set-Content -Path $StateFile -Encoding UTF8
}

function Stop-OwnedFrontEmu($State) {
    if (-not $State) { return }
    if (-not $State.frontStarted) {
        Write-Step "FrontEmu n'a pas ete demarre par ce lanceur : laisse en place."
        return
    }
    $process = Get-Process -Id ([int]$State.frontPid) -ErrorAction SilentlyContinue
    if (-not $process) {
        Write-Step "FrontEmu deja arrete."
        return
    }
    Write-Step ("Arret de FrontEmu (PID {0})..." -f $process.Id)
    Stop-Process -Id $process.Id -Force
}

function Repair-SteamRegistry {
    $steam = Get-Process -Name "steam" -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $steam) {
        $steamExe = Join-Path $SteamDir "steam.exe"
        if (-not (Test-Path $steamExe)) {
            Fail "Steam est introuvable ($steamExe). Installe ou demarre Steam, puis relance."
        }
        Write-Step "Steam n'est pas lance : demarrage..."
        Start-Process -FilePath $steamExe | Out-Null
        for ($i = 0; $i -lt 60; $i++) {
            Start-Sleep -Seconds 1
            $steam = Get-Process -Name "steam" -ErrorAction SilentlyContinue | Select-Object -First 1
            if ($steam) { break }
        }
        if (-not $steam) {
            Fail "Steam n'a pas demarre dans les 60 s."
        }
    }

    $key = "HKCU:\Software\Valve\Steam\ActiveProcess"
    if (-not (Test-Path $key)) {
        Fail "Cle $key absente. Lance Steam une fois avec un compte connecte."
    }

    $dll = Join-Path $SteamDir "steamclient.dll"
    $dll64 = Join-Path $SteamDir "steamclient64.dll"
    if (-not (Test-Path $dll) -or -not (Test-Path $dll64)) {
        Fail "steamclient.dll / steamclient64.dll absents de $SteamDir."
    }

    $props = Get-ItemProperty -Path $key
    $currentDll = [string]$props.SteamClientDll
    $currentDll64 = [string]$props.SteamClientDll64
    $currentPid = 0
    if ($null -ne $props.pid) { $currentPid = [int]$props.pid }

    $needRepair = ($currentDll -ne $dll) -or ($currentDll64 -ne $dll64) -or ($currentPid -ne $steam.Id)
    if ($needRepair) {
        $stamp = Get-Date -Format "yyyyMMdd_HHmmss"
        $backup = Join-Path $env:TEMP ("steam_activeprocess_backup_{0}.txt" -f $stamp)
        reg query "HKCU\Software\Valve\Steam\ActiveProcess" /s 2>$null | Set-Content -Path $backup -Encoding UTF8
        if ($currentDll -match "SmartSteam") {
            Write-Step "Registre Steam detourne par SmartSteamEmu : reparation."
        } else {
            Write-Step "Registre Steam a mettre a jour (PID/DLL) : reparation."
        }
        Set-ItemProperty -Path $key -Name "SteamClientDll" -Value $dll
        Set-ItemProperty -Path $key -Name "SteamClientDll64" -Value $dll64
        New-ItemProperty -Path $key -Name "pid" -Value $steam.Id -PropertyType DWord -Force | Out-Null
        Write-Step ("Registre repare -> {0} (pid={1})" -f $dll64, $steam.Id)
        Write-Step ("Sauvegarde : {0}" -f $backup)
    } else {
        Write-Step ("Registre Steam OK (pid={0}, DLL Valve)." -f $steam.Id)
    }

    # ActiveUser est ecrit par Steam apres la connexion du compte.
    $activeUser = [uint64]0
    for ($i = 0; $i -lt 30; $i++) {
        $value = Get-ItemProperty -Path $key -Name "ActiveUser" -ErrorAction SilentlyContinue
        if ($null -ne $value) { $activeUser = [uint64]$value.ActiveUser }
        if ($activeUser -ne 0) { break }
        Start-Sleep -Seconds 1
    }
    if ($activeUser -eq 0) {
        Write-Step "ATTENTION : ActiveUser=0 (Steam n'est pas connecte). Le login du jeu echouera."
    } else {
        # ActiveUser contient l'account id 32 bits, pas le SteamID64.
        $accountId = [uint64]$activeUser
        $steamId64 = [uint64]76561197960265728 + $accountId
        Write-Step ("Compte Steam actif : {0} (account id {1})." -f $steamId64, $accountId)
    }
}

function Assert-RelayInstalled {
    $target = Join-Path $PluginDir "steam_api64.dll"
    $original = Join-Path $PluginDir "steam_api64_o.dll"
    $relayIni = Join-Path $PluginDir "steam_api64_relay.ini"

    foreach ($path in @($target, $original, $relayIni)) {
        if (-not (Test-Path $path)) {
            Fail ("Relais Steam incomplet : {0} manquant. Reinstalle avec relay\shim\install.ps1." -f $path)
        }
    }

    $signature = Get-AuthenticodeSignature -FilePath $original
    if ($signature.Status -ne "Valid" -or $signature.SignerCertificate.Subject -notmatch "Valve") {
        Fail "steam_api64_o.dll n'est pas la DLL Valve signee : reinstalle le relais (relay\shim\install.ps1)."
    }

    $buildDll = "E:\Battle Aces (Beta)\relay\shim\build\steam_api64.dll"
    if (Test-Path $buildDll) {
        $installedHash = (Get-FileHash -Path $target -Algorithm SHA256).Hash
        $buildHash = (Get-FileHash -Path $buildDll -Algorithm SHA256).Hash
        if ($installedHash -ne $buildHash) {
            Write-Step "ATTENTION : le proxy installe differe du build du relais (proxy obsolete ?)."
        } else {
            Write-Step "Relais Steam installe et a jour."
        }
    }
}

function Start-FrontEmu {
    if (Test-Port $Port) {
        Write-Step ("FrontEmu deja en ecoute sur {0} : reutilise." -f $Port)
        return @{ pid = 0; started = $false }
    }

    if (-not (Test-Path $Python)) {
        $command = Get-Command python -ErrorAction SilentlyContinue
        if (-not $command) {
            Fail "python.exe introuvable (ni $Python ni dans PATH)."
        }
        $script:Python = $command.Source
    }

    $arguments = @(
        "front_emu.py",
        "--port", $Port,
        "--bind", "0.0.0.0",
        "--game-address", "127.0.0.1",
        "--game-port", $Port,
        "--feature-flags", $FeatureFlags
    )
    Write-Step ("Demarrage de FrontEmu sur {0}..." -f $Port)
    $process = Start-Process -FilePath $Python -ArgumentList $arguments `
        -WorkingDirectory $FrontDir -WindowStyle Hidden -PassThru

    for ($i = 0; $i -lt 30; $i++) {
        Start-Sleep -Seconds 1
        if (Test-Port $Port) {
            Write-Step ("FrontEmu pret (PID {0})." -f $process.Id)
            return @{ pid = $process.Id; started = $true }
        }
        if ($process.HasExited) {
            Fail "FrontEmu s'est arrete au demarrage : voir serveur\frontemu\front_emu.log."
        }
    }
    Fail "FrontEmu n'ecoute pas sur le port $Port apres 30 s."
}

function Resolve-Replay([string]$Value) {
    if ([string]::IsNullOrWhiteSpace($Value)) {
        return ""
    }
    if ($Value -in @("dernier", "latest", "auto", "DERNIER")) {
        if (-not (Test-Path $AutoSave)) {
            Fail ("Dossier AutoSaveReplays introuvable : {0}" -f $AutoSave)
        }
        $latest = Get-ChildItem -Path $AutoSave -Filter "*.rep" -File -ErrorAction SilentlyContinue |
            Sort-Object LastWriteTime -Descending | Select-Object -First 1
        if (-not $latest) {
            Fail ("Aucun replay .rep dans {0}" -f $AutoSave)
        }
        return $latest.FullName
    }
    $resolved = [System.IO.Path]::GetFullPath($Value)
    if (-not (Test-Path $resolved)) {
        Fail ("Replay introuvable : {0}" -f $resolved)
    }
    return $resolved
}

function Install-Replay([string]$Path) {
    if (-not (Test-Path $SmokeDir)) {
        New-Item -ItemType Directory -Path $SmokeDir -Force | Out-Null
    }
    Get-ChildItem -Path $SmokeDir -Filter "*.rep" -File -ErrorAction SilentlyContinue | Remove-Item -Force
    $destination = Join-Path $SmokeDir (Split-Path -Leaf $Path)
    Copy-Item -Path $Path -Destination $destination -Force
    Write-Step ("Replay copie : {0}" -f $destination)
}

# --------------------------------------------------------------------------
#  Arret
# --------------------------------------------------------------------------
if ($Stop) {
    $state = Read-LauncherState
    Stop-GameProcess
    Stop-OwnedFrontEmu $state
    if (Test-Path $StateFile) { Remove-Item $StateFile -Force }
    Write-Step "Termine. Steam reste ouvert."
    exit 0
}

# --------------------------------------------------------------------------
#  Verification de l'environnement
# --------------------------------------------------------------------------
Write-Step "=== Lanceur Battle Aces ==="
if (-not (Test-Path $GameExe)) {
    Fail ("Client retail introuvable : {0}" -f $GameExe)
}
if (-not (Test-Path (Join-Path $FrontDir "front_emu.py"))) {
    Fail ("front_emu.py introuvable a cote du lanceur : {0}" -f $FrontDir)
}

$replayPath = Resolve-Replay $Replay

Repair-SteamRegistry
Assert-RelayInstalled

$front = Start-FrontEmu
if ($ServeurSeul) {
    Save-LauncherState ([ordered]@{
        frontPid = $front.pid
        frontStarted = $front.started
        port = $Port
        startedAt = (Get-Date).ToString("o")
    })
    Write-Step "Mode serveur seul : FrontEmu ecoute sur 0.0.0.0:$Port."
    exit 0
}

# --------------------------------------------------------------------------
#  Client
# --------------------------------------------------------------------------
$existing = Get-GameProcess
if ($existing) {
    if (-not $Force) {
        Fail ("Battle Aces tourne deja (PID {0}). Ferme-le, ou relance avec -Force." -f $existing.Id)
    }
    Stop-GameProcess
}

if ($replayPath) {
    Install-Replay $replayPath
    $LogFile = Join-Path $env:TEMP "ba_retail_replay.log"
    if (Test-Path $LogFile) { Remove-Item $LogFile -Force }
}

$arguments = @(
    "-frontoverride", ("127.0.0.1:{0}" -f $Port),
    "-logFile", $LogFile
)
Write-Step ("Lancement du client : {0}" -f $GameExe)
Write-Step ("Arguments : {0}" -f ($arguments -join " "))
$client = Start-Process -FilePath $GameExe -ArgumentList $arguments `
    -WorkingDirectory $GameDir -PassThru

Save-LauncherState ([ordered]@{
    clientPid = $client.Id
    frontPid = $front.pid
    frontStarted = $front.started
    port = $Port
    log = $LogFile
    replay = $replayPath
    startedAt = (Get-Date).ToString("o")
})

if ($replayPath) {
    Start-Sleep -Seconds 2
    $node = Get-Command node -ErrorAction SilentlyContinue
    if (-not $node) {
        Fail "node introuvable : impossible d'appliquer le patch replay Frida."
    }
    Write-Step "Application du patch replay (Frida)..."
    Push-Location $FrontDir
    try {
        & $node.Source "replay_patch.mjs"
        if ($LASTEXITCODE -ne 0) {
            Fail "Le patch Frida a echoue : voir replay_patch.log."
        }
    } finally {
        Pop-Location
    }
    Write-Step "Replay en cours. Le jeu se ferme seul a la fin."
} else {
    Write-Step ("Client lance (PID {0})." -f $client.Id)
    Write-Step ("Journal du client : {0}" -f $LogFile)
    Write-Step "Dans le menu : 1v1 -> file d'attente -> partie contre un bot FrontEmu."
    Write-Step "Pour tout arreter : lancer_battle_aces.bat -Stop"
}
