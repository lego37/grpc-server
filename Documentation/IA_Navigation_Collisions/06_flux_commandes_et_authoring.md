# 06 — Flux de commandes et authoring (tuto, carte, unité)

**Rôle** : montrer le trajet complet d'une décision d'IA jusqu'à l'ordre exécuté
par la simulation, puis donner les recettes d'authoring qui en découlent :
nouveau tutoriel, nouvelle carte, nouvelle unité.

**Preuves** :

- exports natifs `GetAIInputAction`, `AIUpdateSimFrame`, `AIStep`,
  `SimProcessMsg`, `SimStep` ;
- signature managée `AIPlayerProcess.ReadAIInputAction` /
  `ReadUnsafe`, `Simulation.PushSimMessage` ;
- protobuf `GamePb.InputAction`, `InputActionQueue`, `ExecuteCommand`,
  `CommandData`, `InstantCommandData`, `TargetUnitCommandData`,
  `TargetGroundCommandData`, `ExecuteCommandEntityTypeData` ;
- flatbuffers `EntityCommands`, `SimCommand`, `ArrayRange`, `SimFrame` ;
- constantes `RGameConsts.AIUpdateSimFrameRateMS = 250`,
  `GameServerIntegration.DefaultSimTickRate = 20`,
  `AIPlayerProcess.InputActionMemoryBufferSize = 4096`.

---

## 1. Vue d'ensemble

```
                       ┌──────────────────────── monde IA (aiprogram.dll) ───────────┐
                       │ SystemCalculateIntel → SystemFuzzyInput → SystemDefuzzify    │
                       │ → SystemIssueCommand → SystemTacticalGroup → SystemEmote     │
                       │ → SystemCreateDebugView                                      │
                       └───────────────────────────────┬──────────────────────────────┘
                                                       │ GetAIInputAction(handle, armyId, buf, 4096)
                                                       ▼
                                        InputActionQueue (protobuf, 4096 o max)
                                                       │
                              AIPlayerProcess.ReadUnsafe → Simulation.PushSimMessage
                                                       ▼
                                            SimProcessMsg(world, bytes)
                                                       │
                                                       ▼
                       ┌──────────────────────── monde simulation ────────────────────┐
                       │ InputAction.ExecuteCommand → CommandData                     │
                       │   Instant / TargetUnit / TargetGround                        │
                       │ → EntityCommands (flatbuffer) → SimCommand[]                 │
                       │ → 41 systèmes (dont Pathfind, Pathing, Combat…)              │
                       └───────────────────────────────┬──────────────────────────────┘
                                                       │ SimGetSimFrameBuffer / SimMakeSimFrame
                                                       ▼
                                        SimFrame (flatbuffer) → AIUpdateSimFrame
```

Deux formats distincts, à ne jamais confondre :

| Sens | Format | Type racine | Taille |
|---|---|---|---|
| IA → simulation | **protobuf** | `GamePb.InputActionQueue` | buffer fixe de 4096 o |
| simulation → IA | **flatbuffer** | `Uncapped.Flatbuffers.SimFrame` | variable |
| interne simulation | **flatbuffer** | `EntityCommands` / `SimCommand` | variable |

Le monde IA ne connaît **pas** les entités de la simulation : il raisonne sur
des `EntityId` (uint32) extraits du `SimFrame`. Toute commande référence donc
des identifiants, jamais des pointeurs.

---

## 2. Côté IA : les sept systèmes

Ordre prouvé (`0x18007A410` → `0x18007A668`) :

| # | Système | Taille | `Step` | Rôle vis-à-vis des commandes |
|---:|---|---:|---|---|
| 1 | `SystemCalculateIntel` | `0x28` | `0x1800D21A0` | lit le `SimFrame`, met à jour la mémoire |
| 2 | `SystemFuzzyInput` | `0x40` | `0x18007EED0` | calcule les entrées floues |
| 3 | `SystemDefuzzify` | `0x18` | `0x18007C0E0` | agrège les règles → sorties crisp |
| 4 | `SystemIssueCommand` | `0x40` | `0x18009DC80` | **écrit les `InputAction`** |
| 5 | `SystemTacticalGroup` | `0x70` | `0x1800C6120` | affecte les groupes tactiques |
| 6 | `SystemEmote` | `0x28` | `0x1800CF610` | emotes (purement présentation) |
| 7 | `SystemCreateDebugView` | `0x28` | `0x1800AA390` | debug |

`SystemIssueCommand` est le **seul** à produire des commandes. Il consomme les
sorties des systèmes 2–3 et les traduit en `ExecuteCommand`.

