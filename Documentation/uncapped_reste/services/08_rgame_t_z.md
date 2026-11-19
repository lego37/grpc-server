# RGame (T–Z) — types `Uncapped` restants

**Identité** : 35 type(s) — **observé** (stubs `DiffableCs`, `il2cpp.json`).
**Sources** : `DiffableCs/<assembly>/Uncapped/*.cs` ; `serveur/analysis/_lot23_inventory.json`.

Chaque entrée donne la **déclaration exacte**, les champs (offset) et les membres : c'est le contrat pour écrire du code. La « nature » est *observée* (nom + membres) ; aucun comportement n'est affirmé sans désassemblage.

| Type | Nature | Usage |
|---|---|---|
| `TextureShaderParam` | classe dérivant de `ShaderParam` | compilé (`RGame.dll/Uncapped/TextureShaderParam`) |
| `TextUtil` | classe statique d'utilitaires (11 membre(s)) | compilé (`RGame.dll/Uncapped/TextUtil`) |
| `TraitsFilter` | énumération (3 valeur(s)) | cité par 1 fichier(s) de jeu |
| `TransitionEventContext` | classe dérivant de `IContextData` | compilé (`RGame.dll/Uncapped/TransitionEventContext`) |
| `TutorialBotMatchScreenModel` | classe (1 champ(s), 1 membre(s)) | cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/TutorialBotMatchScreenModel`) |
| `TutorialTipGroupRuntime` | classe (2 champ(s), 1 membre(s)) | cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/TutorialTipGroupRuntime`) |
| `UIAnimatorAudioType` | classe dérivant de `IntegerElement<UIAnimatorAudioType, UIAnimatorAudioTable>` | cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UIAnimatorAudioType`) |
| `UiBloomSettingsManager` | composant `MonoBehaviour` (1 champ(s) sérialisé(s)) | compilé (`RGame.dll/Uncapped/UiBloomSettingsManager`) |
| `UIButtonHighlightBehaviour` | classe dérivant de `UIHighlightBehaviour` | compilé (`RGame.dll/Uncapped/UIButtonHighlightBehaviour`) |
| `UICameraTargetControllable` | classe dérivant de `Controllable<UICameraTargetControlContext>, ICreateHandler` | cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UICameraTargetControllable`) |
| `UIConcedePopup` | composant `MonoBehaviour` (8 champ(s) sérialisé(s)) | cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UIConcedePopup`) |
| `UIEventHandler` | composant `MonoBehaviour` (2 champ(s) sérialisé(s)) | compilé (`RGame.dll/Uncapped/UIEventHandler`) |
| `UIFTUERewardsScreen` | classe dérivant de `UIObject` | compilé (`RGame.dll/Uncapped/UIFTUERewardsScreen`) |
| `UIHoverBehaviour` | classe dérivant de `MonoEventProvider, IHoverBehaviour` | compilé (`RGame.dll/Uncapped/UIHoverBehaviour`) |
| `UISelectBehaviour` | classe dérivant de `MonoEventProvider` | cité par 1 fichier(s) de jeu |
| `UITriggerableBehaviour` | classe dérivant de `MonoEventProvider` | compilé (`RGame.dll/Uncapped/UITriggerableBehaviour`) |
| `UnitDeathDuration` | classe dérivant de `IDuration` | compilé (`RGame.dll/Uncapped/UnitDeathDuration`) |
| `UnitMetaData` | classe (0 champ(s), 1 membre(s)) | cité par 4 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UnitMetaData`) |
| `UnitPoolAllocator` | classe dérivant de `IPoolAllocator<UnitPool>` | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `UnitProgressBarConfig` | classe (11 champ(s), 9 membre(s)) | cité par 3 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UnitProgressBarConfig`) |
| `UnitResourceEventArgs` | structure de données (0 champ(s), 3 membre(s)) | cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UnitResourceEventArgs`) |
| `UnitTypeFilter` | structure de données (0 champ(s), 1 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `UnloadEvent` | classe dérivant de `MulticastDelegate` | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `UnloadEventChannelSO` | classe dérivant de `DescriptionBaseSO` | compilé (`RGame.dll/Uncapped/UnloadEventChannelSO`) |
| `Vector4Param` | classe dérivant de `BaseColorParam` | compilé (`RGame.dll/Uncapped/Vector4Param`) |
| `VFXColliderID` | énumération (3 valeur(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `VoidEventChannelSO` | classe dérivant de `DescriptionBaseSO` | compilé (`RGame.dll/Uncapped/VoidEventChannelSO`) |
| `WaypointObjectType` | énumération (2 valeur(s)) | cité par 1 fichier(s) de jeu |
| `WaypointPool` | classe dérivant de `Pool<GameObject>` | cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WaypointPool`) |
| `WaypointPoolAllocator` | classe dérivant de `IPoolAllocator<WaypointPool>` | compilé (`RGame.dll/Uncapped/WaypointPoolAllocator`) |
| `WaypointPoolManager` | classe dérivant de `PoolManager<GameObject, WaypointPool>` | cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WaypointPoolManager`) |
| `WeightedData` | classe dérivant de `IWeightData` | cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WeightedData`) |
| `WorkerHardPoint` | classe (2 champ(s), 1 membre(s)) | cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WorkerHardPoint`) |
| `WorkerTypeFilter` | structure de données (0 champ(s), 1 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `WorldText` | composant `MonoBehaviour` (1 champ(s) sérialisé(s)) | compilé (`RGame.dll/Uncapped/WorldText`) |

---

### `TextureShaderParam`

**Déclaration** : `public class TextureShaderParam : ShaderParam`
**Source** : `DiffableCs/RGame/Uncapped/TextureShaderParam.cs`
**Nature** : classe dérivant de `ShaderParam` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/TextureShaderParam`)

| Champ | Type | Offset |
|---|---|---|
| `Texture` | `Texture` | `0x20` |

```csharp
public TextureShaderParam()
public virtual void UpdateMaterial(Material material)
public virtual void UpdatePropertyBlock(MaterialPropertyBlock propertyBlock)
public virtual void UpdateVisualEffect(VisualEffect visualEffect)
```

---

### `TextUtil`

**Déclaration** : `public static class TextUtil`
**Source** : `DiffableCs/RGame/Uncapped/TextUtil.cs`
**Nature** : classe statique d'utilitaires (11 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/TextUtil`)

```csharp
private static string get_DefaultNoKeyString()
public static string get_HotKeyNotFound()
private static KeyboardTranslationTable get_KeyboardTranslationTable()
private static string get_ToolTipNoKeyString()
public static string GetDeckSlotLocalizationKey(DeckSlotFlags deckSlot)
public static string GetKeyDisplayName(string controlPath)
private static string GetKeyDisplayNameWithFallback(string controlPath, string unmappedFallbackValue)
public static string GetKeyToolTipDisplayName(string controlPath)
public static void InitializeCultureNumberFormat()
public static string TagStringWithColor(string text, Color color)
public static string TagStringWithColor(string text, string colorHexString)
```

---

### `TraitsFilter`

**Déclaration** : `public enum TraitsFilter`
**Source** : `DiffableCs/RGame/Uncapped/TraitsFilter.cs`
**Nature** : énumération (3 valeur(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

| Valeur | Int |
|---|---:|
| `All` | 0 |
| `DomainSpecific` | 1 |
| `NonDomainSpecific` | 2 |

Cité par : `RGame/Uncapped/UnitCounterClientConfig.cs`

---

### `TransitionEventContext`

**Déclaration** : `public class TransitionEventContext : IContextData`
**Source** : `DiffableCs/RGame/Uncapped/TransitionEventContext.cs`
**Nature** : classe dérivant de `IContextData` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/TransitionEventContext`)

| Champ | Type | Offset |
|---|---|---|
| `EventHashCode` | `int` | `0x10` |

```csharp
public TransitionEventContext()
public override void Release()
```

---

### `TutorialBotMatchScreenModel`

**Déclaration** : `public class TutorialBotMatchScreenModel`
**Source** : `DiffableCs/RGame/Uncapped/TutorialBotMatchScreenModel.cs`
**Nature** : classe (1 champ(s), 1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/TutorialBotMatchScreenModel`)

| Champ | Type | Offset |
|---|---|---|
| `State` | `DialogueState` | `0x10` |

```csharp
public TutorialBotMatchScreenModel()
```

Cité par : `RGame/Uncapped/TutorialBotMatchScreenVM.cs`

---

### `TutorialTipGroupRuntime`

**Déclaration** : `public class TutorialTipGroupRuntime`
**Source** : `DiffableCs/RGame/Uncapped/TutorialTipGroupRuntime.cs`
**Nature** : classe (2 champ(s), 1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/TutorialTipGroupRuntime`)

| Champ | Type | Offset |
|---|---|---|
| `Ref` | `DynamicTutorialTipGroupDefinition` | `0x10` |
| `Completed` | `bool` | `0x18` |

```csharp
public TutorialTipGroupRuntime()
```

Cité par : `RGame/Uncapped/UIDynamicTutorialController.cs`

---

### `UIAnimatorAudioType`

**Déclaration** : `public class UIAnimatorAudioType : IntegerElement<UIAnimatorAudioType, UIAnimatorAudioTable>`
**Source** : `DiffableCs/RGame/Uncapped/UIAnimatorAudioType.cs`
**Nature** : classe dérivant de `IntegerElement<UIAnimatorAudioType, UIAnimatorAudioTable>` — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UIAnimatorAudioType`)

| Champ | Type | Offset |
|---|---|---|
| `Name` | `string` | `0x18` |
| `OnPlayForward` | `AudioContainer` | `0x20` |
| `OnPlayReverse` | `AudioContainer` | `0x28` |
| `OnLoop` | `AudioContainer` | `0x30` |

```csharp
public UIAnimatorAudioType()
public virtual string GetName()
```

Cité par : `RGame/Uncapped/UI/UIAnimatorAudioComponent.cs`, `RGame/Uncapped/UIAnimatorAudioTable.cs`

---

### `UiBloomSettingsManager`

**Déclaration** : `public class UiBloomSettingsManager : MonoBehaviour, ICreateHandler, IInitializeHandler, IReleaseHandler`
**Source** : `DiffableCs/RGame/Uncapped/UiBloomSettingsManager.cs`
**Nature** : composant `MonoBehaviour` (1 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UiBloomSettingsManager`)

| Champ | Type | Offset |
|---|---|---|
| `_cameraUi` | `HDCameraUI` | `0x20` |

```csharp
public UiBloomSettingsManager()
public override void Create()
private void EnableUiBloom_OnChanged(Variable obj)
private Variable get_EnableUiBloom()
private IGraphicSettingsObserver get_VariableRegisterGraphics()
public override void Initialize()
private void OnGraphicsQualityChanged(Variable graphicsQuality)
public override void Release()
```

---

### `UIButtonHighlightBehaviour`

**Déclaration** : `public class UIButtonHighlightBehaviour : UIHighlightBehaviour`
**Source** : `DiffableCs/RGame/Uncapped/UIButtonHighlightBehaviour.cs`
**Nature** : classe dérivant de `UIHighlightBehaviour` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UIButtonHighlightBehaviour`)

| Champ | Type | Offset |
|---|---|---|
| `_highlighter` | `GameObject` | `0x28` |

```csharp
public UIButtonHighlightBehaviour()
protected virtual void OnDisableHighlight()
protected virtual void OnEnableHighlight()
```

---

### `UICameraTargetControllable`

**Déclaration** : `public class UICameraTargetControllable : Controllable<UICameraTargetControlContext>, ICreateHandler`
**Source** : `DiffableCs/RGame/Uncapped/UICameraTargetControllable.cs`
**Nature** : classe dérivant de `Controllable<UICameraTargetControlContext>, ICreateHandler` — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UICameraTargetControllable`)

| Champ | Type | Offset |
|---|---|---|
| `_hdCameraUI` | `HDCameraUI` | `0x30` |

```csharp
public UICameraTargetControllable()
protected virtual void RefreshContext(UICameraTargetControlContext context)
```

Cité par : `RGame/Uncapped/CameraController.cs`, `RGame/Uncapped/CockpitScene.cs`

---

### `UIConcedePopup`

**Déclaration** : `public class UIConcedePopup : MonoBehaviour`
**Source** : `DiffableCs/RGame/Uncapped/UIConcedePopup.cs`
**Nature** : composant `MonoBehaviour` (8 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UIConcedePopup`)

| Champ | Type | Offset |
|---|---|---|
| `_acceptButton` | `UIButton` | `0x20` |
| `_declineButton` | `UIButton` | `0x28` |
| `_headerText` | `TMP_Text` | `0x30` |
| `_timerContent` | `GameObject` | `0x38` |
| `_timerText` | `TMP_Text` | `0x40` |
| `_waitTeammate` | `LocalizedString` | `0x48` |
| `_teammateConcede` | `LocalizedString` | `0x50` |
| `_tryAgainCooldown` | `LocalizedString` | `0x58` |

```csharp
public UIConcedePopup()
public void UpdateState(ConcedeState concedeState, Nullable<Single> time)
```

Cité par : `RGame/Uncapped/ConcedeFlowUIController.cs`

---

### `UIEventHandler`

**Déclaration** : `public class UIEventHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler`
**Source** : `DiffableCs/RGame/Uncapped/UIEventHandler.cs`
**Nature** : composant `MonoBehaviour` (2 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UIEventHandler`)

| Champ | Type | Offset |
|---|---|---|
| `EnableEvent` | `UnityEvent` | `0x20` |
| `PointerHoverEvent` | `UnityEvent` | `0x28` |

```csharp
public UIEventHandler()
protected void OnEnable()
```

---

### `UIFTUERewardsScreen`

**Déclaration** : `public class UIFTUERewardsScreen : UIObject`
**Source** : `DiffableCs/RGame/Uncapped/UIFTUERewardsScreen.cs`
**Nature** : classe dérivant de `UIObject` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UIFTUERewardsScreen`)

```csharp
public UIFTUERewardsScreen()
```

---

### `UIHoverBehaviour`

**Déclaration** : `public class UIHoverBehaviour : MonoEventProvider, IHoverBehaviour`
**Source** : `DiffableCs/RGame/Uncapped/UIHoverBehaviour.cs`
**Nature** : classe dérivant de `MonoEventProvider, IHoverBehaviour` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UIHoverBehaviour`)

| Champ | Type | Offset |
|---|---|---|
| `_onHover` | `UITween` | `0x30` |

```csharp
public UIHoverBehaviour()
```

---

### `UISelectBehaviour`

**Déclaration** : `public abstract class UISelectBehaviour : MonoEventProvider`
**Source** : `DiffableCs/RGame/Uncapped/UISelectBehaviour`1.cs`
**Nature** : classe dérivant de `MonoEventProvider` — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

| Champ | Type | Offset |
|---|---|---|
| `_selectionData` | `ISelectionDataProvider<T>` | `0x0` |

```csharp
protected UISelectBehaviour`1()
protected abstract T get_Data()
protected abstract void OnDeselected()
public void OnSelect()
protected abstract void OnSelected()
public void Refresh()
public void SetDataProvider(ISelectionDataProvider<T> provider)
```

Cité par : `RGame/Uncapped/SelectButton`1.cs`

---

### `UITriggerableBehaviour`

**Déclaration** : `public class UITriggerableBehaviour : MonoEventProvider`
**Source** : `DiffableCs/RGame/Uncapped/UITriggerableBehaviour.cs`
**Nature** : classe dérivant de `MonoEventProvider` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UITriggerableBehaviour`)

| Champ | Type | Offset |
|---|---|---|
| `IsToggle` | `bool` | `0x30` |
| `_tween` | `UITween` | `0x38` |
| `_tweencom` | `UITweenComponent` | `0x40` |

```csharp
public UITriggerableBehaviour()
public void OnTrigger()
public void OnTriggerBackwards()
```

---

### `UnitDeathDuration`

**Déclaration** : `public class UnitDeathDuration : IDuration`
**Source** : `DiffableCs/RGame/Uncapped/UnitDeathDuration.cs`
**Nature** : classe dérivant de `IDuration` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UnitDeathDuration`)

