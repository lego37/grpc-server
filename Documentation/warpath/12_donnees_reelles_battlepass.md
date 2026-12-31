# 12 — Données réelles du battle pass (assets retail)

**Rôle** : figer les **paliers réels** de Warpath (saison 1, CBT2) extraits des
assets du build `37822`, et expliquer comment `front_emu` les sert.

**Niveau** : `prouvé` (assets ScriptableObject + itemdefs réels Steam).
**Source** : export `ripped_2022_3_40f1` (identique à `ripped_2026_2_0_0`).

---

## 1. Sources

| Asset | Rôle |
|---|---|
| `SeasonOneDefinition.asset` | `_freeBattlePass = 2`, `_paidBattlePass = 3`, `_paidBattlePassEntitlement = 0` |
| `ProgressionTable.asset` | id `2` → GUID `ea42cb01…` = `CBT2FreeBattlePassDefinition` ; id `3` → `023e298b…` = `CBT2PaidBattlePassDefinition` |
| `CBT2FreeBattlePassDefinition.asset` | 9 paliers (reward + seuil XP) |
| `CBT2PaidBattlePassDefinition.asset` | 11 paliers |
| `_steam_itemdefs_real.json` | noms/raretés des entitlements (cache Steam) |

Chaque palier porte `_reward._items[0]._id._id` (entitlement) et
`_criteria._criteria[0]._value` (seuil d'XP, `stat_type = 2` =
`CRITERION_STAT_TOTAL_XP_EARNED`, opérateur `>=`).

Extraction reproductible :
`serveur/analysis/_battlepass_from_assets.py` → `_battlepass_real.json`.

---

## 2. Piste gratuite (`progression_id = 2`, 9 paliers)

| # | Entitlement | Item | Rareté | Seuil XP |
|---:|---:|---|---|---:|
| 1 | 152 | `HQ_005` | rare | 16 500 |
| 2 | 254 | `Portrait_023` | common | 27 500 |
| 3 | 240 | `ResBase_011` | rare | 38 500 |
| 4 | 253 | `Worker_012` | rare | 55 000 |
| 5 | 161 | `Banner_012` | common | 66 000 |
| 6 | 153 | `Portrait_009` | rare | 77 000 |
| 7 | 32 | `Spray_002` | common | 88 000 |
| 8 | 48 | `ArmyColor_017` | rare | 99 000 |
| 9 | 221 | `Banner_021` | epic | 110 000 |

## 3. Piste payante (`progression_id = 3`, 11 paliers)

| # | Entitlement | Item | Rareté | Seuil XP |
|---:|---:|---|---|---:|
| 1 | 197 | `ResBase_003` | legendary | 5 500 |
| 2 | 160 | `Banner_011` | epic | 11 000 |
| 3 | 146 | `Emote_008` | legendary | 22 000 |
| 4 | 211 | `Worker_005` | epic | 33 000 |
| 5 | 43 | `ArmyColor_006_NP` | legendary | 44 000 |
| 6 | 234 | `Portrait_020` | epic | 49 500 |
| 7 | 256 | `Spray_003` | legendary | 60 500 |
| 8 | 47 | `ArmyColor_016` | epic | 71 500 |
| 10 | 63 | `Fatality_002` | legendary | 82 500 |
| 11 | 222 | `Emote_046` | epic | 93 500 |
| 12 | 139 | `Portrait_005` | legendary | 104 500 |

> Les deux pistes sont **interleavées** par le client
> (`BattlePassRuntime.InterleaveFreeAndPaidRewardItems`, `0x183E25630`) ; les
> seuils réels sont strictement croissants une fois triés (5 500 → 110 000).

---

## 4. Entitlement premium

L'asset porte `_paidBattlePassEntitlement = 0` (aucun). Or
`BattlePassRuntime.IsSubscribed` (`0x183E259C0`) = `SteamInventory.IsOwned(id)`
sans garde : avec `0`, la piste payante serait **verrouillée**. En CBT, le
premium était **gratuit**.

`front_emu.fill_battle_pass` sert donc `battle_pass_entitlement_id = 3`
(`War Credits`, **possédé**) quand l'asset vaut `0` : la piste payante est
débloquée, comme en CBT.

---

## 5. Intégration `front_emu`

`fill_battle_pass(cfg, cs, pp)` :

1. charge `_battlepass_real.json` ;
2. remplit `cs.battle_pass.battle_pass_free/paid` avec
   `progression_config.items` (reward = entitlement réel, criteria = seuil) et
   `progression_state.items` (`granted_reward` identique, `state = GRANTED` si
   `seuil <= XP`) ;
3. recopie dans `pp.current_season` avec le **même** `progression_id` (2/3) ;
4. si le JSON est absent, repli sur l'ancienne génération (FeatureUnlock).

Les entitlements (152, 197, …) sont servis par le proxy Steam
(`_steam_inventory.txt`), donc `SteamInventory.EntitlementCache` les connaît :
`EntitlementVM.RefreshViewModel` ne lève pas de NullReference.

---

## 6. Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _battlepass_from_assets.py          # _battlepass_real.json
python -u _steam_itemdefs_from_cache.py       # noms/raretés des entitlements
# relancer FrontEmu + jeu ; le log doit afficher :
#   battle pass gratuit (reel, id 2) : 9 palier(s), ...
#   battle pass payant (reel, id 3) : 11 palier(s), ...
```

---

## 7. Preuves et état

| Affirmation | Preuve |
|---|---|
| 9 paliers gratuits / 11 payants | `CBT2*BattlePassDefinition.asset` |
| Seuils exacts | `_criteria._criteria[0]._value` |
| Entitlements | `_reward._items[0]._id._id` + `_steam_itemdefs_real.json` |
| Login sert les paliers | log FrontEmu : `battle pass gratuit (reel, id 2) : 9 palier(s)` |
| Premium débloqué | `battle_pass_entitlement_id: 3` (`IsOwned(3)` = vrai) |
| État | **complet** |

**Limite** : la saison est la **CBT2** (dernière livrée dans le build) ; les
saisons ultérieures n'existent pas dans les assets.