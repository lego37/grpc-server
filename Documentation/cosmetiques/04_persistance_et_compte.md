# 04 — Persistance et compte

**Rôle** : documenter où et comment le loadout cosmétique est stocké, chargé,
réparé et envoyé au serveur. Contrairement au deck, il n'y a **pas** de clé
locale : tout passe par le profil serveur (`ProfileData.CosmeticLoadout`).

Preuves : `0x183CBF5E0`, `0x183CBF9F0`, `0x183CBFB10`, `0x183CBFCB0`,
`0x183CC05B0`, `0x183CC0940`, `0x183CC1040`, `0x183CC19E0`, `0x183CC1D30`,
`0x183E2CE60`, `0x183E40D00`, `0x183E40DD0`, `0x183E33540`.

---

## 1. `Cosmetics` en mémoire

```csharp
public class Cosmetics
{
    [SerializeField] private List<SavedCosmetic> _savedItems;   // +0x10
    public Action<CosmeticChangedEvent> Changed { get; set; }    // +0x18
    public List<SavedCosmetic> SavedItems { get; }

    public void EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> itemKey);
    public bool TryGetEquippedCosmetic(IntKey<CosmeticSlot> slot, out IntKey<CosmeticItem> itemKey);
    public bool TryResetInvalidCosmeticsToDefault();
}
```

### 1.1 `SavedCosmetic`

```csharp
[Serializable]
public struct SavedCosmetic
{
    public IntKey<CosmeticSlot> Slot;   // +0x0
    public IntKey<CosmeticItem> Item;   // +0x4
}
```

### 1.2 `CosmeticChangedEvent`

```csharp
public readonly struct CosmeticChangedEvent
{
    public IntKey<CosmeticSlot> Slot { get; }
    public IntKey<CosmeticItem> PreviousItem { get; }
    public IntKey<CosmeticItem> NewItem { get; }
}
```

---

## 2. `EquipCosmeticAsset` — VA `0x183CBFCB0`

**Rôle** : écrire un slot et notifier.

**Algorithme prouvé** :

```text
previous = GetEquippedCosmetic(slot)
si une entrée SavedCosmetic existe pour slot : remplacer son Item
sinon : ajouter SavedCosmetic(slot, item)
Changed?.Invoke(new CosmeticChangedEvent(slot, previous, item))
```

```csharp
public void EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> itemKey)
{
    var previous = GetEquippedCosmetic(slot);

    int index = _savedItems.FindIndex(s => s.Slot.Id == slot.Id);
    if (index >= 0)
        _savedItems[index] = new SavedCosmetic(slot, itemKey);
    else
        _savedItems.Add(new SavedCosmetic(slot, itemKey));

    Changed?.Invoke(new CosmeticChangedEvent(slot, previous, itemKey));
}
```

**Piège** : un item à `_id: 0` ne retire pas l'entrée ; il l'écrit à 0. Pour
retirer, préférer `slot.DefaultItem`.

### 2.1 `GetEquippedCosmetic` / `TryGetEquippedCosmetic`

`GetEquippedCosmetic(slot)` parcourt `_savedItems` et retourne l'item du slot
(0 si absent). `TryGetEquippedCosmetic` résout en plus le `CosmeticItem` dans
`StaticTables` et retourne faux si l'item est absent/invalide.

```csharp
public bool TryGetEquippedCosmetic(IntKey<CosmeticSlot> slot, out IntKey<CosmeticItem> item)
{
    item = GetEquippedCosmetic(slot);
    return item.Id != 0 && StaticTables.GetElement<CosmeticItem>(item) != null;
}
```

---

## 3. `TryResetInvalidCosmeticsToDefault` — VA `0x183CBF5E0`

**Rôle** : réparer un loadout dont un item n'est plus valide (slot supprimé,
item non possédé, label changé).

**Algorithme prouvé** :

```text
changed = false
pour chaque SavedCosmetic :
    slot = StaticTables.GetElement<CosmeticSlot>(s.Slot)
    item = StaticTables.GetElement<CosmeticItem>(s.Item)
    si slot == null ou item == null :
        remplacer par slot.DefaultItem ; changed = true ; continuer
    si !SteamInventory.IsOwned(item.Definition.EntitlementKey) :
        remplacer par slot.DefaultItem ; changed = true ; continuer
    si !slot.FilterItem(item.Definition) :
        remplacer par slot.DefaultItem ; changed = true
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

        bool invalid =
            slot == null || item == null ||
            !SteamInventory.IsOwned(item.Definition.EntitlementKey) ||
            !slot.FilterItem(item.Definition);

        if (!invalid) continue;

        _savedItems[i] = new SavedCosmetic(s.Slot, slot?.DefaultItem ?? default);
        changed = true;
    }

    return changed;
}
```

