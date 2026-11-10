# 10 — Reward (récompenses, battle pass, post-partie)

## Rôle

Servir les récompenses : progression, paliers, claim, récompenses de fin de
partie et télémétrie associée.

## Cartographie

| Élément | Rôle |
|---|---|
| `RewardService` (backend) | contrat serveur (`0x183ADF0E0` etc.) |
| `common_pb.Reward` / `RewardItemEntitlementList` | format |
| `REWARD_STATE_GRANTED` | état d'un palier |
| `front_emu.py` `reward_feature`, `reward_entitlement` | helpers |
| `ProgressionVM`, `UIPostGameController` | UI |

## Flux

```text
front -> client : progression_state { tracks[], items[], state }
client -> front : claim_reward { level }
front -> client : claim_reward_response { reward { items[] } }
```

## Dépendances

- `BattlePassRuntime`, `SeasonRuntime` (saison).
- `FrontServerIntegration.DispatchBIClientTelemetryFromReward` (`0x183E32BB0`).
- `SteamInventory` (entitlements des récompenses).

## Points d'entrée

| Objectif | Où |
|---|---|
| Ajouter un palier | `front_emu.py` (progression) |
| Changer une récompense | `reward_entitlement` / `reward_feature` |
| Intercepter | `tap.py` |

## Contraintes

- **Un palier sans `Reward` plante** : `Uncapped.Reward.FromProto` déréférence
  sans test ; toujours fournir une récompense (au minimum `FeatureUnlock`).
- `ProgressionsRewardItemVM.RefreshViewModel` (`0x183D2E490`) lit
  `Reward.Items[0]` sans tester la longueur → `Items` doit avoir ≥ 1 élément.
- `reward_type` est un `oneof` : `ClearField` des autres membres.

## Exemples techniques

```python
# front_emu.py : récompense = déblocage de fonctionnalité
r.reward_type = 1                      # CommonPb.RewardType.FeatureUnlock
for other in (...): r.ClearField(other)  # oneof
```

```python
# front_emu.py : récompense = entitlement
r.reward_type = 0                      # SingleEntitlement
r.items.add().entitlement_id = ent_id
```

## Recette

```powershell
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' |
  Select-String 'progression|claim|reward'
```

## Limites

Le catalogue de récompenses retail n'est pas livré ; FrontEmu sert un contenu
local (comme `MockShopData`).

**Depuis LOT-34**, l'XP, les victoires, les quêtes journalières (assets réels),
le login quotidien et les notes sont calculés et **persistés** par le
`RewardService` monolithique (`serveur/frontemu/reward_service.py`) : voir
[`../../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md`](../../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md).