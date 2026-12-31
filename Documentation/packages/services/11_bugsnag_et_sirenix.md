# Bugsnag et Sirenix (Odin)

**Identité** : `Bugsnag.dll` / `BugsnagUnity.Windows.dll` (2 classes) et
`Sirenix.*` (6 assemblies) — **prouvé** (assets de configuration) et
**observé** (attributs d'éditeur).
**Sources** : `Assets/Plugins/Bugsnag*.dll`, `Assets/Plugins/Sirenix.*.dll` ;
`resources.assets` ; `DiffableCs/Sirenix*/**` ; LOT-21
[`services/13_odin_sirenix.md`](../../integrations/services/13_odin_sirenix.md).

---

## 1. Bugsnag

### 1.1 Rôle et frontière

Rapporteur de **crash/erreur** vers le service Bugsnag. Le package **possède**
la capture (exceptions, `LogType`, breadcrumbs) et l'envoi HTTP ; il **ne
possède pas** la politique de remontée (configurée dans l'asset).

### 1.2 Cartographie

| Classe | Nature | Emplacement |
|---|---|---|
| `BugsnagSettingsObject` | `ScriptableObject` de config | `resources.assets` (`Assets/Resources`) |
| `BugsnagAutoInit` / `BugsnagCrashReporter` | initialisation / capture | (aucun composant posé) |

### 1.3 Flux

```
BugsnagAutoInit (RuntimeInitializeOnLoad) lit BugsnagSettingsObject
   -> BugsnagCrashReporter.Start(config)
   -> Unity log callback + AppDomain unhandled exception -> envoi
```

### 1.4 Points d'entrée / contraintes

- `BugsnagSettingsObject` : `apiKey`, `notifyLevel`, `autoNotify`, options.
- Aucun composant de scène ; aucun type référencé par `RGame`.
- Un `apiKey` absent ⇒ le rapporteur est inactif.

### 1.5 Preuves

| affirmation | niveau | preuve |
|---|---|---|
| 1 instance `BugsnagSettingsObject` dans `resources.assets` | **prouvé** | `_audit_prefab_scripts.json` |
| 0 référence C# | **prouvé** | `_lot22_asm_refs.py Bugsnag` |

---

## 2. Sirenix (Odin)

### 2.1 Rôle et frontière

**Odin Inspector** (éditeur) + **Odin Serializer** (runtime possible). Dans ce
build, Odin sert à l'**inspecteur** (attributs) et à la **configuration de
sérialisation** ; **aucun** composant Odin n'est posé.

### 2.2 Cartographie

| Assembly | #classes `MonoScript` | Usage |
|---|---:|---|
| `Sirenix.OdinInspector.Attributes` | (attributs) | éditeur |
| `Sirenix.OdinInspector.Modules.UnityLocalization` | 1 | éditeur |
| `Sirenix.Serialization` | 3 | éditeur |
| `Sirenix.Utilities` | 2 | éditeur |
| `Sirenix.Serialization.Config` | 1 | asset `GlobalSerializationConfig` |

Les **8 attributs maison** (`Uncapped.OdinInspector.*`) sont documentés par
LOT-21 (`CaptureParentValues`, `DisableCustomValueDrawer`, `HexNumeric`,
`HideColorEyeDropper`, `ShowTranslation`, `ToggleButtons`,
`TypeFilterAttributeExtensions`, `PreviewCosmeticEditorAssetReference`) ; tous
`[Conditional("UNITY_EDITOR")]`.

### 2.3 Flux

Aucun flux runtime : les attributs disparaissent du build joueur ; le seul
objet présent est l'asset `GlobalSerializationConfig` (réglages d'Odin
Serializer, lus si `Sirenix.Serialization` est utilisé).

### 2.4 Points d'entrée / contraintes

- Étendre l'inspecteur : ajouter un attribut `[Conditional("UNITY_EDITOR")]` +
  un `PropertyDrawer` Odin (côté éditeur).
- **Ne pas** utiliser Odin pour un comportement runtime.
- `GlobalSerializationConfig` : un `ScriptableObject` global ; le modifier
  change la sérialisation Odin de **tous** les assets.

### 2.5 Preuves

| affirmation | niveau | preuve |
|---|---|---|
| 0 composant Odin posé | **prouvé** | `_audit_prefab_scripts.json` |
| 1 asset `GlobalSerializationConfig` | **prouvé** | `_audit_prefab_scripts.json` |
| 0 référence de type Odin dans le jeu | **prouvé** | `_lot22_asm_refs.py Sirenix.*` |
| attributs `[Conditional]` | **observé** | stubs `DiffableCs/RGame.OdinInspector.Attributes/**` |

---

## 3. État

**Complet.** Bugsnag = config seulement ; Odin = éditeur seulement. Aucun des
deux n'a d'effet de gameplay observable.