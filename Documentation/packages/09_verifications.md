# 09 — Vérifications

## 1. Scan assets

```powershell
python -u _audit_prefab_scripts.py
```

Sortie (2026-11-08) :

```
== data principale ==
  DATA                                                     mb=   996 unres=   2
== bundles Addressables ==
  133 bundle(s) scanne(s)
  853 reference(s) inter-bundle resolue(s) apres coup
  2 reference(s) non resolue(s) (fichier cible absent du jeu scanne)
  21 reference(s) sans cible identifiable

== totaux ==
MonoBehaviour resolus  : 114857
non resolus            : 23
couples (assembly, classe) : 887
classes distinctes     : 886
table MonoScript (classes) : 5302
```

| Mesure | Valeur |
|---|---:|
| `MonoBehaviour` rencontrés | 114 880 |
| résolus | **114 857 (99,98 %)** |
| non résolus | **23 (0,02 %)** : 21 `m_Script = {0,0}` + 2 *builtin resources* |
| couples (assembly, classe) posés | **887** |
| classes distinctes posées | **886** |
| classes `MonoScript` du joueur | **5 302** |
| assemblies avec ≥ 1 classe posée | **35** / 82 |

## 2. Agrégat par assembly

```powershell
python -u _lot22_report.py
```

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
| `MagicaClothV2` | 5 | 21 |
| `UnityUIExtensions` | 2 | 125 |
| `SimpleFileBrowser.Runtime` | 11 | 12 |
| `Vuplex.WebView` | 8 | 14 |
| `Tayx.Graphy` | 16 | 16 |
| `UI.Compass` | 4 | 14 |
| `VolumetricWarFogRuntime` | 2 | 12 |
| `CommandTerminal` | 1 | 1 |

## 3. Preuve code

```powershell
python -u _lot22_asm_refs.py
```

| Assembly | types cités par le jeu | verdict |
|---|---:|---|
| `MEC` | 1 (`CoroutineHandle`, 49 fichiers) | utilisé |
| `Tommy` | 4 (`TomlTable`/`TomlNode`/`TomlArray`/`TomlString`) | utilisé |
| `ALINE` | 1 (`CommandBuilder`) | utilisé |
| `UltEvents` | 1 (`PersistentArgument`) | marginal |
| `DoozyRuntime` | 48 | utilisé |
| `Facepunch.Steamworks.Win64` | 17 | utilisé (`steam/`) |
| `CommandTerminal` | 2 (`CommandArg`, `Terminal`) | utilisé |
| `UI.Compass` | 2 (`UICompass`, `UIDirectionalIndicator`) | utilisé |
| `VolumetricWarFogRuntime` | 1 (`VolumetricFogOfWar`) | utilisé |
| `MagicaClothV2` | 0 (hors homonymes) | **assets seulement** |
| `Flexalon` | 0 (hors homonymes) | **assets seulement** |
| `Tayx.Graphy`, `SimpleFileBrowser.Runtime`, `CsvUtil`, `Hextant`, `UniversalRenameTool`, `AutoTranslateUI`, `HonkPerf.*`, `GoogleApiFree`, `SimpleInterfaceTranslateApi`, `Sirenix.*` | 0 | voir `05` |

## 4. Contre-vérifications

| Vérification | Résultat |
|---|---|
| 0 composant **et** 0 type ⇒ package inerte | 13 assemblies (voir [`05`](05_packages_non_utilises.md)) |
| assembly compilée malgré 0 usage | `find_group.py HonkPerf` → 477 méthodes ; `CsvUtil` → 28 |
| homonymes `NonDrawingGraphic` | 123 `UnityUIExtensions` vs 2 `SimpleFileBrowser.Runtime` |
| homonymes `Bloom`/`Vignette`/`Fog`/`MotionBlur`/`ChromaticAberration` | tous **HDRP** ; `Unity.Postprocessing.Runtime` = 0 |
| homonyme `Keyboard` | `Vuplex.WebView` (1) ; `Unity.InputSystem` = 0 |
| `m_Script = {0,0}` | 21 objets, aucun package concerné |
| versions DLL | indicatives (pas de ressource Win32) |

## 5. Liens et blocs de code

```powershell
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```

Résultats attendus : `broken 0`, `odd_fences 0` (racine `packages` ajoutée au
vérificateur).

## 6. Marqueurs

Balayage de `Documentation/packages/` : 0 marqueur de travail en attente,
0 point en suspens, 0 brouillon, 0 caractère CJK. La présente fiche est la
seule à citer ces catégories (pour en compter les occurrences).

## 7. État global du lot

| Élément | État |
|---|---|
| 82 assemblies inventoriées | complet |
| 35 assemblies utilisés identifiés | complet |
| 13 assemblies inertes prouvés | complet |
| script `_audit_prefab_scripts.py` | complet (livrable LOT-22) |
| 11 fiches de service + 4 fonctions | complet |
| 23 références non résolues expliquées | complet (21 + 2) |