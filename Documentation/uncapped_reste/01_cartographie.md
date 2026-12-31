# 01 — Cartographie, types notables et comportements prouvés

## 1. Répartition

| Nature | Nombre |
|---|---:|
| `class` | 211 |
| `struct` | 32 |
| `enum` | 18 |
| `interface` | 15 |
| **Total** | **276** |

Sous-ensembles remarquables :

| Sous-ensemble | Nombre | Où |
|---|---:|---|
| `MonoBehaviour` | 24 | `RGame/Uncapped` (composants de scène) |
| attributs (`*Attribute`) | 19 | `RGame.Util` (inspecteur) + `RGame` |
| `ScriptableObject` | 4 | `BuildPanel`, `FactionPlaylistSetup`, `GpuScoreTable`, `HideInScriptableObjectAttribute` |
| `struct` de données | 32 | config (`RGameServerConfig`, `RGameBuild`, `RGameVersionInfo`), payloads de signaux, jobs |
| `enum` | 18 | modes, types, flags |

## 2. Types notables par domaine

### 2.1 `RGame.Util` — utilitaires et attributs d'inspecteur

| Type | Rôle observé |
|---|---|
| `AudioUtil` | conversions décibel ↔ gain ↔ vitesse ↔ demi-tons (voir §3) |
| `BitOperations` | `TrailingZeroCount` par De Bruijn (voir §3) |
| `QuaternionExtensions` | extension de `Quaternion` |
| `MovingAverageFloat` | moyenne glissante |
| `IndentableStringBuilder` | `StringBuilder` indentable (72 membres) |
| `ValidationTracker` | suivi de validation (10 membres) |
| `SuspendedEventHelper` | `IDisposable` qui suspend/restaure un événement |
| `EaseInQuartProcessor` | `InputProcessor<Vector2>` (easing `EaseInQuart`) |
| `SelectRandomFloatParameter` / `SelectRandomIntParameter` | `StateMachineBehaviour` d'animator |
| `ClassInterfaceConstraintAttribute`, `DisableRichTextAttribute`, `FilterByLocalPrefabAttribute`, `HideInScriptableObjectAttribute`, `LayerAttribute`, `LayerMaskAttribute`, `OnlyShowInSceneEditAttribute`, `ParentEventDropdownSourceAttribute` | attributs d'inspecteur (`PropertyAttribute` pour `LayerAttribute`/`LayerMaskAttribute`) |
| `LayerMaskType` (enum) | 2 valeurs |

### 2.2 `RGame.Const` / `RGame.VariableRegister` — configuration

| Type | Rôle observé |
|---|---|
| `CustomGameConfig` (struct) | 6 membres de configuration de partie |
| `RGameServerConfig` (struct) | adresse/port serveur |
| `RGameBuild`, `RGameVersionInfo` (structs) | version/build |
| `RGameEnvironment`, `EnviornmentLoadMode` (enum, sic) | environnement |
| `AudioMixerParams`, `FlowGraphScreenIds`, `GraphicsDeviceVendors`, `LocalizationKeys`, `TomlConst` | constantes (`RGameConsts.cs`) |
| `IVariableLoader` (interface) | chargement de variables |

### 2.3 `RGame.Collections` / `RGame.Interfaces`

| Type | Rôle observé |
|---|---|
| `GenericRandomSelector<T>` | sélection aléatoire typée |
| `SparseDataSetExtensions` | extensions de `SparseDataSet<T>` (cf. LOT-02) |
| `SimFrameComponentBuffersPool` | pool de `SimFrameComponentBuffers` (cf. LOT-02) |
| `DebugRendererLabelCache`, `ICachedLabelType`, `ILabelAccess<T>` | cache de libellés de debug |
| `RandomStyleExtensions` | tirage de style |
| `IScheduler`, `IScheduleTask` | contrat d'ordonnanceur (`Schedule(task, delay)`) |

