# 09 — État des connaissances et limites

**Rôle** : photographie honnête de ce qui est **établi**, **inféré**,
**reconstruit** ou **inconnu** à la fin de cette campagne d'analyse, avec la
procédure pour combler chaque trou.

Build de référence : retail **`37822`**, Unity `2022.3.40f1`, IL2CPP,
`GameAssembly.dll` SHA-256
`e59d08c01479b27404778048d7e13546dbf3771f6b3912744c7c2bdf80c4e758`.

---

## 1. Tableau de synthèse

| Domaine | Niveau | Ce qui manque |
|---|---|---|
| Architecture IA (3 couches, 7 systèmes) | **prouvé** | — |
| Ordre d'exécution IA | **prouvé** (`0x18007A410`) | — |
| Ordre d'exécution simulation | **prouvé** (`0x18008EA30`, 41 systèmes) | — |
| Sous-monde physique (10 systèmes) | **prouvé** (`0x1800F8E80`) | — |
| Sémantique des 3 couches physiques | **prouvé** (RTTI) | contenu exact des messages |
| Règles floues (structure YAML) | **prouvé** | formule de pertinence |
| Sémantique `OperatorMode` / `Arithmetic` | **valeurs prouvées**, pliage **inféré** | ordre exact, précédence |
| Profils et assets IA | **prouvé** | — |
| Pipeline carte → `MapFrame` | **prouvé** | — |
| `CellShape` (masque 4 bits) | **prouvé** | — |
| Algorithmes de pathfinding | **prouvé** : A\* sur graphe de coins (`0x180136F60`) | sémantique des seuils d'arête |
| Graphe de navigation runtime (nœud `0x30`, arête `0x28`, table nœud → états `0xC`) | **prouvé** | dérivation exacte grille → normales (client) |
| Collisions (3 tâches) | **prouvé** | sémantique des champs |
| Layouts `CollidedComponent` (`0x10`) / `CollisionComponent` (`0x38`) | **prouvé** | sens des champs |
| Flux de commandes IA → sim | **prouvé** | contenu des événements |
| Comportement runtime de l'IA | **prouvé** (hooks Frida : `AIStep`, `SystemFuzzyInput.Step`, `GetAIInputAction` appelées en partie) | — |

---

## 2. Ce qui est prouvé (et comment le vérifier)

### 2.1 Architecture

| Fait | Preuve |
|---|---|
| Monde IA : taille `0x23B48`, ctor `0x180039000` | site d'allocation |
| Monde simulation : taille `0x22C68`, ctor `0x1800270A0` | site d'allocation |
| 7 systèmes IA, ordre `CalculateIntel → FuzzyInput → Defuzzify → IssueCommand → TacticalGroup → Emote → CreateDebugView` | `0x18007A410`–`0x18007A668` |
| `AIStep` itère `world[0x22970]` / `[0x22978]` | `0x1800504D0` |
| `AICreateWorld` → `0x18000D140`, `AIDestroyWorld` → `0x18000D810` | exports + appel |

### 2.2 Physique

| Fait | Preuve |
|---|---|
| `SystemPathfind` = `0x218` o, ctor `0x1800F6170`, `Step` `0x1800F6EB0` | allocation + vtable |
| `SystemPathing` = `0x38` o, ctor `0x1800F8E80`, `Step` `0x1800F9540` | allocation + vtable |
| 10 sous-systèmes dans `SystemPathing` | corps `0x1800F9100` |
| `SystemCollision` = `0x1658` o, ctor `0x18016CF50`, `Step` wrapper `0x180175890` (corps `0x180174180`) | allocation + vtable + décompilation |
| 3 tâches de collision | vtables de lambdas + corps |
| `PathfindService(MapData const&, MapRaycaster const&)` | RTTI |
| `ConvexCorner = Apex + DualWedge` | flatbuffer |
| `CellShape` masque 4 bits | enum + cohérence des noms |
| `SimCellDataHeader` = `(int32, int32, int64)` | struct managé |
| `PathfindService` = `0x388` o, ctor `0x18009E3D0`, stocké à `SystemPathfind+0x18` | site d'allocation + constructeur `0x1800F6170` |
| Graphe : nœud `0x30` o, arête `0x28` o, table nœud → états `0xC` o | bloc de copie `0x18013D3D0`, relaxation `0x1801354D0`, `equal_range` `0x18013C780`, init `0x18013CFD0` |
| Solveur A\* `0x180136F60` : `g + h` euclidien, tas min, decrease-key | décompilation |
| Waypoints `0x18` o écrits dans `PathStateComponent` | `0x18009C960`, hash `0x7BDB80E5` |
| `CollidedComponent` = `0x10` o (3 `u16` + `pad` + `qword`) | `emplace` `0x18016C4F0` |
| `CollisionComponent` = `0x38` o, booléen en `+0x20` | lecture `0x180175220` |
| `FootprintComponent` = `0x30` o, rayon `Fixed` en `+0x00` | accesseur `0x180088CB0`, usage `0x1801580C0` |
| 3 événements : hashes `0x7323E51E`/`0x08`, `0xF6F10D6B`/`0x04`, `0xB9E6FB45`/`0x38` | helpers `0x18016C640/C790/C880` |
| `Contact` = `0x30` o, stride `0x30`, `b0`/`b1` décrivent `other` | tâche `0x18016EE20` |
| `CollisionFilterComponent` = `{u32 flags; u32 mask}` ; test `(mask(self) & flags(other))` | `0x18016EE20` |
| Publication via `pool_handler` paresseux (`0x38` o) et `D0`/`D0+0x48` | helpers + sites d'appel |
| Handlers `0x18015ADE0` / `0x18015A640` / `0x180159F80` | thunks `0x180143780/90/A0` |

