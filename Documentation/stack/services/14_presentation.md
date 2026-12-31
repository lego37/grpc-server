# 14 — Présentation (scènes, HDRP, UI)

## Rôle

Charger et afficher les scènes de menu et de partie, le pipeline HDRP, les
canvases d'UI et les effets.

## Cartographie

| Élément | Source |
|---|---|
| `RGameMenuScene.unity` | bundle `b4db037eef029a3807aada7f12f1ecdc` |
| `RGameManagers` (scène de managers) | bundle (scènes de jeu) |
| `UIPopupCanvas` / `UIPostGameCanvas` | scènes/prefabs |
| `HDRenderPipelineAsset` | `HDRP/` |
| `UnitPreviewRT` | bundle `8779b549651992b1586b32e7d7927266` |
| `CosmeticPreviewRenderTexture` | bundle `2fa2b6e70fed51f3d26c422052c7443a` |

Scènes de jeu : `RGame1v1`, `RGame2v2`, `RGamePlane`, `RGameTemplate` (dossiers
de l'export S3).

## Flux

```text
boot -> RGameMenuScene (menus, Hangar, UI)
partie -> scène de map (RGame1v1/2v2) + UIPostGameCanvas
fin    -> retour RGameMenuScene
```

## Dépendances

- HDRP (pipeline, volumes, passes custom) — voir `HDRP/`.
- Addressables (chargement des scènes/prefabs).
- `UIPoolManager` (prefabs d'UI), `UnitPoolManager` (unités 3D).

## Points d'entrée

| Objectif | Où |
|---|---|
| Changer une scène | bundle Addressables |
| Changer un canvas | prefab (UI) |
| Changer un effet | `HDRP/`, `richfx/`, `vfx/` |

## Contraintes

- HDRP : exposition et bloom calibrés sur la capture retail (voir
  `../04_points_ouverts.md` §3.11).
- Les `RenderTexture` peuvent être absentes de l'export (dans un bundle).
- Les scènes de map sont chargées par Addressables, pas par nom de fichier.

## Exemples techniques

```python
# inspection d'un bundle de scène
import UnityPy
env = UnityPy.load(r"...\b4db037eef029a3807aada7f12f1ecdc.bundle")
for o in env.objects:
    if o.type.name == "GameObject":
        print(o.read().m_Name)
```

## Recette

```powershell
python -u serveur\analysis\_bundle_prefabs.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\b4db037eef029a3807aada7f12f1ecdc.bundle"
```

## Limites

Le rendu exact (exposition HDRP) demande une calibration sur capture retail ;
les shaders sont du bytecode DXBC (voir `HDRP/` et `ui_menus/shaders/`).