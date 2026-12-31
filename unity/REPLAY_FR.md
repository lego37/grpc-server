# Replay visuel

## Contrainte de depart

`RGame.dll` exporte ne contient que des **stubs** (ex. `Replay.LoadFromStream`
fait un simple `ret`). Unity ne peut donc pas rejouer la simulation reelle :
pas d'etat de sante, pas de morts, pas de projectiles.

Le replay est une **reconstruction visuelle** a partir des evenements du
fichier `.rep` : carte, apparitions, deplacements, attaques, vitesses. C'est
une validation du projet Unity et de l'UI retail, pas une simulation exacte.

## Pipeline

```
replay .rep
   -> serveur/analysis/export_replay.py
   -> Assets/App/Resources/Replays/sample_replay.json
   -> ReplayPlayer (Unity, runtime)
```

### Export

```powershell
cd 'E:\Battle Aces (Beta)\work'
py -3.11 serveur/analysis/export_replay.py "chemin\replay.rep" -o "sortie.json"
```

- Sans argument, exporte le replay d'exemple depuis
  `%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays`
  vers `Assets/App/Resources/Replays/sample_replay.json`.
- Le decodeur `.rep` est `serveur/frontemu/replay_dec.py` (protobuf).
- Les noms d'unites viennent de `Assets/UnitTable.asset`
  (`entityType` -> `_name`).
- Les stats viennent des attributs du replay : sante, degats, vitesse, portee,
  `ATTR_CYCLE_LENGTH`.
- Les coordonnees fixes sont divisees par `2^32`.

### Schema JSON

```jsonc
{
  "version": 1,
  "source": "fichier.rep",
  "fps": 20,
  "frameCount": 5051,
  "duration": 252.55,
  "map": { "name": "...", "width": 542, "height": 540, "rle": [valeur, compte, ...] },
  "armies": [ { "name": "ilego37", "team": 0, "deck": [75, 74, ...] } ],
  "localTeam": 0,
  "types": [ { "id": 75, "name": "Crab", "health": ..., "damage": ...,
               "speed": ..., "cycle": ..., "range": ..., "radius": ... } ],
  "initial": [ { "f": 0, "type": 3, "team": 0, "x": ..., "z": ... } ],
  "spawns":  [ { "f": 41, "type": 75, "team": 0, "x": ..., "z": ... } ],
  "commands":[ { "f": 668, "kind": "move", "type": 75, "team": 0,
                 "x": ..., "z": ..., "target": 0, "pos": true } ]
}
```

`types` est un **tableau** et non un dictionnaire : `JsonUtility` ne sait pas
deserialiser les dictionnaires.

### Contenu du replay d'exemple

- 5 051 frames, 20 fps, 252,55 s (~4 min 12).
- Carte `RGame1v1.unity`, 542 x 540, RLE de 2 129 valeurs (0 = vide,
  2 = sol praticable).
- 7 types : HQ, ExpansionDormant, Destroyer, Hunter, Crab, Ballista, KingCrab.
- 10 unites initiales, 128 apparitions, 286 commandes.
- Commandes : 107 `move`, 62 `attack`, 4 `hold`, 9 `rally`, 8 `build`,
  92 `train`, 4 `upgrade`.
- Equipes : les 5 premiers spawns = equipe 0, les 5 suivants = equipe 1.
  Le signe de X n'est pas fiable (une expansion traverse le centre).
- Mapping `abilityId` -> type visuel : 12 move, 88 attack, 14 hold, 9 rally,
  16 build, 34/36/40 train, 3/5 upgrade.

## Rendu

- Carte : texture `width x height` (542 x 540) generee depuis le RLE. La
  grille brute est indexee `col = X`, `row = Z` ; la ligne 0 est le **Z
  minimum**. `BuildMapTexture` l'ecrit en haut de la texture
  (`pixelRow = height - 1 - row`) et **inverse les colonnes**
  (`pixelCol = width - 1 - col`).
- Repere d'affichage **prouve le 2026-11-06** : `u = 1 - nx`, `v = nz`
  (v mesure depuis le haut), soit `x = (1 - nx) * size`,
  `y = (1 - nz) * size` en coordonnees UI. La base de l'equipe locale est donc
  **en bas a gauche** et celle de l'ennemi **en haut a droite**.
