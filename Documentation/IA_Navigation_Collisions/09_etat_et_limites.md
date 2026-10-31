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
| Sémantique `OperatorMode` / `Arithmetic` | **inféré** | pliage exact, précédence |
| Profils et assets IA | **prouvé** | — |
| Pipeline carte → `MapFrame` | **prouvé** | — |
| `CellShape` (masque 4 bits) | **prouvé** | — |
| Algorithmes de pathfinding | **reconstruction** | solveur exact, sélection des coins |
| Collisions (3 tâches) | **prouvé** | champs des composants |
| Flux de commandes IA → sim | **prouvé** | contenu des événements |
| Comportement runtime de l'IA | **non testé** | `aiprogram.dll` crashe |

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
| `SystemCollision` = `0x1658` o, ctor `0x18016CF50`, `Step` `0x180175890` | allocation + vtable |
| 3 tâches de collision | vtables de lambdas + corps |
| `PathfindService(MapData const&, MapRaycaster const&)` | RTTI |
| `ConvexCorner = Apex + DualWedge` | flatbuffer |
| `CellShape` masque 4 bits | enum + cohérence des noms |
| `SimCellDataHeader` = `(int32, int32, int64)` | struct managé |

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
| `0x87D08F8F` = vue multi-composants | contexte de `SystemPathfind::Step` | mauvais composant |

---

## 4. Ce qui est reconstruction

| Élément | Statut |
|---|---|
| Algorithme de pathfinding (graphe de tangence + plus court chemin) | reconstruction très étayée : coins + wedges + raycasts + composantes connexes |
| Sélection des coins par cône (`Cosines`) | reconstruction |
| Lissage du chemin | reconstruction |
| Pipeline interne de collision (densité → contacts → spéciaux) | reconstruction basée sur les noms et les corps |
| Résolution des contacts (qui pousse qui, de combien) | reconstruction |

Ces reconstructions sont **suffisantes pour authorer** (cartes, unités,
tutoriels) mais **pas pour réimplémenter** le moteur à l'identique.

---

## 5. Ce qui est inconnu

| Sujet | Pourquoi | Comment le résoudre |
|---|---|---|
| Champs de `CollisionComponent`, `FootprintComponent`, `CollidedComponent` | pas de pendant managé, pas de symbole | instrumentation runtime (watchpoints) ou décompilation complète des accesseurs |
| Contenu des 3 événements de collision | payload non documenté | idem |
| Pointeur de `PathfindService` dans `SystemPathfind` | structure de `0x218` o non mappée | cartographier les `std::array` à `+0x58`, `+0x158`, `+0x1B8` |
| Solveur de plus court chemin | aucun nom | trace d'exécution sur une carte simple |
| Hash `0x87D08F8F` | pas un nom simple | énumérer les vues entt du registre |
| `CrispValueTuning` / `FuzzySetTuningOverride` | absents de `DiffableCs` | chercher dans `GameAssembly.dll` |
| Comportement réel de l'IA | `aiprogram.dll` crashe | isolation processus + map frame valide |
| `EdgeAirSpace` sémantique exacte | seul le nom | comparer plusieurs cartes custom |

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
[03_profils_et_assets_ia.md](03_profils_et_assets_ia.md)). La seule zone
d'ombre est le **pliage exact** des opérateurs, qui se contourne en n'utilisant
que `Default` + `And`/`Or` simples.

---

## 8. Prochaines étapes suggérées

Par ordre de rentabilité :

1. **Cartographier `SystemPathfind`** (`0x218` o) pour localiser le
   `PathfindService` et les trois `std::array`. Débloque l'analyse du solveur.
2. **Instrumenter une collision** (watchpoint sur `CollidedComponent`) pour
   obtenir la disposition des champs.
3. **Isoler `aiprogram.dll`** dans un processus fils avec un `MapFrame` minimal
   valide, pour obtenir une première exécution prouvée.
4. **Énumérer les vues entt** du registre simulation pour résoudre
   `0x87D08F8F`.
5. **Comparer deux cartes custom** pour trancher `EdgeAirSpace`.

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
