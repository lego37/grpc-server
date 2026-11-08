# Flexalon

**Identité** : bibliothèque **Flexalon** (`Flexalon.dll`, 28 classes
`MonoScript`, 721 méthodes) — **prouvé** (assets).
**Sources** : `unity/ripped_2022_3_40f1/ExportedProject/Assets/Plugins/Flexalon.dll` ;
bundles `2fa2b6e7…` (UI) et `8e675ab2…` (scène racine) ;
`DiffableCs/Flexalon/**`.

## 1. Rôle et frontière

Flexalon est un **moteur de mise en page 3D/UI par contraintes** : chaque objet
reçoit un `FlexalonObject` (taille, marges, offset, échelle) et un
`FlexalonResult` (taille/position résolues) ; un composant **`Layout`** calcule
l'arrangement des enfants.

Flexalon **possède** le calcul de taille/position et les contraintes ; il
**ne possède pas** le rendu (`RectTransform`/`Transform` restent Unity) ni la
logique d'écran.

## 2. Cartographie

### 2.1 Classes posées (3 classes / 1 253 instances)

| Classe | Instances | Rôle |
|---|---:|---|
| `FlexalonResult` | 638 | résultat calculé (taille/offset/position) stocké sur le nœud |
| `FlexalonObject` | 614 | paramètres du nœud (taille, marges, padding, offset, échelle, rotation) |
| `Flexalon` | 1 | **manager racine** (`_updateInEditMode`, `_updateInPlayMode`, `_skipInactiveObjects`, `_inputProvider`) |

