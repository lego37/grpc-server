# 13 — Unités : `UnitDefinition` → prefab Addressables

**But** : résoudre les 64 `PrefabAsset` (GUID) des `UnitDefinition_*.asset`
vers leur entrée Addressables, avec le `UnitType` id. C'est la table qui
permet de retrouver le prefab visuel d'une unité à partir de sa définition.

**Niveau** : **prouvé** — assets exportés (`ripped_2026_2_0_0`) + tables
`_catalog_guid_addr.tsv` / `_catalog_guid_path.tsv` générées depuis
`Battle Aces_Data/StreamingAssets/aa/catalog.json`.

## 1. Méthode reproductible

```text
1. Pour chaque UnitDefinition_*.asset :
   - m_Name
   - UnitType._id
   - PrefabAsset.m_AssetGUID
2. Résoudre le GUID dans :
   - _catalog_guid_addr.tsv  (GUID -> adresse Addressables)
   - sinon _catalog_guid_path.tsv (GUID -> chemin d'asset)
3. Le prefab est chargé par Addressables à l'adresse/au chemin trouvé.
```

Résultat : **64/64** GUID résolus (63 par adresse, 1 par chemin).

## 2. Table complète

| `UnitDefinition` | `UnitType` id | GUID prefab | Résolution |
|---|---:|---|---|
| `UnitDefinition_AdvancedBlink` | 52 | `449a6b6db67eaab4f866b57161112504` | address `AdvancedBlink` |
| `UnitDefinition_Advancedbot` | 37 | `f3f1e27ad4d050643bc8652f58526b13` | address `AdvancedBot` |
| `UnitDefinition_AdvancedDestroyer` | 85 | `4b4e8c6cb1c718c4ab53ea8778b64b97` | address `AdvancedDestroyer` |
| `UnitDefinition_AdvancedMortar` | 69 | `97f660d6f5d5fe548b8dab24694c9193` | address `AdvancedMortar` |
| `UnitDefinition_AdvancedRecall` | 61 | `5b31e5ff2b64a484784a90030f90b4e3` | address `AdvancedRecall` |
| `UnitDefinition_AirBlockerUnit` | 88 | `6518516a5123cdd44859c655bdec3779` | address `BlockerUnit_Prefab` |
| `UnitDefinition_Airship` | 72 | `f2fc30a71ddb1264fa70bf55b8026349` | address `Airship` |
| `UnitDefinition_Artillery` | 49 | `aae9e24ccf3cc124886e70e46528acf7` | address `Artillery` |
| `UnitDefinition_Assaultbot` | 39 | `6f8a22ae6c827954ca91ed4dbe5056e4` | address `Assaultbot` |
| `UnitDefinition_Ballista` | 76 | `2d0cc971dac93ff409551ff03581c15b` | address `Ballista` |
| `UnitDefinition_Beetle` | 24 | `ccd894ba8b8cb1a46949da7dd7d08140` | address `Beetle` |
| `UnitDefinition_Behemoth` | 57 | `c7c689bed8cd6ec4794b01c134ebafc6` | address `Behemoth` |
| `UnitDefinition_Blaster` | 26 | `db6178802f23a2649922c8b1b5028ee8` | address `Blaster` |
| `UnitDefinition_Blink` | 42 | `16970e8a85da8614da64b805233d3d4b` | address `Blink` |
| `UnitDefinition_BlinkHunter` | 35 | `cb23e32f00b6cbc43b394bb1f402e889` | address `BlinkHunter` |
| `UnitDefinition_Bomber` | 8 | `fea2aecaa28174b4aa1506c28ee3667d` | address `Bomber` |
| `UnitDefinition_Bulwark` | 47 | `cf3c939b8d3466f448ecfa862e9914f0` | address `Bulwark` |
| `UnitDefinition_Butterfly` | 73 | `3e4f973ec5843724bbb0c521173f4a30` | address `Butterfly` |
| `UnitDefinition_Crab` | 75 | `a58393920d03b224b9a4ca0685632875` | address `Crab` |
| `UnitDefinition_Crossbow` | 84 | `2fcc481fc1852bc4690341c72995d6a7` | address `Crossbow` |
| `UnitDefinition_Crusader` | 17 | `a9ded5458d0ed194d9f1fab6a9f50fbc` | address `Crusader` |
| `UnitDefinition_Destroyer` | 58 | `f4633382adb6f314480b6360249c0315` | address `Destroyer` |
| `UnitDefinition_Dragonfly` | 11 | `d2958b83b3b0fba4a8c945fa1ce3219d` | address `Dragonfly` |
| `UnitDefinition_DragonFly_Missile` | 23 | `7a9d87b484db37548b99fb859147bf5a` | address `DragonflyMissile` |
| `UnitDefinition_ExpansionBuilt` | 18 | `0e81404ef4affc04697db5de4f1b6027` | address `ExpansionBuilt` |
| `UnitDefinition_ExpansionDormant` | 19 | `0e81404ef4affc04697db5de4f1b6027` | address `ExpansionBuilt` |
| `UnitDefinition_Falcon` | 13 | `abb3975999eb9dc4fb658ddf97739203` | address `Falcon` |
| `UnitDefinition_FlakTurret` | 53 | `a33d65aaeeda4484b9e7d34f8b0feccf` | address `FlakTurret` |
| `UnitDefinition_Gargantua` | 86 | `c51413bf816cc9e4f97bcad6361aa523` | address `Gargantua` |
| `UnitDefinition_GargantuaMissile` | 95 | `22a447ad30041e647895762ae61a7bfc` | address `GargantuaMissile` |
| `UnitDefinition_GroundBlockerUnit` | 89 | `6518516a5123cdd44859c655bdec3779` | address `BlockerUnit_Prefab` |
| `UnitDefinition_GuardianShield` | 105 | `597a794c69f01934d9f652c235cfa5c3` | address `GuardianShield_Prefab` |
| `UnitDefinition_Gunbot` | 1 | `4f5624a4407d02a48a3add7c1a3075d8` | address `Gunbot` |
| `UnitDefinition_HeavyBallista` | 77 | `8ae5e50c68d70354fb3078d0290d0504` | address `HeavyBallista` |
| `UnitDefinition_HeavyHunter` | 38 | `a2ac73561607a234283b8e3388fff4b0` | address `Hunter` |
| `UnitDefinition_HeavyHunter_Missile` | 99 | `2c23bf38a9c5a5943908a490db0a9bf7` | address `HeavyHunterMissile` |
| `UnitDefinition_Hornet` | 25 | `816d8d22f9517a84ea79e1cab3097813` | address `Hornet` |
| `UnitDefinition_HQ` | 3 | `82293aee6bdedcc45895322eef865db4` | address `HQSocket_1v1` |
| `UnitDefinition_Hunter` | 74 | `1983287fdd762f344b802cfae44cbeed` | path `Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab` |
| `UnitDefinition_Katbus` | 29 | `d194b579bfe1f8d468a1147cc613fb03` | address `Katbus` |
| `UnitDefinition_KingCrab` | 80 | `69251c476b2a3b14a970b5836d7ee2ad` | address `KingCrab` |
| `UnitDefinition_Knight` | 83 | `5b3731b4f49d20d49bf08b41e0969f70` | address `Knight` |
| `UnitDefinition_Kraken` | 48 | `924c399cdf0c43e4b9583319b07667d6` | address `Kraken` |
| `UnitDefinition_Locust` | 54 | `471e1bd16c38a2d4eb2e046d045b989c` | address `Locust` |
| `UnitDefinition_Mammoth` | 51 | `ed3e8a8406c156d41bf055d0bb878cb0` | address `Mammoth` |
| `UnitDefinition_MissileBot` | 6 | `834386b3e759a904693dd2cbf7391bfa` | address `Assets/RGame/Content/Units/Combat Units/MissileBot/MissileBot_Prefab.prefab` |
| `UnitDefinition_MissileOnestage` | 65 | `3ebdcfc2615bf094780b79c082490e11` | address `OneStageMissile` |
| `UnitDefinition_MissileTwoStage` | 10 | `9b56ad14abe087348b58b745df3b3b8c` | address `MissileBotMissile` |
| `UnitDefinition_Mortar` | 9 | `d20732393c5e4644686194993bb3b7b3` | address `Mortar` |
| `UnitDefinition_Predator` | 14 | `6cfe6928862931b40af5821b6ca08c07` | address `Predator` |
| `UnitDefinition_Recall` | 34 | `8f188e0011b350c44ad9b7c668fa2953` | address `Recall` |
| `UnitDefinition_RecallHunter` | 40 | `7447f5476d2705047811602d9d19897e` | address `RecallHunter` |
| `UnitDefinition_RecallShocker` | 68 | `4c8bdfeee65b39d488578a3a4036b383` | address `RecallShocker` |
| `UnitDefinition_Scorpion` | 27 | `9167e19831da8984db453dfc44946634` | address `Scorpion` |
| `UnitDefinition_Shade` | 12 | `40675354da4849940bcb69c9d16313b4` | address `Shade` |
| `UnitDefinition_Shocker` | 41 | `7924d4c7f1d11344a8c6b007a6ae5337` | address `Shocker` |
| `UnitDefinition_Sniper` | 32 | `83a619a1300b6cc4180e3a055ff8e794` | address `Sniper` |
| `UnitDefinition_Stinger` | 70 | `7c86b307cac7158439096e3dc4c5e649` | address `Stinger` |
| `UnitDefinition_SwiftShocker` | 64 | `4609fd9e45aa2094a90362c39538b340` | address `SwiftShocker` |
| `UnitDefinition_Turret` | 20 | `3152e99d91f11894c880b2acaacbb3c2` | address `Turret` |
| `UnitDefinition_Valkyrie` | 30 | `900f7a3263f19234a84db82693ef901e` | address `Valkyrie` |
| `UnitDefinition_ValkyrieMissile` | 96 | `d9eccbc93083f3744a3c25d718c8c625` | address `ValkyrieMissile` |
| `UnitDefinition_Wasp` | 2 | `9114386228af8ad4ba0d07ec72dc7c7d` | address `Wasp` |
| `UnitDefinition_Worker` | 7 | `33f439da12c43e047a8485c70fd40264` | address `Worker` |

