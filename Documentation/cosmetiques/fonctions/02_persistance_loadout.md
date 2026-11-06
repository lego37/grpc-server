# 02 — Persistance du loadout

**Rôle** : décrire chaque méthode qui lit, répare, écrit ou envoie le loadout
cosmétique.

---

## 1. `Cosmetics.EquipCosmeticAsset` — VA `0x183CBFCB0`

**Algorithme prouvé** :

```text
previous = GetEquippedCosmetic(slot)
si entrée SavedCosmetic pour slot : remplacer Item
sinon : ajouter SavedCosmetic(slot, item)
Changed?.Invoke(CosmeticChangedEvent(slot, previous, item))
```

```csharp
public void EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> itemKey)
{
    TryGetEquippedCosmetic(slot, out var previous);
    int i = _savedItems.FindIndex(s => s.Slot.Id == slot.Id);
    if (i >= 0) _savedItems[i] = new SavedCosmetic(slot, itemKey);
    else _savedItems.Add(new SavedCosmetic(slot, itemKey));
    Changed?.Invoke(new CosmeticChangedEvent(slot, previous, itemKey));
}
```

**Piège** : l'événement est levé même si `previous == item` ; le retail ne
dédoublonne pas ici (c'est `SelectCosmeticVM.EquipCosmetic` qui évite l'appel).

---

## 2. `GetEquippedCosmetic` / `TryGetEquippedCosmetic`

**VA** : `0x183CBFB10` / `0x183CBF9F0`.

```text
GetEquippedCosmetic(slot) :
    parcourir _savedItems
    si Slot.Id == slot.Id : retourner Item
    retourner default

TryGetEquippedCosmetic(slot, out item) :
    item = GetEquippedCosmetic(slot)
    retourner item.Id != 0 et StaticTables.GetElement<CosmeticItem>(item) != null
```

```csharp
public bool TryGetEquippedCosmetic(IntKey<CosmeticSlot> slot, out IntKey<CosmeticItem> item)
{
    item = GetEquippedCosmetic(slot);
    return item.Id != 0 && StaticTables.GetElement<CosmeticItem>(item) != null;
}
```

---

## 3. `Cosmetics.TryResetInvalidCosmeticsToDefault` — VA `0x183CBF5E0`

**Algorithme prouvé** :

```text
changed = false
pour chaque SavedCosmetic s :
    slot = StaticTables.GetElement<CosmeticSlot>(s.Slot)
    item = StaticTables.GetElement<CosmeticItem>(s.Item)
    si slot == null ou item == null :
        s.Item = slot.DefaultItem ; changed = true ; continuer
    si !SteamInventory.IsOwned(item.Definition.EntitlementKey) :
        s.Item = slot.DefaultItem ; changed = true ; continuer
    si !slot.FilterItem(item.Definition) :
        s.Item = slot.DefaultItem ; changed = true
retourner changed
```

```csharp
public bool TryResetInvalidCosmeticsToDefault()
{
    bool changed = false;
    for (int i = 0; i < _savedItems.Count; i++)
    {
        var s = _savedItems[i];
        var slot = StaticTables.GetElement<CosmeticSlot>(s.Slot);
        var item = StaticTables.GetElement<CosmeticItem>(s.Item);

        if (slot == null || item == null ||
            !SteamInventory.IsOwned(item.Definition.EntitlementKey) ||
            !slot.FilterItem(item.Definition))
        {
            _savedItems[i] = new SavedCosmetic(s.Slot, slot?.DefaultItem ?? default);
            changed = true;
        }
    }
    return changed;
}
```

**Piège** : ne lève pas `Changed` ; l'appelant (`LoadProfileData`) resauvegarde
s'il y a eu réparation.

---

## 4. `CosmeticsUtils.LoadFromProto` — VA `0x183CC05B0`

**Algorithme prouvé** : 12 appels `EquipCosmeticAsset`, un par champ non nul.

```csharp
public static void LoadFromProto(CosmeticLoadout l, Cosmetics c,
                                 ClientGlobalConfigDefinition cfg)
{
    void E(Cosmetic x, IntKey<CosmeticSlot> slot)
    { if (x != null && x.Id != 0) c.EquipCosmeticAsset(slot, new IntKey<CosmeticItem>(x.Id)); }

    E(l.Fatality, cfg.FatalityCosmeticSlot);
    E(l.ArmyColor, cfg.ArmyColorCosmeticSlot);
    E(l.HqSkin, cfg.HQSkinCosmeticSlot);
    E(l.ExpansionSkin, cfg.ExpansionSkinCosmeticSlot);
    E(l.WorkerSkin, cfg.WorkerSkinCosmeticSlot);
    E(l.Portrait, cfg.PortraitCosmeticSlot);
    E(l.Banner, cfg.BannerCosmeticSlot);
    E(l.Emote1, cfg.EmoteCosmeticSlot1);
    E(l.Emote2, cfg.EmoteCosmeticSlot2);
    E(l.Emote3, cfg.EmoteCosmeticSlot3);
    E(l.Emote4, cfg.EmoteCosmeticSlot4);
    E(l.Spray, cfg.SprayCosmeticSlot);
}
```

