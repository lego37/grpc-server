# 08 — Vérifications

**Rôle** : commandes reproductibles et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Attendu : hash consigné dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Liste et API des types

```powershell
python -u _abilities_types.py                 # 118 types
python -u _abilities_extract.py > _abilities_api.txt
```

Attendu : `118 types` ; `_abilities_api.txt` contient les champs `//Field offset`
et les signatures de méthodes.

---

## 3. Mapping `CastType` → caster

```powershell
python -u il2cpp_disasm.py 0x18379DF10 > _dis_ab_factory.txt
```

Attendu :

- `mov rdx,[r12]` ; `mov rax,[rdx+0x1C8]` (vtable `get_CastType`) ;
- `add eax,-2` ; `cmp eax,8` ; `ja` hors plage ;
- table de saut aux VA `0x18379E026`, `E089`, `E0D1`, `E125`, `E2DA`, `E35B`,
  `E3AF`, `E442`, `E449` ;
- `0x18379E442` = `xor eax,eax` (Passive → `null`) ;
- chaîne `"No Implementation for '{0}' Ability Caster"`.

---

## 4. Coût

```powershell
python -u il2cpp_disasm.py 0x183E6BB90 > _dis_ab_cost.txt
```

Attendu :

- `GetResourceCost(armyId)` ;
- `GetUint(0)` vs `cost+0x14` → `[r14]` ;
- `GetUint(4)` vs `cost+0x18` → `[r14+1]` ;
- `GetUint(0xC) - GetUint(8)` vs `GetSupplyCost(armyId)` → `[r14+2]` ;
- retour = `[r14] && [r14+1]`.

---

## 5. Charges / cooldown

```powershell
python -u il2cpp_disasm.py 0x183E5AE80 0x183E5ADB0 > _dis_ab_charge.txt
```

Attendu :

- `CanCast` : `GetFloat(+4) >= 1.0f` (`0x1864E44C8`) → `true` ;
  sinon `GetUint(+8) > 0` → `false` ; sinon `Mathf.Epsilon > pct` ;
- `GetCooldownRemainingPercentage` : 0 si `MaxCharges <= 0`, 0 si cooldown nul,
  0 si `MaxCharges <= CurrentCharges`, sinon `1 - fmod(CurrentCharges, 1)`.

---

## 6. Contraintes de ciblage (proto → config)

```powershell
python -u il2cpp_disasm.py 0x1837B5C70 0x183E72B10 > _dis_ab_target.txt
```

Attendu :

- `TargetAbilityConstraintConfig.FromProto` : `RequiredFilter`/`TargetFilter`
  via `LabelFilter.LoadFrom` (proto `+0x18` / `+0x20`), `Range = (float)proto+0x28 * 2^-32`
  (`0x1864E3F74`), `ActivatedArmyFilterType = proto+0x30` ;
- `TargetPriorityFilterConfig.FromProto` : liste de `TargetPriorityFilter`
  (appels `TargetPriorityFilter.FromProto` `0x183E72A00`).

---

## 7. Statuts

```powershell
python -u il2cpp_disasm.py 0x183DC18D0 0x1837AF680 > _dis_ab_status.txt
```

Attendu :

- `StatusEffect.ToProto` construit `StatusEffectConfig`
  (`key` 1, `lifetime` 2, `interruptOnAttack` 3, `modifierKeys` 4) ;
- `ApplyStatusEffectAbilityDefinition.ToProto` construit
  `ApplyStatusEffectsAbility` (`statusEffectKeys` 1).

---

## 8. Protobuf

```powershell
python -u _abilities_protos.py > _abilities_protos.txt
Select-String -Path _abilities_protos.u8.txt -Pattern "TargetAbilityConstraint|StatusEffectConfig|TargetPriorityFilter"
```

Attendu : 57 messages ; `TargetAbilityConstraint` (`RequiredFilter` 1,
`TargetFilter` 2, `Range` 3, `ActivatedArmyFilter` 5) ; `StatusEffectConfig`
(`Key` 1, `Lifetime` 2, `InterruptOnAttack` 3, `ModifierKeys` 4).

---

## 9. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _abilities_types.txt
```

Attendu : `TOTAL 118 types, 0 absents de la documentation`.

---

## 10. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py --root abilities
```

Attendu : `broken 0` ; `odd_fences 0`.

---

## 11. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 118, 0 absent |
| mapping CastType | 9 cas (2..10), Passive → `null` |
| cast non implémenté | `NotImplementedException` |
| `MetCost` | retour `primary && secondary` |
| `CanCast(charge)` | seuil `CurrentCharges >= 1.0f` |
| `Range` proto | `long` × `2^-32` |
| composite | LIFO, unité avant sol |
| protos | 57 messages |

---

## 12. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)
- [`../signals/08_verifications.md`](../signals/08_verifications.md)