```csharp
public UnitDeathDuration()
public virtual string ToString()
```

---

### `UnitMetaData`

**Déclaration** : `public abstract class UnitMetaData`
**Source** : `DiffableCs/RGame/Uncapped/UnitMetaData.cs`
**Nature** : classe (0 champ(s), 1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 4 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UnitMetaData`)

```csharp
protected UnitMetaData()
```

Cité par : `RGame/Uncapped/ExpansionMeta.cs`, `RGame/Uncapped/FundSourceMeta.cs`, `RGame/Uncapped/InitialUnitSetup.cs`, `RGame/Uncapped/WorkerLocationMeta.cs`

---

### `UnitPoolAllocator`

**Déclaration** : `internal class UnitPoolAllocator : IPoolAllocator<UnitPool>`
**Source** : `DiffableCs/RGame/Uncapped/UnitPoolManager.cs`
**Nature** : classe dérivant de `IPoolAllocator<UnitPool>` — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

```csharp
public UnitPoolAllocator()
public IGameDependenciesProvider get_Dependencies()
public void set_Dependencies(IGameDependenciesProvider value)
```

---

### `UnitProgressBarConfig`

**Déclaration** : `public class UnitProgressBarConfig`
**Source** : `DiffableCs/RGame/Uncapped/UnitProgressBarConfig.cs`
**Nature** : classe (11 champ(s), 9 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 3 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UnitProgressBarConfig`)