- Preuves : le sprite retail `Assets/Texture2D/RGame1v1_Minimap_BG.png`
  (`MapMeta.MinimapBGImage`) et notre grille decrivent la meme ile ; leurs six
  trous coincident sous **un seul miroir d'axe** (IoU 0,978) et non sous
  l'identite (0,486) ni la rotation 180 (0,486). La capture retail
  `concept_&_correction/ba_replay_01.png` tranche entre les deux candidats
  restants (opposes de 180 degres, la carte etant point-symetrique) : le
  joueur y est a sa base avec le rectangle de camera en bas a gauche du
  minimap. `RGame1v1_MetaData.asset` confirme en placant les 10 unites
  initiales sur des cellules praticables (10/10 ; les deux autres hypotheses
  en placent 8 dans le vide).
- Perspective par alliance : `MapMeta._flippedPerspectiveAlliances` vaut `[1]`
  sur `RGame1v1` (camera et UI retournees a 180 degres pour l'alliance 1).
  `ReplayUtil.FlippedPerspective` applique la meme rotation quand
  `localTeam == 1`, comme le client retail.
- L'ancien rendu (`x = nx`, `y = (1 - nz)`) etait le **miroir** de ce repere :
  le QG local apparaissait en bas a droite. Les fichiers
  `BattleAces_mask_*.png` du 31/10 ne peuvent pas servir de reference : leur
  carte est dessinee avec Y inverse et seuls les marqueurs variaient.
- Monde centre en `(0,0)`, bornes x `[-271, 271]`, z `[-270, 270]`
  (`cellSize = 0.5`, `542 x 540` cellules).
- Unites : disques et anneaux proceduraux aux couleurs d'equipe, icone via
  `UnitIconCatalog` (recherche normalisee, insensible a la casse), repli sur
  un label `HQ` / `EXP` pour les structures.
- Apparition : animation d'echelle ; les groupes qui partagent la meme position
  sont etales en spirale (`radius = 1.0 * sqrt(slot + 1)`), sinon 100 hunters
  se superposent en une seule icone.
- Attaque : anneau sur la cible et traceur periodique (toutes les 10 frames)
  tant que l'unite est en etat `attacking`.
- Promotion KingCrab : la moitie des crabs de l'equipe 0 est promue au premier
  ordre de type 80 (frame 1415), log `crabes promus en KingCrab=5`.

## Navigateur de replays

Ouvre par le bouton `REPLAY` du menu principal ou `F8`. Il est cree par
l'application (aucun prefab retail dedie) et reutilise les sprites, polices et
couleurs du menu retail via `ReplayUiCatalog`.

### Donnees

- `serveur/analysis/export_all_replays.py` exporte les `.rep` de
  `AutoSaveReplays` vers `Assets/App/Resources/Replays/<id>.json` et ecrit
  `manifest.json` : `id`, fichier, titre, date, build, mode, carte, fps,
  frames, equipe locale, duree, taille, joueurs et decks.
- Etat build #23 : **99 replays** dans le manifeste (100 fichiers JSON avec
  l'ancien `sample_replay.json`), aucun JSON reference manquant.
- Build #25 : navigateur, `VOIR EN SOLO` (`fr`), `RETOUR` vers le navigateur
  et `F8` vers le menu revalides apres le reglage final du fond de menu.
- Un export echoue encore sur
  `lego37-vs-Robot d'entrainement-build-37822_2026.10.24-04.58.14.rep`
  (`list index out of range`). Voir `ECHECS_FR.md`.

### Ecran (reference 1920 x 1080)

- En-tete : titre 44 pt, sous-titre 17 pt, regle horizontale.
- Liste : panneau `520 x 820` a `(60,150)`, lignes `82 px` espacees de
  `6 px`, scrollbar permanente ; le compteur est localise.
- Apercu : panneau `640 x 640` a `(620,150)`, carte `530 x 530`, titre et
  meta joueurs/mode, timeline, boutons retour / lecture-pause / vitesse /
  statistiques.
- Decks : panneau `576 x 640` a `(1284,150)`, deux cartes joueur avec les
  8 slots du deck (icones retail, libelles localises).
- Actions : `VOIR EN SOLO` (250 x 64) lance le replay selectionne ;
  `VOIR AVEC D'AUTRES` est **desactive** et grise, avec la mention hors ligne
  (`@App/ReplayOffline`) ; `PLUS D'OPTIONS`, `STATISTIQUES`, `RETOUR`.
- Tous ces boutons, ainsi que la barre de lecture, utilisent les sprites
  retail via `AppButtonSkin` : `UI-commonButton_Base`/`_Hover`/`_Pressed`/
  `_Disabled` + ombre pour les boutons standards (meme rendu que `OPTIONS`),
  `UI-commonButton_secondary_*` (orange) pour `VOIR EN SOLO`. Geometrie
  inchangee (le clic de validation `VOIR EN SOLO` reste a `(731,687)` en
  1600 x 900).
- La selection d'une ligne recharge l'apercu et les decks sans lancer la
  simulation complete. `VOIR EN SOLO` appelle `MenuController.OpenReplay`
  puis l'ecran `ReplayUI` ; le `RETOUR` du lecteur revient au navigateur.

### Statistiques

- Resume : duree, carte, date, build.
- Par joueur : nom, equipe, deck 8 slots.
- Joueur local : unites deployees, nombre d'ordres, APM. Les donnees non
  reconstruisibles (ennemi, replay sans commandes) restent `-`.
- Modal `1280 x 860` ; fermeture par la croix ou `Echap`. La note
  `@App/ReplayNoStats` rappelle que la simulation retail n'est pas rejouee.

### Localisation et polices

- Toutes les chaines du navigateur et du lecteur sont des cles `@App/...`
  presentes dans les 16 `ui_<locale>.json`.
- Les libelles crees a l'execution utilisent `UiLocalization.LocaleFont` :
  l'asset retail de la langue (JP/KR/SC/TC/RU) est conserve et recoit en tete
  de chaine un secours dynamique complet (`AttachDynamicFallback`) construit
  depuis le TTF/OTF source. Cela corrige les glyphes absents des
  sous-ensembles retail, par ex. `温` dans `重温你录制的对局`.
- Balayage build #23 : 15 locales (`ja`, `fr`, `ko`, `zh-HK`, `ru`, `en`,
  `de`, `es-419`, `es-ES`, `it`, `nl`, `pl`, `pt-BR`, `pt-PT`, `sv`) + le
  `zh-CN` deja valide, aucun tofu. Lecture solo `ja`, `fr`, `zh-CN` : titres,
  statut, carte et actions localises. Seul avertissement benin :
  l'ellipse de `Tomorrow-Bold SDF`, absente de la police retail.

