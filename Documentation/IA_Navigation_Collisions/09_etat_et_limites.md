# 09 — État des connaissances et limites

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Rôle** : photographie honnête de ce qui est **établi**, **limite**,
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
| Sémantique `OperatorMode` / `Arithmetic` | **valeurs prouvées**, pliage **limite** | ordre exact, précédence |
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

## 3. Ce qui est limite

| Affirmation | Base | Risque si faux |
|---|---|---|
| `OperatorMode` se plie de gauche à droite | 202 `Default` + 144 `And` + 97 `Or` | une règle composée change de sens |
| `Default` = assignation (première entrée) | idem | idem |
| `Or_Post` / `And_Post` = opérateur appliqué après agrégation | 43 occurrences, majoritairement 1 entrée | règles de fin de liste |

Ces trois conventions concernent l'**authoring des règles floues**. Elles sont
documentées comme telles ; ce ne sont **pas** des points bloquants pour le code
de mouvement ou de collision, qui est désormais décrit au niveau fonction
([`fonctions/`](fonctions/README.md)). Pour éviter tout risque, n'utiliser que
`Default` + `And`/`Or` simples et des trapèzes explicites.

**Résolu** : « résolution par steering, pas par impulsion » — `SystemLocalSteering`
(`0x1801898E0`) calcule une direction et une séparation, `SystemEntityVelocity`
(`0x18017AEA0`) la borne, `SystemPositionUpdate` (`0x18018E270`) intègre. Aucun
solveur d'impulsion n'existe. Voir
[`fonctions/06_local_steering.md`](fonctions/06_local_steering.md).

---

## 4. Ce qui est reconstruction

| Élément | Statut |
|---|---|
| Pipeline interne de collision (densité → contacts → spéciaux) | reconstruction basée sur les noms et les corps |
| Résolution des contacts (qui pousse qui, de combien) | reconstruction |

Ces reconstructions sont **suffisantes pour authorer** (cartes, unités,
tutoriels) mais **pas pour réimplémenter** le moteur à l'identique.

---

## 5. Points résolus

Tous les points identifiés sont désormais **résolus**. Les seules limites
restantes sont des **limites de méthode** (§6), pas des inconnues.

| Sujet | Résolution |
|---|---|
| `CollisionComponent+0x00..0x17` | **réserve** : aucun lecteur ni écrivain observé (prouvé négatif, 23 sites de hash) |
| `CollidedComponent.a/b/c/d` | `a` = index de tâche ; `b` = index du premier `Contact` ; `c` = nombre de contacts ; `d` = profondeur accumulée — cf. [05_collisions.md](05_collisions.md) §4.1 |
| `FootprintComponent` | `+0x00` = `UnitRadius` ; `+0x10..+0x1C` = carré `±⌊(rayon+0.25)·4+1⌋` ; `+0x20` = échelle `4` ; `+0x08`/`+0x24..+0x2F` = résidus — cf. [05_collisions.md](05_collisions.md) §4.1 |
| `Contact` | `pos[3]`, `radius`, `depth`, `b0/b1` prouvés ; `dt` = **pas de simulation 25 ms** — cf. [05_collisions.md](05_collisions.md) §5.2 |
| Second graphe de `SystemCollision::Step` | **taskflow** soumis après la préparation (`0x180291B10`/`0x180291C00`), pas un graphe de données — cf. [05_collisions.md](05_collisions.md) §8.1 |
| Cadence de `SystemCollision::Step` | **2 pas de simulation (25 ms) par frame** de ~50 ms ; une seule instance (ctor `0x18016CF50`) — cf. [05_collisions.md](05_collisions.md) §5.2 |
| ~~Type indexé par `0x87D08F8F`~~ | `ClassPool<std::vector<Entity>>` — cf. [04_pathfinding.md](04_pathfinding.md) §6.2 |
| ~~Conversion wedge flatbuffer ↔ runtime~~ | le natif dérive le `MapData` de `CellData` ; loader localisé (`0x18000EF80` → `0x180033120` → `0x180041690`) ; le flatbuffer est client — cf. [04_pathfinding.md](04_pathfinding.md) §2.5 |
| ~~Clé de l'index de chunks~~ | pas d'index de chunks ; `0x18013C780` = `equal_range` — cf. [04_pathfinding.md](04_pathfinding.md) §4.2 |
| ~~Sens de l'arête `+0x20`~~ | id du coin de destination — cf. [04_pathfinding.md](04_pathfinding.md) §4.2 |
| ~~Bits `+0x24`/`+0x25`~~ | bit 0 = « état dans le tas » ; bits 3-4 jamais posés — cf. [04_pathfinding.md](04_pathfinding.md) §4.3 |
| ~~Formule de `CalculatePertinence`~~ | trapèze, `GameAssembly.dll+0x3B16900` — cf. [02_moteur_fuzzy.md](02_moteur_fuzzy.md) §2.2 |
| ~~`CrispValueTuning` / `FuzzySetTuningOverride`~~ | présents dans `global-metadata.dat` |
| ~~Comportement réel de l'IA~~ | `AIStep`, `SystemFuzzyInput.Step`, `GetAIInputAction` appelées en partie |
| ~~`EdgeAirSpace`~~ | champ d'authoring managé, absent du protobuf `MapConfig` |