| Champ | Type | Offset |
|---|---|---|
| `_overrideProgressBarSize` | `bool` | `0x10` |
| `_progressBarWidth` | `float` | `0x14` |
| `_progressBarHeight` | `float` | `0x18` |
| `_overrideProgressBarOffset` | `bool` | `0x1C` |
| `_progressBarYOffset` | `float` | `0x20` |
| `_progressBarZOffset` | `float` | `0x24` |
| `_eventOwner` | `IEventOwner` | `0x28` |
| `_staticGameData` | `StaticGameData` | `0x30` |
| `_entityConfig` | `EntityConfig` | `0x38` |
| `_halfSize` | `Nullable<float2>` | `0x40` |
| `_offset` | `Nullable<float3>` | `0x4C` |

```csharp
public UnitProgressBarConfig()
private float get_DefaultWidth()
private float get_DefaultYOffset()
public float2 get_HalfSize()
public float3 get_Offset()
private Vector3 get_ProgressBarOffset()
private Vector2 get_ProgressBarSize()
public void Initialize(EntityConfig entityConfig)
public void Release()
```

Cité par : `RGame/Uncapped/ActivationComponent.cs`, `RGame/Uncapped/HeadQuarters.cs`, `RGame/Uncapped/HealthComponent.cs`

---