## Barre ReplayUI

Le prefab retail `Assets/ReplayUI.prefab` fournit la barre de controle. Elle
est concue pour un `VerticalLayoutGroup` + `ContentSizeFitter` dont les hauteurs
exportees sont incompletes (racine 40 px, enfants etales). `ReplayPlayer.LayoutBar`
desactive ces layouts et place les elements manuellement.

Geometrie finale :

- racine `Replays` : `(55, 60)`, taille `430 x 200`, ancre bas-gauche ;
- pile `ReplayStackedContainer` : marge 20 -> `390 x 160` ;
- en-tete `SpectatingPlayerContainer` : `350 x 60`, pivot haut-gauche ;
- reduction `MinimizeButtonContainer` : `20 x 32`, pivot haut-droit ;
- scrubber `ScrubberBar` : `350 x 10`, y `-74` ;
- boutons `ButtonsCheckboxesContainer` : `350 x 60`, y `-96` ;
- ligne : redemarrer x=0, lecture/pause x=45, vitesses x=90 ;
- `SpeedText` sort de son conteneur et vient a droite de la ligne ;
- `Blur` desactive (shader `UI_CustomBlur` factice), `BG` en
  `UI-dialogBG` sombre.

Labels : `SpectatingText` = `REPLAY`, `PlayerName` = `army0 vs army1`.
`SpectatingPlayerContainer` et `RestartButtonContainer` etaient inactifs dans
le prefab : ils sont actives au runtime.

## Controles

- Lecture / pause.
- Vitesses : `0.25x`, `0.5x`, `1x`, `2x`, `4x`, `8x`.
- Redemarrage a la frame 0.
- Scrubber : deplacement direct dans la timeline.
- Reduction : masque `Replays`, affiche `AppReplayRestore` au meme endroit ;
  restauration inverse.
- `F8` bascule replay <-> menu depuis n'importe quel ecran.
- Bouton `REPLAY` dans le menu principal, en bas a gauche.

### Coordonnees player 1600x900 (build #9)

La fenetre est decalee de `(-7, 2)` par rapport a la capture ; les clics sont
donnes en coordonnees ecran.

| Controle | Coordonnee |
| --- | --- |
| `RETOUR` replay | `(103, 78)` |
| Scrubber (50 %) | `(197, 759)` |
| Redemarrer | `(86, 839)` |
| Lecture / pause | `(122, 839)` |
| Vitesse - | `(160, 839)` |
| Vitesse + | `(190, 839)` |
| Reduire la barre | `(376, 746)` |
| Restaurer la barre | `(140, 865)` |

