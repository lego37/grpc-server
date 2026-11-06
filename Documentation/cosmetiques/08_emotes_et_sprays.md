# 08 — Emotes et sprays en jeu

**Rôle** : documenter l'utilisation des cosmétiques **pendant une partie** :
emotes (bulles + animation + VFX) et sprays (décalques au sol), y compris l'UI
de sélection et les commandes réseau.

Preuves : `0x183C220E0`, `0x183C227B0`, `0x183C22D20`, `0x183C4D230`,
`0x183C4DDC0`, `0x183C4D8F0`, `0x18337A9790`, `0x183CCBCC0`.

---

## 1. Données

| Élément | Rôle |
|---|---|
| `CosmeticEmoteAssetReference` | `Emotion`, `Text`, `LifeTime`, `IsTypeWriter`, `TextEffects`, `Animation`, `Vfx` |
| `CosmeticItemAssetReference` (spray) | prefab de spray |
| `CosmeticItemMaterialAssetReference` (spray) | matériau du décalque |
| `CosmeticItemAssetReferenceSprite` (spray) | icône |
| `SpraySystemSettings` | `MaxConcurrentSprayPerPlayer` (3), `SprayRadius` (3) |
| `ClientGlobalConfigDefinition.SprayAbilityGroup` | groupe d'ability du spray |

---

## 2. `EmoteSystem`

```csharp
public class EmoteSystem : IGameplaySystem
{
    private ClientGlobalConfigDefinition _clientConfig;  // +0x10
    private Simulation _simulation;                      // +0x18
    private GameServerIntegration _gameServer;           // +0x20
    private UIEmoteDisplay _emoteDisplay;                // +0x28
    private ArmyEmoteState[] _armyEmoteStates;           // +0x30
}
```

### 2.1 `ArmyEmoteState`

```csharp
public class ArmyEmoteState
{
    public List<CosmeticItem> Emotes;
    public CosmeticEmoteAssetReference LastEmoteAsset;
    public int LastEmoteStartFrame;
    public int LastEmoteEndFrame;

    public bool TryGetEmote(uint index, out CosmeticItem emote);
    public void UpdateLastEmotePerformed(CosmeticEmoteAssetReference asset, int frame, int gameFps);
    public void ClearLastEmotePerformed();
}
```

### 2.2 `GetArmyEmote(uint armyId, uint index)` — VA `0x183C227B0`

```csharp
public CosmeticItem GetArmyEmote(uint armyId, uint emoteIndex)
    => _armyEmoteStates[armyId].TryGetEmote(emoteIndex, out var e) ? e : null;
```

### 2.3 `TriggerEmote(EmoteSignal)` — VA `0x183C22D20`

**Contrat** :

```text
state = _armyEmoteStates[signal.ArmyId]
emote = state.TryGetEmote(signal.Index)
si emote == null : return
asset = emote.Definition.TryGetEmoteAssetReference()
_emoteDisplay.Show(player, emote)
state.UpdateLastEmotePerformed(asset, frame, fps)
_gameServer.Send(new EmoteCommand(signal.Index))
```

```csharp
private void TriggerEmote(EmoteSignal signal)
{
    var state = _armyEmoteStates[signal.ArmyId];
    if (!state.TryGetEmote(signal.Index, out var emote)) return;

    emote.Definition.TryGetEmoteAssetReference(out var asset);
    var player = _simulation.GetPlayer(signal.ArmyId);
    _emoteDisplay.Show(player, emote);

    state.UpdateLastEmotePerformed(asset, _simulation.CurrentFrame, _simulation.Fps);
    _gameServer.Send(new EmoteCommand(signal.Index));
}
```

### 2.4 `RegisterEmote` / `UnregisterEmote`

`RegisterEmote(RegisterEmoteSignal)` ajoute une emote à l'état d'armée ;
`UnregisterEmote(UnregisterEmoteSignal)` la retire. `OnFrameUpdated`
(`0x183C22AB0`) masque l'emote quand `LastEmoteEndFrame` est atteint.

### 2.5 `OnGameCreated` / `OnPlayerJoined`

