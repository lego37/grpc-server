# 07 — Outils de démarrage et de preuve

Dernière mise à jour : 28/10/2026.

Cette fiche décrit les outils **spécifiques au démarrage** ajoutés dans
`demarrage/outils/`, puis rappelle les outils d'analyse existants à utiliser
pour lire les journaux. L'inventaire général reste
`serveur/analysis/OUTILS_FR.md`.

## 1. Vue d'ensemble

| Outil | Rôle | État |
| --- | --- | --- |
| `outils/capture_ecran.ps1` | capture PNG de l'écran virtuel | validé |
| `outils/watch_log.ps1` | copie horodatée d'un journal sans timestamps | validé |
| `analysis/front_timeline.py` | chronologie des sessions front | existant |
| `analysis/log_timeline.py` | une ligne par message, sans corps protobuf | existant |
| `analysis/ports_probe.py` | ports réellement ouverts par le client | existant |
| `frontemu/lancer_battle_aces.ps1` | lanceur retail + FrontEmu + Steam | existant |
| `analysis/launch_test.ps1` | ancien lanceur SmartSteamLoader | **déprécié** |

## 2. `capture_ecran.ps1`

### Rôle

Prendre une capture de **tout l'écran virtuel** et l'enregistrer en PNG. Utile
quand le clavier/souris est peu fiable : on ne clique pas, on prouve l'état de
l'écran.

### Usage

```powershell
& 'E:\Battle Aces (Beta)\work\demarrage\outils\capture_ecran.ps1' `
    -Out 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28\accueil.png'
```

### Comportement

- utilise `System.Windows.Forms.SystemInformation.VirtualScreen` ;
- capture tous les moniteurs, pas seulement la fenêtre du jeu ;
- crée le dossier de sortie si nécessaire ;
- écrit un PNG et affiche ses dimensions ;
- ne modifie ni le jeu ni les journaux.

### Résultat observé

Le 28/10, la capture faisait `5632x2424` pour le retail et `5632x2598` pour la
session via la copie (la géométrie de l'écran virtuel a changé entre les deux).
Les deux images sont dans `preuves/2026-10-28/`.

### Limite

Si la session Windows est verrouillée ou l'écran éteint, la capture peut être
noire. Déverrouiller puis recommencer.

## 3. `watch_log.ps1`

### Rôle

`Player.log` et le journal `-logFile` d'Unity n'ont **pas d'heures**. Ce script
lit le fichier en flux et préfixe chaque nouvelle ligne par le temps écoulé
depuis le début de la capture. Il ajoute aussi un en-tête avec l'heure absolue
de départ, pour pouvoir recoller la capture à l'heure réelle.

### Usage

```powershell
powershell -NoProfile -ExecutionPolicy Bypass `
    -File 'E:\Battle Aces (Beta)\work\demarrage\outils\watch_log.ps1' `
    -Path "$env:TEMP\ba_retail.log" `
    -Out 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28\demarrage.log' `
    -TimeoutSec 240
```

Pour un lancement en arrière-plan avec `Start-Process`, mettre toute la ligne
d'arguments dans une seule chaîne avec des guillemets autour des chemins :
`-ArgumentList` ne les ajoute pas. Exemple dans
[`05_lancement_et_diagnostic_FR.md`](05_lancement_et_diagnostic_FR.md) §4.

Paramètres :

| Paramètre | Défaut | Effet |
| --- | --- | --- |
| `-Path` | obligatoire | journal à suivre ; peut ne pas exister au départ |
| `-Out` | obligatoire | fichier de capture horodatée |
| `-TimeoutSec` | `180` | durée maximale de capture |
| `-PollMs` | `100` | intervalle de scrutation en fin de fichier |

### Ce que produit la capture

```text
=== capture demarree 2026-10-28 20:01:52.407 | source C:\...\ba_retail.log ===
[+  0.042s] === ouverture de C:\...\ba_retail.log ===
[+  0.052s] premiere ligne
[+  2.017s] === fin de capture (timeout 2s) ===
```

L'en-tête donne l'heure absolue ; les lignes suivantes donnent le delta. Pour
retrouver l'heure d'une ligne, ajouter le delta à l'heure de l'en-tête.

### Fonctionnement

- attend la création du fichier si nécessaire ;
- ouvre le fichier avec `FileShare.ReadWrite | Delete`, car Unity le garde
  ouvert en écriture ;
- lit les nouvelles lignes et les écrit immédiatement (`AutoFlush`) ;
- s'arrête au timeout, à la suppression du fichier ou sur `Ctrl+C` ;
- ne modifie jamais le journal source.

### Tests du 28/10

| Test | Résultat |
| --- | --- |
| fichier existant, 4 lignes espacées de 600 ms | 4 lignes + marqueur de fin |
| fichier créé 1,2 s après le démarrage | ligne capturée |
| accents UTF-8 (`démarré`, `écran`) | conservés dans le fichier |
| timeout de 2 s | marqueur `fin de capture` écrit, seul |
| suppression du fichier en cours de capture | marqueur `fichier supprime/renomme, fin`, sans marqueur de timeout |
| chemins contenant des espaces via `Start-Process` | capture correcte |

La console PowerShell 5.1 peut afficher `?` à la place des accents ; le fichier
est bien en UTF-8. Vérifier avec :

```powershell
Get-Content $cap -Encoding UTF8
```

### Limites

- Le script ouvre le fichier **une fois**. Si Unity le tronque ou le remplace
  pendant la capture, il faut relancer le watcher.
- Il ne suit pas une rotation de journal (le fichier courant change de nom).
  Pour un nouveau lancement, utiliser un nouveau fichier `-logFile` ou
  supprimer l'ancien **avant** de démarrer le watcher.
- Il ne date pas chaque ligne en absolu : c'est un choix pour garder la lecture
  simple. L'en-tête + le delta suffisent.

### Ancienne version

La première version utilisait `New-Object System.IO.FileStream(...)` sur
plusieurs lignes, ce que PowerShell 5.1 refuse. La version actuelle utilise
`[System.IO.FileStream]::new(...)`. Voir
[`04_pannes_et_pieges_FR.md`](04_pannes_et_pieges_FR.md).

## 4. `front_timeline.py`

Outil existant, dans `serveur/analysis/`.

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python front_timeline.py --sessions
python front_timeline.py --startup --session 270
python front_timeline.py --types --session 270
python front_timeline.py --unanswered
```