**Piège** : un champ proto `null` **conserve** le slot existant (il ne le vide
pas). Pour vider, le serveur doit envoyer `Cosmetic { id: 0 }` ou le slot doit
être réparé.

---

## 5. `CosmeticsUtils.ToProto` — VA `0x183CC0940`

**Algorithme prouvé** : pour chaque slot, `TryGetEquippedCosmetic`, puis
remplir le champ correspondant.

```csharp
public static CosmeticLoadout ToProto(Cosmetics c, ClientGlobalConfigDefinition cfg)
{
    var l = new CosmeticLoadout();
    if (c.TryGetEquippedCosmetic(cfg.FatalityCosmeticSlot, out var i)) l.Fatality = new Cosmetic { Id = (int)i.Id };
    if (c.TryGetEquippedCosmetic(cfg.ArmyColorCosmeticSlot, out i)) l.ArmyColor = new Cosmetic { Id = (int)i.Id };
    // ... 12 champs
    return l;
}
```

### 5.1 `ToProto(CosmeticChangedEvent, ...)` — VA `0x183CC1040`

Version incrémentale : ne renseigne que le champ du slot modifié.

```csharp
public static CosmeticLoadout ToProto(CosmeticChangedEvent e,
                                      ClientGlobalConfigDefinition cfg)
{
    var l = new CosmeticLoadout();
    var slot = e.Slot.Id;
    if (slot == cfg.FatalityCosmeticSlot.Id) l.Fatality = new Cosmetic { Id = (int)e.NewItem.Id };
    else if (slot == cfg.ArmyColorCosmeticSlot.Id) l.ArmyColor = new Cosmetic { Id = (int)e.NewItem.Id };
    // ...
    return l;
}
```

---

## 6. `AccountService.LoadProfileData` — VA `0x183E2CE60`

**Séquence cosmétique** :

```text
CosmeticsUtils.LoadFromProto(payload.CosmeticLoadout, _cosmetics, _clientConfig)
si _cosmetics.TryResetInvalidCosmeticsToDefault() :
    _frontServer.SaveCosmeticLoadout(
        CosmeticsUtils.ToProto(_cosmetics, _clientConfig))
_cosmetics.Changed += _frontServer.SaveCosmetic
```

```csharp
CosmeticsUtils.LoadFromProto(profile.CosmeticLoadout, _cosmetics, _clientConfig);
if (_cosmetics.TryResetInvalidCosmeticsToDefault())
    _frontServer.SaveCosmeticLoadout(CosmeticsUtils.ToProto(_cosmetics, _clientConfig));
_cosmetics.Changed += _frontServer.SaveCosmetic;
```

**Piège** : l'abonnement doit être posé **après** `LoadFromProto`, sinon la
réparation elle-même enverrait des requêtes.

---

## 7. `FrontServerIntegration.SaveCosmetic` — VA `0x183E40D00`

```text
loadout = CosmeticsUtils.ToProto(event, _clientConfig)
SaveCosmeticLoadout(loadout)
SendBIClientCosmeticsModifiedTelemetry(event.Slot, event.NewItem, _cosmetics)
```

```csharp
public void SaveCosmetic(CosmeticChangedEvent e)
{
    SaveCosmeticLoadout(CosmeticsUtils.ToProto(e, _clientConfig));
    SendBIClientCosmeticsModifiedTelemetry(e.Slot, e.NewItem, _cosmetics);
}
```

`SaveCosmeticLoadout` (`0x183E40DD0`) envoie un `SaveCosmeticLoadoutRequest`
(champ `27` d'`AccountServerConsumer`).

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| loadout dans le TOML | profil serveur |
| `null` proto = vidage | conserve le slot |
| `Changed` levé par `TryReset…` | non, par `EquipCosmeticAsset` |
| abonner avant `LoadFromProto` | requêtes parasites |
| `TryReset` sans resauvegarde | réparation perdue au prochain login |
| `ToProto` global vs événement | deux méthodes |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CBFCB0 0x183CBF5E0 0x183CC05B0 0x183CC0940
python -u il2cpp_disasm.py 0x183E2CE60 0x183E40D00 0x183E40DD0
```

Voir aussi : `../04_persistance_et_compte.md`.