### `UnitResourceEventArgs`

**Déclaration** : `public struct UnitResourceEventArgs`
**Source** : `DiffableCs/RGame/Uncapped/UnitResourceEventArgs.cs`
**Nature** : structure de données (0 champ(s), 3 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/UnitResourceEventArgs`)

```csharp
public UnitResourceEventArgs(uint entityId, uint order = 0)
public uint get_EntityId()
public uint get_ExpansionOrder()
```

Cité par : `RGame/Uncapped/ResourceBuildingEventCreator.cs`, `RGame/Uncapped/UnitManager.cs`

---

### `UnitTypeFilter`

**Déclaration** : `private struct UnitTypeFilter : ITypeFilter`
**Source** : `DiffableCs/RGame/Uncapped/ProtocolUtil.cs`
**Nature** : structure de données (0 champ(s), 1 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

```csharp
public override bool Passes(GlobalConfigDefinition globalConfig, uint type)
```

---

### `UnloadEvent`

**Déclaration** : `internal sealed class UnloadEvent : MulticastDelegate`
**Source** : `DiffableCs/RGame/Uncapped/UnloadEventChannelSO.cs`
**Nature** : classe dérivant de `MulticastDelegate` — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

```csharp
public UnloadEvent(object object, IntPtr method)
public override IAsyncResult BeginInvoke(GameSceneSO gs, AsyncCallback callback, object object)
public override AsyncOperationHandle<SceneInstance> EndInvoke(IAsyncResult result)
public override AsyncOperationHandle<SceneInstance> Invoke(GameSceneSO gs)
```

---

### `UnloadEventChannelSO`

**Déclaration** : `public class UnloadEventChannelSO : DescriptionBaseSO`
**Source** : `DiffableCs/RGame/Uncapped/UnloadEventChannelSO.cs`
**Nature** : classe dérivant de `DescriptionBaseSO` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/UnloadEventChannelSO`)

