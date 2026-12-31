# 07 — Décalques, sprays et emotes

**Rôle** : documenter les VFX persistants au sol (sprays, décalques), leur
fondu/libération, et les emotes jouées par armée.

Preuves : `GroundDecalController.cs`, `SprayFadeController.cs`,
`SpraySystem.cs`, `SprayGroundCaster.cs`, `SprayMapCommand.cs`,
`SpraySystemSettings.cs`, `EmoteSystem.cs`, `UIEmoteDisplay.cs`,
`EmoteDisplayVM.cs`, `UIPerformEmoteButton.cs`, VA `0x183B1BD70` (`Awake`),
`0x183C4DDC0` (`OnSpray`), `0x183C22D20` (`TriggerEmote`).

---

## 1. Décalques HDRP

### 1.1 `GroundDecalController`

```csharp
public class GroundDecalController : MonoBehaviour
{
    [SerializeField] private DecalProjector _decalProjector; // +0x20
    [SerializeField] private float _lifetime;                // +0x28
    protected override void Awake();   // 0x183B1BD70
}
```

`Awake` anime la propriété de fade du `DecalProjector` de 1 à 0 sur
`_lifetime`, puis laisse le décalque s'éteindre.

### 1.2 `SprayFadeController`

```csharp
public class SprayFadeController : MonoBehaviour, IInitializeHandler
{
    private static readonly int NormalizedLifetime;   // propriété shader
    [SerializeField] private DecalProjector _decalProjector; // +0x20
    [SerializeField] private float _fadeDuration;   // +0x28
    [SerializeField] private float _totalDuration;  // +0x2C
    [SerializeField] private GameObject _spawnVfx;  // +0x30
    private CoroutineHandle _fadeCoroutine;         // +0x38
    private float _spawnInTime;                     // +0x3C
    private float _fadeStartTime;                   // +0x40
    private float _fadeEndTime;                     // +0x44
    private PoolObject<GameObject> _poolObject;     // +0x48
    private Action _releaseAction;                  // +0x58

    public void ScheduleFadeAndRelease(PoolObject<GameObject> poolObj, Action releaseAction);
    public void StartFade();
    public void TriggerSpawnInVisual();
    public void RemoveImmediately();
    private void CompleteRelease();
}
```

Flux : `ScheduleFadeAndRelease` mémorise le `PoolObject` et l'action de
libération ; `StartFade` lance la coroutine qui pousse `NormalizedLifetime`
(propriété shader du matériau de décalque) puis appelle `CompleteRelease`.

---

## 2. `SpraySystem`

```csharp
public class SpraySystem : IGameplaySystem
{
    private ClientGlobalConfigDefinition _clientConfig; // +0x10
    private IGameObjectPool _gameObjectPool;            // +0x18
    private Simulation _simulation;                     // +0x20
    private SpraySystemSettings _settings;              // +0x28
    private SparseDataSet<GameObject> _cosmeticArmySpray; // +0x30
    private Queue<SprayFadeController>[] _existingSprays; // +0x38

    public GameObject GetSprayTemplate(SimPlayer player);
    public bool IsOverlappingExistingSpray(Vector3 position);
    private void OnSpray(SpraySignal spraySignal);
    private void Simulation_GameCreated(object _, GameCreatedEventArgs arg);
}
```

`SpraySystemSettings` :

```csharp
public class SpraySystemSettings
{
    public int MaxConcurrentSprayPerPlayer; // +0x10
    public float SprayRadius;               // +0x14
}
```

### 2.1 `OnSpray` — `0x183C4DDC0`

```text
OnSpray(signal):
    player = simulation.GetPlayer(signal.armyId)
    if player invalid: LogWarning("Invalid army ID encountered in SpraySystem...")
    template = GetSprayTemplate(player)
    obj = _gameObjectPool.Take(template)
    obj.transform.SetPositionAndRotation(signal.position, signal.rotation)
    fade = obj.GetComponent<SprayFadeController>()
    if fade == null:
        LogWarning("Spray without fade controller detected...")
    fade.ScheduleFadeAndRelease(obj, () => _gameObjectPool.Release(obj))
    _existingSprays[armyId].Enqueue(fade)
    si la file dépasse MaxConcurrentSprayPerPlayer:
        plus ancien -> RemoveImmediately()
```

### 2.2 `SprayGroundCaster`

```csharp
public class SprayGroundCaster : PlayerGroundCaster
{
    public SprayGroundCaster(AbilityGroup abilityGroup, CursorManager cursor,
                             Simulation simulation, UnitManager unitManager,
                             SignalRouter signalRouter, SpraySystem spraySystem,
                             SpraySystemSettings settings, IGameObjectPool pool);
    public override void Activate(bool queueCast, UnitSelectionSet selection, bool contextual, Perspective mapPerspective);
    public override CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 position, bool previewOnly);
}
```