`GameObject` observés : `UnitAttacksText`, `UnitTraitText`, … (libellés d'UI
d'unité) et le nœud racine `Flexalon`.

### 2.2 Emplacements

| Bundle | `AssetBundle.name` | Contenu |
|---|---|---|
| `2fa2b6e70fed51f3d26c422052c7443a.bundle` | `5b77b42499bc91a20f14036ad5eee12a.bundle` (1 720 assets) | `FlexalonObject` + `FlexalonResult` |
| `8e675ab2882c5c16dacec2b050003038.bundle` | `cdc943fcab2a5cc156afa2faed61ff6a.bundle` (1 asset) | `Flexalon` (manager) sur le `GameObject` racine `RGame` |

### 2.3 Configuration sérialisée (prouvée)

`FlexalonObject` (`_version = 4`) :

| Champ | Valeur observée |
|---|---|
| `_widthType` / `_width` | `2` / `100.0` |
| `_heightType` / `_height` | `2` / `100.0` |
| `_maxWidthType` / `_maxWidth` | `1` / `255.0` |
| `_offset` / `_scale` / `_rotation` | `(0,0,0)` / `(1,1,1)` / identité |
| marges (`_marginLeft/Right/Top/Bottom`) | `0` |
| padding (`_paddingLeft/Right/Top/Bottom`) | `0` |
| `_skipLayout` | `0` |

`Flexalon` (manager) :

| Champ | Valeur |
|---|---|
| `_updateInEditMode` | `1` |
| `_updateInPlayMode` | `1` |
| `_skipInactiveObjects` | `1` |
| `_inputProvider` | `null` |

## 3. Flux d'exécution

```
[Scene] GameObject "RGame"
   └─ Flexalon (manager)   _updateInEditMode=1, _updateInPlayMode=1

[UI prefab] parent … enfants porteurs de FlexalonObject
   FlexalonNode (interne) : _dirty / _hasResult / _parent / _children
   Flexalon (manager).Update() : parcourt les nœuds sales
       -> Measure(nœud, size, min, max)      [Flexalon.Layout]
       -> Arrange(nœud, layoutSize)          [Flexalon.Layout]
       -> écrit FlexalonResult(size, offset, ...)
```

**Constat prouvé** : dans ce build, **aucun** composant de layout
(`FlexalonFlexibleLayout`, `FlexalonGridLayout`, `FlexalonCurveLayout`,
`FlexalonRadialLayout`, `FlexalonShapeLayout`, `FlexalonCircleLayout`, … — les
28 classes existent dans `Flexalon.dll`) n'est **attaché à un asset**. Seuls
`Flexalon` (manager), `FlexalonObject` et `FlexalonResult` le sont.

⇒ La taille/position des nœuds vient donc des **`FlexalonResult` sérialisés**
(valeurs calculées en éditeur) et du **manager** qui les rafraîchit ; aucune
contrainte de layout n'est recalculée à l'exécution dans ce build.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Flexalon.Update` (manager) | `Flexalon` | nœuds `FlexalonObject` | `FlexalonResult` |
| `FlexalonNode.Measure/Arrange` | `Flexalon.Layout` (interface) | `Vector3 size/min/max` | `Bounds` / positions |
| `FlexalonResult` | Unity `Transform`/`RectTransform` | — | taille/offset stockés |

Aucune dépendance depuis `RGame.dll` (0 référence de type).

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| changer une taille | `FlexalonObject._width`/`_height` (+ `SizeType`) sur le prefab |
| ajouter un layout actif | ajouter un `FlexalonFlexibleLayout`/`FlexalonGridLayout` sur le **parent** (non utilisé aujourd'hui) |
| piloter par code | `Flexalon.Flexalon` (manager) — **non fait** dans ce build |
| recalculer en éditeur | `_updateInEditMode = 1` (déjà actif) |

## 6. Contraintes

- **Aucune référence C#** : on ne peut pas modifier le layout par script de jeu.
- `FlexalonObject` est `[DisallowMultipleComponent]`.
- `SizeType` : `0 = None`, `1 = OfParent`, `2 = Fixed` (les valeurs observées
  `_widthType = 2` / `_heightType = 2` = taille fixe en pixels).
- Les `FlexalonResult` sont **sérialisés** : modifier un `FlexalonObject` en
  éditeur exige un recalcul (`Flexalon > Update Layout`).
- Pas d'`InputProvider` : pas d'interaction Flexalon (drag/resize) à
  l'exécution.

## 7. Exemples techniques

```csharp
// Reproduire le modèle de données observé (aucun code de jeu requis)
var obj = go.AddComponent<FlexalonObject>();
obj.WidthType  = SizeType.Fixed;  obj.Width  = 100f;
obj.HeightType = SizeType.Fixed;  obj.Height = 100f;
obj.MaxWidthType = SizeType.OfParent; obj.MaxWidthOfParent = 1f;
obj.Offset = Vector3.zero;
obj.Scale  = Vector3.one;

// Manager (sur le root de scène)
var mgr = root.AddComponent<Flexalon>();
mgr.UpdateInEditMode  = true;
mgr.UpdateInPlayMode  = true;
mgr.SkipInactiveObjects = true;

// (optionnel) layout actif — PAS dans le build retail
var layout = parent.AddComponent<FlexalonFlexibleLayout>();
```

## 8. Recettes

```powershell
python -u _lot22_locations.py Flexalon
python -u -c "import json;d=json.load(open('_audit_prefab_scripts.json',encoding='utf-8'));print([c for c,v in d['tables'].items() if v=='Flexalon' and d['attached'].get(c)])"
# -> ['Flexalon', 'FlexalonObject', 'FlexalonResult']
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 3 classes / 1 253 instances | **prouvé** | `_audit_prefab_scripts.json` |
| `FlexalonObject` config (100×100, max 255) | **prouvé** | lecture UnityPy du bundle `2fa2b6e7…` |
| manager `Flexalon` sur `RGame` | **prouvé** | bundle `8e675ab2…` |
| **aucun** composant de layout attaché | **prouvé (négatif)** | table `MonoScript` du bundle `2fa2b6e7…` = `{FlexalonObject, FlexalonResult}` |
| 0 référence C# | **prouvé** | `_lot22_asm_refs.py Flexalon` → 1 faux positif (`Directions`) |

**État** : complet.