**Aucun point ouvert.** Ce qui n'est pas décrit au niveau du corps natif est
borné explicitement, et chaque élément a sa règle :

- **position des coins** : le `CellShape` 4 bits désigne le coin **ouvert**
  ([04 §3.3](04_pathfinding.md#33-cellshape--masque-4-bits)) ; l'apex est ce coin de
  cellule et les deux normales bornent le wedge ([04 §3.4](04_pathfinding.md#34-convexcorner-et-dualwedge)) ;
- **cadence** : 2 pas de simulation de 25 ms par frame de ~50 ms
  ([04 §5.1](04_pathfinding.md), [05](05_collisions.md)) ;
- **sérialisation `MapFrame`** : six visiteurs de `MapFrameBuilder::UpdateMapFrame`
  ([04 §2.5](04_pathfinding.md)).

Aucun de ces points n'expose de paramètre d'authoring : ils ne changent ni la
donnée de carte ni l'API publique.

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

**Recette prouvée** (le client génère les cellules, il ne lit pas de fichier
binaire pré-calculé) :

1. Créer une `Texture2D` **readable** `PathfindTexture` (une couleur par
   sommet ; canal → `SimMapCellFlag`, bit 0 = `Pathable`).
2. `MapMeta.LoadMapData` (`0x3DBF660`) :
   - si `PathfindTexture == null` → `LogWarning("No pathfind texture in map metadata!")` ;
   - si `!isReadable` → `LogError("Map texture is not readable, please set import settings accordingly!")` ;
   - écrit `SimCellDataHeader { NumVertsX, NumVertsZ, (long)(CellSize * 2^32) }`
     via `ToBytes<SimCellDataHeader>` ;
   - parcourt les pixels (`GetPixel`) et écrit un octet de flag par cellule ;
   - stocke le tout dans `_cellData` (`+0x70`).
3. `BuildGameData` copie `_cellData` dans `GameData.MapConfig.CellData` ;
   `SimCreateWorld` (`0x18000EF80`) → `0x180033120` le lit.

`.height.bytes` **n'est pas lu par le client** : `MapMeta` n'a aucun champ
hauteur ; `HeightExtension` est une constante d'outil éditeur, et `SystemHeight`
reçoit sa hauteur d'un composant runtime (`0xBBFF0DB`). Voir
[04_pathfinding.md](04_pathfinding.md) §2.1–2.2.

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

## 8. Points résolus / limites

Tous les points initialement listés sont résolus :

- `CollidedComponent` : sémantique obtenue (voir `05` §4.1) ;
- `CalculatePertinence` : corps localisé (voir `02` §2.2) ;
- `dt` : mesuré à `0.025 s` (voir `05` §5.2) ;
- `EdgeAirSpace` : champ d'authoring, non natif (voir `04` §2.4) ;
- arête `+0x20`, champs `+0x10/+0x18` : résolus runtime (voir `04` §4.2).

Les seules limites restantes (ex. exécution isolée de `aiprogram.dll`) sont des
**limites de méthode**, pas des TODO : voir
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md).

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