**Piège** : cette méthode **mute** `_savedItems` sans lever `Changed` ; c'est
`LoadProfileData` qui resauvegarde ensuite.

---

## 4. Proto `CosmeticLoadout`

`CommonPb.CosmeticLoadout` a **12 champs** `Cosmetic` :

| Champ proto | N° | Clé `ClientGlobalConfigDefinition` |
|---|---:|---|
| `Fatality` | 1 | `FatalityCosmeticSlot` (4) |
| `ArmyColor` | 2 | `ArmyColorCosmeticSlot` (5) |
| `HqSkin` | 3 | `HQSkinCosmeticSlot` (1) |
| `ExpansionSkin` | 4 | `ExpansionSkinCosmeticSlot` (2) |
| `WorkerSkin` | 5 | `WorkerSkinCosmeticSlot` (3) |
| `Portrait` | 6 | `PortraitCosmeticSlot` (6) |
| `Banner` | 7 | `BannerCosmeticSlot` (7) |
| `Emote1` | 8 | `EmoteCosmeticSlot1` (9) |
| `Emote2` | 9 | `EmoteCosmeticSlot2` (10) |
| `Emote3` | 10 | `EmoteCosmeticSlot3` (11) |
| `Emote4` | 11 | `EmoteCosmeticSlot4` (12) |
| `Spray` | 12 | `SprayCosmeticSlot` (8) |

`CommonPb.Cosmetic` :

```protobuf
message Cosmetic { int32 id = 1; }
```

> Les 12 champs sont **fixes** : le loadout ne peut pas contenir les slots 13–17
> (GameAnnouncer, Stickers, MenuAnnouncer).

---

## 5. `CosmeticsUtils`

### 5.1 `LoadFromProto` — VA `0x183CC05B0`

**Algorithme prouvé** : pour chacun des 12 champs non nuls, appeler
`EquipCosmeticAsset(slotKey, itemId)`.

```csharp
public static void LoadFromProto(CosmeticLoadout loadout, Cosmetics cosmetics,
                                 ClientGlobalConfigDefinition cfg)
{
    Equip(loadout.Fatality,      cfg.FatalityCosmeticSlot,      cosmetics);
    Equip(loadout.ArmyColor,     cfg.ArmyColorCosmeticSlot,     cosmetics);
    Equip(loadout.HqSkin,        cfg.HQSkinCosmeticSlot,        cosmetics);
    Equip(loadout.ExpansionSkin, cfg.ExpansionSkinCosmeticSlot, cosmetics);
    Equip(loadout.WorkerSkin,    cfg.WorkerSkinCosmeticSlot,    cosmetics);
    Equip(loadout.Portrait,      cfg.PortraitCosmeticSlot,      cosmetics);
    Equip(loadout.Banner,        cfg.BannerCosmeticSlot,        cosmetics);
    Equip(loadout.Emote1,        cfg.EmoteCosmeticSlot1,        cosmetics);
    Equip(loadout.Emote2,        cfg.EmoteCosmeticSlot2,        cosmetics);
    Equip(loadout.Emote3,        cfg.EmoteCosmeticSlot3,        cosmetics);
    Equip(loadout.Emote4,        cfg.EmoteCosmeticSlot4,        cosmetics);
    Equip(loadout.Spray,         cfg.SprayCosmeticSlot,         cosmetics);
}

private static void Equip(Cosmetic cosmetic, IntKey<CosmeticSlot> slot, Cosmetics c)
{
    if (cosmetic != null && cosmetic.Id != 0)
        c.EquipCosmeticAsset(slot, new IntKey<CosmeticItem>(cosmetic.Id));
}
```

### 5.2 `ToProto` — VA `0x183CC0940`

Construit un `CosmeticLoadout` en appelant `TryGetEquippedCosmetic` pour chaque
slot et en remplissant le champ correspondant.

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

### 5.3 `ToProto(CosmeticChangedEvent, ...)` — VA `0x183CC1040`

Version incrémentale : un `CosmeticLoadout` ne contenant que le champ concerné
par l'événement (utilisée par `SaveCosmetic`).