### 2.3 Données

| Fait | Preuve |
|---|---|
| 242 règles (105 + 89 + 45 + 3) | comptage par `m_Script` |
| 63 profils, 18 presets | `AIProfileTable` / `AIDeckPresetTable` |
| `GameMode` = protobuf à 7 valeurs | `CommonPb.GameMode` |
| Trapèzes `FundPrimary_*` | `FuzzySetTuning_Normal.asset` |
| `CrispWeight` = enum, pas un poids | `DefaultCrispValues.asset` |

### 2.4 Commandes

| Fait | Preuve |
|---|---|
| `InputActionQueue` (protobuf) → `SimProcessMsg` | signatures managées |
| buffer de 4096 o | `AIPlayerProcess.InputActionMemoryBufferSize` |
| IA à 4 Hz, simulation à 20 Hz | constantes |
| `SimCommand {AbilityId, Position, Target}` | flatbuffer |

---

## 3. Ce qui est inféré

| Affirmation | Base | Risque si faux |
|---|---|---|
| `OperatorMode` se plie de gauche à droite | 202 `Default` + 144 `And` + 97 `Or` | une règle composée change de sens |
| `Default` = assignation (première entrée) | idem | idem |
| `Or_Post` / `And_Post` = opérateur appliqué après agrégation | 43 occurrences | règles de fin de liste |
| `FuzzySet.CalculatePertinence` = trapèze | assets + littérature | degré d'appartenance décalé |
| Collision = cercles 2D | `fmath::FCircle`, absence de capsule/polygone | unités non circulaires |
| Résolution par steering, pas par impulsion | ordre des systèmes, absence de solveur | comportement de poussée |
| `MinObstacleWidth` = goulet minimal | nom + usage | seuil de passage |
| `EdgeObstacleMap` = booléen par arête | nom + longueur | indexation |
| Arête : `+0x08` = longueur, `+0x10` = `dot(dir,n1src)`, `+0x18` = `dot(dir,n1dst)` | **prouvé runtime** (Frida, 5106/5106) ; la contrainte est une continuité angulaire, pas une clearance | — |
| Nœuds : normales unitaires quantifiées à 45°, `n2 = n1 + 45°` | **prouvé runtime** | — |

---

## 4. Ce qui est reconstruction

| Élément | Statut |
|---|---|
| Pipeline interne de collision (densité → contacts → spéciaux) | reconstruction basée sur les noms et les corps |
| Résolution des contacts (qui pousse qui, de combien) | reconstruction |

Ces reconstructions sont **suffisantes pour authorer** (cartes, unités,
tutoriels) mais **pas pour réimplémenter** le moteur à l'identique.

---

## 5. Ce qui est inconnu

