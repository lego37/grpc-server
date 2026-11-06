# 08 — Assets, entitlements et extensions

**Rôle** : comportement du chargement d'assets cosmétiques, du test de propriété
et des extensions de recherche.

---

## 1. `CosmeticItemVM.LoadAssetToBindable` / `UpdateAssetBindable`

**Signatures génériques** :

```csharp
private void LoadAssetToBindable<T>(AssetReferenceT<T> assetReference)
    where T : UnityEngine.Object;

private void UpdateAssetBindable<T>(T newValue)
    where T : UnityEngine.Object;
```

**Contrat** :

```text
LoadAssetToBindable(ref) :
    si ref == null : retour
    ref.LoadAssetAsync().Completed += h =>
        si succès : UpdateAssetBindable(h.Result)

UpdateAssetBindable(value) :
    si value est Sprite         : Sprite = value
    sinon si value est Material : Material = value
    sinon si value est AnimationClip : Animation = value
    sinon : Debug.LogError("Unhandled cosmetic bindable update for type {0}")
```

```csharp
private void LoadAssetToBindable<T>(AssetReferenceT<T> reference) where T : Object
{
    if (reference == null) return;
    reference.LoadAssetAsync().Completed += h =>
    {
        if (h.Status == AsyncOperationStatus.Succeeded)
            UpdateAssetBindable(h.Result);
    };
}

private void UpdateAssetBindable<T>(T value) where T : Object
{
    switch (value)
    {
        case Sprite s: Sprite = s; break;
        case Material m: ResetMaterialOverrides(); Material = m; break;
        case AnimationClip a: Animation = a; break;
        default:
            Debug.LogError($"Unhandled cosmetic bindable update for type {typeof(T)}");
            break;
    }
}
```

> Le message `Unhandled cosmetic bindable update for type {0}` est un littéral
> réel du build (`0x1813C8DD6`).

---

## 2. `SteamInventory.IsOwned` — VA `0x183E86920`

**Contrat** :

```csharp
bool owned = SteamInventory.IsOwned(entitlementKey);
```

Utilisé par :
- `SelectCosmeticVM.OnEquipSelectedItem` / `OnSelectAndConfirm` ;
- `SelectCosmeticVM.PassesOwnershipFilter` ;
- `Cosmetics.TryResetInvalidCosmeticsToDefault`.

```csharp
private bool PassesOwnershipFilter(IntKey<Entitlement> key) => _filter switch
{
    FilterCosmetics.Owned => SteamInventory.IsOwned(key),
    FilterCosmetics.Unowned => !SteamInventory.IsOwned(key),
    _ => true
};
```

**Piège** : sans Steam (mode debug), `IsOwned` peut retourner faux pour tout ;
prévoir un override.

---

## 3. `CosmeticAssetExtensions.FindCosmeticItems`

**Surcharges** :

```csharp
public static IEnumerable<CosmeticItem> FindCosmeticItems(
    CosmeticSlotLabelFilter labelFilter, SimPlayer player);          // 0x183DA41D0

public static IEnumerable<CosmeticItem> FindCosmeticItems(
    CosmeticSlotLabelFilter labelFilter, IntKey<CosmeticItem>[] cosmetics); // 0x183DA4250
```

**Contrat** : pour chaque clé, résoudre le `CosmeticItem` et tester
`labelFilter.Passes(item.Definition.Label)`.

```csharp
public static IEnumerable<CosmeticItem> FindCosmeticItems(
    CosmeticSlotLabelFilter filter, IntKey<CosmeticItem>[] keys)
{
    foreach (var key in keys)
    {
        var item = StaticTables.GetElement<CosmeticItem>(key);
        if (item != null && filter.Passes(item.Definition.Label))
            yield return item;
    }
}
```

---

## 4. `CosmeticAssetExtensions.FindSkinCosmeticEvents` — VA `0x183DA4360`

```text
skinLabels = filtre des slots de skin (CoreSkin/ExpansionSkin/WorkerSkin)
pour chaque item de FindCosmeticItems(skinLabels, cosmetics) :
    pour chaque CosmeticItemEventCollectionKey key de item.Definition.Metadata :
        résultat.Add(key.Key)
retourner résultat
```

```csharp
public static IntKey<EventCollection>[] FindSkinCosmeticEvents(
    IntKey<UnitType> unitType, IntKey<CosmeticItem>[] cosmetics)
{
    var list = new List<IntKey<EventCollection>>();
    foreach (var item in FindCosmeticItems(skinLabelFilter, cosmetics))
    foreach (var m in item.Definition.Metadata)
        if (m is CosmeticItemEventCollectionKey key) list.Add(key.Key);
    return list.ToArray();
}
```

---

## 5. `FindDefaultFatalityAsset` / `FindFatalityAssets`

| Méthode | VA | Rôle |
|---|---:|---|
| `FindDefaultFatalityAsset(ClientGlobalConfigDefinition)` | `0x183DA47E0` | clé d'event de la fatality par défaut |
| `FindFatalityAssets(filter, localPlayer, ownerPlayer, sim)` | `0x183DA4C80` | clé d'event de la fatality du joueur |

Contrat : chercher le cosmétique `Fatality` équipé (ou le défaut), puis
retourner son `CosmeticItemEventCollectionKey`.

```csharp
public static CosmeticItemEventCollectionKey FindDefaultFatalityAsset(
    ClientGlobalConfigDefinition cfg)
{
    var item = StaticTables.GetElement<CosmeticItem>(cfg.FatalityCosmeticSlot.DefaultItem);
    foreach (var m in item.Definition.Metadata)
        if (m is CosmeticItemEventCollectionKey key) return key;
    return default;
}
```

---

## 6. `SendBIClientCosmeticsModifiedTelemetry` — VA `0x183E33540`

**Rôle** : envoyer un événement BI quand un cosmétique est équipé.

```text
SendBIClientCosmeticsModifiedTelemetry(slot, item, cosmetics)
  -> remplit ClientCosmeticsModifiedTable
  -> BusinessIntelligence
```

```csharp
public void SendBIClientCosmeticsModifiedTelemetry(
    IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> item, Cosmetics cosmetics)
{
    _bi.ClientCosmeticsModified(new ClientCosmeticsModified
    {
        Slot = slot.Id,
        Item = item.Id,
        // ...
    });
}
```

Ce n'est pas bloquant pour le fonctionnement ; un portage peut l'omettre.

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| charger un asset cosmétique par chemin | AssetReference catalogue |
| `LoadAssetToBindable` synchrone | `Completed` callback |
| `IsOwned` sans Steam | faux partout |
| `FindCosmeticItems` sans filtre | tous les items |
| `FindSkinCosmeticEvents` sans `CosmeticSlotUnitKey` | événements d'autres unités |
| BI oubliée | pas de télémétrie, pas de gameplay |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x1813C8DD6 0x183E86920 0x183DA41D0 0x183DA4360
python -u il2cpp_disasm.py 0x183DA47E0 0x183DA4C80 0x183E33540
```

Voir aussi : `../06_apercu_et_rendu.md`, `../04_persistance_et_compte.md`.