| Champ | Type | Offset |
|---|---|---|
| `OnUnloadingRequested` | `UnloadEvent` | `0x28` |

```csharp
public UnloadEvent(object object, IntPtr method)
public override IAsyncResult BeginInvoke(GameSceneSO gs, AsyncCallback callback, object object)
public override AsyncOperationHandle<SceneInstance> EndInvoke(IAsyncResult result)
public override AsyncOperationHandle<SceneInstance> Invoke(GameSceneSO gs)
public UnloadEventChannelSO()
public AsyncOperationHandle<SceneInstance> RaiseEvent(GameSceneSO locationToUnload)
```

---

### `Vector4Param`

**Déclaration** : `public class Vector4Param : BaseColorParam`
**Source** : `DiffableCs/RGame/Uncapped/Vector4Param.cs`
**Nature** : classe dérivant de `BaseColorParam` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/Vector4Param`)

| Champ | Type | Offset |
|---|---|---|
| `_firstVector` | `Vector2` | `0x20` |
| `_secondVector` | `Vector2` | `0x28` |

```csharp
public Vector4Param()
public virtual Color get_Color()
```

---

### `VFXColliderID`

**Déclaration** : `internal enum VFXColliderID`
**Source** : `DiffableCs/RGame/Uncapped/Unit.cs`
**Nature** : énumération (3 valeur(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

| Valeur | Int |
|---|---:|
| `All` | 0 |
| `Melee` | 1 |
| `Ranged` | 2 |

---

### `VoidEventChannelSO`

**Déclaration** : `public class VoidEventChannelSO : DescriptionBaseSO`
**Source** : `DiffableCs/RGame/Uncapped/VoidEventChannelSO.cs`
**Nature** : classe dérivant de `DescriptionBaseSO` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/VoidEventChannelSO`)

