# Assembly-CSharp — types `Uncapped` restants

**Identité** : 2 type(s) — **observé** (stubs `DiffableCs`, `il2cpp.json`).
**Sources** : `DiffableCs/<assembly>/Uncapped/*.cs` ; `serveur/analysis/_lot23_inventory.json`.

Chaque entrée donne la **déclaration exacte**, les champs (offset) et les membres : c'est le contrat pour écrire du code. La « nature » est *observée* (nom + membres) ; aucun comportement n'est affirmé sans désassemblage.

| Type | Nature | Usage |
|---|---|---|
| `DoozyPerfTest` | composant `MonoBehaviour` (6 champ(s) sérialisé(s)) | compilé (`Assembly-CSharp.dll/Uncapped/DoozyPerfTest`) |
| `PhysicsToggle` | composant `MonoBehaviour` (8 champ(s) sérialisé(s)) | compilé (`Assembly-CSharp.dll/Uncapped/PhysicsToggle`) |

---

### `DoozyPerfTest`

**Déclaration** : `public class DoozyPerfTest : MonoBehaviour`
**Source** : `DiffableCs/Assembly-CSharp/Uncapped/DoozyPerfTest.cs`
**Nature** : composant `MonoBehaviour` (6 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : compilé (`Assembly-CSharp.dll/Uncapped/DoozyPerfTest`)

| Champ | Type | Offset |
|---|---|---|
| `Root` | `RectTransform` | `0x20` |
| `PrefabToTest` | `GameObject` | `0x28` |
| `NumberOfInstances` | `int` | `0x30` |
| `TestFrequence` | `float` | `0x34` |
| `_uicontainers` | `List<UIContainer>` | `0x38` |
| `_nextShowTime` | `float` | `0x40` |

```csharp
public DoozyPerfTest()
protected void Start()
protected void Update()
```

---

### `PhysicsToggle`

**Déclaration** : `public class PhysicsToggle : MonoBehaviour`
**Source** : `DiffableCs/Assembly-CSharp/Uncapped/PhysicsToggle.cs`
**Nature** : composant `MonoBehaviour` (8 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : compilé (`Assembly-CSharp.dll/Uncapped/PhysicsToggle`)

| Champ | Type | Offset |
|---|---|---|
| `RagdollButton` | `Button` | `0x20` |
| `ResetButton` | `Button` | `0x28` |
| `RagdollButtonText` | `TMP_Text` | `0x30` |
| `Prefab` | `GameObject` | `0x38` |
| `_instance` | `GameObject` | `0x40` |
| `_ragdollRigidBodies` | `Rigidbody[]` | `0x48` |
| `_ragdollToggleOn` | `bool` | `0x50` |
| `_animator` | `Animator` | `0x58` |

```csharp
public PhysicsToggle()
private void Awake()
private void DisableRagdoll()
private void EnableRagdoll()
private void ExecuteRagdollAction()
private void OnRagdollButtonClicked()
private void OnResetButtonClicked()
private void RecreatePrefabInstance()
```

---

