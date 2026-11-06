# 08 — Matériaux et propriétés de shader

**Rôle** : documenter les VFX qui modifient des matériaux : tweens de
propriétés de shader, échanges de matériaux (swaps) et matériaux hologramme.

Preuves : `MaterialPropertyEffectComponent.cs`,
`MaterialPropertyEffectEventConfig.cs`, `MaterialSwapEventConfig.cs`,
`MaterialPropertyTween.cs`, `MaterialPropertyTweenDefinition.cs`,
`MaterialPropertyName.cs`, `Render3DUnitConfig.cs`, VA `0x183BDDE90`
(`MaterialSwapEventConfig.Trigger`), `0x183BAF280` (`ChangeMaterials`).

---

## 1. `MaterialPropertyEffectComponent`

```csharp
public class MaterialPropertyEffectComponent : MonoBehaviour,
    IInjectGameDependencies, IInjectEventOwner, IReleaseHandler, IArmyColorsHandler
{
    private static MaterialPropertyType[] MaterialPropertyTypes;

    private IReadOnlyList<Renderer> ActiveRenderers { get; set; }        // +0x20
    private ActiveRendererMaterialState[] _activeRenderersState;         // +0x28
    private Dictionary<int, MaterialPropertyType> _modifiedShaderProperties; // +0x30
    private IEventOwner _eventOwner;                                     // +0x38
    private SignalRouter _signalRouter;                                  // +0x40
    private SharedMaterialInstanceCollectionOwner _sharedMaterialInstanceOwner; // +0x48
    private IMaterialInstancePool _materialInstancePool;                 // +0x50

    public void BuildLocalDataCache();
    public void ApplyMaterialProperty(PlaybackData playback);
    public void SetFloatMaterialShaderParam(IntKey<MaterialPropertyName> key, float value);
    public void SetColorMaterialShaderParam(IntKey<MaterialPropertyName> key, Color value);
    public void StopMaterialProperty(MaterialPropertyTweenDefinition tween);
    public void ChangeMaterials(TransformMaterialSwap[] swaps);
    public void AssignCustomMaterials(CustomMaterialSwap[] swaps, HashSet<string> exclude);
    public void ResetShaderParams();
    public void ResetToDefaultMaterials();
    public void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColorsKey);
}
```

`ActiveRendererMaterialState` (imbriqué) :

```csharp
private class ActiveRendererMaterialState
{
    private readonly Renderer Renderer;                 // +0x10
    private readonly Material DefaultSharedMaterial;    // +0x18
    private readonly IntKey<TransformLabel> TransformLabel; // +0x20
    public Material CurrentSharedMaterial;              // +0x28
    public PoolObject<Material> CurrentMaterialInstance; // +0x30
    public AssetReferenceT<Material> LastRequestedMaterialAsset; // +0x40
    public CosmeticArmyColors PreviousArmyColors;       // +0x48

    public Material InstanceMaterial(SharedMaterialInstanceCollectionOwner owner);
    public void ResetToSharedMaterial(SharedMaterialInstanceCollectionOwner owner);
    public void UpdateCurrentMaterial(Material shared, PoolObject<Material> instance);
}
```

- `BuildLocalDataCache` collecte les `Renderer` enfants et leur matériau
  partagé par défaut ;
- les **instances** de matériau sont poolées via `IMaterialInstancePool` ;
- `_modifiedShaderProperties` mémorise les propriétés modifiées pour pouvoir
  les réinitialiser.

---

## 2. `MaterialPropertyEffectEventConfig`

```csharp
[DisplayName("Change Shader Property")]
public class MaterialPropertyEffectEventConfig : LoopEventData<MaterialPropertyEffectEventConfig>
{
    public IntKey<MaterialPropertyTween> MaterialProperty; // +0x18
    [SerializeReference] public IDuration Duration;        // +0x20
    public bool StretchToFit;                              // +0x28
}
```

`IDuration` :

```csharp
public interface IDuration { Nullable<float> GetDuration(EventContext ctx); }
```

Implémentations : `InfiniteDuration`, `FixedDuration` (via
`MaterialPropertyTweenDefinition.FixedDuration`).

### 2.1 `MaterialPropertyTweenDefinition`

```csharp
[CreateAssetMenu(fileName = "MaterialPropertyTweenDefinition", ...)]
public class MaterialPropertyTweenDefinition : ScriptableObject
{
    private IntKey<MaterialPropertyName> _name; // +0x18
    private AnimationCurve _curve;              // +0x20
    [SerializeReference] public IMaterialMetaValue Value; // +0x28
    public float InterpolateValue(float progress);
}
```