`OnGameCreated` initialise `_armyEmoteStates` (4 slots d'emote par armée) à
partir des cosmétiques équipés ; `OnPlayerJoined(SimPlayer)` enregistre les
emotes du joueur.

---

## 3. `SpraySystem`

```csharp
public class SpraySystem : IGameplaySystem
{
    private ClientGlobalConfigDefinition _clientConfig;   // +0x10
    private IGameObjectPool _gameObjectPool;              // +0x18
    private Simulation _simulation;                       // +0x20
    private SpraySystemSettings _settings;                // +0x28
    private SparseDataSet<GameObject> _cosmeticArmySpray; // +0x30
    private Queue<SprayFadeController>[] _existingSprays; // +0x38
}
```

### 3.1 `GetSprayTemplate(SimPlayer)` — VA `0x183C4D8F0`

Retourne le prefab de spray du joueur (métadonnée `CosmeticItemAssetReference`
du cosmétique `Spray`).

### 3.2 `OnSpray(SpraySignal)` — VA `0x183C4DDC0`

**Contrat** :

```text
si IsOverlappingExistingSpray(position) : return
template = GetSprayTemplate(player)
instance = _gameObjectPool.Take(template)
instance.transform.position = position
fade = instance.GetComponent<SprayFadeController>()
fade.ScheduleFadeAndRelease(poolObject, release)
_gameServer.Send(new SprayMapCommand(position, perspective))
```

### 3.3 `IsOverlappingExistingSpray(Vector3)` — VA `0x183C4E780`

Vérifie la distance contre `_settings.SprayRadius` et la limite
`MaxConcurrentSprayPerPlayer` par armée (`Queue<SprayFadeController>[]`).

---

## 4. Composants de spray

| Composant | Rôle |
|---|---|
| `SprayGroundCaster` | prévisualisation et placement au sol (`DecalProjector`) |
| `SprayFadeController` | spawn-in, fondu, release dans le pool |
| `GroundDecalController` | décalque au sol |

### 4.1 `SprayGroundCaster`

```csharp
public class SprayGroundCaster : PlayerGroundCaster
{
    private SignalRouter _signalRouter;               // +0x58
    private SpraySystem _spraySystem;                 // +0x60
    private SpraySystemSettings _settings;            // +0x68
    private PoolObject<GameObject> _sprayPreviewTracker; // +0x70
    private GameObject _sprayPreview;                 // +0x80
    private DecalProjector _sprayPreviewDecal;        // +0x88
    private Material _sprayPreviewMaterial;           // +0x90
}
```

`ProcessMapInput` (`0x1837A8CE0`) met à jour l'aperçu décalque ;
`Activate` / `Deactivate` arment/désarment le caster.

### 4.2 `SprayFadeController`

```csharp
public class SprayFadeController : MonoBehaviour, IInitializeHandler
{
    private DecalProjector _decalProjector;  // +0x20
    private float _fadeDuration;             // +0x28
    private float _totalDuration;            // +0x2C
    private GameObject _spawnVfx;            // +0x30
    private float _spawnInTime;              // +0x3C
    private float _fadeStartTime;            // +0x40
    private float _fadeEndTime;              // +0x44
    private PoolObject<GameObject> _poolObject; // +0x48
    private Action _releaseAction;           // +0x58

    public void ScheduleFadeAndRelease(PoolObject<GameObject> poolObj, Action releaseAction);
    public void StartFade();
    public void TriggerSpawnInVisual();
    public void RemoveImmediately();
}
```

`CalculateNormalizedLifetime()` (`0x183CCC230`) expose une propriété de shader
`NormalizedLifetime` pour le fondu du décalque.

---

## 5. UI

### 5.1 `UICosmeticAbilities`

```csharp
public class UICosmeticAbilities : UIObject, IInjectGameDependencies, ICreateHandler
{
    [SerializeField] private UIContainer _showCosmeticsButton;       // +0x38
    [SerializeField] private UIContainer _cosmeticsSelector;         // +0x40
    [SerializeField] private UIPerformEmoteButton[] _performEmoteButtons; // +0x48
    private CadenceManager _cadenceManager;   // +0x50
    private GameServerIntegration _gameServer; // +0x58
    private Simulation _simulation;           // +0x60
    private SignalRouter _signalRouter;       // +0x68
    private EmoteSystem _emoteSystem;         // +0x70
}
```

`TryToggleEmoteSpraySelector()` ouvre/ferme le sélecteur ; `StartPerformSpray()`
arme le caster ; `UpdateEmoteCosmetics()` remplit les 4 boutons à partir de
`EmoteSystem` ; `UpdateEmoteButtonInteractability()` applique le cooldown.

### 5.2 `UIPerformEmoteButton`

```csharp
public class UIPerformEmoteButton : BindUISelectableToInputAction, IInjectGameDependencies
{
    [SerializeField] private LocalizeStringEvent _localizeName; // +0x60
    public uint EmoteIndex { get; }
    public void PerformEmote();       // publie EmoteSignal(EmoteIndex)
    public void UpdateCosmetic(CosmeticItem cosmeticItem);
    public void UpdateInteractability(bool isInteractable);
}
```

### 5.3 `UIEmoteDisplay`

```csharp
public class UIEmoteDisplay : UIObject, IInjectGameDependencies
{
    [SerializeField] private EmoteDisplayVM[] _selfAllianceEmotes;   // +0x38
    [SerializeField] private EmoteDisplayVM[] _enemyAllianceEmotes;  // +0x40
    public void Show(SimPlayer player, CosmeticItem emoteCosmetic);
    public void Hide(uint armyId, bool instant);
}
```

`EmoteDisplayVM` affiche le texte (typewriter), l'animation et le VFX de
l'emote (voir [06](06_apercu_et_rendu.md) §8).

---

## 6. Commandes réseau

| Commande | Fichier | Contenu |
|---|---|---|
| `EmoteCommand` | `GamePb.EmoteCommand` | `uint Index` |
| `SprayMapCommand` | `GamePb.SprayCommand` | `Vector3 Location`, `Perspective` |

```csharp
public class EmoteCommand : ICommand
{
    public uint Index { get; }
    public override InputAction ToProto();
}

public class SprayMapCommand : ICommand
{
    public Vector3 Location { get; }
    public override InputAction ToProto();
}
```

Le serveur de jeu rejoue l'input ; les autres clients affichent l'emote/spray
via le même `EmoteSignal`/`SpraySignal`.

---

## 7. Flux complet

```text
UICosmeticAbilities
  ├─ bouton emote (4) -> UIPerformEmoteButton.PerformEmote()
  │     -> EmoteSignal(index)
  │     -> EmoteSystem.TriggerEmote
  │          -> UIEmoteDisplay.Show(player, emote)
  │          -> EmoteCommand -> GameServer
  └─ bouton spray -> StartPerformSpray()
        -> SprayGroundCaster (aperçu décalque)
        -> SpraySignal(location)
        -> SpraySystem.OnSpray
             -> SprayFadeController
             -> SprayMapCommand -> GameServer
```

---

## 8. Recette : déclencher une emote

```csharp
public void PerformEmote(uint index)
{
    var system = Services.Get<EmoteSystem>();
    var player = Services.Get<Simulation>().LocalPlayer;

    system.TriggerEmote(new EmoteSignal(player.ArmyId, index));
}
```

### 8.1 Poser un spray

```csharp
public void Spray(Vector3 worldPosition)
{
    var system = Services.Get<SpraySystem>();
    system.OnSprayPublic(new SpraySignal(worldPosition));
}
```

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| emotes stockées dans l'item | elles sont dans `CosmeticEmoteAssetReference` |
| `EmoteSystem` crée le VFX | c'est `EmoteDisplayVM` / `UIEmoteDisplay` |
| spray sans `SprayFadeController` | reste indéfiniment |
| dépasser `MaxConcurrentSprayPerPlayer` | `IsOverlappingExistingSpray` refuse |
| oublier `EmoteCommand` | les autres joueurs ne voient pas l'emote |
| utiliser `EmoteSignal` hors partie | pas de `Simulation` |
| confondre `GameAnnouncer` et `Emote` | labels 6 vs 5 |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C227B0 0x183C22D20 0x183C4DDC0 0x183C4E780
python -u il2cpp_disasm.py 0x183CCC230 0x183CCC330 0x183CCBCA0
```

Voir aussi : [06](06_apercu_et_rendu.md), [09](09_collection_et_entrees.md),
`fonctions/06_emotes_sprays.md`.