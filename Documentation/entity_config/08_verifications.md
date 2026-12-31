# 08 — Vérifications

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
python -u _entityconfig_types.py     # 89 types
python -u _entityconfig_extract.py > _entityconfig_api.txt
```

Attendu : `89 types` ; API contenant `EntityConfig`, `GlobalConfig*`,
`IntegerElement`, `IntKey`, `IntTable`, `LabelFilter`, `*ToProto`,
`IEntityConfig*`.

---

## 3. `FromProto` = point d'entrée

```powershell
python -u il2cpp_disasm.py 0x183E6CB70 > _dis_entity_fromproto.txt
```

Attendu : `StaticTables.GetAbilityConfig` (`0x183E722D0`),
`AttackConfig.FromProto` (`0x1837AFAD0`), `TypeInfo:SparseSet`,
`"unit type id {0} not found - perhaps mainline server has a new version?..."`.

---

## 4. Attributs

```powershell
python -u _dis_fixed.py 0x183E6DD90 0x60
python -u _dis_fixed.py 0x183E6DDF0 0x70
```

Attendu : boucle sur `[rcx+0x50]` (`Attributes`), comparaison `[rdx+0x10]` au
type demandé, retour de `[rdx+0x14]` ; `0` (`xorps`) si absent.

---

## 5. Prédicats et valeurs

```powershell
python -u _entity_pred_dis.py
```

Attendu : `xor al,al; ret` (always-fails), `cmp dword ptr [rcx+0x10], 1`
(`PassCriteria`), `cmp dword ptr [rdx+0x10], 7` (`AttrSplashDamageRadius`),
`mulss xmm6, [rbx+0x18]` (conditionnel), `divss xmm6, xmm1` (supply).

---

## 6. Tables et clés

```powershell
python -u _dis_fixed.py 0x180856A30 0x20   # OnDuplicateKeyFound : [rcx+0x14] = newKey
python -u _dis_fixed.py 0x18090FD60 0x20   # get_IsMarkedForEdit : byte [rcx+0x10]
python -u _dis_fixed.py 0x1818FE120 0x80   # IntTable.GetElementByID : _fastLookUp + _elements
```

---

## 7. Filtres de labels

```powershell
python -u _dis_fixed.py 0x1817D17C0 0xE0   # PassesFilter(set)
python -u _dis_fixed.py 0x1817D15E0 0x1C0  # PassesFilter(array)
```

Attendu : `TypeInfo:IReadOnlySet<uint>` ; deux passes (requis puis exclus),
`sete al` sur l'exclusion.

---

## 8. Conversion globale

```powershell
python -u _dis_fixed.py 0x183DB25E0 0x500
```

Attendu : `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`),
`TypeInfo:ProtocolUtil`, `TypeInfo:DeckConfig`, `TypeInfo:GlobalOutOfCombat`,
`GlobalConfig()` (`0x183943CA0`).

---

## 9. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _entityconfig_types.txt
```

Attendu : `TOTAL 89 types, 0 absents de la documentation`.

---

## 10. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 11. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 89, 0 absent |
| `FromProto` | `StaticTables.GetAbilityConfig` + `AttackConfig.FromProto` |
| attributs | `Attributes[]`, `0` si absent |
| prédicats | always-fails = false ; splash = radius > 0 |
| tables | `_id` `uint`, `_fastLookUp`, `InvalidKeyId`/`CustomKeyId` |
| labels | requis tous inclus, exclus aucun |
| conversion | temps float → fixed64 |

---

## 12. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)