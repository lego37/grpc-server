# SimpleFileBrowser

**Identité** : **Simple File Browser** (`SimpleFileBrowser.Runtime.dll`,
16 classes `MonoScript`, 602 méthodes) — **prouvé** (assets), **0 référence
C#** dans les assemblies de jeu.
**Sources** : `Assets/Plugins/SimpleFileBrowser.Runtime.dll` ;
`resources.assets` (data principale) ; `DiffableCs/SimpleFileBrowser.Runtime/**`.

## 1. Rôle et frontière

Boîte de dialogue **ouvrir/enregistrer un fichier** (native ou UI) pour Windows,
macOS, Linux, Android, iOS, WebGL. Le package **possède** l'UI de navigation et
les filtres ; il **ne possède pas** la lecture/écriture du fichier choisi.

C'est un **outil** : dans ce build il est livré sous `Assets/Resources`
(canvas complet) mais **aucun code de jeu ne l'appelle**.

## 2. Cartographie

### 2.1 Classes posées (11 classes / 12 instances, dans `resources.assets`)

| Classe | `GameObject` |
|---|---|
| `FileBrowser` | `SimpleFileBrowserCanvas` |
| `FileBrowserMovement` | `SimpleFileBrowserWindow` |
| `FileBrowserItem` | `SimpleFileBrowserItem` |
| `FileBrowserQuickLink` | `SimpleFileBrowserQuickLink` |
| `FileBrowserRenamedItem` | `RenamedItem` |
| `FileBrowserContextMenu` | `ContextMenu` |
| `FileBrowserDeleteConfirmationPanel` | `DeleteConfirmationPanel` |
| `FileBrowserCursorHandler` | `WindowDragGizmo` |
| `RecycledListView` | `Files` |
| `UISkin` | (asset) |
| `NonDrawingGraphic` ×2 | (fonds transparents du canvas) |

### 2.2 Emplacement

`DATA` = `resources.assets` (dossier `Assets/Resources` du projet). L'asset est
donc **inclus d'office** dans le build, indépendamment de son usage.

## 3. Flux d'exécution

```
FileBrowser.ShowLoadDialog(onSuccess, onCancel, pickMode, …)
  -> instancie/active le canvas (Resources.Load du prefab)
  -> navigation, filtres, sélection
  -> onSuccess(string[] paths) / onCancel()
FileBrowser.ShowSaveDialog(...) -> idem, écriture du nom
FileBrowser.HideDialog(invokeCancelCallback)
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `ShowLoadDialog` / `ShowSaveDialog` | `SimpleFileBrowser.Runtime` + `UnityEngine.UI` | callbacks + mode | `string[]` |
| `FileBrowserHelpers` | `System.IO` | chemin | lecture/écriture |
| `UISkin` | `Sprite`/`Font` | — | apparence |

**0 référence de type** dans `RGame*`/`Assembly-CSharp*` : aucun code de jeu
n'ouvre la boîte de dialogue.

## 5. Points d'entrée

- `FileBrowser.ShowLoadDialog(...)` / `ShowSaveDialog(...)` — API statique.
- `FileBrowser.AddQuickLink(name, path, icon)` — raccourcis.
- `FileBrowser.Skin` — apparence.

## 6. Contraintes

- Le prefab vit dans `Assets/Resources` : il est **toujours** embarqué (coût
  mémoire), même inutilisé.
- API statique : un seul dialogue à la fois (`FileBrowser.IsOpen`).
- Les callbacks sont des délégués (`OnSuccess`, `OnCancel`) : attention aux
  captures qui gardent des objets vivants.

## 7. Exemples techniques

```csharp
using SimpleFileBrowser;

// Ouvrir un fichier (ex. import de replay)
FileBrowser.ShowLoadDialog(
    onSuccess: paths => { /* paths[0] = fichier choisi */ },
    onCancel:  () => { },
    pickMode:  FileBrowser.PickMode.Files,
    title:     "Choisir un replay",
    loadButtonText: "Ouvrir");

// Enregistrer
FileBrowser.ShowSaveDialog(
    onSuccess: paths => { /* paths[0] = destination */ },
    onCancel:  () => { },
    pickMode:  FileBrowser.PickMode.Files,
    initialFilename: "mon_replay.replay");
```

## 8. Recettes

```powershell
python -u _lot22_locations.py SimpleFileBrowser.Runtime
python -u -c "import json;d=json.load(open('_audit_prefab_scripts.json',encoding='utf-8'));print(d['sources_by_class']['FileBrowser'])"
# -> {'DATA': 1}
python -u _lot22_asm_refs.py SimpleFileBrowser.Runtime
# -> AUCUNE reference de type dans le jeu (28 types)
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 11 classes / 12 instances dans `resources.assets` | **prouvé** | `_audit_prefab_scripts.json` (`DATA`) |
| prefab complet (canvas + fenêtre + items) | **prouvé** | `GameObject` listés |
| 0 référence C# | **prouvé** | `_lot22_asm_refs.py` |
| API publique | **prouvé** | `DiffableCs/.../FileBrowser.cs` |

**État** : complet. **Nuance** : « livré et posé » ≠ « ouvert par le jeu » —
aucun appel n'a été trouvé dans les assemblies de jeu.