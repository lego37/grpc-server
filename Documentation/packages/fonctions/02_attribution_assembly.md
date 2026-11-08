# Attribution classe → assembly → package

## 1. Contrat

Entrée : `attached` (classe → nombre d'instances) et `tables`
(classe → `m_AssemblyName` du `MonoScript`).
Sortie : pour chaque assembly, le nombre de classes posées et d'instances.

## 2. Algorithme

```text
pour chaque (classe, n) dans attached :
    si classe commence par "<" : ignorer          # sentinelles
    asm ← tables[classe]
    classes[asm].add(classe)
    instances[asm] += n
```

## 3. Pourquoi `m_AssemblyName` et pas le namespace

Plusieurs assemblies partagent un namespace (`Uncapped` est à la fois dans
`RGame.dll`, `RGame.Util.dll`, `RGame.Collections.dll`, …). Le **seul**
discriminant fiable est `MonoScript.m_AssemblyName`, lu sur l'objet
`MonoScript` réel.

Vérifié : `DoozyRuntime.dll` (454 classes) vs `RGame.UI.DoozyRuntime.Bindy.dll`
(33 classes) vs `RGame` (1 577) — trois assemblies distincts pour des noms
proches.

## 4. Résultat (prouvé)

| Assembly | classes | instances |
|---|---:|---:|
| `UnityEngine.UI` | 24 | 52 339 |
| `RGame` | 597 | 25 347 |
| `DoozyRuntime` | 47 | 14 377 |
| `Unity.TextMeshPro` | 8 | 6 742 |
| `Assembly-GraphicMaterialOverride` | 5 | 5 437 |
| `Unity.Localization` | 7 | 5 198 |
| `Unity.RenderPipelines.HighDefinition.Runtime` | 34 | 1 747 |
| `Flexalon` | 3 | 1 253 |
| `Animancer` | 2 | 935 |
| … | | |
| `MagicaClothV2` | 5 | 21 |

**35 assemblies** avec ≥ 1 classe posée, sur 82 dans la table `MonoScript`.

## 5. Cas limites

- Une classe homonyme dans deux assemblies : la clé est **`assembly|classe`**,
  construite à la résolution du `MonoScript` (et non après coup depuis un nom
  de classe). C'est ce qui permet de distinguer :
  `UnityUIExtensions.NonDrawingGraphic` (123) de
  `SimpleFileBrowser.Runtime.NonDrawingGraphic` (2), ou
  `Vuplex.WebView.Keyboard` (1) de `Unity.InputSystem`., ou encore les
  `Bloom`/`Vignette`/`Fog` de **HDRP** (utilisés) de ceux de
  `Unity.Postprocessing.Runtime` (0).
- Les classes `<unresolved>`/`<unreadable>` sont exclues des totaux.

## 6. Réutilisation

```python
import collections, json

d = json.load(open("_audit_prefab_scripts.json", encoding="utf-8"))
att, tab = d["attached"], d["tables"]
per = collections.defaultdict(lambda: [0, 0])   # asm -> [classes, instances]
seen = collections.defaultdict(set)
for cls, n in att.items():
    if cls.startswith("<"):
        continue
    asm = tab[cls]
    seen[asm].add(cls)
    per[asm][1] += n
for asm, s in seen.items():
    per[asm][0] = len(s)
for asm, (c, i) in sorted(per.items(), key=lambda kv: -kv[1][1]):
    print(f"{i:7d} {c:5d}  {asm}")
```