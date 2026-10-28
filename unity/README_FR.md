# Client Unity - index

Documentation fragmentee du client Unity 6 de Battle Aces.
Chaque fichier couvre un sujet precis ; ne pas recreer un document unique.

| Document | Contenu |
| --- | --- |
| [MIGRATION_FR.md](MIGRATION_FR.md) | Migration Unity 6, UGUI/TMP, shaders, plugins, build player |
| [UI_REELLE_FR.md](UI_REELLE_FR.md) | UI retail : ecrans, corrections transverses, localisation |
| [REPLAY_FR.md](REPLAY_FR.md) | Replay visuel : export `.rep`, schema JSON, `ReplayPlayer`, barre ReplayUI |

## Projet

- Projet : `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6`
- Unity : `6000.6.7f1` (Hub), Windows 64 bits
- Scene de demarrage : `Assets/App/Scenes/BattleAcesMenu.unity`
- Code applicatif : `Assets/App/Runtime` (runtime) et `Assets/App/Editor` (outils)
- Catalogue d'ecrans : `Assets/App/Resources/ScreenCatalog.asset` (13 prefabs)
- Sortie player : `E:\BattleAcesPlayer\BattleAces.exe`

## Commandes utiles

Les commandes batch Unity doivent passer le chemin du projet entre guillemets
via `Start-Process` (sinon Unity ne demarre pas correctement).

```powershell
$unity='D:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe'
$proj='E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6'

# Catalogue + icones + scene + reglages
Start-Process $unity -ArgumentList "-batchmode -quit -projectPath `"$proj`" -executeMethod App.EditorTools.BuildApp.BuildAll -logFile E:\BattleAces_build.log" -Wait

# Player Windows complet (~7,4 Go)
Start-Process $unity -ArgumentList "-batchmode -quit -projectPath `"$proj`" -executeMethod App.EditorTools.BuildApp.BuildWindowsPlayer -logFile E:\BattleAces_build_player.log" -Wait

# Rendu d'un ecran dans un PNG 1920x1080
$env:BA_PROBE_SCREEN='ReplayUI'
$env:BA_PROBE_OUT='E:\BattleAces_replay.png'
$env:BA_PROBE_LOG='E:\BattleAces_replay.txt'
$env:BA_PROBE_DUMP='0'
Start-Process $unity -ArgumentList "-batchmode -quit -projectPath `"$proj`" -executeMethod App.EditorTools.MenuProbe.Run -logFile E:\BattleAces_probe.log" -Wait
```

## Lancement du player

```powershell
Start-Process 'E:\BattleAcesPlayer\BattleAces.exe' -ArgumentList '-screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile E:\BattleAces_player.log'
```

- `F8` bascule vers le replay (et revient au menu).
- Bouton `REPLAY` ajoute en bas a gauche du menu principal, a cote de `OPTIONS`.
- Pendant une partie retail la souris est captive : le clavier a l'ecran reste
  le moyen fiable de cliquer.

## Etat actuel

- 13 ecrans retail instancies depuis leurs prefabs d'origine.
- Localisation francaise appliquee a l'execution (`App.UiLocalization`).
- Replay visuel jouable (lecture, pause, vitesse, scrubbing, reduction).
- Navigation complete depuis le menu : BOUTIQUE, BATTLEPASS (SAISON 1 /
  NIVEAU 4), CLASSEMENT, AMIS, DECK, COSMETIQUES, PLANS D'UNITE, PROFIL.
- Cosmetiques : selection de ligne (fond bleu + bordure), bouton `EQUIPER`,
  coche verte sur l'objet equipe.
- Player build #9 valide : 13 ecrans, `SAISON 1` / `Fin de saison : 42 jours`,
  navigation et `RETOUR`, replay 2x/4x, reduction/restauration, `F8`, `QUITTER`.
- Pipeline 3D/HDRP non fonctionnel : shaders exportes factices, package HDRP absent.
- Simulation de partie impossible : `RGame.dll` exporte ne contient que des stubs.

## Regles de travail

- Lire ce dossier avant chaque phase et noter ici toute erreur rencontree.
- Ne pas modifier `prompt_en_cours.txt`.
- Ne pas suivre le projet `MainProjectBuild2` (gele).
- Les gros fichiers (logs, PNG de sonde, player) restent sur `E:`.
- Ne pas versionner PNG, DLL, EXE, PDB ni logs.
- Pousser les checkpoints sur `dev`; fusionner `main` seulement apres
  verification utilisateur.