`MaterialPropertyName.PropertyId` = `Shader.PropertyToID(_name)` (caché).

---

## 3. `MaterialSwapEventConfig`

```csharp
[DisplayName("Material Swap")]
public class MaterialSwapEventConfig : UnitEventData
{
    public FactionConfig[] FactionConfigs;   // +0x18

    public class FactionConfig
    {
        public IntKey<FactionType> Faction;      // +0x10
        public TransformMaterialSwap[] MaterialSwaps; // +0x18
    }

    public class TransformMaterialSwap
    {
        public IntKey<TransformLabel> TransformLabel; // +0x10
        public AssetReferenceT<Material> MaterialReference; // +0x18
    }
}
```

`Trigger` (`0x183BDDE90`) : récupère
`IEventOwner.MaterialPropertyEffectComponent`, choisit la `FactionConfig` de
l'armée, puis appelle `ChangeMaterials(swaps)` (`0x183BAF280`) et
`ChangeRendererMaterial` (`0x183BAF680`).

---

## 4. Matériaux hologramme (`Render3DUnitConfig`)

```csharp
public class Render3DUnitConfig : ScriptableObject
{
    public class CustomMaterialSwap
    {
        public Material CustomMaterial;              // +0x10
        public IntKey<TransformLabel> TransformLabel; // +0x18
    }

    private int Layer;                              // +0x18
    private uint RenderingLayerMask;                // +0x1C
    private IntKey<PresentationLabel> PresentationLabel; // +0x20
    private IntKey<TransformLabel>[] HideLabels;    // +0x28
    public Vector3 Rotation3DUIEnabled;             // +0x30
    public Vector3 Rotation3DUIDisabled;            // +0x3C
    private CustomMaterialSwap[] HologramMaterialSwaps; // +0x48
    private string[] _excludeCopyMaterialProperties; // +0x50
    public HashSet<string> ExcludeCopyMaterialPropertySet;
}
```

Utilisé par l'aperçu 3D UI (voir
[`../deck_unite/08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md)) :
`AssignCustomMaterials(HologramMaterialSwaps, exclude)` remplace les matériaux
des `TransformLabel` ciblés, sans copier les propriétés exclues.

---

## 5. Flux

```text
MaterialPropertyEffectEventConfig.Trigger
  -> MaterialPropertyEffectComponent.ApplyMaterialProperty(playback)
       -> SetFloat/SetColor sur le matériau
       -> tween via AnimationCurve + IDuration

MaterialSwapEventConfig.Trigger
  -> MaterialPropertyEffectComponent.ChangeMaterials(swaps)
       -> ChangeRendererMaterial(state, material)
            -> AssetReference charge le matériau
            -> InstanceMaterial / UpdateCurrentMaterial
```

---

## 6. Recette

```csharp
// tween d'émission
var tween = new MaterialPropertyTweenDefinition {
    _name = emissionKey,
    _curve = AnimationCurve.EaseInOut(0, 0, 1, 1),
    Value = new FloatMetaValue(0f, 8f),
};

var evt = new MaterialPropertyEffectEventConfig {
    MaterialProperty = tweenKey,
    Duration = new FixedDuration(0.35f),
    StretchToFit = true,
};
```

Pour un **swap** :

```csharp
new MaterialSwapEventConfig {
    FactionConfigs = new[] {
        new FactionConfig {
            Faction = factionKey,
            MaterialSwaps = new[] {
                new TransformMaterialSwap { TransformLabel = engineLabel,
                                            MaterialReference = engineMat },
            },
        },
    },
};
```

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| modifier `renderer.sharedMaterial` | utiliser `MaterialPropertyEffectComponent` |
| oublier `ResetShaderParams` | propriété figée |
| swap = texture | c'est un **matériau** (AssetReference) |
| `MaterialPropertyName` = chaîne | table → `PropertyId` caché |
| tween sans `Duration` | durée infinie |
| copier toutes les propriétés | `ExcludeCopyMaterialPropertySet` |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183BDDE90 0x183BAF280 0x183BAF680
Select-String -Path names_index.tsv -Pattern 'MaterialPropertyEffectComponent\.'
```

Voir aussi : [03_evenements_et_eventowner.md](03_evenements_et_eventowner.md),
[`../deck_unite/08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md).