Affiche un **aperçu** du spray (décalque semi-transparent) avant validation,
puis `SprayMapCommand` envoie l'ordre (`location`, `mapPerspective`).

### 2.3 Assets

- `Assets/RGame/Content/VFX/Sprays/` (4 entrées) ;
- textures/shaders de décalque HDRP.

---

## 3. Emotes

```csharp
public class EmoteSystem : IGameplaySystem
{
    private ClientGlobalConfigDefinition _clientConfig; // +0x10
    private Simulation _simulation;                     // +0x18
    private GameServerIntegration _gameServer;          // +0x20
    private UIEmoteDisplay _emoteDisplay;               // +0x28
    private ArmyEmoteState[] _armyEmoteStates;          // +0x30

    public CosmeticItem GetArmyEmote(uint armyId, uint emoteIndex);
    private void TriggerEmote(EmoteSignal trigger);
    private void RegisterEmote(RegisterEmoteSignal reg);
    private void UnregisterEmote(UnregisterEmoteSignal unreg);
    private void OnFrameUpdated(object sender, FrameUpdatedEventArgs e);
}
```

`ArmyEmoteState` : `Emotes`, `LastEmoteAsset`, `LastEmoteStartFrame`,
`LastEmoteEndFrame`, `TryGetEmote`, `UpdateLastEmotePerformed`.

### 3.1 `TriggerEmote` — `0x183C22D20`

```text
TriggerEmote(signal):
    state = _armyEmoteStates[signal.armyId]
    if state.TryGetEmote(signal.index, out emote)
       and emote.TryGetEmoteAssetReference(out asset):
        _emoteDisplay.Show(simPlayer, emote)
        state.UpdateLastEmotePerformed(asset, frame, GetUnscaledSimTickRate())
```

### 3.2 UI

```csharp
public class UIEmoteDisplay : UIObject, IInjectGameDependencies
{
    private EmoteDisplayVM[] _selfAllianceEmotes;  // +0x38
    private EmoteDisplayVM[] _enemyAllianceEmotes; // +0x40
    public void Show(SimPlayer player, CosmeticItem emoteCosmetic);
    public void Hide(uint armyId, bool instant);
}
```

`EmoteDisplayVM` :

```csharp
public class EmoteDisplayVM : ViewModel<EmoteDisplayModel>
{
    private VisualEffect _vfxPlayer;                      // +0x80
    private GraphicMaterialOverride _materialOverride;    // +0x88
    private Material _material;                           // +0x90
    private AnimationClip _animation;                     // +0x98
    private VisualEffectAsset _vfx;                       // +0xA0
    private LocalizedString _dialog;                      // +0xA8
    public void Show();
    public void Hide(bool instant);
    private void UpdateVfx(AssetReferenceT<VisualEffectAsset> vfxReference);
}
```

`UIPerformEmoteButton` déclenche l'emote (`PerformEmote`, `EmoteIndex`).

---

## 4. Flux résumé

```text
Spray
  SprayGroundCaster.ProcessMapInput -> SprayMapCommand
    -> Sim -> SpraySignal
    -> SpraySystem.OnSpray -> GetSprayTemplate
       -> pool.Take -> SprayFadeController.ScheduleFadeAndRelease
       -> NormalizedLifetime -> fade -> Release

Emote
  UIPerformEmoteButton.PerformEmote -> EmoteSignal
    -> EmoteSystem.TriggerEmote -> UIEmoteDisplay.Show
       -> EmoteDisplayVM.Show -> UpdateVfx(VisualEffectAsset) -> _vfxPlayer.Play()
```

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| spray = simple prefab | prefab + `SprayFadeController` + décalque |
| spray permanent | `ScheduleFadeAndRelease` libère automatiquement |
| emote = animation seule | `EmoteDisplayVM` joue aussi un `VisualEffect` |
| `UIEmoteDisplay` global | un VM par armée (allié/ennemi) |
| `GroundDecalController` et `SprayFadeController` identiques | l'un est générique, l'autre gère pool + VFX |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C4DDC0 0x183C4D8F0 0x183C22D20
python -u il2cpp_disasm.py 0x183B1BD70
```

Voir aussi : [fonctions/05_spray_emote_decal.md](fonctions/05_spray_emote_decal.md),
[`../cosmetiques/08_emotes_et_sprays.md`](../cosmetiques/08_emotes_et_sprays.md).