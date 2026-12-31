# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire les types

```powershell
python -u _entityconfig_types.py                 # 89 types -> _entityconfig_types.txt
python -u _entityconfig_extract.py > _entityconfig_api.txt
python -u _entityconfig_table.py                 # -> _entityconfig_table.md
python -u _entityconfig_u8.py                    # conversions UTF-8
```

---

## 2. Prouver la conversion d'entité

```powershell
python -u il2cpp_disasm.py 0x183E6CB70 0x183E6DD90 0x183E6DDF0 0x183E6DE60 0x183E6DEE0 0x183E6F820 > _dis_entity_core.txt
```

Attendu :

- `FromProto` appelle `StaticTables.GetAbilityConfig` (`0x183E722D0`) et
  `AttackConfig.FromProto` (`0x1837AFAD0`) ;
- `GetAttributeValue` boucle sur `Attributes` (`+0x50`) et lit `value` (`+0x14`) ;
- `GlobalConfig.FromProto` appelle `GenericLabelFilter.FromProto` (`0x1817D11F0`)
  trois fois.

---

## 3. Prouver les prédicats et valeurs

```powershell
python -u _entity_pred_dis.py     # -> _dis_entity_pred.txt
```

Attendu (extraits) :

- `EntityConfigAlwaysFailsPredicate` : `xor al,al; ret` ;
- `EntityConfigHasLabelPredicate` : compare `_passCriteria` à 1
  (`RequireAllLabels`) ;
- `EntityConfigDoesSplashDamagePredicate` : cherche `AttributeType == 7`
  (`AttrSplashDamageRadius`) et renvoie `value > 0` ;
- `EntityConfigConditionalValueMultiplier` : `mulss xmm6, [rbx+0x18]` si le
  prédicat passe ;
- `EntityConfigPerSupplyValueModifier` : `divss xmm6, xmm1`.

---

## 4. Prouver la conversion globale

```powershell
python -u _dis_fixed.py 0x183DB25E0 0x500
```

Attendu : `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`),
`GlobalConfig()` (`0x183943CA0`), `TypeInfo:ProtocolUtil`, `TypeInfo:DeckConfig`,
`TypeInfo:GlobalOutOfCombat`.

---

## 5. Prouver les tables et clés

```powershell
python -u _dis_fixed.py 0x1818FD140 0x60   # IntKey.IsValid
python -u _dis_fixed.py 0x1818FC940 0x50   # IntKey.ToProto
python -u _dis_fixed.py 0x1818FE120 0x80   # IntTable.GetElementByID
python -u _dis_fixed.py 0x1818FDFA0 0xC0   # IntTable.RebuildFastLookup
python -u _dis_fixed.py 0x180856A30 0x20   # IntegerElement.OnDuplicateKeyFound
```

---

## 6. Reproduire une valeur calculée

```csharp
// DPS
float dps = new EntityConfigAttackDpsFieldValue().GetValue(entityConfig);

// portée d'attaque (AttackConfig.TargetAbilityConstraint.Range)
float range = new EntityConfigAttackRangeFieldValue().GetValue(entityConfig);

// attribut typé
float speed = new EntityConfigAttributeFieldValue
    { /* _attributeType = AttributeType.AttrSpeed */ }.GetValue(entityConfig);
```

## 7. Reproduire un prédicat

```csharp
var hasLabel = new EntityConfigHasLabelPredicate();
// _passCriteria = RequireAtLeastOneLabel (0) | RequireAllLabels (1)
// _labels = { ... }
bool ok = hasLabel.PassesCondition(entityConfig);
```

## 8. Reproduire un filtre de labels

```csharp
var filter = new LabelFilter();
filter.RequiredLabels = new[] { new IntKey<EntityLabel>(1) };
filter.ExcludedLabels = new[] { new IntKey<EntityLabel>(2) };
bool passes = filter.Passes(new IntKey<EntityLabel>(3));       // 0x1817D18A0
bool passesAll = filter.PassesFilter(new[] { new IntKey<EntityLabel>(1) }); // 0x1817D15E0
GamePb.LabelFilter proto = filter.ToProto();                   // 0x1817D10A0
filter.FromProto(proto);                                       // 0x1817D11F0
```

## 9. Reproduire la conversion globale

```csharp
var converter = ScriptableObject.CreateInstance<GlobalConfigToProto>();
converter.Inject(clientGlobalConfig);                 // hérité de BaseToProto
GamePb.GlobalConfig proto = converter.ToProto(globalConfigDefinition); // 0x183DB25E0
// puis côté client :
var runtime = new GlobalConfig();
runtime.FromProto(proto);                             // 0x183E6F820
```

## 10. Reproduire la conversion d'une entité

```csharp
var entity = new EntityConfig();
entity.FromProto(gamePbEntityConfig, staticGameData);  // 0x183E6CB70
float dmg = entity.GetAttributeValue(AttributeType.AttrDamage); // 0x183E6DD90
```

## 11. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _entityconfig_types.txt   # 89, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py                                               # odd_fences 0
```

---

## 12. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)
- [`12_conversion_config.md`](12_conversion_config.md)