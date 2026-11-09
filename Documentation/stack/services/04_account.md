# 04 — Account (identité, droits, decks)

## Rôle

Cache du profil joueur : identité, droits (entitlements Steam), decks, notes de
matchmaking, drapeaux de fonctionnalités, quêtes.

## Cartographie

| Élément | VA |
|---|---|
| `AccountService.Init` | `0x183E29900` |
| `AccountService.LoadProfileData` | `0x183E2CE60` |
| `get_ProfileCache` | `0x183E717FA0` |
| `SaveDeckAtIndex` | `0x183E2DE40` |
| `SaveSelectedDeck` | `0x183E2E040` |
| `SaveDecks` | `0x183E2E260` |
| `IsUnitUnlocked` | `0x183E2E300` |
| `GetUnitUnlockedFlags` | `0x183E2E320` |
| `IsUnitInFreeRotation` | `0x183E2E570` |
| `HasFeatureFlag` | `0x183E29890` / `0x183E298E0` |
| `GetHighestMatchmakingRating` | `0x183E29750` |
| `TryGetMatchmakingRatingForGameMode` | `0x183E296B0` |

Champs : `ProfileCache` (`ProfileData`), `ServerFlags`, `Experiments`
(`ABetterChoiceExperiments`), `QuestManager`, `ServiceEventInformation`.

## Flux

```text
login_response { profile_data }
  -> AccountService.Init (0x183E29900)
  -> LoadProfileData (0x183E2CE60)
       -> ProfileCache = profile
       -> decks (AccountData.decks)
       -> cosmétiques (CosmeticLoadout)
       -> entitlements (SteamInventory)
  -> menu : IsUnitUnlocked / HasFeatureFlag / GetHighestMatchmakingRating
jeu     : GetUnitUnlockedFlags (bit 4 Owned)
```

## Dépendances

- `SteamInventory.IsOwned` (droits) — exige le pont Steam.
- `FrontServerIntegration` (sauvegardes : `SaveDeck`, `SaveCosmetic`).
- `QuestManager`, `Cosmetics`, `ClientDeckSelector`.

## Points d'entrée

| Objectif | Où |
|---|---|
| Donner un droit | pont Steam (`steam_inventory.txt`) |
| Débloquer une fonctionnalité | `AccountData.feature_flags` (`front_emu.py`) |
| Changer un deck | message front `save_deck` |
| Forcer un rating | `profile_data` (front) |

## Contraintes

- `GetUnitUnlockedFlags` renvoie un **bitfield** : `2` = entitlement invalide,
  `4` = `Owned`, `8` = rotation gratuite, `0x10` = autre.
- Un entitlement `0` renvoie `Owned` (cf. `SteamInventory.IsOwned`).
- `LoadProfileData` remplace le cache : un `profile_data` vide remet le compte
  à neuf.

## Exemples techniques

```csharp
var flags = account.GetUnitUnlockedFlags(unitKey);   // 0x183E2E320
bool owned = (flags & 4) != 0;
```

```python
# front_emu.py
pd.account_data.feature_flags = cfg.feature_flags   # bit 0 = ProvingGroundsComplete
```

## Recette

```powershell
node serveur\analysis\frida_run.mjs serveur\analysis\ba_unlock.js frontemu\frida_unlock.log
# attendu : GetUnitUnlockedFlags 90/90 Owned
```

## Limites

La persistance réelle est côté backend (non livré) ; `front_emu` sert un profil
local.