| Sujet | Pourquoi | Comment le résoudre |
|---|---|---|
| Sémantique des champs de `CollisionComponent` (hors `+0x1C/+0x20/+0x21/+0x28`) | `CollisionComponent+0x00..0x17` : **aucun lecteur/écrivain observé** (réserve, initialisée) | watchpoints |
| ~~`CollidedComponent.a/b/c/d`~~ | **résolu** : `a` = index de tâche, `b` = index du tableau de contacts (inféré), `c` = **nombre de contacts** (`+=1`), `d` = **profondeur accumulée** (`+=`), cf. [05_collisions.md](05_collisions.md) §4.1 | — |
| ~~Champs de `FootprintComponent`~~ | **résolu** : `+0x00` rayon `Fixed`, `+0x10..+0x1C` = carré `±⌊(rayon+0.25)·4+1⌋`, `+0x20` échelle `= 4` (**dérivés du rayon**) ; `+0x08` et `+0x24..+0x2F` = **résidus** jamais écrits — cf. [05_collisions.md](05_collisions.md) §4.1 | — |
| Sémantique des cinq `Fixed` du `Contact` (événement ancré) | **prouvée** : `pos[3]` = position prédite de `other`, `radius` = rayon de `other`, `depth` = `r_self + r_other - distance(X/Z)` ; `dt` de prédiction = **`0.025 s`** (Fixed `0x06666666`, mesuré runtime) | relation exacte au tick managé (demi-tick ?) |
| Rôle du « second graphe » soumis par `SystemCollision::Step` | **précisé** : c'est le **graphe de tâches** (taskflow `[rbx+0x48]`, soumis par `0x180291B10`, attendu par `0x180291C00`), distinct du graphe du corps `0x180174180` ; ni un graphe de pathfinding ni une donnée de collision, le détail des tâches reste non nommé | trace d'exécution |
| ~~Type indexé par `0x87D08F8F`~~ | **résolu** : `ClassPool<std::vector<Entity>>` (pool de vecteurs d'entités, non composant ; voir [04_pathfinding.md](04_pathfinding.md) §6.2) | — |
| ~~Conversion inverse flatbuffer → runtime du wedge~~ | **résolu (native)** : `SimCreateWorld` parse le **protobuf `game_pb::GameData`** et `MapConfig` ne contient que `CellData` (octets de grille) — **pas d'angles**. Le `MapData` natif (nœuds `0x30`) est donc dérivé de la **grille**, pas des `DualWedge` ; le flatbuffer `MapFrame` (`{x,y,n1.y,n2.y}`) n'est qu'une **sérialisation client**. La « conversion inverse » est un problème managé/client, sans effet sur la simulation | dérivation exacte grille → apex/normales (si besoin client) |
| ~~Clé de l'index de chunks~~ | **résolu** : pas d'index de chunks ; `0x18013C780` est un `equal_range` sur les arêtes triées par source (voir [04_pathfinding.md](04_pathfinding.md) §4.2) | — |
| ~~Sens de l'arête `+0x20`~~ | **résolu runtime** : ce n'est pas un champ de drapeaux mais l'**id du coin de destination** (5106/5106) | — |
| ~~Bits des drapeaux d'état `+0x24`/`+0x25`~~ | **résolu** : `+0x25` **bit 0** = « état présent dans le tas » (prouvé) ; bits `3`-`4` **jamais posés** en retail (scan exhaustif des écritures `+0x24`/`+0x25`) → la garde `& 0x18` de la decrease-key est toujours vraie (**prouvé négatif**) ; `+0x24` recopié du parent | — |
| ~~Formule de `CalculatePertinence`~~ | **prouvée** : `Uncapped.FuzzySet::CalculatePertinence` est **managé** (`RGame.dll`) compilé en IL2CPP à `GameAssembly.dll+0x3B16900` ; c'est le trapèze standard (`A/B/C/D` en `+4/+8/+0xC/+0x10`, cf. [02_moteur_fuzzy.md](02_moteur_fuzzy.md) §2.2) | — |
| ~~`CrispValueTuning` / `FuzzySetTuningOverride`~~ | **résolu** : présents dans `global-metadata.dat` (champs de `AIFuzzyTuning`) ; l'absence était celle du dump `DiffableCs` | — |
| ~~Comportement réel de l'IA~~ | **prouvé runtime** : en partie, `AIStep` (`aiprogram.dll+0xDEE0`), `SystemFuzzyInput.Step` (`+0x7EEE0`) et `GetAIInputAction` (`+0xE200`) sont toutes appelées. `GetAIInputAction` est appelée par le jeu avec `(world, armyId=1, buffer, 0x1000)` : le buffer de **4096** est l'appel normal ; le crash de l'outil venait d'un appel **hors partie** (monde IA non initialisé) | — |
| ~~`EdgeAirSpace`~~ | **résolu (sim)** : absent du protobuf `MapConfig` (qui ne porte que `AssetRuntimeKey`, `DisplayName`, `CheckSum`, `CellData`, `Alliances`) → **non utilisé par la simulation native** ; c'est un champ d'authoring `MapMeta+0x58` (`Vector2`, `(5.5, 28)` en 1v1), managé/éditeur | — |

---

## 6. Limites de méthode

1. **Une seule build.** Toutes les adresses sont valides pour `37822`. Une mise
   à jour du jeu invalide les VA, pas forcément les structures.
2. **Pas de PDB.** Les noms viennent de la RTTI ; les fonctions locales n'ont
   pas de nom.
3. **Pas de trace runtime fiable.** L'IA native n'a pas pu être exécutée sans
   crash ; les preuves d'exécution sont donc limitées à la simulation.
4. **Les corps IL sont des stubs.** `DiffableCs` sert aux signatures et aux
   enums, jamais à la logique.
5. **Les assets peuvent changer.** `m_Script` est un fileID local ; un
   réimport le change.

---

## 7. Ce qu'un développeur peut faire dès maintenant

### 7.1 Écrire un tutoriel

Tout est disponible : scène, `MapMeta`, `InitialState`, `ScriptGraphAsset`,
`AIProfile` (`ModeFtue`), `AIDeck`. Voir
[06_flux_commandes_et_authoring.md](06_flux_commandes_et_authoring.md) §5.

### 7.2 Écrire une carte

Tout est disponible sauf l'outil de génération `.cells.bytes` /
`.height.bytes` (outil éditeur, non documenté ici). Voir §6 de la même fiche
et [04_pathfinding.md](04_pathfinding.md) §2.

### 7.3 Écrire une unité

Les données d'authoring sont dans `../HDRP/04_unites_et_donnees.md` ; la partie
physique/IA est dans [05_collisions.md](05_collisions.md) §10 et
[06_flux_commandes_et_authoring.md](06_flux_commandes_et_authoring.md) §7.

### 7.4 Modifier l'IA

Les règles, profils, decks et tunings sont entièrement documentés
([02_moteur_fuzzy.md](02_moteur_fuzzy.md),
[03_profils_et_assets_ia.md](03_profils_et_assets_ia.md)). Les deux zones
d'ombre sont le **pliage exact** des opérateurs et la **formule
d'appartenance**, qui se contournent en n'utilisant que `Default` +
`And`/`Or` simples et des trapèzes explicites dans le tuning.

---

## 8. Prochaines étapes suggérées

Par ordre de rentabilité :

1. **Instrumenter une collision** (watchpoint sur `CollidedComponent` et sur
   `CollisionComponent+0x20`) pour obtenir la sémantique des champs.
2. **Instrumenter `SystemFuzzyInput`** pour confirmer le trapèze et localiser
   le corps de `CalculatePertinence`.
3. **Isoler `aiprogram.dll`** dans un processus fils avec un `MapFrame` minimal
   valide, pour obtenir une première exécution prouvée.
4. **Confirmer `dt`** (premier qword du payload de `0x18016EE20`) par un
   watchpoint sur une frame de simulation.
5. ~~Trancher l'interprétation « clearance »~~ : **fait** (runtime) — `+0x10`
   et `+0x18` sont des cosinus `dot(dir, n1)`.
6. ~~Décoder les 2 bits `lo`/`hi` de l'arête `+0x20`~~ : **fait** — c'est l'id
   du coin de destination (la table `0xC` groupe les états par coin).
7. **Comparer deux cartes custom** pour trancher `EdgeAirSpace`.

---

## 9. Non-objectifs

- Réimplémenter le moteur de combat.
- Documenter le rendu HDRP (déjà couvert par `../HDRP/`).
- Documenter l'UI (déjà couvert par `../ui_menus/`).
- Fournir un émulateur Steam ou une copie du jeu.

---

## 10. Renvois

- [README.md](README.md) — vue d'ensemble et plan.
- [01_architecture_ia.md](01_architecture_ia.md) — les trois couches.
- [02_moteur_fuzzy.md](02_moteur_fuzzy.md) — trapèzes et règles.
- [03_profils_et_assets_ia.md](03_profils_et_assets_ia.md) — profils, decks,
  tunings.
- [04_pathfinding.md](04_pathfinding.md) — carte, `MapFrame`, pathfinding.
- [05_collisions.md](05_collisions.md) — contacts et résolution.
- [06_flux_commandes_et_authoring.md](06_flux_commandes_et_authoring.md) —
  commandes et recettes.
- [07_outils_et_methodes.md](07_outils_et_methodes.md) — reproduction.
- [08_echecs_et_pieges.md](08_echecs_et_pieges.md) — échecs et pièges.
- [10_annexe_enums.md](10_annexe_enums.md) — énumérations et hashs.
