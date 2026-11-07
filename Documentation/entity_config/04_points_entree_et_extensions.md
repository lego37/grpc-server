# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre la couche de données.

---

## 1. Lire une valeur calculée

```csharp
float dps       = new EntityConfigAttackDpsFieldValue().GetValue(entityConfig);
float portee    = new EntityConfigAttackRangeFieldValue().GetValue(entityConfig);
float vitesse   = new EntityConfigAttributeFieldValue { AttributeType = AttributeType.AttrSpeed }
                      .GetValue(entityConfig);
// ou directement, sans passer par un calculateur :
float dmg = entityConfig.GetAttributeValue(AttributeType.AttrDamage);   // 0x183E6DD90
bool ok   = entityConfig.TryGetAttributeValue(AttributeType.AttrHealth, out var hp); // 0x183E6DDF0
```

## 2. Tester un prédicat

```csharp
bool passes = predicate.PassesCondition(entityConfig);   // IEntityConfigPredicate
bool okSlot = entityConfig.IsValidInBuildReleaseForSlot(DeckSlotFlags.DeckSlotCore);
                                                                             // 0x183E6DE60
```

## 3. Ajouter une valeur calculée

Implémenter `IEntityConfigFieldValueCalculator` :

```csharp
public sealed class MyFieldValue : IEntityConfigFieldValueCalculator
{
    public float GetValue(EntityConfig entityConfig)
        => entityConfig.GetAttributeValue(AttributeType.AttrRegen)
           * entityConfig.GetAttributeValue(AttributeType.AttrHealth);
}
```

Puis la référencer dans la définition de tooltip/pool qui la consomme
(elles sérialisent `[SerializeReference] IEntityConfigFieldValueCalculator`).

## 4. Ajouter un prédicat

Implémenter `IEntityConfigPredicate` :

```csharp
public sealed class MyPredicate : IEntityConfigPredicate
{
    [SerializeField] private IntKey<EntityLabel>[] _labels;
    [SerializeField] private PassCriteria _passCriteria;

    public bool PassesCondition(EntityConfig entityConfig)
        => entityConfig.LabelSet.Passes(...);   // voir LabelFilter
}
```

Puis l'ajouter à `EntityConfigPredicateTable` :

```csharp
var table = ScriptableObject.CreateInstance<EntityConfigPredicateTable>();
var element = new EntityConfigPredicateElement { Name = "My Predicate", Predicate = new MyPredicate() };
// `IntegerElement` assigne _id (voir 11_tables_et_integer_element.md)
```

## 5. Ajouter un modificateur

```csharp
public sealed class MyValueModifier : IEntityConfigValueModifier
{
    public float ModifyValue(EntityConfig e, float value) => value + 1f;
}

public sealed class MyRangeModifier : IEntityConfigRangeModifier
{
    public int ModifyRange(EntityConfig e, int range) => range + 2;
}
```

## 6. Ajouter un attribut

1. ajouter la valeur à `GamePb.AttributeType` (enum **généré** : à faire dans le
   schéma proto, pas à la main) ;
2. côté runtime, l'attribut est porté par `GameAttribute` (`_type`@`0x10`,
   `_value`@`0x14`) dans `EntityConfig.Attributes` ;
3. `GetAttributeValue` / `EntityConfigAttributeFieldValue` le liront
   automatiquement.

> Modifier `GamePb.AttributeType` « à la main » casserait l'alignement
> protobuf : les valeurs passent par `MergeFrom`/`WriteTo`.

## 7. Ajouter une définition transverse

1. créer un `ScriptableObject` (souvent héritant d'une base `*ManagementConfig`
   ou d'un conteneur d'items) ;
2. exposer les champs sérialisés (`IntKey<>`, `LocalizedString`, `Reward`,
   `UncappedDateTime`, `Deck`, ...) ;
3. implémenter `ToProto()` (ou `ToProto(ServiceDataConfig)`) vers le message
   `GamePb` correspondant ;
4. l'enregistrer dans le conteneur parent (`ServiceDataConfigDefinition`,
   `ProgressionManagementConfigDefinition`, ...).

Modèle :

```csharp
public sealed class MyDefinition : ScriptableObject
{
    [SerializeField] private IntKey<UnitType>[] _units;

    public MyConfig ToProto(ServiceDataConfig serviceConfig)
        => new MyConfig { /* ... */ };   // 1 champ proto par champ runtime
}
```

## 8. Ajouter un convertisseur

```csharp
public sealed class MyToProto : BaseToProto<MyDefinition, GamePb.MyConfig>
{
    public override void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }
    public override void UpdateDynamicConfig(DynamicGameConfig gameConfig,
        FrontServerIntegration server, Cosmetics cosmetics) { }

    protected override GamePb.MyConfig ToProto(MyDefinition source)
        => new GamePb.MyConfig { /* mapping */ };
}
```

Puis l'enregistrer dans `GameDataConverter` (champ `IToProtoConverter`).

Surcharger un convertisseur existant (patch) :

```csharp
public sealed class MyOverride : OverrideToProto<MyDefinition, GamePb.MyConfig>
{
    [SerializeReference] protected IToProtoConverter _baseConverter;  // base
    public int MyOverrideValue;
    protected override GamePb.MyConfig ToProto(MyDefinition source)
    {
        var cfg = (GamePb.MyConfig)_baseConverter.ToProto(source);
        cfg.Value = MyOverrideValue;
        return cfg;
    }
}
```

## 9. Étendre `EntityConfig`

- **champ proto** : ajouter le champ dans le schéma protobuf puis regénérer
  `GamePb.EntityConfig` ; le runtime doit le lire dans `EntityConfig.FromProto`
  (`0x183E6CB70`) ;
- **champ runtime seul** (calculé/cache) : l'ajouter au runtime, sans toucher au
  proto.

## 10. Ne pas faire

- sérialiser un `IntKey<>` sans charger la table (le nom devient
  `[Invalid Key {0}]`) ;
- traiter `GamePb.*` comme la source runtime (c'est un DTO) ;
- copier un champ temps sans `GameTimeConversion.FloatTimeToFixed64Time`
  (mauvaise échelle) ;
- instancier un `GenericLabelFilter` avant `StaticTables` (résolution des
  labels impossible) ;
- supposer que `GetAttributeValue` renvoie `-1` : il renvoie `0`.

---

## 11. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)
- [`12_conversion_config.md`](12_conversion_config.md)