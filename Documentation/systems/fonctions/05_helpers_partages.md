# 05 — Helpers partagés

**Rôle** : comportement des méthodes utilitaires que plusieurs systèmes
appellent, avec leur VA.

**Niveau** : **prouvé**.

---

## 1. `MapSystem.TryGetMapBaseFund` — `0x183C36E20`

```csharp
public bool TryGetMapBaseFund(FrameUpdatedEventArgs args, uint entityId,
                              uint expansionOrder, out MapBaseFund baseFund);
```

- si `expansionOrder == 0` : lit `_hqFundBuffer` ; sinon
  `_expansionFundBuffer` ;
- en échec : `Debug.LogError("Missing HQ BaseFund in Map for armyId:{0}")` ou
  `"Missing Expansion BaseFund in Map for armyId:{0}, expansionOrder:{1}"` ;
- appelé par `FundSystem` et `SpawnWorkerSystem`.

**Piège** : renvoie `false` sans exception ; l'appelant doit gérer.

---

## 2. `EventHandleManager.TransferEventHandle` — `0x183BB5A00`

```csharp
public void TransferEventHandle(uint fromEntityId, Id toEventOwnerId);
```

Transfère les `IEventHandle` en cours d'un propriétaire à un autre. Utilisé par
`RepresentativeSystem.TransferRepToNextRep` pour que les VFX/audio suivent le
nouveau représentant.

**Piège** : si `toEventOwnerId` n'existe pas, le handle est perdu (pas
d'exception visible).

---

## 3. `MaterialPropertyEffectComponent.SetFloatMaterialShaderParam` — `0x183BB01F0`

```csharp
public void SetFloatMaterialShaderParam(IntKey<MaterialPropertyName> key, float value);
```

Applique une propriété de shader sur les matériaux instanciés. Utilisé par
`UnitFadeSystem` (fondu de brouillard) et par les tweens.

**Piège** : passe par les **instances** de matériau ; modifier
`renderer.sharedMaterial` directement casse le batching.

---

## 4. `JobHandle.ScheduleBatchedJobs` — `0x18501C230`

```csharp
public static void ScheduleBatchedJobs();
```

Appelé **après chaque pas** dans `ProcessUpdate`. Ce n'est pas un simple
« flush » de fin de frame : les jobs d'un pas peuvent dépendre du pas précédent.

---

## 5. `Simulation.PresentAvailableSimFrame` — `0x183E65C70`

```csharp
public void PresentAvailableSimFrame();
```

Présente la dernière frame de simulation disponible. Appelé **avant** les jobs
et les `Update`.

**Piège** : si la simulation n'a pas avancé, la frame présentée est identique ;
les systèmes lisent alors deux fois la même frame.

---

## 6. `AppendAnimations`/`TriggerAnimationsForState` — `0x183C01A00`

```csharp
public void TriggerAnimationsForState(EntityState state);
```

Déclenche les animations correspondant à un état d'entité. Utilisé par
`ActivationSystem.SetInitialAnimation`.

---

## 7. `UnitManager.Reset` — `0x183C05BC0`

```csharp
public void Reset();
```

Appelé **après** les 31 `Reset` par `RGameInstance.ResetSystems`. Remet l'état
interne des unités (sélection, caches) à zéro.

**Piège** : si un système garde une référence à une `Unit`, elle est invalide
après ce reset.

---

## 8. `UnitManager.PrewarmUnitPool` — `0x183C06270`

```csharp
public void PrewarmUnitPool(SimPlayer player);
```

Préchauffe le pool d'unités pour un joueur (appelé par
`RGameInstance.LoadPlayerAssets`).

---

## 9. `VariableRegister.get_Instance` — `0x183B0A670`

```csharp
public static VariableRegister Instance { get; }
```

Point d'accès aux variables de réglage (`CapFrameRateInMenus`, `VSyncCount`,
`DebugRenderFlags`). Utilisé par `FrameRateLimiterSystem`,
`DynamicResolutionSystem`, `DirectionalSectorSystem` (debug).

---

## 10. `RenderPipelineManager.beginContextRendering` — `0x1850C7EA0`

```csharp
public static event Action<ScriptableRenderContext, List<Camera>> beginContextRendering;
```

Hook SRP utilisé par `LightLimiterSystem` pour budgéter les lumières à chaque
début de contexte.

---

## 11. `DynamicResolutionHandler.SetDynamicResScaler` — `0x184952810`

```csharp
public static void SetDynamicResScaler(PerformDynamicRes scaler,
                                       DynamicResScalePolicyType type);
```

Branche le PID de `DynamicResolutionSystem` sur HDRP.

---

## 12. Vérifications

```powershell
python -u il2cpp_disasm.py 0x183C36E20 0x183BB5A00 0x183BB01F0 0x18501C230
python -u il2cpp_disasm.py 0x183E65C70 0x183C01A00 0x183C05BC0 0x183C06270
```

---

## 13. Voir aussi

- [`../03_dependances_et_services.md`](../03_dependances_et_services.md)
- [`../services/03_mapsystem.md`](../services/03_mapsystem.md)