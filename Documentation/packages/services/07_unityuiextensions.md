# UnityUIExtensions

**Identité** : **Unity UI Extensions** (`UnityUIExtensions.dll`, 153 classes
`MonoScript`) — **prouvé** (assets), **0 référence C#**.
**Sources** : `Assets/Plugins/UnityUIExtensions.dll` ; `DiffableCs/UnityUIExtensions/**`.

## 1. Rôle et frontière

Composants UI supplémentaires (graphiques personnalisés, lignes, cercles,
effets). Le package **possède** les `Graphic`/`MaskableGraphic` ; il **ne
possède pas** le layout (Unity `LayoutGroup`) ni le canvas.

## 2. Cartographie

### 2.1 Classes posées (2 classes / 125 instances)

| Classe | Instances | Rôle |
|---|---:|---|
| `NonDrawingGraphic` | 123 | `Graphic` qui **ne dessine rien** mais capte le raycast (bloqueur transparent) |
| `UILineRenderer` | 2 | tracé de ligne/polyligne dans un `Canvas` |

`GameObject` : `RaycastBlocker` (×121), `BannerButton`, `UI LineRenderer`.

> **Ne pas compter les 125 `NonDrawingGraphic` du jeu comme un seul package** :
> 2 d'entre eux appartiennent à `SimpleFileBrowser.Runtime` (canvas de la boîte
> de dialogue). La distinction vient de la clé `assembly|classe`
> ([`../fonctions/02`](../fonctions/02_attribution_assembly.md)).

### 2.2 Emplacements

| Bundle | Instances | Détail |
|---|---:|---|
| `2fa2b6e7…` (UI) | 123 | 121 `NonDrawingGraphic` + 2 `UILineRenderer` |
| `8e675ab2…` (scène) | 1 | `NonDrawingGraphic` |
| `DATA` | 1 | `NonDrawingGraphic` |

## 3. Flux d'exécution

Aucun flux propre : ce sont des `Graphic` dont `OnPopulateMesh` est vide
(`NonDrawingGraphic`) ou génère une ligne (`UILineRenderer`). Unity les
reconstruit avec le `Canvas`.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `NonDrawingGraphic.OnPopulateMesh` | `UnityEngine.UI` | `VertexHelper` | mesh vide (raycast conservé) |
| `UILineRenderer.OnPopulateMesh` | `UnityEngine.UI` | points | mesh de ligne |

## 5. Points d'entrée

- `NonDrawingGraphic` : à poser sur un objet pour **bloquer les clics** vers
  l'arrière-plan sans afficher de visuel.
- `UILineRenderer` : `Points`/`LineList` (liste de `Vector2`), `LineThickness`,
  `color`.

## 6. Contraintes

- `NonDrawingGraphic` a `raycastTarget = true` par défaut : s'il est mal placé,
  il **avale** les clics.
- `UILineRenderer` fonctionne en coordonnées locales du `RectTransform`.
- 0 référence C# : tout est statique dans les prefabs.

## 7. Exemples techniques

```csharp
// Bloqueur de clic transparent
var blocker = go.AddComponent<UnityEngine.UI.Extensions.NonDrawingGraphic>();
blocker.raycastTarget = true;

// Ligne UI
var line = go.AddComponent<UnityEngine.UI.Extensions.UILineRenderer>();
line.Points = new[] { new Vector2(0,0), new Vector2(100,100) };
line.LineThickness = 2f;
```

## 8. Recettes

```powershell
python -u _lot22_locations.py UnityUIExtensions
python -u -c "import json;d=json.load(open('_audit_prefab_scripts.json',encoding='utf-8'));print(d['attached']['NonDrawingGraphic'], d['attached']['UILineRenderer'])"
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 123 `NonDrawingGraphic` + 2 `UILineRenderer` | **prouvé** | `_audit_prefab_scripts.json` |
| `GameObject` `RaycastBlocker` / `UI LineRenderer` | **prouvé** | `details` |
| 0 référence C# | **prouvé** | `_lot22_asm_refs.py` |

**État** : complet.