Le scrub met la lecture en pause (etat `PAUSE`), puis le bouton lecture
reprend. A `4x`, 4 secondes reelles font avancer le replay de 16 secondes
(verifie `01:51` -> `02:07`). La barre continue de jouer quand elle est
reduite ; la restauration retrouve la position courante.

## Sonde

- `BA_PROBE_SCREEN=ReplayUI` + `BA_REPLAY_FRAME=<n>` rend une frame precise.
- `BA_PROBE_DUMP=7` : arborescence complete de l'ecran (rects, materiaux).
- `BA_PROBE_DUMP=8` : test automatique des controles. Sortie attendue :

```
ReplayUI TEST replays=True restore=False time='00:00  /  04:12' speed='1 x'
ReplayUI TEST apres lecture: play=False pause=True
ReplayUI TEST apres pause: play=True pause=False
ReplayUI TEST vitesse+ '2 x'
ReplayUI TEST vitesse- '1 x'
ReplayUI TEST redemarrage '00:00  /  04:12'
ReplayUI TEST scrub 1500 '01:15  /  04:12'
ReplayUI TEST reduit replays=False restore=True
ReplayUI TEST restaure replays=True restore=False
```

## Erreurs a ne pas repeter

- **Ne pas utiliser `Destroy` en mode editeur pendant une sonde** : la
  destruction est differee et fausse les mesures. Utiliser `DestroyImmediate`
  (`ReplayPlayer.DestroyNow`).
- **Ne pas laisser les `VerticalLayoutGroup` / `ContentSizeFitter` de la barre
  actifs** : la racine reste a 40 px et les enfants sortent du panneau.
- **Ne pas ancrer les enfants de la barre en bas-gauche** : ils montent hors du
  panneau. Pivots haut-gauche / haut-droit.
- **Ne pas laisser `Blur` actif** : shader factice, rendu blanc.
- **Ne pas oublier `flipY`** sur la texture de carte : les QG tombent dans le
  vide.
- **Ne pas deserialiser `types` en dictionnaire** : `JsonUtility` echoue
  silencieusement.
- En batchmode, `Screen.width` vaut 640 x 480 : les raycasts ne sont valides
  qu'apres `camera.Render()`.
- Les attaques avec seulement `target` (sans `pos`) ne font qu'illuminer le QG :
  pas d'etat `attacking`, donc pas de traceur continu.
- **Ne jamais utiliser le glyphe `\u25b8` (`▸`) dans un label TMP cree par
  l'application** : la police exportee ne le contient pas et
  `TMP_FontAsset.TryAddCharacterInternal` leve une `NullReferenceException`
  qui annule tout le rebuild du texte. Le bouton de restauration devenait
  alors un rectangle vide. Utiliser du texte ASCII (`REPLAY  >`).
  Les glyphes `\u2014` et `\u00b7` sont presents et fonctionnent.
- **Ne pas utiliser `\u25cf` (cercle noir) dans la legende** : il n'existe ni
  dans Tomorrow-Medium ni dans NotoSans-Symbols. Utiliser `\u2022` (puce),
  present dans Tomorrow-Medium. Le glyphe etait a l'origine de l'avertissement
  « character not found » et forcait TMP a parcourir les secours dynamiques.
- **Nettoyer la police runtime avant de creer des labels** : `ReplayPlayer`
  utilise la copie `Resources/fonts & materials/Tomorrow-Medium SDF`, qui
  n'est referencee par aucun `TMP_Text` de prefab. `SanitizeFonts` ne la
  visitait pas ; sa chaine contenait des doublons de polices Noto dont
  l'atlas dynamique est absent. `UiLocalization.SanitizeFont(_font)` est
  appele dans `ShowScreen` et dans `ReplayPlayer.Initialize`.

## Limites connues

- Pas de morts, de degats ni de projectiles reels.
- Les commandes sont appliquees **par type et par equipe**, pas par entite :
  les identifiants exacts ne sont pas reconstituables depuis l'ordre des
  `createEntity`.
- Le Practice Bot ne donne presque que des ordres `train` / `build` / `rally` :
  son armee reste a la base, le replay montre surtout les mouvements du joueur
  local.
- De nombreux replays 2v2 ne contiennent ni `create_entity` ni
  `execute_command` : l'apercu et les statistiques restent alors statiques ou
  vides.
- Un replay ne s'exporte pas encore (`list index out of range`, voir
  `ECHECS_FR.md`) ; le navigateur ignore simplement les fichiers absents du
  manifeste.
- Pas de fog of war ni de lock camera (cases retail masquees).
- Le replay est une validation visuelle, pas une preuve de simulation.
