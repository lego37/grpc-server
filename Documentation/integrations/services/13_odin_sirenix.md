# Attributs Odin (Sirenix)

**Identité** : `Uncapped.OdinInspector.{CaptureParentValuesAttribute,
DisableCustomValueDrawerAttribute, HexNumericAttribute,
HideColorEyeDropperAttribute, ShowTranslationAttribute,
ToggleButtonsAttribute, TypeFilterAttributeExtensions}` +
`Uncapped.OdinInspector.PreviewCosmeticEditorAssetReferenceAttribute`
(`RGame.dll`) — **prouvé**.
**Sources** : `DiffableCs/RGame.OdinInspector.Attributes/Uncapped/OdinInspector/*.cs`,
`DiffableCs/RGame/Uncapped/OdinInspector/*.cs` ; `_integ_dis_misc.u8.txt`.

## 1. Rôle et frontière

Étendre l'**inspecteur Odin** (Sirenix) : affichage hexadécimal, boutons
True/False, traduction, filtrage de types, aperçu de cosmétique. **Tous** sont
`[Conditional("UNITY_EDITOR")]` : aucun effet dans le build joueur.

## 2. Cartographie

| Attribut | `AttributeUsage` | Champs |
|---|---|---|
| `CaptureParentValuesAttribute` | 384 (Field=256\|Property=128) | — |
| `DisableCustomValueDrawerAttribute` | 384 | — |
| `HexNumericAttribute` | 384, `[IncludeMyAttributes]` | — |
| `HideColorEyeDropperAttribute` | `All = 32767` | — |
| `ShowTranslationAttribute` | 384, `[IncludeMyAttributes]` | — |
| `ToggleButtonsAttribute` | 384 | 11 propriétés auto (`TrueText`, `FalseText`, `TrueTooltip`, `FalseTooltip`, `TrueIcon`, `FalseIcon`, `TrueColor`, `FalseColor`, `SizeCompensation`, `AlwaysDrawAsActive`, `SingleButton`) |
| `TypeFilterAttributeExtensions` | static | — |
| `PreviewCosmeticEditorAssetReferenceAttribute` | 384, `[IncludeMyAttributes]` | — |

## 3. Flux d'exécution

Tous sont des **attributs** : ils n'ont pas de flux runtime. Leur comportement
est porté par les **processors/drawers Odin** (DLL éditeur non exportée).

`ToggleButtonsAttribute` (0x183AF25D0) stocke ses 11 paramètres :

```csharp
public ToggleButtonsAttribute(
    string trueText = "Yes", string falseText = "No", bool singleButton = false,
    float sizeCompensation = 1, string trueTooltip = "", string falseTooltip = "",
    string trueColor = "", string falseColor = "", string trueIcon = "",
    string falseIcon = "", bool alwaysDrawAsActive = false)
```

## 4. Dépendances

| Attribut | Dépend de |
|---|---|
| `HexNumeric`, `ToggleButtons`, `ShowTranslation`, `CaptureParentValues`, `DisableCustomValueDrawer`, `PreviewCosmeticEditorAssetReference` | `Sirenix.OdinInspector` (éditeur) |
| `TypeFilterAttributeExtensions` | `Sirenix.OdinInspector` (filtres de types) |
| `HideColorEyeDropper` | Odin (drawer couleur) |

## 5. Points d'entrée

Poser l'attribut sur un champ/propriété sérialisé :

```csharp
[HexNumeric]                 public int mask;
[ToggleButtons]              public bool enabled;
[ShowTranslation]            public LocalizedString label;
[HideColorEyeDropper]        public Color tint;
[CaptureParentValues]        public SomeSettings settings;
[DisableCustomValueDrawer]   public int rawValue;
[PreviewCosmeticEditorAssetReference] public AssetReferenceT<Mesh> mesh;
```

## 6. Contraintes

- `[Conditional("UNITY_EDITOR")]` : les attributs **disparaissent** du build ;
  ne jamais les utiliser pour un comportement runtime.
- Un attribut sans drawer/processor Odin est **ignoré** silencieusement.
- `ToggleButtonsAttribute` : 11 paramètres nommés ; `singleButton` change le
  rendu ; `alwaysDrawAsActive` force l'état actif.
- `AttributeUsage(384)` = `Field | Property` ; `HideColorEyeDropper` s'applique
  à `All` (32767).

## 7. Exemples techniques

```csharp
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
[Conditional("UNITY_EDITOR")]
[IncludeMyAttributes]
public sealed class ShowTranslationAttribute : Attribute { }
```

## 8. Recettes

```powershell
python -u find_group.py "OdinInspector"
python -u _utils_summarize.py _integ_dis_misc.u8.txt 0x183AF25D0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 8 attributs `[Conditional("UNITY_EDITOR")]` | observé | stubs + `AttributeUsage` |
| `ToggleButtonsAttribute` a 11 paramètres | prouvé | 0x183AF25D0 (constructeur 11 args) + 11 getters |
| `PreviewCosmeticEditorAssetReference` est dans `RGame.dll` | observé | chemin source |

**État** : complet.