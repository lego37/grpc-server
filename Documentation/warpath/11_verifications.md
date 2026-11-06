# 11 — Vérifications

**Rôle** : commandes reproductibles pour vérifier chaque affirmation de la
documentation Warpath.

Tous les chemins sont relatifs à `E:\Battle Aces (Beta)\work\`.

---

## 1. Le vocabulaire

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json;d=json.load(open('_loc_all.json',encoding='utf-8-sig'));print(d['Battlepass']);print(d['BattlepassFeature']);print(d['PurchaseBPText'])"
```

Attendu :

```text
{'de-DE': 'Warpath', 'en-US': 'Warpath', ...}
{'de-DE': 'Warpath (Battlepass)', 'en-US': 'Warpath (Battle Pass)', ...}
{'de-DE': 'Warpath kaufen', 'en-US': 'Purchase Warpath', ...}
```

---

## 2. Les signatures

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped'
python -u C:\Users\lego37\AppData\Local\Temp\opencode\sig.py BattlePassDefinition.cs BattlePassRuntime.cs
```

Attendu : `FreeBattlePass`, `PaidBattlePass`, `PaidBattlePassEntitlement`,
`IsSubscribed`, `SubscriptionPrice`, `PricePerLevel`,
`LevelPurchaseCurrencyType`.

---

## 3. Le désassemblage (vérifier le nom)

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E25390 0x183E25910 0x183E259C0 0x183E25A20
```

Attendu : `FromProto`, `UpdateState`, `IsSubscribed`, `SubscriptionPrice` —
**et non** un nom d'un autre système.

```powershell
python -u il2cpp_disasm.py 0x183D2F510 0x183D317C0 0x183D30BC0
```

Attendu : `UpdateProgressionLevel`, `AssignProgressionRequiredLevel`,
`UpdateState(IEnumerable, ProgressionState)`.

### 3.1 Piège aliasé

```powershell
python -u il2cpp_disasm.py 0x180845F80
```

Attendu : `DecalSystem.set_Handle` — **pas** `BattlePassRuntime.Init`. Cela
prouve que le RVA `845f80` de `names_index.tsv` est faux.

---

## 4. Les protos

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs\RGame.Generated\CommonPb'
Select-String -Path BattlePassConfig.cs -Pattern 'FieldNumber'
Select-String -Path BattlePassRuntimeState.cs -Pattern 'FieldNumber'
Select-String -Path ProgressionItemState.cs -Pattern 'FieldNumber'
Select-String -Path RewardState.cs -Pattern '='
```

Attendu :

```text
BattlePassConfig: 1 free, 2 paid, 3 entitlement
BattlePassRuntimeState: 1 free, 2 paid, 3 entitlementId
ProgressionItemState: 1 id, 2 state, 3 grantedReward, 4 steamRequestId, 5 unixTimeSeconds
RewardState: None=0, Pending=1, Granted=2
```

---

## 5. Les valeurs numériques

Les seuils (`RequiredProgress`) et les ids de paliers sont dans les **assets**
de la saison, pas dans le code. Pour les lire :

```powershell
# tables sérialisées
Get-ChildItem 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' -Recurse -Filter '*.asset' |
  Where-Object { $_.Name -match 'Progression|Season|BattlePass' } |
  Select-Object -First 20 FullName
```

Inspecter les `_items` / `_criteria` de la `ProgressionDefinition` de la saison.

---

## 6. L'UI

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json;print(len(json.load(open('_bind_battlepass_full.json',encoding='utf-8'))))"
```

Attendu : `57` (composants Bindy de `BattlepassMainScreen`).

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\Documentation\ui_menus\15_dialogues_secondaires.md' -Pattern 'Battlepass_PurchaseLevelsDialog|PostGame_BattlepassRewardsScreen'
```

Attendu : ids `41` et `74`.

---

## 7. Le flux serveur

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E2C1F0 0x183E2BD40 0x183E2C850
```

Attendu : `FrontServer_OnReconcileProgression`, `HandleProgressionUpdate`,
`GameServer_EndOfGameResponse`.

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\serveur\frontemu\proto\common_reward_pb.proto' -Pattern 'message ReconcileProgressionResponse|new_rewards|player_progression'
```

Attendu : le message et ses champs.

---

## 8. La cohérence documentaire

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _check_ui_links.py --root ../../Documentation/warpath ../../Documentation/steam
```

Attendu : aucun lien cassé.

---

## 9. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| `Battlepass` en-US | `Warpath` |
| `BattlepassFeature` en-US | `Warpath (Battle Pass)` |
| `BattlePassConfig` champs | 3 |
| `BattlePassRuntimeState` champs | 3 |
| `RewardState` | 0/1/2 |
| `IsSubscribed` | `SteamInventory.IsOwned` |
| `SubscriptionPrice` | `CostAmount` |
| `RequiredLevel` | `index + 1` |
| `RequiresSubscription` | `!isFree` |
| composants Bindy `40` | 57 |
| dialogues Warpath | 41, 43, 44, 45, 70, 71, 74, 75 |

---

## 10. Voir aussi

- [00_sources_et_preuves.md](00_sources_et_preuves.md)
- [10_pieges_et_limites.md](10_pieges_et_limites.md)
- [`../steam/15_verifications.md`](../steam/15_verifications.md)