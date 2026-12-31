# 12 — Points d'entrée et extensions

**Rôle** : dire **où intervenir** pour ajouter, modifier ou étendre un VFX.

---

## 1. Points d'entrée par objectif

| Objectif | Point d'entrée | Type |
|---|---|---|
| ajouter un VFX à un événement | `VisualEffectEventConfig._visualEffects` | asset |
| ajouter un VFX instancié | `InstancedVFXEventConfig.Data` | asset |
| ajouter un tracer | `TracerEffectEventConfig` | asset |
| ajouter une interaction de matériau | `MaterialPropertyEffectEventConfig` / `MaterialSwapEventConfig` | asset |
| ajouter un décalque | `SpawnPrefabEventConfig` + `GroundDecalController` | asset + prefab |
| ajouter un spray | `SpraySystem` (cosmétique spray) | code + asset |
| ajouter une emote | `EmoteSystem` + `CosmeticEmoteAssetReference` | code + asset |
| changer le déclencheur | `EventRunner.Trigger*` | code |
| changer la durée d'un VFX | `ActiveVisualEffect.IsFinished` | code |
| changer la couleur d'armée | `VisualEffectManager.AssignArmyColors` | code |
| ajouter un signal VFX | `RootedVFXSignal` / `InstancedVFXSystem` | code |
| ajouter un binder GPU | `VFXAttachBinder` / `VFXEndpointAttachBinder` | code + VFX |
| ajouter une propriété d'événement | `IVisualEffectEventProperty` | code |
| changer la scène d'un VFX de décor | scène de map | scène |

---

## 2. Extension d'un événement existant

```csharp
// 1. ajouter le prefab dans l'EventConfigAsset (éditeur ou YAML)
var cfg = ScriptableObject.CreateInstance<VisualEffectEventConfig>();
cfg.AttachTo = transformLabelKey;                 // 0 = global
cfg._visualEffects = new[] { vfxPrefab };
cfg.Properties = new IVisualEffectEventProperty[] { };

// 2. l'ajouter à un UnitStateEvent
var stateEvent = new UnitStateEvent {
    EventRequirement = requirementKey,
    CustomRequirement = null,
    EventData = cfg,
    OnceInALifeTime = false,
};
```

## 3. Extension d'un événement avec impact

`VisualEffectHitEventProperty` calcule le point d'impact :

```csharp
public struct VisualEffectHitEventProperty : IVisualEffectEventProperty
{
    public bool IsHitByEventGrounded;
    public bool AttachOnHit;
    public bool UseMeleeColliders;
    // ...
    public void PreSpawnApply(EventContext ctx);
    public void PostSpawnApply(EventContext ctx, VisualEffect ve);
}
```

Pour un nouvel effet d'impact : implémenter `IVisualEffectEventProperty` et
l'ajouter à `Properties`.

## 4. Extension du manager

```csharp
// hook Harmony sur VisualEffectManager
[HarmonyPatch(typeof(VisualEffectManager), nameof(VisualEffectManager.PlayGlobalVisualEffect))]
static class Patch
{
    static void Postfix(int __result) { /* tracer le handle */ }
}
```

Pour un nouveau mode de rendu (ex. VFX screen-space), ajouter un système
`IGameplaySystem` et l'enregistrer dans `RGameInstance.InitSystems`.

---

## 5. Points de coupure (à ne pas casser)

| Point | Risque |
|---|---|
| `VisualEffectPool.Take` sans `Release` | fuite de pool |
| `InstancedVFXSystem._bufferSize` trop petit | index hors borne |
| `SetInvalid` oublié | slots fantômes |
| `TracerEffectEventConfig.CreateEventHandle` | lève une exception (looping) |
| `EventCollection` non enregistrée | aucun VFX |
| `AssignArmyColors` oublié | couleurs d'équipe fausses |
| `EventContext.EventOwnerId` invalide | VFX non rattaché |

---

## 6. Ordre recommandé pour une extension

```text
1. ajouter/valider le prefab VFX (Addressables)
2. l'insérer dans le bon EventConfigAsset
3. l'accrocher à un UnitStateEvent avec la bonne requirement
4. vérifier la scène (map vs menu)
5. tester le déclencheur (state/hit/label/timeline)
6. profiler (InstancedVFXSystem si N élevé)
```

---

## 7. Voir aussi

- [03_evenements_et_eventowner.md](03_evenements_et_eventowner.md)
- [04_visual_effect_manager_et_pool.md](04_visual_effect_manager_et_pool.md)
- [05_instanced_vfx_et_binders.md](05_instanced_vfx_et_binders.md)
- [13_recettes.md](13_recettes.md)