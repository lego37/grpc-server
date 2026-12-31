# 14 — Dépendances et points d'entrée (pile HDRP, scènes, simulation)

**But** : répondre à *de quoi dépend quoi* et *où intervenir* sur la pile qui
construit une partie — sans recopier les fiches de détail, qui restent la
référence.

**Niveau** : **prouvé** (couches, exports, chaîne `CreateGame`, chargement des
plugins). Les points *limite* renvoient à [09_etat_et_limites.md](09_etat_et_limites.md).

---

## 1. Graphe de dépendances

```text
Battle Aces.exe
 └─ UnityPlayer.dll                      Unity 2022.3.40f1, IL2CPP
     ├─ GameAssembly.dll                 tout le code C# compilé
     │   ├─ RGame (nom logique)          FSM, GameData, UI, replay
     │   ├─ Simulation  (P/Invoke)       delegates [PluginFunctionAttr]
     │   └─ AIProgram   (P/Invoke)       delegates IA
     ├─ Battle Aces_Data/Plugins/x86_64/
     │   ├─ Simulation.dll               monde déterministe (41 systèmes)
     │   ├─ aiprogram.dll                IA (7 systèmes)
     │   └─ fuzzylogicai.dll             flou (non chargée en partie)
     ├─ StreamingAssets/aa/              catalogue + bundles Addressables
     │   └─ scènes, prefabs, ScriptableObjects
     └─ grpc_csharp_ext.dll              transport gRPC (front / game)
```

| Module | Fournit | Consommé par | Fiche |
|---|---|---|---|
| `UnityPlayer.dll` | moteur, scène, rendu, Addressables, coroutines | tout | [01 §1](01_pile_et_boot.md) |
| `GameAssembly.dll` | logique managée réelle (IL2CPP) | — | [01 §1](01_pile_et_boot.md) |
| `Simulation.dll` | `SimInit`/`SimCreateWorld`/`SimStep`/`SimProcessMsg`/`SimGetMapFrame` | `Simulation.cs` | [12](12_exports_simulation.md) |
| `aiprogram.dll` | `AIInit`/`AICreateWorld`/`AIStep`/`GetAIInputAction` | `AIProgram.cs` | [`../IA_Navigation_Collisions/fonctions/13`](../IA_Navigation_Collisions/fonctions/13_ai_native.md) |
| Addressables | scènes de carte, prefabs d'unités, UI | `MapManager`, `UnitPool`, `UIMenuController` | [03](03_scenes_et_cartes.md), [13](13_unites_addressables.md) |
| HDRP | pipeline, volumes, caméras | toutes les scènes | [06](06_hdrp_et_rendu.md) |
| gRPC | front + game services | `RGame` réseau | [`../reseau_et_steam/03_transport_grpc.md`](../reseau_et_steam/03_transport_grpc.md) |

### 1.1 Dépendances qui n'en sont pas

- `RGame.dll` **n'existe pas** au runtime : l'assembly exportée par AssetRipper
  n'est qu'un support de signatures ; ses corps sont des stubs.
- Les `.shader` exportés ne sont **pas** le code de rendu : la vérité est en
  DXBC dans les bundles ([06 §8](06_hdrp_et_rendu.md)).
- Les DLL natives n'importent que `KERNEL32.dll` : aucune dépendance CRT à
  reproduire.

---

## 2. Flux de dépendance au démarrage

```text
RGameInit (scène System/RGameInit)
  └─ chargement des tables statiques
       └─ PersistentManagers
            └─ FSM RGameSingleton
                 └─ RGameMainMenuState → UIMenuController (prefabs UI)
                      └─ RGameJoiningGameState
                           └─ GameServerIntegration.ProcessJoinedGame
                                └─ Simulation.CreateGame(gameData, cb, recordFrames)
                                     ├─ MapManager.Load (Addressables, additif)
                                     ├─ SimInit + SimCreateWorld
                                     ├─ SimGetMapFrame(Size)
                                     └─ StartSimThread
```

Détail : [01 §2–4](01_pile_et_boot.md), [02 §3](02_simulation_native.md).

---

## 3. Points d'entrée

