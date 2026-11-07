# 10 — Assets et chargement

**Rôle** : où sont les assets de capacités, comment ils sont catalogués et
convertis en runtime.

---

## 1. Assets identifiés

Export : `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets`.

| Famille | Exemples | Preuve |
|---|---|---|
| Groupes | `AbilityGroupAttack`, `AbilityGroupMove`, `AbilityGroupBlink`, `AbilityGroupHoldPosition`, `AbilityGroupPlayerSpray`, `AbilityGroupSetup`, `AbilityGroupUpgrade*`, `AbilityGroup*Ping` (30+) | noms d'assets |
| Définitions | `AttackAbility`, `BuildExpansionAbility`, `CreateUnitFromDeckAbility_Slot0..3`, `EnterTargetAbility_Size_*`, `AttackAbility`... (~98 assets avec `_resourceCost`/`_charges`) | scan `_abilities_assets2.py` |
| Capacités d'unité | `UnitAbility_Gunbot_Overclock`, `UnitAbility_Missilebot_Overclock` (`_statusEffects`), `UnitAbility_Mortar_Siege`/`Unsiege` (`_setupTime`) | idem |
| Tables | `AbilityTable`, `AbilityPresentationTable`, `AbilityRepeatTimeTable`, `TargetPriorityFilterTable` | noms d'assets |
| Présentation | `AbilityButtonColor_NotEnoughResources`, `AbilityButtonIcon*` | noms d'assets |

Comptage (reproductible) : `python -u _abilities_assets2.py`.

> **Limite d'export** : le projet exporté utilise un **fileID de script
> partagé** pour l'assembly ; le comptage par `m_Script.fileID` est donc moins
> fiable que celui par **signature de champ** (`_castType`, `_resourceCost`,
> `_statusEffects`, `_deckSlot`, ...). Utiliser la signature.

---

## 2. Catalogue et indexation

- `AbilityTable` : catalogue des `AbilityDefinition` (clé `IntKey<Ability>`).
- `AbilityPresentationTable` : `IntKey<AbilityPresentationElement>` → icône et nom.
- `AbilityRepeatTimeTable` : `AbilityCastType` → `AbilityRepeatTimeElement`
  (`InitialDelay`, `RepeatCadence`).
- `StatusEffectTable` : `IntKey<StatusEffect>` → `StatusEffectDefinition`.
- `TargetPriorityFilterTable` : `TargetPriorityFilterType`.

Ces tables alimentent `StaticGameData` (indexé par `IntKey<T>`), utilisé par
`AbilityConfig.FromProto` et les casters.

---

## 3. Référencement

| Référence | Clé | Résolution |
|---|---|---|
| `IntKey<Ability>` | `Ability.Key` (`+0x34`) | `AbilityTable` |
| `IntKey<AbilityGroup>` | groupes de deck (`ActiveAbilityGroupTable`) | [`../deck_unite/`](../deck_unite/README.md) |
| `IntKey<StatusEffect>` | `ApplyStatusEffectAbilityDefinition._statusEffects` | `StatusEffectTable` |
| `IntKey<Modifier>` / `IntKey<AttackModifier>` | modificateurs appliqués | tables de config (LOT-08) |
| `IntKey<UnitType>` | unités construites/ciblées | `UnitDefinition` |
| `IntKey<ButtonElement>` / `IntKey<CursorElement>` | `AbilityGroup.ButtonVisual`, `CursorOverride` | tables UI |

**Propriété clé** : un asset ne référence **pas** un objet, mais un **`IntKey`**
(entier). C'est ce qui rend le catalogue sérialisable et comparable côté
serveur/simulation.

---

## 4. Chargement → runtime

```text
1. StaticGameData charge les tables (Addressables / GameData).
2. Pour chaque AbilityDefinition :
       AbilityConfig proto = definition.ToProto();       // oneof
3. AbilityConfig runtime = AbilityConfig.CreateAbilityByType(
       proto.AbilityCase, simulation);                   // 0x183E6B150
4. runtime.FromProto(proto, staticGameData);             // 0x183E6B810
5. Les casters lisent runtime (coûts, ciblage, charges).
```

`AbilityDefinitionToProto.ToProto(AbilityDefinition)` (`0x1837AF4D0`) est la
base ; chaque sous-classe remplit son champ oneof (ex.
`ApplyStatusEffectAbilityDefinition.ToProto` `0x1837AF680` →
`ApplyStatusEffectsAbility`).

---

## 5. Champs d'asset → proto (exemples)

| Asset | Champ | Proto |
|---|---|---|
| `AbilityDefinition` | `_resourceCost` `+0x20` | `AbilityConfig.resourceCost` (2) |
| `AbilityDefinition` | `_prerequisite` `+0x28` | `AbilityConfig.prerequisite` (3) |
| `AbilityDefinition` | `_charges` `+0x30` | `AbilityConfig.charges` (4) |
| `AbilityDefinition` | `_delayable` `+0x1D` | `AbilityConfig.delayable` (6) |
| `ApplyStatusEffectAbilityDefinition` | `_statusEffects` `+0x48` | `ApplyStatusEffectsAbility.statusEffectKeys` (1) |
| `BuildUnitFromDeckAbilityDefinition` | `_deckSlot` `+0x48` | `CreateUnitFromDeckAbility.deckSlot` (1) |
| `EnterTargetAbilityDefinition` | `_loadSize` `+0x50` | `EnterTargetAbility.loadSize` (1) |
| `LoadTargetAbilityDefinition` | `_loadCapacity` `+0x58` | `LoadTargetAbility.loadCapacity` (1) |
| `UnloadAbilityDefinition` | `_unloadRange`/`_unloadDelay` `+0x48`/`+0x4C` | `UnloadAbility.unloadRange` 1 / `unloadDelay` 2 |
| `SetupAbilityDefinition` | `_setupTime` `+0x48` | `SetupAbility.setupTime` (1) |
| `PerformActionAbilityDefinition` | `PerformTime`/`PerformArc`/`PerformActions` | `PerformActionAbility.performTime` 1 / `performArcHalfAngle` 2 / `performActions` 3 |
| `UpgradeTechBuildingAbilityDefinition` | `_building`/`_tier`/`_researchTime` | `UpgradeTechBuilding.techBuilding` 1 / `techTier` 3 / `researchTimeMs` 2 |
| `StatusEffectDefinition` | `_lifetime`/`_interruptOnAttack`/`_modifiers` | `StatusEffectConfig.lifetime` 2 / `interruptOnAttack` 3 / `modifierKeys` 4 |

---

## 6. Contraintes de chargement

- un asset = une classe de script (GUID `dd44eea2348736c5433002f2f1066f5a`) ;
- les valeurs numériques de durée sont en **entiers** dans le proto ;
- `Range` de ciblage est un `long` scalé (`2^-32`) côté proto ;
- l'absence de table (`StaticGameData` vide) empêche la résolution des
  `IntKey` → `GameData` est **obligatoire** (cf. `SimCreateWorld`).

---

## 7. Recette d'inventaire

```powershell
python -u _abilities_assets2.py            # comptage par signature
python -u _audit_asset_signatures.py       # familles connues
```

---

## 8. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`annexes/protos.md`](annexes/protos.md)
- [`../deck_unite/10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md)