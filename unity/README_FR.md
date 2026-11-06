# Client Unity - index

Documentation fragmentee du client Unity 6 de Battle Aces.
Chaque fichier couvre un sujet precis ; ne pas recreer un document unique.

| Document | Contenu |
| --- | --- |
| [MIGRATION_FR.md](MIGRATION_FR.md) | Migration Unity 6, UGUI/TMP, shaders, plugins, build player |
| [UI_REELLE_FR.md](UI_REELLE_FR.md) | UI retail : ecrans, corrections transverses, localisation |
| [REPLAY_FR.md](REPLAY_FR.md) | Replay visuel : export `.rep`, schema JSON, navigateur, `ReplayPlayer`, barre ReplayUI |
| [SHADERS_FR.md](SHADERS_FR.md) | Import des shaders retail (`GUI SSU`, `Additive SSU`, `UI/Glow`) : etat, pieges, suites |
| [INTERACTIONS_FR.md](INTERACTIONS_FR.md) | Cablage des boutons et dialogues, ecran par ecran : fait / restant |
| [3D_HDRP_FR.md](3D_HDRP_FR.md) | 3D/HDRP : installation, mesures des shaders, faisabilite |
| [ASSETRIPPER_SHADERS_FR.md](ASSETRIPPER_SHADERS_FR.md) | AssetRipper : modes d'export shader, niveau 3, limites |
| [ECHECS_FR.md](ECHECS_FR.md) | Journal des echecs : build, UI, replays, polices, outils |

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

# Rendu dans une autre langue
$env:BA_PROBE_LOCALE='ja'
$env:BA_PROBE_SCREENS=';OptionsMenu'
$env:BA_PROBE_OUT='E:\BattleAces_ja.png'
Start-Process $unity -ArgumentList "-batchmode -quit -projectPath `"$proj`" -executeMethod App.EditorTools.MenuProbe.Run -logFile E:\BattleAces_probe_ja.log" -Wait
```

## Lancement du player

```powershell
Start-Process 'E:\BattleAcesPlayer\BattleAces.exe' -ArgumentList '-screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile E:\BattleAces_player.log'
```

- `F8` bascule vers le replay (et revient au menu).
- Bouton `REPLAY` ajoute en bas a gauche du menu principal, a cote de `OPTIONS`.
- Pendant une partie retail la souris est captive : le clavier a l'ecran reste
  le moyen fiable de cliquer.

## Validation automatisee

Scripts dans `E:\Battle Aces (Beta)\work` :

- `BattleAces_click.ps1 -x -y -processId -wait` : clic synthetique avec
  `SetForegroundWindow` (le focus est indispensable) ;
- `BattleAces_shot.ps1 -out -processId` : capture de la fenetre du player ;
- `BattleAces_locales.ps1 -processId` : ouvre OPTIONS > LANGUE et selectionne
  les 16 locales au clavier, une capture par locale ;
- `BattleAces_screens.ps1 -processId` : ouvre les 8 ecrans secondaires depuis
  le menu, capture chacun et revient au menu ;
