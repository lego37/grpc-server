# UI.Compass

**Identité** : package **UI.Compass** (`UI.Compass.dll`, 4 classes
`MonoScript`, 38 méthodes) — **prouvé** (assets + code).
**Sources** : `Assets/Plugins/UI.Compass.dll` ; bundles `2fa2b6e7…`,
`dcdf94dd…`, `22afcd27…` ; `DiffableCs/UI.Compass/**`.

## 1. Rôle et frontière

Afficher une **boussole** et des **indicateurs directionnels** (flèches vers un
objectif hors écran). Le package **possède** le widget de boussole, les
indicateurs de bord d'écran et la coloration ; il **ne possède pas** le calcul
de direction (fourni par le jeu via `ObjectiveUIController`).

## 2. Cartographie

### 2.1 Classes posées (4 classes / 14 instances)

| Classe | Instances | Rôle |
|---|---:|---|
| `UICompassScreenEdge` | 9 | indicateur collé au bord de l'écran |
| `UICompass` | 2 | widget boussole principal |
| `UIDirectionalIndicator` | 2 | flèche vers une cible |
| `UICompassColorData` | 1 | asset de couleurs |

`GameObject` observés : `Compass`, `Bottom`, `Left`, `Top`,
`DirectionalIndicator`.

### 2.2 Emplacements

| Bundle | `AssetBundle.name` | Usage |
|---|---|---|
| `2fa2b6e7…` | `5b77b42499bc91a20f14036ad5eee12a.bundle` | `UICompass`, `UICompassScreenEdge` (prefab HUD) |
| `dcdf94ddb3d497da5d019d2532d55e07.bundle` | `3d97e66905a33667a2a217614d4a875b.bundle` | `UIDirectionalIndicator` |
| `22afcd27e427dc74c718d35a50f695e4.bundle` | `4cf532c592bffc725c832cc1599e976b.bundle` (7 917 assets) | `UICompassColorData` (asset de données) |

## 3. Flux d'exécution

```
UIInGameContent (RGame)  --ref--> UICompass
   -> la boussole lit l'orientation de la caméra (cap)
   -> UICompassScreenEdge / UIDirectionalIndicator positionnent les marqueurs
      sur le bord de l'écran quand la cible sort du champ

ObjectiveUIController (RGame.ObjectiveFramework) --ref--> UIDirectionalIndicator
   -> fournit la cible (objectif)
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `UICompass` | `UI.Compass` | caméra/cap | orientation affichée |
| `UIDirectionalIndicator` | `UI.Compass` | position cible | flèche de bord |
| `UICompassScreenEdge` | `UI.Compass` | cible | marqueur de bord |
| `UICompassColorData` | `UI.Compass` + `RectTransform` | — | couleurs |

Références de jeu prouvées : `UICompass` dans
`RGame/Uncapped/UI/UIInGameContent.cs` ; `UIDirectionalIndicator` dans
`RGame.ObjectiveFramework/Uncapped/ObjectiveFramework/ObjectiveUIController.cs`.

## 5. Points d'entrée

- `UICompass` sur le prefab HUD (`UIInGameContent`).
- `UIDirectionalIndicator` piloté par `ObjectiveUIController`.
- `UICompassColorData` : asset de couleurs (modifiable sans code).

## 6. Contraintes

- Dépend d'un `Canvas` (Screen Space) et d'un `RectTransform`.
- Les indicateurs supposent une caméra de jeu ; en menu, ils ne sont pas
  instanciés.
- `UICompassColorData` est un `ScriptableObject` : une couleur manquante laisse
  la valeur par défaut.

## 7. Exemples techniques

```csharp
// Le jeu fournit la cible ; le package affiche.
public class ObjectiveUIController : MonoBehaviour
{
    [SerializeField] private UIDirectionalIndicator _indicator;

    public void Track(Transform target)
    {
        _indicator.Target = target;   // suivi de bord d'ecran
        _indicator.enabled = true;
    }
}

// Boussole HUD
[SerializeField] private UICompass _compass;   // UIInGameContent
```

## 8. Recettes

```powershell
python -u _lot22_locations.py UI.Compass
python -u _lot22_asm_refs.py UI.Compass
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 4 classes / 14 instances | **prouvé** | `_audit_prefab_scripts.json` |
| `UICompass` référencé par `UIInGameContent` | **prouvé** | `_lot22_asm_refs.txt` (type unique) |
| `UIDirectionalIndicator` référencé par `ObjectiveUIController` | **prouvé** | idem |
| emplacements des bundles | **prouvé** | `_lot22_bundles_clean.txt` |

**État** : complet.