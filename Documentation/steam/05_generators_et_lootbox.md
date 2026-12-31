# 05 — Générateurs (loot boxes)

**Rôle** : documenter l'ouverture de loot boxes : contexte, pondérations,
appels Steam, résultats et signaux.

Preuves : `0x183E8A060` (`RunSteamGenerator`), `0x183E8A790`
(`FinalizeGeneratorContext`), `GeneratorDefinition`, `RuntimeGeneratorItem`,
`SteamGeneratorContext`.

---

## 1. Données

### 1.1 `GeneratorDefinition`

```csharp
public class GeneratorDefinition
{
    private GeneratorItemDescriptor[] _items;   // +0x10
    public GeneratorItemDescriptor[] Items { get; }

    public double GetDropChance(IntKey<Entitlement> entitlementKey);
    public string ToJson();
}
```

`GeneratorItemDescriptor` :

```csharp
public class GeneratorItemDescriptor
{
    private IntKey<Entitlement> _itemId;   // +0x10
    private uint _weight;                  // +0x14
    public IntKey<Entitlement> EntitlementKey { get; }
    public uint Weight { get; }
}
```

### 1.2 `RuntimeGeneratorItem`

```csharp
public class RuntimeGeneratorItem
{
    public IntKey<Entitlement> Entitlement;   // +0x10
    public double Weight;                     // +0x18
    public double DropChance;                 // +0x20
    public double DropChanceEditor;           // +0x28
}
```

### 1.3 `SteamGeneratorContext`

```csharp
public class SteamGeneratorContext : ICloneable
{
    public Dictionary<InventoryItem, int> Results;                       // +0x10
    public Dictionary<IntKey<Entitlement>, int> ContinuationResults;     // +0x18
    public InventoryDefId GeneratorDefId;                                // +0x20
    public int RequestedNumberToGenerate;                                // +0x24
    public int GenerationsThisBatch;                                     // +0x28
    public int GenerationsWithContinuation;                              // +0x2C
    public bool WasSuccessful;                                           // +0x30
    public Mutex Mutex;                                                  // +0x38
}
```

### 1.4 Constantes

```csharp
public const string ItemTypeGenerator = "generator";
public const int GeneratorPerRequestMax = 10000;
public const int GeneratorPerSteamCallMax = 200;
public const int AutoConsumeIfGeneratorCountAboveThis = 10;
```

---

## 2. `RunSteamGenerator` — VA `0x183E8A060`

**Algorithme prouvé** :

```text
clone = context.Clone()
clear results
si !TryLockRequest() : return
def = InventoryDef.FindDefinition(context.GeneratorDefId)
si def n'existe pas : déverrouiller + return
IncrementPendingCallsInParallel()
task = def.GenerateItemAsync(context.RequestedNumberToGenerate)
→ PostGeneratorTaskAsync(task, clone)
→ FinalizeGeneratorContext(clone)
```

```csharp
public static void RunSteamGenerator(SteamGeneratorContext context)
{
    var clone = (SteamGeneratorContext)context.Clone();
    clone.Results.Clear();

    if (!TryLockRequest()) return;

    var def = InventoryDef.FindDefinition(context.GeneratorDefId);
    if (def.Id == 0) { UnlockRequest(); return; }

    IncrementPendingCallsInParallel();
    def.GenerateItemAsync(context.RequestedNumberToGenerate)
       .ContinueWith(t => PostGeneratorTaskAsync(t, clone));
}
```

### 2.1 Découpage des lots

`GeneratorPerSteamCallMax = 200` : un tirage de plus de 200 items est découpé en
appels Steam successifs (`GenerationsThisBatch`).

`GeneratorPerRequestMax = 10000` : borne d'une requête joueur.

---

## 3. `FinalizeGeneratorContext` — VA `0x183E8A790`

**Rôle** : agréger `Results`, calculer `ContinuationResults` (items qui sont
eux-mêmes des générateurs : un tirage peut rendre un autre coffre), déverrouiller
et publier.

```csharp
private static void FinalizeGeneratorContext(SteamGeneratorContext ctx)
{
    foreach (var kv in ctx.Results)
    {
        var item = kv.Key;
        var def = item.Definition;
        if (def.Type == ItemTypeGenerator)
            ctx.ContinuationResults[EntitlementFor(def)] = kv.Value;
    }

    UnlockRequest();
    QueuedSignalRouter.Publish(new SteamInventoryUpdatedSignal());
}
```

---

## 4. `ExchangeGeneratorContext`

```csharp
public class ExchangeGeneratorContext
{
    public Dictionary<InventoryItem, int> Results;    // +0x10
    public IntKey<Entitlement> GeneratorEntitlementKey; // +0x18
    public int GeneratorsOpened;                      // +0x1C
    public void Complete();
}
```

Utilisé pour les échanges (doublons/tirages groupés) : `Complete()` publie les
résultats.

---

## 5. Flux complet

```text
UI (ShopLootBoxVM / UIShopOpenLootBoxVM)
  -> SteamInventory.RunSteamGenerator(context)
       -> InventoryDef.GenerateItemAsync(n)
       -> PostGeneratorTaskAsync -> OnInventoryUpdated
       -> FinalizeGeneratorContext
            -> ContinuationResults (coffres imbriqués)
            -> SteamInventoryUpdatedSignal
  -> UI relit l'inventaire (IsOwned/GetTotalItemCount) et affiche les gains
```

---

## 6. Émulation

Un émulateur doit :

1. fournir `InventoryDef` de type `generator` avec ses `GeneratorDefinition` ;
2. implémenter `GenerateItem(defId, count)` en tirant selon les pondérations :

```python
def generate_item(gen_def_id, count):
    items = load_generator(gen_def_id)  # [(entitlement_id, weight)]
    total = sum(w for _, w in items)
    out = {}
    for _ in range(count):
        r = random() * total
        acc = 0
        for eid, w in items:
            acc += w
            if r < acc:
                out[eid] = out.get(eid, 0) + 1
                break
    return out
```

3. renvoyer un `InventoryResult` et incrémenter les items possédés ;
4. gérer les générateurs imbriqués (un item tiré peut être un générateur).

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| un seul appel Steam pour 10 000 items | découpage à 200 |
| un tirage rend directement un cosmétique | il peut rendre un **autre** coffre |
| `Results` est une liste simple | c'est un `Dictionary<InventoryItem,int>` |
| oublier `ContinuationResults` | coffres imbriqués perdus |
| ignorer `Mutex` | courses entre tirages |
| `DropChance` = `Weight` | `DropChance` est normalisé |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E8A060 0x183E8A790
Select-String -Path names_index.tsv -Pattern 'RunSteamGenerator|FinalizeGeneratorContext'
```

Voir aussi : [06_craft_et_doublons.md](06_craft_et_doublons.md),
[`../warpath/08_acquisition_cosmetiques.md`](../warpath/08_acquisition_cosmetiques.md).