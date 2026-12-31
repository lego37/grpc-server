# 03 — Générateurs (loot boxes)

**Rôle** : comportement de `RunSteamGenerator` et `FinalizeGeneratorContext`.

| Méthode | VA |
|---|---|
| `RunSteamGenerator` | `0x183E8A060` |
| `FinalizeGeneratorContext` | `0x183E8A790` |

---

## 1. Structures

```csharp
public class SteamGeneratorContext : ICloneable
{
    public Dictionary<InventoryItem, int> Results;                   // +0x10
    public Dictionary<IntKey<Entitlement>, int> ContinuationResults; // +0x18
    public InventoryDefId GeneratorDefId;                            // +0x20
    public int RequestedNumberToGenerate;                            // +0x24
    public int GenerationsThisBatch;                                 // +0x28
    public int GenerationsWithContinuation;                          // +0x2C
    public bool WasSuccessful;                                       // +0x30
    public Mutex Mutex;                                              // +0x38
}
```

---

## 2. `RunSteamGenerator` — `0x183E8A060`

```text
RunSteamGenerator(SteamGeneratorContext context):
    clone = context.Clone()
    clone.Results.Clear()
    if !TryLockRequest(): return
    def = InventoryDef.FindDefinition(context.GeneratorDefId)
    if def.Id == 0: UnlockRequest(); return
    IncrementPendingCallsInParallel()
    def.GenerateItemAsync(context.RequestedNumberToGenerate)
        .ContinueWith(t => PostGeneratorTaskAsync(t, clone))
```

### Constantes

| Constante | Valeur |
|---|---:|
| `GeneratorPerRequestMax` | `10000` |
| `GeneratorPerSteamCallMax` | `200` |
| `AutoConsumeIfGeneratorCountAboveThis` | `10` |

### Découpage

Un tirage > 200 items est découpé en appels successifs
(`GenerationsThisBatch`).

### Piège

`TryLockRequest` échoue si une autre opération est en cours : ne pas réessayer
en boucle serrée.

---

## 3. `FinalizeGeneratorContext` — `0x183E8A790`

```text
FinalizeGeneratorContext(ctx):
    foreach kv in ctx.Results:
        def = kv.Key.Definition
        if def.Type == "generator":
            ctx.ContinuationResults[EntitlementFor(def)] = kv.Value
    UnlockRequest()
    QueuedSignalRouter.Publish(new SteamInventoryUpdatedSignal())
```

### Conséquence

Un tirage peut rendre un **autre coffre**. Ces coffres vont dans
`ContinuationResults` et doivent être ouverts à leur tour (ou affichés comme
« coffre obtenu »).

---

## 4. Flux

```text
UI (ShopLootBoxVM / UIShopOpenLootBoxVM)
  -> SteamInventory.RunSteamGenerator(ctx)
       -> InventoryDef.GenerateItemAsync(n)
       -> PostGeneratorTaskAsync
       -> OnSteamInventoryUpdated
       -> FinalizeGeneratorContext
            -> ContinuationResults
            -> SteamInventoryUpdatedSignal
```

---

## 5. Émulation

```python
def run_generator(ctx):
    results = {}
    for _ in range(ctx.requested):
        eid = weighted_pick(load_generator(ctx.def_id))
        results[eid] = results.get(eid, 0) + 1
    for eid, n in results.items():
        inventory.add(eid, n)
    return results
```

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| 10 000 items en un appel | découpage à 200 |
| tirage = cosmétique direct | peut rendre un coffre |
| `Results` = liste | dictionnaire |
| oublier `ContinuationResults` | coffres perdus |
| ignorer `Mutex` | courses |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E8A060 0x183E8A790
```

Voir aussi : [../05_generators_et_lootbox.md](../05_generators_et_lootbox.md).