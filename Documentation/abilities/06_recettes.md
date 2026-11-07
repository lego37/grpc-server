# 06 — Recettes reproductibles

**Rôle** : commandes et patches exacts pour reproduire ou étendre le système.

Toutes les commandes partent de `E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier les types du lot

```powershell
python -u _abilities_types.py                 # fige _abilities_types.txt (118 types)
python -u _abilities_extract.py > _abilities_api.txt
python -u _abilities_protos.py > _abilities_protos.txt
python -u _abilities_table.py > _abilities_table.md
```

---

## 2. Reproduire le mapping `CastType` → caster

```powershell
python -u il2cpp_disasm.py 0x18379DF10 > _dis_ab_factory.txt
```

Lire : `mov rdx,[r12]` -> `[rdx+0x1C8]` (vtable `get_CastType`), `add eax,-2`,
`cmp eax,8`, `ja` hors plage, puis `jmp` via la table à `0x18379E538`
(9 entrées). Chaque bloc construit un caster concret.

Table reproductible (CastType → caster) :

| CastType | VA du bloc | Caster |
|---:|---|---|
| 2 | `0x18379E026` | `InstantAbilityCaster` (`0x1837A1CC0`) |
| 3 | `0x18379E089` | `TargetUnitAbilityCaster` (`0x1837AB570`) |
| 4 | `0x18379E0D1` | `TargetGroundAbilityCaster` (`0x1837AA430`) |
| 5 | `0x18379E125` | `CompositeAbilityCaster` + ground + unit |
| 6 | `0x18379E2DA` | `PlaceUnitAbilityCaster` (`0x1837A2F00`) |
| 7 | `0x18379E35B` | `PingGroundCaster` (`0x1837A2470`) |
| 8 | `0x18379E3AF` | `SprayGroundCaster` (`0x1837A8B00`) |
| 9 | `0x18379E442` | `null` (Passive) |
| 10 | `0x18379E449` | `PingInstantCaster` (`0x1837A2980`) |

---

## 3. Reproduire le calcul de coût

```powershell
python -u il2cpp_disasm.py 0x183E6BB90 > _dis_ab_cost.txt
```

Algorithme `MetCost(resources, armyId, out result)` :

```text
cost = GetResourceCost(armyId)
result.HasEnoughPrimaryResource   = resources[0]   >= cost.primary    // +0x14
result.HasEnoughSecondaryResource = resources[4]   >= cost.secondary  // +0x18
supplyAvailable = resources[0xC] - resources[8]
result.HasEnoughSupply = supplyAvailable >= GetSupplyCost(armyId)     // +0x1C result
return HasEnoughPrimaryResource && HasEnoughSecondaryResource         // supply NON incluse
```

---

## 4. Reproduire `CanCast(SimAbilityCharge)`

```powershell
python -u il2cpp_disasm.py 0x183E5AE80 0x183E5ADB0 > _dis_ab_charge.txt
```

```text
CanCast(charge):
    if flatbuf(charge).CurrentCharges >= 1.0f: return true
    if flatbuf(charge).MaxCharges > 0:         return false
    return Mathf.Epsilon > GetCooldownRemainingPercentage(charge)
```

`SimAbilityCharge` (flatbuffer) : `AbilityId` (+0), `CurrentCharges` (+4),
`MaxCharges` (+8), `AvailableRecharges` (+12), `Cooldown` (+16).

---

## 5. Écrire un caster (reconstruction)

```csharp
public sealed class MyAbilityCaster : AbilityCaster
{
    public MyAbilityCaster(AbilityGroup group, CursorManager cursor, Simulation sim)
        : base(group, cursor) { }

    public override bool CanTargetUnits => false;

    public override CasterInputResult ProcessMapInput(
        UnitSelectionSet selection, Vector3 position, bool previewOnly)
    {
        // 1) valider, 2) construire la commande
        var command = new ExecuteTargetGroundCommand(
            castersByType, position, MapPerspective, QueueCast);
        return new CasterInputResult(command, AbilityGroup, continueCasting: false);
    }

    public override CasterInputResult ProcessPointerInput(
        UnitSelectionSet selection, Vector2 position, bool previewOnly)
        => default;
}
```

Brancher dans `InstantiateCasterForAbility` : ajouter un `case` pour le nouveau
`AbilityCastType`.

---

## 6. Écrire une aptitude spécialisée

```csharp
[CreateAssetMenu(menuName = "Scriptable Objects/Abilities/My Ability",
                 order = 100)]
public sealed class MyAbilityDefinition : AbilityDefinition
{
    [SerializeField] private float _myParam;
    public override AbilityConfig ToProto()
    {
        var cfg = base.ToProto();
        cfg.MyAbility = new MyAbility { /* ... */ };
        return cfg;
    }
}
```

Puis, côté runtime, une classe `MyAbilityConfig : AbilityConfig` et un `case`
dans `AbilityConfig.CreateAbilityByType`.

---

## 7. Vérifier un asset et son proto

```powershell
# 1) signature de la classe d'asset
python -u _audit_asset_signatures.py --class AttackAbilityDefinition

# 2) presence du type dans le binaire
python -u find_group.py "AttackAbilityDefinition" | Select-String "ToProto"

# 3) champs proto attendus
Select-String -Path _abilities_protos.u8.txt -Pattern "AttackAbility"
```

---

## 8. Vérifications de la documentation

```powershell
python -u _audit_roadmap_types.py --types-file _abilities_types.txt   # 118, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py --root abilities                          # odd_fences 0
```

---

## 9. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`fonctions/02_caster_factory.md`](fonctions/02_caster_factory.md)
- [`08_verifications.md`](08_verifications.md)