| Objectif | Où intervenir | Effet | Risque / contrainte |
|---|---|---|---|
| Changer l'ordre de boot | `RGameInit` + FSM `RGameSingleton` ([01 §2–3](01_pile_et_boot.md)) | séquence d'init | les états supposent les tables déjà chargées |
| Créer une partie | `Simulation.CreateGame` (`0x183E67540`) | charge la carte et démarre le thread | `gameData` doit être complet (sinon retour silencieux) |
| Changer la carte | `GameData.MapConfig` + scène `GameSceneSO.SceneAddress` | carte jouable | la scène doit être dans le catalogue Addressables |
| Changer la grille de navigation | `MapMeta.LoadMapData` (`0x3DBF660`) | cellules | `PathfindTexture` **readable** obligatoire |
| Ajouter une unité | `UnitDefinition` + conversion (`GameDataConverter`) | entité simulée | invisible si non référencée |
| Charger un prefab d'unité | `Addressables.LoadAssetAsync<GameObject>(guid)` | visuel | 63 adresses + 1 chemin ([13](13_unites_addressables.md)) |
| Changer le rendu | `HDRP.asset`, volumes, caméras ([06 §3–7](06_hdrp_et_rendu.md)) | image | le retail utilise HDRP Medium, D3D11 |
| Ajouter un écran | `UIPrefabTable` + `ShowUIObject.Show` ([`../ui_menus/04`](../ui_menus/04_canvas_et_prefabs.md)) | UI | canvas par `CanvasType` |
| Relire un replay | `--ReplayFiles` / `--ReplaySmokeTest` + FSM replay ([10](10_replays.md)) | playback | casse exacte des arguments |
| Remplacer une DLL native | `SetSimDll` / `?SimulationDllPathIdxStandAlone` ([01 §5](01_pile_et_boot.md)) | autre implémentation | respecter les signatures de [02 §2](02_simulation_native.md) |
| Ajouter un service réseau | `RGame` + `front_pb` ([`../reseau_et_steam/services/12`](../reseau_et_steam/services/12_serveur_de_reference.md)) | échange client/serveur | backend retail non livré |

---

## 4. Exemples techniques

### 4.1 Créer une partie depuis du code managé

```csharp
// Prouvé : signature exacte (02 §3), adresse 0x183E67540.
var sim = dependencies.Get<Simulation>();
sim.CreateGame(gameData, onGameCreated: () => Debug.Log("world ready"),
               recordFrames: true);
```

`CreateGame` lit `[gameData + 0x30]` → `GameSceneSO.SceneAddress`, charge la
scène en additif, puis exécute `SimInit` / `SimCreateWorld` /
`SimGetMapFrame` / `StartSimThread`.

### 4.2 Lire la carte côté natif

```csharp
int size = 0;
Simulation.SimGetMapFrameSize(handle, ref size);
byte[] mapFrame = new byte[size];
Simulation.SimGetMapFrame(handle, out mapFrame);
```

### 4.3 Charger le visuel d'une unité

```csharp
// 63 unités par adresse, Hunter par chemin (13).
var op = Addressables.LoadAssetAsync<GameObject>("Crab");
var prefab = await op.Task;
```

### 4.4 Rendre le projet HDRP utilisable (reconstruction)

```csharp
// SetupHdrp.cs, étapes prouvées (06 §2.1)
var hdrp = AssetDatabase.LoadAssetAtPath<HDRenderPipelineAsset>("Assets/Settings/HDRP.asset");
GraphicsSettings.defaultRenderPipeline = hdrp;
foreach (var q in QualitySettings.names)
    QualitySettings.SetQualityLevel(...); // renderPipeline = hdrp
```

---

## 5. Contraintes du moteur et de la plateforme

| Contrainte | Valeur | Conséquence |
|---|---|---|
| Unity retail | `2022.3.40f1` | les assets 2026 ne sont pas bit-compatibles |
| Scripting backend | **IL2CPP** | pas d'IL lisible : désassembler `GameAssembly.dll` |
| API graphique | **D3D11** | shaders en DXBC |
| Pipeline | **HDRP Medium** | volumes/caméras retail spécifiques |
| Assets | Addressables (`StreamingAssets/aa`) | un GUID hors catalogue ne charge pas |
| Textures de données | doivent être **readable** | `LoadMapData` log une erreur sinon |
| DLL natives | `Plugins/x86_64`, sans CRT | mauvais chemin = écran d'échec |
| Déterminisme | `dt = 0.025 s`, Q32.32 | toute modification de systèmes invalide les replays |

---

## 6. Pièges

1. **`RGame.dll` n'est pas la logique** : lire ses corps IL ne prouve rien.
2. **Un GUID absent de l'export n'est pas absent du build** : croiser
   `_catalog_guid_addr.tsv` et `_catalog_guid_path.tsv`.
3. **`MapManager.Load` paraît sans appelant** : IL2CPP l'a inliné dans
   `CreateGame`.
4. **Ne pas confondre scène de menu et scène de partie** : la carte est chargée
   en additif par `CreateGame`.
5. **Un `.shader` exporté est un aplat** : le comportement est dans les bundles.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Couches et fichiers | [01 §1](01_pile_et_boot.md) |
| DLL dans `Plugins/x86_64` | [01 §5](01_pile_et_boot.md) |
| Chaîne `CreateGame` | désassemblage `0x183E67540`, [02 §3](02_simulation_native.md) |
| Signatures des exports | [02 §2](02_simulation_native.md) |
| Corps des exports | [12](12_exports_simulation.md) |
| 64 prefabs d'unités | [13](13_unites_addressables.md) |
| HDRP / versions | [06 §1](06_hdrp_et_rendu.md) |

---

## 8. Voir aussi

- [README](README.md) — index du domaine
- [01_pile_et_boot.md](01_pile_et_boot.md) — couches et FSM
- [02_simulation_native.md](02_simulation_native.md) — DLL et `GameData`
- [06_hdrp_et_rendu.md](06_hdrp_et_rendu.md) — rendu
- [`../LEDGER/05_cartographie_et_flux.md`](../LEDGER/05_cartographie_et_flux.md) — vue globale inter-domaines