### 5.4 `GetCosmeticSlot` — VA `0x183CC19E0`

Retourne la `CosmeticSlot` d'une `CosmeticDefinition` à partir de son `Label`
(et éventuellement de son `CosmeticSlotUnitKey`).

### 5.5 `AddCosmeticsEntitlements` / `AddCosmeticsEntitlementsBuildTime`

Ajoutent les `Entitlement` des cosmétiques équipés à une requête protobuf
(deck, profil, build time). Voir
[`../deck_unite/fonctions/03_serialisation_et_hex.md`](../deck_unite/fonctions/03_serialisation_et_hex.md).

---

## 6. `AccountService.LoadProfileData` — VA `0x183E2CE60`

**Séquence cosmétique prouvée** :

```text
Debug.Log("[Account] Loading ProfileCache with new payload.")
ProfileCache = payload
...
CosmeticsUtils.LoadFromProto(payload.CosmeticLoadout, _cosmetics, _clientConfig)
si _cosmetics.TryResetInvalidCosmeticsToDefault() :
    _frontServer.SaveCosmeticLoadout(
        CosmeticsUtils.ToProto(_cosmetics, _clientConfig))
_cosmetics.Changed += _frontServer.SaveCosmetic
// couleur d'armée déterministe si tutoriel non terminé
```

```csharp
CosmeticsUtils.LoadFromProto(profile.CosmeticLoadout, _cosmetics, _clientConfig);

if (_cosmetics.TryResetInvalidCosmeticsToDefault())
    _frontServer.SaveCosmeticLoadout(
        CosmeticsUtils.ToProto(_cosmetics, _clientConfig));

_cosmetics.Changed += _frontServer.SaveCosmetic;
```

**Pourquoi pas de TOML** : le profil est reçu du serveur (`LoginResponse` →
`ProfileData`). Le fichier local ne stocke que les decks, les options et les
états de menu. Un cosmétique équipé hors ligne n'existe pas.

---

## 7. `FrontServerIntegration`

### 7.1 `SaveCosmetic(CosmeticChangedEvent)` — VA `0x183E40D00`

```text
loadout = CosmeticsUtils.ToProto(event, clientConfig)
SaveCosmeticLoadout(loadout)
SendBIClientCosmeticsModifiedTelemetry(event.Slot, event.NewItem, _cosmetics)
```

### 7.2 `SaveCosmeticLoadout(CosmeticLoadout)` — VA `0x183E40DD0`

```text
request = new SaveCosmeticLoadoutRequest { CosmeticLoadout = loadout }
FrontServerConsumer.Send(request)   // AccountServerConsumer champ 27
```

```csharp
public void SaveCosmetic(CosmeticChangedEvent e)
{
    SaveCosmeticLoadout(CosmeticsUtils.ToProto(e, _clientConfig));
    SendBIClientCosmeticsModifiedTelemetry(e.Slot, e.NewItem, _cosmetics);
}

public void SaveCosmeticLoadout(CosmeticLoadout loadout)
{
    _front.Send(new SaveCosmeticLoadoutRequest { CosmeticLoadout = loadout });
}
```

### 7.3 Messages

| Message | Où |
|---|---|
| `SaveCosmeticLoadoutRequest` | `AccountServerConsumer` champ 27 |
| `SaveCosmeticLoadoutRequest` (front) | `FrontServerConsumer` champ 37 |
| `SaveCosmeticLoadoutResponse` | `AccountClientConsumer` champ 25 |
| `ProfileData.CosmeticLoadout` | champ 18 |
| `FrontPb.UpdateCosmetics` | notification de mise à jour |

> Le client envoie le message **sur le flux front** (`FrontServerConsumer`
> champ 37), un **slot à la fois** : mesuré dans `front_emu.log`
> (`save_cosmetic_loadout_request { cosmetic_loadout { emote_3 { id: 134 } } }`).
> Il n'attend aucune réponse (le cas 36 de `ProcessMessage` tombe sur le handler
> par défaut). Le champ 27 d'`AccountServerConsumer` couvre le même contrat côté
> service account.

### 7.4 Émulation `FrontEmu` (LOT-31)

FrontEmu **conserve** le loadout reçu et le **re-sert** au login :