### 2.4 `RGame` — composants de scène (24 `MonoBehaviour`)

`AmbientEmitter`, `AutoQualitySetter`, `BaseSelectionCircle`, `ConfirmTrigger`,
`EmptyBar`, `FaceCamera`, `HardpointsComponent`, `LifeTimeOverride`,
`PresentationEventReceiver`, `QualityControlManager`, `RagdollResetComponent`,
`RangePreviewComponent`, `ResourceBuildingEventCreator`, `SDFComponent`,
`SceneResultProvider`, `ShadowQualityController`, `SpriteProgressBar`,
`WorldText`, `PhysicsToggle`, … — voir les fiches `services/05`–`08` pour les
champs et offsets.

### 2.5 `Assembly-CSharp`

| Type | Rôle observé |
|---|---|
| `DoozyPerfTest` | rig de test de performance Doozy (échantillon) |
| `PhysicsToggle` | bascule la physique (debug) |

## 3. Comportements **prouvés** (désassemblage + constantes)

### 3.1 `AudioUtil`

Constantes lues dans `.rdata` de `GameAssembly.dll` :

| Adresse | Valeur |
|---|---|
| `0x1864E4AA0` | `20.0f` |
| `0x1864E4818` | `10.0` (double) |
| `0x1864E4FA8` | `-96.0f` |
| `0x1864E4A50` | `12.0f` |
| `0x1864E4770` | `2.0` (double) |
| `0x1864E4820` | `12.0` (double) |

| Méthode | VA | Comportement prouvé |
|---|---|---|
| `ConvertDecibelToGainMultiplier(float dB)` | `0x183AFD540` | `dB <= -96 ? 0 : (float)Math.Pow(10, dB / 20)` |
| `ConvertSemitoneToPlayspeedMultiplier(float s)` | `0x183AFD5D0` | `(float)Math.Pow(2, s / 12)` |
| `ConvertPlayspeedMultipliterToSemitone(float m)` | `0x183AFD640` | `(float)(Math.Log(m) * 12 / Math.Log(2))` |

Extrait (`0x183AFD540`) :

```asm
divss xmm0, [0x1864E4AA0]        ; dB / 20
cvtss2sd xmm1, xmm0
movsd xmm0, [0x1864E4818]        ; 10.0
call  Pow(Double, Double)
comiss xmm1(-96.0), xmm6(dB)
jb   garder
xorps xmm0, xmm0                 ; dB <= -96 -> 0
```

### 3.2 `BitOperations.TrailingZeroCount`

| Méthode | VA |
|---|---|
| `TrailingZeroCount(uint)` | `0x183AFE010` |
| `TrailingZeroCount(int)` | `0x183AFDF10` |
| cctor (table) | `0x183AFE0E0` |

Algorithme prouvé (De Bruijn) :

```text
v'      = v & (0u - v)                       ; bit de poids faible isole
index   = (v' * 0x077CB531u) >> 27
result  = TrailingZeroCountDeBruijn[index]   ; byte[32]
```

La table `byte[32]` est allouée et remplie par
`RuntimeHelpers.InitializeArray` dans le constructeur statique
(`0x183AFE0E0`). Le cas `v == 0` donne `v' = 0` ⇒ `index = 0` ⇒
`TrailingZeroCountDeBruijn[0]`.

```asm
mov ecx, edi ; neg ecx ; and ecx, edi        ; v & -v
imul edx, ecx, 0x077CB531
shr  rdx, 0x1b                               ; >> 27
movzx eax, byte ptr [rdx + table]
```

## 4. Renvois

- Types de collections (sparse sets, buffers) : LOT-02 `collections/`.
- Types d'événements et de signaux : LOT-03 `signals/`.
- Types de conditions : LOT-11 `conditions/`.
- Attributs d'inspecteur Odin : LOT-21 `integrations/services/13`.
- Configuration TOML : [`../packages/services/10_tommy.md`](../packages/services/10_tommy.md).