Le monde IA tourne à **4 Hz** (`AIUpdateSimFrameRateMS = 250`) alors que la
simulation tourne à **20 Hz** (`DefaultSimTickRate = 20`, repli ; pas effectif mesuré 25 ms). Une
décision d'IA est donc appliquée pendant **5 ticks** de simulation. C'est
volontaire : l'IA ne doit pas réagir à chaque tick.

> **Piège** : ne pas appeler `AIStep` à chaque tick de simulation. Le buffer
> d'`InputAction` n'est vidé qu'à la lecture ; appeler plus souvent produit des
> commandes dupliquées.

---

## 3. Le contrat `GetAIInputAction`

```c
// export aiprogram.dll
int GetAIInputAction(ulong worldHandle,
                     uint  armyId,
                     const void* buffer,
                     uint  bufferSize);
```

Côté managé (`AIPlayerProcess`) :

- `InputActionMemoryBufferSize = 4096` ;
- `_inputActionReaderMemPtr` (offset `0x88`) : mémoire non managée allouée une
  fois ;
- `_inputActionReadBuffer` (offset `0x90`) : tableau managé de 4096 octets ;
- `_requestedAsArmyId` (offset `0xA0`) : armée pour laquelle l'IA joue.

Le flux est une coroutine `ReadAIInputAction` qui :

1. appelle `GetAIInputAction` sur le handle du monde IA ;
2. désérialise `InputActionQueue` ;
3. pousse chaque `InputAction` dans `Simulation.PushSimMessage`.

`InputActionQueue` ne contient qu'un champ : `repeated InputAction Actions`.
Il n'y a **ni numéro de frame ni checksum** : l'ordre d'arrivée est l'ordre
d'application.

### 3.1 Les cinq variantes d'`InputAction`

```protobuf
message InputAction {
  oneof action {
    ExecuteCommand  execute_command  = 1;
    CreateEntity    create_entity    = 2;
    JoinArmy        join_army        = 3;
    DebugCommand    debug_command    = 4;
    UICommand       ui_command       = 5;
  }
}
```

| Variante | Usage |
|---|---|
| `ExecuteCommand` | ordre d'unité (déplacer, attaquer, capacité) |
| `CreateEntity` | spawn (armée, type, position, rotation, `UnitSetupData`) |
| `JoinArmy` | rattachement d'un joueur à une armée (`ArmyId`, `Deck`, `BannerId`, `PortraitId`) |
| `DebugCommand` | triche / debug |
| `UICommand` | commande d'interface (ping, spray…) |

### 3.2 `ExecuteCommand`

```protobuf
message ExecuteCommand {
  CommandData command_data = 1;
  repeated ExecuteCommandEntityTypeData entity_type_data = 2;
  bool queued = 3;
}
```

