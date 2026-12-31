# 07 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types et API

```powershell
python -u _quest_types.py     # 20 types
python -u _quest_extract.py > _quest_api.txt
```

Attendu : `QuestUtil`, `QuestItem`, `AlertContext`, `AlertEventCreator`,
`AlertPrefab`, `AlertPrefabsConfig`, `AlertPriority`, `AlertType`,
`PingType`, `PlayerPingSignal`, `AlertPingSignal`, `LocalPlayerInfoCache`,
`PlayerMatchEntry`, `PartyInvite`, `ArmyToProto`, `FTUEArmyToProto`,
`TailoredUXResponseHandler`, `UIPlayerFunds`, `AlertManagerEventConfig`,
`DailyLoginRewardTrackTable`.

---

## 3. Comptage de quêtes

```powershell
python -u il2cpp_disasm.py 0x183DD6750 > _dis_quest.txt
```

Attendu : `GetResultCount` → `TypeInfo:IQuestFilter` (`0x186B57F80`).

---

## 4. Alertes

```powershell
python -u il2cpp_disasm.py 0x183B24450 0x183B220F0
```

Attendu : `AlertContext.Create` → `GenericPool<AlertContext>` (`0x186AED6D0`) ;
`AlertEventCreator.Initialize` → `add_GameCreatedEvent` / `add_SimulationShutdownEvent`.

---

## 5. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _quest_types.txt
```

Attendu : `TOTAL 20 types, 0 absents de la documentation`.

---

## 6. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 7. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 20, 0 absent |
| comptage quêtes | `GetResultCount` `0x183DD6750` |
| pooling alerte | `0x183B24450` |
| abonnements | `0x183B220F0` |

---

## 8. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`05_recettes.md`](05_recettes.md)