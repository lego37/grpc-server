# Manifeste de dépréciation — 28/10/2026

Ce sous-dossier contient deux ensembles :

- les **sondes Frida d'UI** abandonnées le 28/10/2026 après l'échec des appels
  IL2CPP et le crash de `frida-agent.dll` (voir plus bas) ;
- un inventaire d'**outils et restes d'anciens émulateurs** qui ne servent plus
  au lancement retail, mais qui sont laissés en place pour ne pas casser les
  références historiques.

La méthode actuelle est décrite dans
[`demarrage/05_lancement_et_diagnostic_FR.md`](../../../../demarrage/05_lancement_et_diagnostic_FR.md).
Le lanceur de référence est
`serveur/frontemu/lancer_battle_aces.ps1` (ou son `.bat`).

La fiche retail correspondante est
[`retail/08_echecs_et_pieges_FR.md`](../../../../retail/08_echecs_et_pieges_FR.md).

## Sondes Frida d'UI archivées le 28/10/2026

Ces cinq scripts ont tenté d'activer `ShopButtonContainer` à l'exécution. Ils
n'ont modifié aucun fichier du jeu, mais les appels IL2CPP se sont révélés
instables et le hook `GameObject.SetActive` a fait crasher le client au
détachement (`0xc0000409`, offset `0xfa389d`, PID `46528`). **Ne pas les
relancer sur le retail.**

| Fichier | Taille | Rôle | Résultat |
| --- | ---: | --- | --- |
| `ba_shop_activate.js` | 7 763 o | activer `ShopButtonContainer` via `FindObjectsOfType` + `SetActive` | violations d'accès `0x2a` / `0xa`, `GameObject.Find` → `null` |
| `ba_shop_hook.js` | 7 320 o | hooker `GameObject.SetActive` pour parcourir la hiérarchie | `system error` dans le hook, crash au détachement |
| `ba_ui_methods.js` | 2 840 o | lister les méthodes `Find*` d'`UnityEngine.Object` | diagnostic seul, pas de correction |
| `ba_ui_find_test.js` | 5 000 o | tester les surcharges `FindObjectsOfType` / `FindObjectsByType` | toutes instables |
| `ba_ui_find_names.js` | 3 373 o | tester `GameObject.Find` sur des noms courants | `null` pour tous les noms testés |

Journaux correspondants :
`retail/preuves/2026-10-28/frida_shop_activate.log`,
`frida_shop_hook.log`, `frida_shop_hook2.log`, `frida_shop_hook3.log`,
`frida_ui_methods.log`, `frida_ui_find_test.log`, `frida_ui_find_names.log`.

Pour réutiliser ces scripts, il faudrait d'abord stabiliser les appels IL2CPP
depuis Frida sur ce build (ou passer par un autre mécanisme d'injection), puis
fournir un inventaire Steam / des itemdefs. L'activation seule ne donnerait
qu'un écran vide.

## Pourquoi les outils SSE ne sont pas déplacés

- `serveur/analysis/launch_test.ps1` est encore cité dans
  `serveur/frontemu/README_FR.md` (preuves du 24/10) et dans
  `serveur/analysis/OUTILS_FR.md` (section « déprécié »).
- Les fichiers `config.xml`, `SmartSteamEmu.ini` et `cream_api.*` sont dans le
  dossier du jeu, pas dans le dépôt. Les déplacer modifierait l'installation
  retail et pourrait casser un test ancien.
- Un fichier déplacé sans mise à jour des liens devient un lien mort.

## Manifeste

| Fichier | Emplacement | Taille | État | Raison | Réutilisation |
| --- | --- | ---: | --- | --- | --- |
| `launch_test.ps1` | `serveur/analysis/` | 1 262 o | déprécié, **non déplacé** | lance `SmartSteamLoader_x64.exe`, écrit `SmartSteamEmu.ini`, tue `Battle Aces` et le loader sans distinction, efface `Player.log` | uniquement pour reproduire un test SSE antérieur, avec sauvegarde du registre Steam |
| `SmartSteamLoader_x64.exe` | `<jeu>\SmartSteamEmu\` | 289 792 o | reste inactif | injecte SmartSteamEmu et détourne l'API Steam | non recommandé |
| `SmartSteamEmu.ini` | `<jeu>\SmartSteamEmu\` | 1 650 o | reste inactif | configuration du loader SSE (`CommandLine`, `Target`) | non recommandé |
| `config.xml` | `<jeu>\` | 3 466 o | reste inactif | configuration SSE, `ManualSteamId 76561198000000000` | non recommandé |
| `SSELauncher.exe` | `<jeu>\` | 232 960 o | reste inactif | ancien lanceur SSE | non recommandé |
| `cream_api.ini` | `<jeu>\Battle Aces_Data\Plugins\x86_64\` | 1 601 o | reste inactif | configuration CreamAPI (`appid 480`, `steam_api_o.dll`) | non recommandé |
| `cream_api.log` | `<jeu>\Battle Aces_Data\Plugins\x86_64\` | 803 o | reste inactif | trace du 03/11/2025, chemin `D:/Battle Aces (Beta) - free` | aucune : ne prouve rien sur l'installation actuelle |

`<jeu>` = `E:\Battle Aces (Beta)\Battle Aces (Beta) - free`.

## Ce qui remplace ces outils

| Ancien | Actuel |
| --- | --- |
| `launch_test.ps1` + `SmartSteamLoader_x64.exe` | `frontemu/lancer_battle_aces.ps1` (ou `.bat`), lancement direct |
| `SmartSteamEmu.ini` / `config.xml` | registre Steam réel + relais `steam_api64.dll` |
| `cream_api.ini` | relais `steam_api64.dll` + `steam_api64_o.dll` |
| `Player.log` écrasé | `-logFile <chemin>` + copie dans `demarrage/preuves/AAAA-MM-JJ/` |

## Conditions pour archiver réellement plus tard

1. Mettre à jour toutes les références à `launch_test.ps1` dans les README.
2. Vérifier qu'aucun test en cours ne dépend de `SmartSteamEmu.ini`.
3. Déplacer le fichier sous son nom d'origine dans ce dossier.
4. Ajouter une ligne dans `../README_FR.md` et recalculer les liens.
5. Ne pas toucher aux DLL Steam du dossier du jeu : le relais en dépend.

## Vérification rapide

```powershell
Test-Path 'E:\Battle Aces (Beta)\work\serveur\analysis\launch_test.ps1'
Get-Item 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\config.xml',
        'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\SmartSteamEmu\SmartSteamEmu.ini'
```

Les fichiers doivent être présents ; leur présence ne signifie pas qu'ils sont
utilisés.