## 3. Pièges

- **Le GUID n'est pas un `m_Script`** : c'est une `AssetReference` ; il se
  résout par le catalogue, pas par les `.meta` de l'export.
- **`HeavyHunter` (id 38) pointe vers `Hunter`** : prefab partagé, ce n'est
  pas une erreur.
- **`ExpansionBuilt` (18) et `ExpansionDormant` (19) partagent le même
  prefab** (`ExpansionBuilt`).
- **`AirBlockerUnit` (88) et `GroundBlockerUnit` (89) partagent
  `BlockerUnit_Prefab`.**
- Un GUID absent des deux tables serait une **référence morte** ; ici il
  n'y en a aucune.

## 4. Preuves

| Élément | Preuve |
|---|---|
| 64 `UnitDefinition` | fichiers `Assets/RGame/ScriptableObject/UnitDefinitions/UnitDefinition_*.asset` |
| `PrefabAsset` | champ `m_AssetGUID` de chaque asset |
| Résolution | `serveur/analysis/_catalog_guid_addr.tsv` et `_catalog_guid_path.tsv` |
| Catalogue source | `Battle Aces_Data/StreamingAssets/aa/catalog.json` |

Voir aussi : [`04_unites_et_donnees.md`](04_unites_et_donnees.md) (données
d'unité), [`08_echecs_et_pieges.md`](08_echecs_et_pieges.md) §3.5 (GUID).