`queued = true` empile l'ordre derrière l'ordre courant (file d'ordres) ;
`queued = false` remplace l'ordre courant.

`CommandData` est un `oneof` :

| Variante | Champs | Usage |
|---|---|---|
| `InstantCommandData` | (vide) | capacité sans cible |
| `TargetUnitCommandData` | `TargetEntityId`, `IsFocusFire`, `IsStickyPriorityTarget` | attaque / capacité sur unité |
| `TargetGroundCommandData` | `Position` | déplacement / capacité au sol |

`ExecuteCommandEntityTypeData` :

```protobuf
message ExecuteCommandEntityTypeData {
  uint32 ability_id = 1;
  repeated uint32 casters = 2;
  UnitType unit_type = 3;
}
```

C'est le **cœur du format** : une commande est décrite par
`(ability_id, casters[], unit_type)` + une cible. Le `unit_type` permet
d'appliquer la même commande à un lot hétérogène et de laisser la simulation
filtrer les unités qui possèdent l'abilité.

> **Piège** : `ability_id` n'est pas l'index d'une ligne dans un tableau
> d'abilities. C'est l'`_id` de `AbilityDefinition`. Un `0` signifie
> « commande par défaut » (déplacement / attaque automatique).

---

## 4. Côté simulation : `SimProcessMsg`

```c
int SimProcessMsg(ulong worldHandle, const void* buffer, uint bytes);
```

Le buffer est le protobuf `InputActions` (ou `InputActionsEncoded`) sérialisé.
La simulation :

1. décode les `InputAction` ;
2. pour chaque `ExecuteCommand`, résout les casters et l'abilité ;
3. écrit les ordres dans les composants (`DestinationComponent`,
   `AttackTargetOverrideComponent`, `MovementIntentionComponent`…) ;
4. les systèmes du tick suivant les exécutent.

### 4.1 `EntityCommands` / `SimCommand`

À l'intérieur du monde simulation, les ordres sont regroupés par entité dans un
flatbuffer :

```
EntityCommands
├─ Lookup            ArrayRange { First, Last, EntitiesLength, ByteBufferPosition }
├─ CommandsLength    int
└─ Commands[]        SimCommand {
                       AbilityId  uint32
                       Position   Vec3
                       Target     uint32
                     }
```

`Lookup` associe une entité à une plage de `SimCommand` : c'est le format
« compact » utilisé pour transmettre un lot d'ordres dans le `SimFrame`.

| Champ | Sens |
|---|---|
| `AbilityId` | `_id` de l'abilité à exécuter |
| `Position` | cible sol (Vec3 ; Y souvent 0) |
| `Target` | `EntityId` cible (0 si aucune) |

Ce format est **interne** : un mod d'authoring ne le produit pas à la main, il
passe par `InputAction`.

---

## 5. Recette : nouveau tutoriel

Un tutoriel est une **scène** + un **script de progression**. Il n'y a pas de
« type tutoriel » dans les données ; tout est porté par :

- `ObjectiveFramework.EVENTNAME` (`Tutorial1`, `Tutorial2`,
  `DeckBuildingTutorial`, `ProvingGroundsTutorial`) ;
- un `ScriptGraphAsset` (Visual Scripting) ;
- une carte dédiée ou une carte retail réutilisée.

### 5.1 Étapes

1. **Choisir la carte** : partir de `RGamePlane_MetaData` (petite, `EdgeAirSpace
   (10,10)`) pour un tutoriel court ; `RGame1v1` pour un tutoriel complet.
2. **Créer la scène** : dupliquer la scène du tutoriel existant le plus proche,
   remplacer l'asset `Map.MetaDataAsset` par le `MapMeta` choisi.
3. **Placement initial** : renseigner `MapMeta.InitialState.InitialUnits`
   (`EntityUnitType._id`, `ArmyId`, `Location`, `Rotation`, `UnitSetupData`).
4. **Objectifs** : créer un `ScriptGraphAsset` et brancher les événements
   `ObjectiveFramework.EVENTNAME` ; ne pas coder les objectifs dans un
   `MonoBehaviour` custom, sinon ils ne seront pas sérialisés dans les replays.
5. **IA** : si le tutoriel a un adversaire, utiliser un `AIProfile` dédié
   (`GameMode = 3` = `ModeFtue`) et un `AIDeck` de type `CharacterPreset` ou
   `Custom` (voir [03_profils_et_assets_ia.md](03_profils_et_assets_ia.md)).
6. **Vérifier** : `MapMeta.GameMode` doit être `3` pour un tutoriel, sinon
   l'IA de matchmaking ne sera pas sélectionnée.

> **Piège** : `AIProfile.GameMode` est un `CommonPb.GameMode`
> (`ModeFtue = 3`), pas un `Uncapped.UI.GameMode`. Les deux enums ont des
> valeurs différentes ; utiliser le mauvais produit un profil « introuvable »
> silencieux.

---

## 6. Recette : nouvelle carte

La structure de données est documentée en détail dans
[04_pathfinding.md](04_pathfinding.md) §2 et dans
`../HDRP/03_scenes_et_cartes.md`. Ici, seulement la chaîne d'authoring.

### 6.1 Checklist

1. **Scène** : `Map` + `MapMeta` + `LightingRig` + volumes FOW.
2. **`MapMeta`** :
   - `GameMode` (1 = 1v1, 2 = 2v2, 3 = Ftue) ;
   - `CellSize = 0.5` (doit être identique partout) ;
   - `EdgeAirSpace` (marge de bord) ;
   - `FOWMinCellsPerMeter = 4`, `FOWMaxSize = 256`, `FOWPadding = 2` ;
   - `_mapDataFileName = <Scène>.unity` ;
   - `InitialState.InitialUnits`.
3. **Générer** `.cells.bytes` et `.height.bytes` avec l'outil éditeur.
4. **Vérifier** au runtime :
   `Simulation.SimMap.CellSize == MapMeta.CellSize`.
5. **Tester** le pathfinding sur les quatre coins et sur chaque goulet.

### 6.2 Contraintes de design

| Contrainte | Valeur retail | Raison |
|---|---|---|
| Résolution de grille | 0,5 m | `CellSize` |
| Largeur minimale de passage | `MinObstacleWidth` (calculé) | pathfinding par coins |
| Marge de bord | `EdgeAirSpace` `(5.5, 28)` sur 1v1/2v2 | spawn et caméra |
| Alignement des obstacles | sur les bords de cellules | évite les `CellShape` partiels inutiles |
| Hauteur | `.height.bytes`, purement visuelle pour le pathfinding | chemin 2D |

> **Piège** : une carte sans `MapBoundaryEdges` ne produit aucun
> `EntityBoundaryCollisionEvent`. Les unités peuvent sortir visuellement de la
> carte sans être arrêtées.

---

## 7. Recette : nouvelle unité

Les données pures sont dans `../HDRP/04_unites_et_donnees.md`
(`UnitDefinition`, `EntityConfig`). Ici, on ajoute la partie **IA et
physique**.

### 7.1 Données à renseigner

| Donnée | Où | Effet |
|---|---|---|
| `UnitRadius` | `UnitDefinition` / `EntityConfig` | rayon de sélection et de collision |
| `FootprintComponent` | runtime | rayon effectif de navigation |
| `CollisionComponent` | runtime | forme de collision |
| `CollisionFilterComponent` | runtime | qui pousse qui |
| `FlyingComponent` | runtime | ignore le pathfinding sol |
| `AnchorComponent` | runtime | bâtiment / tourelle |
| `AllowedUnits` | `AIFuzzyTuning` | l'IA a-t-elle le droit de produire cette unité |

### 7.2 Étapes

1. Créer l'`UnitDefinition` et l'`EntityConfig` (voir HDRP 04).
2. Décider la **classe de mouvement** :
   - sol : `PathStateComponent` + `FootprintComponent` + `CollisionComponent` ;
   - vol : `FlyingComponent`, pas de `PathStateComponent` ;
   - ancré : `AnchorComponent` + `BypassSpatialHashComponent`.
3. Ajouter l'unité à un `AIDeck` (`Type = Custom` ou `DeckPreset`).
4. Ajouter l'unité à `AIFuzzyTuning.AllowedUnits` si le tuning restreint les
   unités autorisées (`HQDecisionOutputs.UseAllowedUnitSetting = 62`).
5. Vérifier que les règles IA qui la concernent utilisent bien son
   `UnitRule` / `UnitAbilityRule` (inventaire dans
   [03_profils_et_assets_ia.md](03_profils_et_assets_ia.md)).
6. Tester : production, déplacement, combat, mort.

### 7.3 Impact sur l'IA

L'IA ne « voit » une unité que par deux canaux :

- **`SimFrame`** : présence, position, vie, supply (via `SystemCalculateIntel`) ;
- **`AIDeck` / `AllowedUnits`** : droit de la produire.

Une unité absente de l'`AIDeck` ne sera **jamais** produite par l'IA, même si
elle est autorisée par le tuning. Une unité présente dans le deck mais absente
de `AllowedUnits` sera produite puis ignorée par les règles.

---

## 8. Diagramme récapitulatif des formats

```
                 authoring                    runtime
 ┌───────────────────────────┐   ┌────────────────────────────────────┐
 │ UnitDefinition            │   │ FootprintComponent                 │
 │ EntityConfig              │──▶│ CollisionComponent                 │
 │ AbilityDefinition         │   │ CollisionFilterComponent           │
 │ AIProfile / AIDeck        │   │ PathStateComponent                 │
 │ MapMeta / CellData        │   │ PositionComponent / Velocity       │
 └───────────────────────────┘   └────────────────────────────────────┘
             │                                   ▲
             │                                   │ SimProcessMsg
             ▼                                   │
      MapFrame / SimFrame ──────────────▶ InputActionQueue (protobuf)
```

---

## 9. Pièges de flux

1. **Deux protobufs différents** : `InputActions` (par frame, plusieurs joueurs)
   et `InputActionQueue` (par joueur, une file). Ne pas les interchanger.
2. **Pas de numéro de frame dans `InputActionQueue`** : l'ordre d'arrivée fait
   foi ; un buffer tronqué à 4096 o perd silencieusement les commandes
   suivantes.
3. **`ability_id = 0`** est une commande par défaut, pas une erreur.
4. **`queued`** change la sémantique : `false` écrase la file d'ordres.
5. **L'IA tourne à 4 Hz**, la simulation à 20 Hz : une commande est répétée ou
   maintenue pendant 5 ticks.
6. **`SimFrame` est en flatbuffer, `InputAction` en protobuf** : les deux
   bibliothèques sont présentes dans le binaire, ne pas mélanger les buffers.
7. **Le monde IA ne voit pas les changements de carte** après `AICreateWorld`.
8. **Un `ExecuteCommand` avec `casters` vides** est ignoré sans erreur.

Voir [07_outils_et_methodes.md](07_outils_et_methodes.md) pour reproduire ces
vérifications, et [10_annexe_enums.md](10_annexe_enums.md) pour les énumérations
complètes.