Il reconstruit les sessions à partir des ouvertures/fermetures de
`FrontConnection` et affiche les messages client/serveur. C'est l'outil à
utiliser en premier pour comprendre un démarrage ou un échec de login.

## 5. `log_timeline.py`

```powershell
python log_timeline.py ..\frontemu\front_emu.log 19:46 19:47
```

Affiche une ligne par message, sans le corps protobuf. Utile quand
`front_emu.log` est trop gros ou trop bavard.

## 6. `ports_probe.py`

```powershell
python ports_probe.py --watch 300
```

Relève les ports ouverts par le client. Utile pour vérifier que le client
contacte bien `10148` (ou `10151`) et pas un autre environnement.

## 7. `lancer_battle_aces.ps1`

Ce n'est pas un outil d'analyse mais le lanceur de référence :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
.\lancer_battle_aces.bat
.\lancer_battle_aces.bat -Stop
```

Il vérifie le registre Steam, le relais, le front, puis lance le client avec
`-frontoverride` et `-logFile`. Voir
[`05_lancement_et_diagnostic_FR.md`](05_lancement_et_diagnostic_FR.md).

## 8. `smoke_lan.py --externe`

Dans la copie, le mode `--externe` a été corrigé :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu_correction_test'
python smoke_lan.py --externe --port 10151
```

Il vérifie deux clients, le salon, les identités distinctes et
`create_game_response`. En mode externe, il ne peut pas inspecter le GameData
du processus serveur : cette vérification est ignorée explicitement.

Le 28/10, le test a passé sur `10151`. L'original n'a pas été modifié.

## 9. Outils dépréciés

| Outil | Raison | Décision |
| --- | --- | --- |
| `analysis/launch_test.ps1` | utilise SmartSteamLoader, tue les processus sans distinction | conservé, ne plus utiliser |
| `SmartSteamLoader_x64.exe` | détourne le registre Steam | ne plus lancer |
| `SmartSteamEmu.ini` / `config.xml` | configuration de l'émulateur | restes, non utilisés |
| `cream_api.ini` / `cream_api.log` | ancien CreamAPI, chemin `D:/...` | restes, non utilisés |

Ne pas supprimer ces fichiers sans décision explicite : ils documentent
l'historique. Le manifeste du 28/10/2026 est déjà écrit dans
[`../serveur/analysis/_archive/2026-10-28/README_FR.md`](../serveur/analysis/_archive/2026-10-28/README_FR.md) ;
il ne déplace volontairement aucun fichier. Un archivage physique devra mettre
à jour les liens et `OUTILS_FR.md` avant de bouger quoi que ce soit.

## 10. Archivage

Règle générale : **ne rien détruire**.

- Un outil qui ne sert plus va dans `serveur/analysis/_archive/AAAA-MM-JJ/`.
- Garder le nom d'origine.
- Ajouter une ligne dans `analysis/_archive/README_FR.md` : fichier, raison,
  date, condition de réutilisation.
- Mettre à jour les liens du README et de `OUTILS_FR.md`.

Le manifeste du 28/10/2026 couvre `launch_test.ps1` et les restes
SmartSteamEmu / CreamAPI ; aucun fichier n'a été déplacé. Voir §9.

Ne pas archiver sans vérifier : `paths.py`, `autotest.py`, `il2cpp_disasm.py`,
`frida_common.mjs`, `frida_run.mjs`, `names_index.tsv`, `assets_map.json`,
`ai_profiles.json`, `proto_inventory.*`, les captures de référence.

## 11. Choisir le bon outil

| Besoin | Outil |
| --- | --- |
| prouver l'écran atteint | `capture_ecran.ps1` |
| mesurer la chronologie du client | `watch_log.ps1` |
| comprendre un login front | `front_timeline.py --startup` |
| lire un gros journal sans le corps | `log_timeline.py` |
| vérifier le port contacté | `ports_probe.py` |
| lancer le retail | `lancer_battle_aces.ps1` |
| tester la copie | `smoke_lan.py --externe`, `test_ameliorations.py` |
| tester le protocole sans jeu | `selftest.py`, `test_patches.py` |
