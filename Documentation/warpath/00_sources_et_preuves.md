# 00 — Sources, outils et preuves

**Rôle** : dire d'où vient chaque affirmation sur Warpath, comment la
revérifier, et pourquoi les montages existants ne sont pas une source.

---

## 1. Les sources

| # | Source | Chemin | Contenu | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `work\DiffableCs\RGame\Uncapped\` | modèle + runtime Warpath | corps souvent vides |
| S2 | Protos générés | `work\DiffableCs\RGame.Generated\{CommonPb,RewardPb,AccountPb,FrontPb}` | messages de progression | pas de logique |
| S3 | Désassemblage natif | `GameAssembly.dll`, `names_index.tsv` | vrai corps des méthodes | RVAs parfois aliasés |
| S4 | Assets | `unity\ripped_2026_2_0_0\ExportedProject\Assets\` | prefabs, localisation, tables | pas de code |
| S5 | Localisation | `serveur\analysis\_loc_all.json` | correspondance Warpath ⇄ battle pass | — |
| S6 | Journaux réels | `Player.log`, `frontemu\front_emu.log` | progression, reward | dépend de la session |

---

## 2. Outils

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis\`.

| Outil | Usage |
|---|---|
| `il2cpp_disasm.py` | désassemblage natif annoté |
| `sig.py` (sonde, non versionnée) | extraction des signatures managées |
| `_check_ui_links.py` | liens relatifs des docs |
| `unity_bindy_dump.py` | liaisons Bindy des prefabs |

### 2.1 Adresse native

`VA = 0x180000000 + RVA`. Exemple : `BattlePassRuntime.FromProto` RVA `3e25390`
→ VA `0x183E25390`.

### 2.2 Alias des RVAs

`names_index.tsv` peut associer **une même adresse à plusieurs noms**. Ce n'est
pas toujours un RVA faux : le linker peut **fusionner** des méthodes dont le
code machine est identique (*identical code folding*). Exemple :
`BattlePassRuntime.Init` RVA `845f80` → VA `0x180845F80`, que
`il2cpp_disasm.py` affiche comme `DecalSystem.set_Handle` parce que des dizaines
de setters de référence partagent le même corps. **Vérifier** avec
`il2cpp.json` (`addressMap.methodDefinitions`) et avec l'IL
(`asm_tool dump`).

### 2.3 `BattlePassRuntime.Init` — VA `0x180845F80`

**Résolu.** L'adresse est `0x180845F80` (RVA `0x845F80`). Le corps machine est :

```text
lea r8, [rcx + 0x78]        ; this + 0x78 = _accountService
mov [r8], rdx               ; _accountService = accountService
(write barrier GC)
ret
```

L'IL le confirme (`asm_tool dump RGame.dll Uncapped.BattlePassRuntime Init`,
sortie conservée dans `serveur/analysis/_il_battlepass_init.txt`) :

```text
ldarg.0
ldc.i4 120                  ; 0x78
add
stloc V_0
ldarg accountService
stloc V_0
ret
```

`SeasonRuntime.Init` (`0x183E26BE0`) **inline** exactement la même écriture
(`_battlePass._accountService = accountService`).

Le nom affiché par `il2cpp_disasm.py` est ambigu car `0x180845F80` est partagé
par de nombreux setters (`DecalSystem.set_Handle`, `RGameSingleton.set_MinimapManager`,
`CommonPb.ProfileData.set_SessionEnd`, etc.) — même corps, adresse unique. La
preuve du comportement vient de l'IL, pas du nom affiché.

---

## 3. Preuves des faits majeurs

| Fait | Preuve | Où |
|---|---|---|
| Warpath = battle pass | localisations `Battlepass`, `BattlepassFeature` | S5 |
| `BattlePassDefinition` (3 champs) | `BattlePassDefinition.cs` | S1 |
| proto `BattlePassConfig` (3 champs) | `CommonPb/BattlePassConfig.cs` | S2 |
| `BattlePassRuntime : ProgressionRuntime` | `BattlePassRuntime.cs` | S1 |
| `BattlePassRuntime.Init` = `_accountService = arg` (`+0x78`) | IL `asm_tool dump` + `0x180845F80` | S1/S3 |
| `UpgradeBattlePassLevel` = validation d'index, **aucune transaction** | IL + `0x183C9A850` | S1/S3 |
| prix des niveaux = `count × PricePerLevel` | IL `UpdateTotalLevelPurchasePrice` `0x183C9A480` | S1/S3 |
| `IsSubscribed` → `SteamInventory.IsOwned` | `0x183E259C0` | S3 |
| `SubscriptionPrice` = `ExchangeCost.CostAmount` | `0x183E25A20` | S3 |
| niveau par seuils cumulés | `UpdateProgressionLevel` `0x183D2F510` | S3 |
| `RequiredLevel = index+1` | `AssignProgressionRequiredLevel` `0x183D317C0` | S3 |
| interleave gratuit/premium | `InterleaveFreeAndPaidRewardItems` `0x183E25630` | S3 |
| `RewardState` = None/Pending/Granted | `CommonPb/RewardState.cs`, `0x183D2D570` | S2/S3 |
| `GrantedNewReward` (5 cas) | `CommonPb/GrantedNewReward.cs` | S2 |
| `RequiresSubscription = !isFree` | `ProgressionRewardItemRuntime.FromProto` `0x183D2D470` | S3 |
| écran `BattlepassMainScreen` | prefab `40`, `BattlepassMainScreenVM` | S4 |

---

## 4. Ne pas faire confiance aux montages existants

| Idée reçue | Réalité |
|---|---|
| « warpath » est un système distinct du battle pass | c'est le **même** système |
| la progression est calculée par le client | le client **reçoit** `PlayerProgression` |
| les récompenses se « claim » par un bouton | le serveur accorde (`Granted`), le client anime |
| le premium est un achat d'objet | c'est un entitlement Steam (`IsOwned`) |
| le prix de l'abonnement est un champ texte | il vient de `EntitlementExchangeCost.CostAmount` |
| frontemu est l'implémentation de référence | c'est un **test incomplet** |

---

## 5. Vérifications rapides

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# signatures Warpath
python -u -c "import json,glob; print('ok')"
Select-String -Path names_index.tsv -Pattern 'BattlePassRuntime\.|SeasonRuntime\.|ProgressionRuntime\.'

# désassemblage (vérifier le nom affiché)
python -u il2cpp_disasm.py 0x183E25390 0x183E259C0 0x183D2F510

# localisation
python -u -c "import json;d=json.load(open('_loc_all.json',encoding='utf-8-sig'));print(d['BattlepassFeature'])"
```

---

## 6. Documents liés

- [README.md](README.md) — index.
- [01_cartographie_stack.md](01_cartographie_stack.md) — composants.
- [`../steam/00_sources_et_preuves.md`](../steam/00_sources_et_preuves.md) — sources Steam.