```text
save_cosmetic_loadout_request
  -> fusionne le(s) slot(s) recu(s) dans l'entree du joueur
     (identite = peer_identity : steam_id du login)
  -> ecrit serveur/frontemu/cosmetic_loadout.json
       { "76561198090297144": { "hq_skin": 11, "emote_3": 134 } }
build_login_response
  -> relit le fichier et remplit LoginResponse.cosmetic_loadout
     ET ProfileData.cosmetic_loadout (prioritaire sur --cosmetic)
  -> un slot a 0/absent reste EFFACE
```

Fonctions : `load_cosmetic_state`, `save_cosmetic_state`,
`cosmetic_state_for`, `ensure_cosmetic_state` (`front_emu.py`). Sans ce
stockage, la sélection revenait au défaut à chaque démarrage (défaut constaté).

Tests : `smoke_cosmetic_loadout.py` (in-process, 3/3) et
`smoke_cosmetic_live.py` (gRPC sur le serveur réel, 2/2).

---

## 8. Propriété (Steam / entitlements)

`CosmeticItem` implémente `IEntitlementEnforced` ; `CosmeticDefinition.EntitlementKey`
porte le droit. La propriété est testée par `SteamInventory.IsOwned(IntKey<Entitlement>)` :

- dans `SelectCosmeticVM.OnEquipSelectedItem` / `OnSelectAndConfirm` avant
  d'équiper ;
- dans `Cosmetics.TryResetInvalidCosmeticsToDefault` pour réparer ;
- dans `PassesOwnershipFilter` pour le filtre `Owned`/`Unowned`.

```csharp
bool owned = SteamInventory.IsOwned(definition.EntitlementKey);
```

Voir [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md).

---

## 9. Recette : persistance complète

```csharp
[Serializable]
public sealed class CosmeticSave
{
    public List<SavedCosmeticDto> Items = new();
}

[Serializable]
public struct SavedCosmeticDto { public int Slot; public int Item; }

public static class CosmeticPersistence
{
    public static CosmeticSave FromLoadout(CosmeticLoadout l, ClientGlobalConfigDefinition c)
    {
        var save = new CosmeticSave();
        void Add(Cosmetic x, int slot)
        {
            if (x != null && x.Id != 0)
                save.Items.Add(new SavedCosmeticDto { Slot = slot, Item = x.Id });
        }
        Add(l.Fatality, c.FatalityCosmeticSlot.Id);
        Add(l.ArmyColor, c.ArmyColorCosmeticSlot.Id);
        Add(l.HqSkin, c.HQSkinCosmeticSlot.Id);
        Add(l.ExpansionSkin, c.ExpansionSkinCosmeticSlot.Id);
        Add(l.WorkerSkin, c.WorkerSkinCosmeticSlot.Id);
        Add(l.Portrait, c.PortraitCosmeticSlot.Id);
        Add(l.Banner, c.BannerCosmeticSlot.Id);
        Add(l.Emote1, c.EmoteCosmeticSlot1.Id);
        Add(l.Emote2, c.EmoteCosmeticSlot2.Id);
        Add(l.Emote3, c.EmoteCosmeticSlot3.Id);
        Add(l.Emote4, c.EmoteCosmeticSlot4.Id);
        Add(l.Spray, c.SprayCosmeticSlot.Id);
        return save;
    }
}
```

---

## 10. Pièges

| Piège | Réalité |
|---|---|
| chercher le loadout dans le TOML | il est dans le profil serveur |
| remplacer `_savedItems` | modifier l'instance (les abonnés gardent la référence) |
| oublier `Changed` | pas de sauvegarde ni d'UI |
| équiper un item non possédé | `SteamInventory.IsOwned` d'abord |
| oublier `TryResetInvalidCosmeticsToDefault` | loadout incohérent après rotation |
| croire que les 17 slots sont persistés | seuls 1–12 |
| oublier `ToProto` après réparation | la réparation n'est pas sauvée |
| confondre `CosmeticLoadout` et `LocalDeckStorage` | structures et transports différents |

## 11. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CBFCB0 0x183CBF5E0 0x183CC05B0 0x183CC0940
python -u il2cpp_disasm.py 0x183E2CE60 0x183E40D00 0x183E40DD0

# persistance emulee (LOT-31)
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
python -u smoke_cosmetic_loadout.py      # 3/3 (fusion, re-service, desquipement)
python -u smoke_cosmetic_live.py         # 2/2 (serveur en direct sur :10148)
```

Voir aussi : [03](03_modele_de_donnees.md), `fonctions/02_persistance_loadout.md`,
[`../reseau_et_steam/services/03_account_service.md`](../reseau_et_steam/services/03_account_service.md).