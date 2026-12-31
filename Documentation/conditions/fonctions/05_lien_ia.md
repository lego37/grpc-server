# fonctions/05 — Lien IA natif

**Rôle** : prouver comment les labels de simulation sont poussés au moteur IA.
**État** : **complet**.

---

## 1. `AIManager.UpdateLabelBufferFromSim(LabelRegistryType)` — `0x183B972B0`

```text
1. Simulation.TryUpdateSimLabelsBuffer(LabelRegistryType)   0x183E626D0
   -> Nullable<Unity.Collections.NativeArray<byte>>
2. si HasValue :
     AIProgram.<delegate>(ptr, size)                        (TypeInfo:AIProgram 0x186AD1798)
3. dispose du NativeArray (Allocator)
```

Message d'erreur : `"The NativeArray can not be Disposed because it was not
allocated with a valid allocator."` (`0x186AD95D8`).

## 2. Signature

```csharp
public void UpdateLabelBufferFromSim(LabelRegistryType type);
```

`LabelRegistryType` sélectionne le registre de labels (voir
`reseau_et_steam/rgame_generated/annexes/GamePb.md`).

## 3. Réimplémentation

```csharp
public void UpdateLabelBufferFromSim(LabelRegistryType type)
{
    var maybe = _playerSimulation.TryUpdateSimLabelsBuffer(type);  // 0x183E626D0
    if (!maybe.HasValue) return;
    var native = maybe.Value;                                       // NativeArray<byte>
    try
    {
        AIProgram.AIUpdateLabel(_aiWorld, (uint)type,
            (IntPtr)native.GetUnsafePtr(), (uint)native.Length);
    }
    finally { native.Dispose(); }
}
```

> `AIProgram.AIUpdateLabel` correspond au delegate natif appelé via
> l'indirection `[r10 + 0x18]` dans `0x183B972B0` ; le contrat exact est décrit
> dans [`../../ai_managed/11_lien_natif.md`](../../ai_managed/11_lien_natif.md)
> §4.

## 4. Place dans la chaîne

```text
Simulation (labels)
  -> AIManager.UpdateLabelBufferFromSim(type)   0x183B972B0
  -> Simulation.TryUpdateSimLabelsBuffer        0x183E626D0
  -> AIProgram.AIUpdateLabel                     (natif)
  -> moteur flou natif
```

En parallèle, côté présentation :
`PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) met à jour les labels
présentation pour les conditions UI.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `UpdateLabelBufferFromSim` | prouvé | `0x183B972B0` |
| `TryUpdateSimLabelsBuffer` | prouvé | `0x183E626D0` |
| `TypeInfo:AIProgram` | prouvé | `0x186AD1798` |
| message NativeArray | prouvé | `0x186AD95D8` |

**État** : complet.

---

## 6. Voir aussi

- [`../../ai_managed/11_lien_natif.md`](../../ai_managed/11_lien_natif.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)