- `BattleAces_verify5.ps1 -Tag verifyN` : revalidation en un passage (menu,
  navigateur, `VOIR EN SOLO`), relance le player et capture trois PNG
  suffixes par le tag (`-Tag verify5` = build #25, `-Tag verify6` = build
  #26) ;
- `BattleAces_dialogs.ps1 -Tag verifyN` : fond anime (deux captures espacees),
  navigation vers la BOUTIQUE et ouverture d'un dialogue retail (`OUVRIR`),
  avec verification des clics dans `[ClickDebug]` ;
- `BattleAces_sweep23.ps1` (archive) : balayage des 16 locales sur le build
  #23, conserve pour reference.

Les captures et logs restent sur `E:` et ne sont pas versionnes.
Toujours lire `[ClickDebug] clic ecran=... -> HIT|MISS` dans le log du player
avant de conclure qu'un bouton ne repond pas (voir `ECHECS_FR.md`).

## Etat actuel

- 13 ecrans retail instancies depuis leurs prefabs d'origine.
- Localisation runtime en 16 langues (`App.UiLocalization`), selecteur
  OPTIONS > LANGUE, polices de secours CJK/russe via `LocalizedFonts.asset`.
- Replay visuel jouable (lecture, pause, vitesse, scrubbing, reduction) et
  **navigateur de replays** : liste des 99 replays exportes, apercu anime,
  decks, statistiques, `VOIR EN SOLO`, multi grise hors ligne. Voir
  `REPLAY_FR.md`.
- Carte alignee en **miroir X** : QG local (bleu) en bas a gauche, QG ennemi
  (rouge) en haut a droite, comme le sprite retail. Preuves et details dans
  `REPLAY_FR.md` (§ « Rendu »).
- Fond du menu retail restaure (grille, halo, vignette, aplat bleu nuit) avec
  des alphas fixes apres `NormalizeMaterials`. Voir `UI_REELLE_FR.md`.
- **Shaders retail importes** : `GUI SSU`, `Additive SSU` et `UI/Glow` sont
  reconstructs en HLSL dans les `.shader` exportes (bloc `Properties`
  conserve). 128 images du menu sont rendues par les vrais shaders : cadre
  cyan, halo ping-pong, contour interieur cyan des contrats, grille, bordures
  de cartes. Les alphas du prefab sont de nouveau utilises (plus de
  compensation). Voir `SHADERS_FR.md`.
- Boutons du menu alignes sur le retail : les cadres cyan des entrees
  (SAISON, DECK, OBJETS, AMIS, BOUTIQUE, CLASSEMENTS, CONTRATS, PLANS) sont
  retablis par `StyleRetailFrames`; `REPLAY`, `RETOUR` et la barre d'action du
  navigateur de replays utilisent les vrais sprites `UI-commonButton_*` via
  `AppButtonSkin`; les cartes de mode affichent le badge de gain retail
  (banniere, insigne, `1500`). Le **survol est retabli sur tous les boutons**
  (`AppButtonHover` : variante `Hover`/`Pressed` des fonds
  `UI-commonButton_*`, eclaircissement du cadre et trait d'accent pour les
  boutons a `Borders`). Voir `UI_REELLE_FR.md`.
- Polices : secours dynamique complet (TTF/OTF) en tete de chaine pour
  JP/KR/SC/TC/RU ; `温` de `重温你录制的对局` s'affiche en `zh-CN`.
- Player **build #30** valide : 13 ecrans + 5 dialogues, 16 locales, navigateur
  et lecture solo (`fr`), shaders retail (128 images), fond de menu anime,
  interactions de tous les ecrans, carte dans le bon sens. Taille
  `7 636 316 034` octets. Captures `_verify9_*`, `_verify30_anim*`,
  `_verify30_dialog.png`. Builds precedents : `_verify8_*` (#28), `_verify7_*`
  (#27), `_verify6_*` (#26), `_verify5_*` (#25).
- **Interactions** : les ViewModels retail ne tournent pas, donc chaque bouton
  est recable sur une action de l'application. Les dialogues retail
  (`Common_SimpleDialog`, dialogues de caisse, achat de niveaux) sont
  instancies au-dessus de l'ecran courant avec les libelles des tables du jeu ;
  `Echap` ferme. Etat complet : `INTERACTIONS_FR.md`.
- Navigation complete depuis le menu : BOUTIQUE, BATTLEPASS (SAISON 1 /
  NIVEAU 4), CLASSEMENT, AMIS, DECK, COSMETIQUES, PLANS D'UNITE, PROFIL.
- Cosmetiques : selection de ligne (fond bleu + bordure), bouton `EQUIPER`,
  coche verte sur l'objet equipe.
- Selecteur OPTIONS > LANGUE valide en clic et au clavier sur les **16
  locales** (fr, en, de, es-419, es-ES, it, ja, ko, nl, pl, pt-BR, pt-PT,
  ru, sv, zh-CN, zh-HK) : aucune exception TMP, aucun texte `@...` visible.
  Les tables partielles retombent sur l'anglais (et `zh-HK` sur `zh-CN`).
- La liste deroulante est reparee a l'execution (`Viewport` exporte de taille
  nulle) ; les dropdowns sont fermes avant destruction d'un ecran pour ne pas
  laisser le `Blocker` plein ecran actif.
- PlayMain : cartes `2v2` / `1v1` et change de mode par clic ; `RETOUR` retail
  valide. Voir `UI_REELLE_FR.md`.
- Pipeline 3D/HDRP non fonctionnel : 710 shaders exportes factices sur 728
  (couleur unie). Le package HDRP 17.6.0 est en revanche **present** dans
  l'editeur et installable hors ligne. Voir `3D_HDRP_FR.md`.
- Simulation de partie impossible : `RGame.dll` exporte ne contient que des stubs.

## Regles de travail

- Lire ce dossier avant chaque phase et noter ici toute erreur rencontree.
- Ne pas modifier `prompt_en_cours.txt`.
- Ne pas suivre le projet `MainProjectBuild2` (gele).
- Les gros fichiers (logs, PNG de sonde, player) restent sur `E:`.
- Ne pas versionner PNG, DLL, EXE, PDB ni logs.
- Pousser les checkpoints sur `dev`; fusionner `main` seulement apres
  verification utilisateur.
