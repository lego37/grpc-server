# ============================================================
#  capture_ecran.ps1 - capture d'ecran simple pour preuve de demarrage
#
#  Pourquoi : le clavier et la souris de la machine sont peu fiables pendant
#  les tests ; une capture horodatee permet de verifier l'ecran atteint sans
#  cliquer. Le script capture tout l'ecran virtuel et enregistre un PNG.
#
#  Usage :
#    powershell -NoProfile -ExecutionPolicy Bypass -File capture_ecran.ps1 `
#      -Out "E:\...\ecran.png"
# ============================================================
param(
    [Parameter(Mandatory = $true)][string]$Out
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$bounds = [System.Windows.Forms.SystemInformation]::VirtualScreen
$bitmap = New-Object System.Drawing.Bitmap($bounds.Width, $bounds.Height)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
try {
    $graphics.CopyFromScreen($bounds.Left, $bounds.Top, 0, 0, $bitmap.Size)
    $dir = Split-Path -Parent $Out
    if ($dir -and -not (Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
    }
    $bitmap.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
    Write-Output ("Capture : {0} ({1}x{2})" -f $Out, $bounds.Width, $bounds.Height)
} finally {
    $graphics.Dispose()
    $bitmap.Dispose()
}