| Champ | Type | Offset |
|---|---|---|
| `OnEventRaised` | `UnityAction` | `0x28` |

```csharp
public VoidEventChannelSO()
public void RaiseEvent()
```

---

### `WaypointObjectType`

**Déclaration** : `public enum WaypointObjectType`
**Source** : `DiffableCs/RGame/Uncapped/WaypointObjectType.cs`
**Nature** : énumération (2 valeur(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

| Valeur | Int |
|---|---:|
| `Marker` | 0 |
| `Path` | 1 |

Cité par : `RGame/Uncapped/WaypointPoolManager.cs`

---

### `WaypointPool`

**Déclaration** : `public class WaypointPool : Pool<GameObject>`
**Source** : `DiffableCs/RGame/Uncapped/WaypointPool.cs`
**Nature** : classe dérivant de `Pool<GameObject>` — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WaypointPool`)

| Champ | Type | Offset |
|---|---|---|
| `_meshRendererMap` | ``Dictionary<GameObject, List`1<MeshRenderer>>`` | `0x60` |
| `_materialInstanceMap` | ``Dictionary<GameObject, List`1<PoolObject`1<Material>>>`` | `0x68` |
| `_instancedMaterialsScratchPad` | `List<Material>` | `0x70` |

```csharp
public WaypointPool()
protected virtual GameObject CreatePooledItem()
private void EnableRenderers(GameObject instance, bool enabled)
public string get_DebugName()
public IMaterialInstancePool get_MaterialInstancePool()
public GameObject get_WaypointObjPrefab()
public List<PoolObject`1<Material>> GetInstancedMaterials(PoolObject<GameObject> waypointObjInstance)
public List<PoolObject`1<Material>> GetInstancedMaterials(GameObject waypointObjInstance)
protected virtual void OnDestroyPoolObject(GameObject instance)
protected virtual void OnReleasedToPool(GameObject instance)
protected virtual void OnTakeFromPool(GameObject instance)
public void set_DebugName(string value)
public void set_MaterialInstancePool(IMaterialInstancePool value)
public void set_WaypointObjPrefab(GameObject value)
```

Cité par : `RGame/Uncapped/WaypointPoolAllocator.cs`, `RGame/Uncapped/WaypointPoolManager.cs`

---

### `WaypointPoolAllocator`

**Déclaration** : `public class WaypointPoolAllocator : IPoolAllocator<WaypointPool>`
**Source** : `DiffableCs/RGame/Uncapped/WaypointPoolAllocator.cs`
**Nature** : classe dérivant de `IPoolAllocator<WaypointPool>` — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/WaypointPoolAllocator`)

```csharp
public WaypointPoolAllocator()
public IGameDependenciesProvider get_Dependencies()
public GameObject get_WaypointMarkerPrefab()
public GameObject get_WaypointPathPrefab()
public void set_Dependencies(IGameDependenciesProvider value)
public void set_WaypointMarkerPrefab(GameObject value)
public void set_WaypointPathPrefab(GameObject value)
```

---

### `WaypointPoolManager`

**Déclaration** : `public class WaypointPoolManager : PoolManager<GameObject, WaypointPool>`
**Source** : `DiffableCs/RGame/Uncapped/WaypointPoolManager.cs`
**Nature** : classe dérivant de `PoolManager<GameObject, WaypointPool>` — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WaypointPoolManager`)

| Champ | Type | Offset |
|---|---|---|
| `_maxWaypoints` | `int` | `0x28` |

```csharp
public WaypointPoolManager(int maxWaypoints)
public WaypointPool PoolByType(WaypointObjectType type)
```

Cité par : `RGame/Uncapped/WaypointManager.cs`

---

### `WeightedData`

**Déclaration** : `public abstract class WeightedData : IWeightData`
**Source** : `DiffableCs/RGame/Uncapped/WeightedData.cs`
**Nature** : classe dérivant de `IWeightData` — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WeightedData`)

| Champ | Type | Offset |
|---|---|---|
| `Weight` | `int` | `0x10` |

```csharp
protected WeightedData()
```

Cité par : `RGame/Uncapped/EventWithWeight.cs`, `RGame/Uncapped/PrefabWithWeight.cs`

---

### `WorkerHardPoint`

**Déclaration** : `public class WorkerHardPoint`
**Source** : `DiffableCs/RGame/Uncapped/WorkerHardPoint.cs`
**Nature** : classe (2 champ(s), 1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.dll/Uncapped/WorkerHardPoint`)

| Champ | Type | Offset |
|---|---|---|
| `Position` | `Vector3` | `0x10` |
| `Rotation` | `Quaternion` | `0x1C` |

```csharp
public WorkerHardPoint()
```

Cité par : `RGame/Uncapped/InitialActionToProto.cs`, `RGame/Uncapped/WorkerLocationMeta.cs`

---

### `WorkerTypeFilter`

**Déclaration** : `private struct WorkerTypeFilter : ITypeFilter`
**Source** : `DiffableCs/RGame/Uncapped/ProtocolUtil.cs`
**Nature** : structure de données (0 champ(s), 1 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

```csharp
public override bool Passes(GlobalConfigDefinition globalConfig, uint type)
```

---

### `WorldText`

**Déclaration** : `public class WorldText : MonoBehaviour`
**Source** : `DiffableCs/RGame/Uncapped/WorldText.cs`
**Nature** : composant `MonoBehaviour` (1 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.dll/Uncapped/WorldText`)

| Champ | Type | Offset |
|---|---|---|
| `_text` | `TextMeshPro` | `0x20` |

```csharp
public WorldText()
public string get_Text()
public void set_Text(string value)
```

---

