# Tayx.Graphy

**Identité** : **Graphy – Ultimate FPS/RAM/Audio Monitor** (`Tayx.Graphy.dll`,
23 classes `MonoScript`, 279 méthodes) — **prouvé** (assets).
**Sources** : `Assets/Plugins/Tayx.Graphy.dll` ; bundle `03ea8069…` ;
`DiffableCs/Tayx.Graphy/**`.

## 1. Rôle et frontière

HUD de **performance** (FPS, RAM, audio, avancé) affiché en superposition.
Package **outil de développement** : il ne participe pas au gameplay.

## 2. Cartographie

### 2.1 Classes posées (16 classes / 16 instances)

| Module | Classes |
|---|---|
| Racine | `GraphyManager`, `GraphyDebugger` |
| FPS | `G_FpsManager`, `G_FpsMonitor`, `G_FpsGraph`, `G_FpsText` |
| RAM | `G_RamManager`, `G_RamMonitor`, `G_RamGraph`, `G_RamText` |
| Audio | `G_AudioManager`, `G_AudioMonitor`, `G_AudioGraph`, `G_AudioText` |
| Avancé | `G_AdvancedData` |
| Marqueurs | `G_MarkerManager` |

Chaque module est sur un `GameObject` dédié (`FPS - Module`, `RAM - Module`,
`AUDIO - Module`, `ADVANCED - Module`, `MARKER - Module`), sous le
`GameObject` `Graphy`.

### 2.2 Emplacement

| Bundle | `AssetBundle.name` | Contenu |
|---|---|---|
| `03ea80691548bd9ae4025f0c566acb1b.bundle` | `0c3a645839ac49a998ef5097f0e6f3df.bundle` (118 assets) | `Graphy.prefab`, `PersistentManagers.asset`, `PlayerActions.inputactions`, `Master.mixer` |

`Graphy.prefab` est une **dépendance du bundle de la scène `PersistentManagers`**
(le bundle contient aussi le `Canvas` et les `AudioMixerController` de cette
scène) : l'overlay est donc **placé dans la scène persistante**.

## 3. Flux d'exécution

```
GraphyManager (racine Graphy, singleton G_Singleton<GraphyManager>)
  m_enableOnStartup -> Enable()
  m_graphyMode (FULL/LIGHT) + m_*ModuleState (FULL/TEXT/BASIC/BACKGROUND/OFF)
  m_enableHotkeys + m_toggleActiveKeyCode -> Enable()/Disable()
  Update   -> G_FpsMonitor / G_RamMonitor / G_AudioMonitor echantillonnent
  GraphyDebugger -> declenche des actions sur seuils (FPS bas, RAM haute)
  G_MarkerManager -> marqueurs de timing sur la timeline Graphy
```

`GraphyManager` expose `Enable()` / `Disable()`, les propriétés `Active`,
`CurrentFPS`, `AverageFPS`, `AllocatedRam`, et l'état par module
(`FpsModuleState`, `RamModuleState`, …).

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `G_FpsMonitor` | `UnityEngine.Time` | — | FPS |
| `G_RamMonitor` | `Unity.Profiling` / `System.GC` | — | RAM |
| `G_AudioMonitor` | `AudioListener` | — | niveau audio |
| `GraphyDebugger` | `GraphyManager` | seuils | actions de debug |

Aucune référence C# depuis le jeu : le prefab est posé, pas piloté par code.

## 5. Points d'entrée

- `GraphyManager` (prefab `Graphy.prefab`) : preset, raccourcis, position.
- `GraphyDebugger` : conditions → actions (utile pour tester des scénarios).
- Modules : activables individuellement.

## 6. Contraintes

- Overlay `Canvas` en `Screen Space - Overlay` : masque le HUD s'il est mal
  configuré.
- Coût CPU/GPU non négligeable en `FULL` (graphes `UI` redessinés chaque frame).
- `GraphyDebugger` peut déclencher des `UnityEvent` — ne pas l'activer en
  production sans revue.

## 7. Exemples techniques

```csharp
// Le prefab est autonome. Pour le piloter :
var mgr = graphyRoot.GetComponent<Tayx.Graphy.GraphyManager>();
mgr.Enable();                 // afficher l'overlay
mgr.Disable();                // le masquer
bool actif = mgr.Active;      // etat courant
float fps  = mgr.CurrentFPS;  // FPS mesure
```

## 8. Recettes

```powershell
python -u _lot22_locations.py Tayx.Graphy
python -u -c "import UnityPy;e=UnityPy.load(r'...\03ea80691548bd9ae4025f0c566acb1b.bundle');
[print(c[0]) for o in e.objects if o.type.name=='AssetBundle' for c in (o.read().m_Container or []) if c[0].endswith('.prefab')]"
# -> Graphy.prefab
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 16 classes / 16 instances | **prouvé** | `_audit_prefab_scripts.json` |
| `Graphy.prefab` dans le bundle `03ea8069…` | **prouvé** | `AssetBundle.m_Container` |
| bundle = scène `PersistentManagers` | **observé** | contenu (`Canvas`, `AudioMixer`, `PersistentManagers.asset`) |
| 0 référence C# | **prouvé** | `_lot22_asm_refs.py Tayx.Graphy` |

**État** : complet.