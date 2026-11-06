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

`names_index.tsv` contient des entrées avec des RVAs **faux**. Exemple :
`BattlePassRuntime.Init` RVA `845f80` pointe en réalité
`DecalSystem.set_Handle`. **Toujours** vérifier que
`il2cpp_disasm.py <VA>` affiche le bon nom avant de citer une adresse.

### 2.3 Adresse de `BattlePassRuntime.Init`

La vraie initialisation est **inlinée** dans `SeasonRuntime.Init`
(`0x183E26BE0`) : elle écrit `_accountService` (offset `+0x78`) dans
`_battlePass`. Il n'y a pas de VA distinct fiable à citer pour
`BattlePassRuntime.Init`.

---

## 3. Preuves des faits majeurs

| Fait | Preuve | Où |
|---|---|---|
| Warpath = battle pass | localisations `Battlepass`, `BattlepassFeature` | S5 |
| `BattlePassDefinition` (3 champs) | `BattlePassDefinition.cs` | S1 |
| proto `BattlePassConfig` (3 champs) | `CommonPb/BattlePassConfig.cs` | S2 |
| `BattlePassRuntime : ProgressionRuntime` | `BattlePassRuntime.cs` | S1 |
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
