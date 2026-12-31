# 10 — Assets et Addressables

**Rôle** : inventorier les assets VFX, leurs catégories, leurs bundles et les
conventions d'adressage, pour pouvoir reconstruire ou remplacer un VFX.

Preuves : `serveur/analysis/_catalog_guid_addr.tsv`,
`serveur/analysis/assets_map.json`, exports `ripped_2022_3_40f1` /
`ripped_2026_2_0_0`.

---

## 1. Volumétrie

- **1 098** entrées VFX dans `_catalog_guid_addr.tsv` (filtre `/VFX/`) ;
- **56** entrées VFX supplémentaires hors `RGame/Content/VFX` (unités/HQ) ;
- extensions :

| Extension | Nombre | Rôle |
|---|---:|---|
| `.png` | 412 | textures (bruit, trails, distorsion) |
| `.prefab` | 266 | prefabs VFX jouables |
| `.vfx` | 123 | graphes Visual Effect Graph |
| `.mesh` | 89 | géométries (`_Geo`) |
| `.fbx` | 60 | modèles (oiseaux, débris) |
| `.mat` | 38 | matériaux |
| `.shadergraph` | 32 | sous-graphes (`_Shader Subgraphs`) |
| `.tga` | 32 | textures |
| `.anim` | 14 | animations |
| `.asset` | 12 | ScriptableObjects (SDF, configs) |
| `.playable` | 5 | timelines |
| autres | ~15 | `.psd`, `.jpg`, `.controller`, `.shader`, `.tif` |

---

## 2. Catégories

| Catégorie | Entrées | Contenu |
|---|---:|---|
| `_Textures` | 404 | bruit, trails, distorsion, shapes |
| `_Geo` | 140 | meshes et FBX |
| `02_Impact` | 55 | impacts de projectiles |
| `01_Tracers` | 55 | tracers |
| `00_Muzzle FX` | 53 | flashes de bouche |
| `04_Death` | 46 | morts d'unités |
| `Missile Trails` | 23 | traînées de missiles |
| `Deprecated` | 21 | assets non utilisés |
| `_Noises` | 21 | bruit |
| `06_Speed Driven Afterburner` | 17 | post-combustion |
| `Blink` | 16 | téléportation |
| `Orbital Heat Beam` | 16 | faisceau orbital (HQ) |
| `03_Splatter` | 15 | éclaboussures |
| `_6WayLitParticles` | 14 | particules éclairées |
| `_Shaders` | 13 | shaders VFX |
| `Thruster` | 12 | propulseurs |
| `ShellEjection` | 12 | éjection de douilles |
| `Environment` | 11 | ambiance |
| `Fire` | 11 | feu |
| `Smoke` | 10 | fumée |
| `Dusted` | 10 | poussière (HQ) |
| `Electricity` | 9 | électricité |
| `SnowGlobe` | 8 | boule de neige (HQ) |
| `Fireworks` / `Twitch Fireworks` | 13 | feux d'artifice |
| `Sprays` | 4 | sprays |
| `Heal` | 4 | soins |
| `_SDFs` / `SDF Circuits` | 3 | champs de distance |
| `UI` | 1 | VFX UI |

Autres : `Overclock`, `WaspBladeGlow`, `Kraken_Halo`, `Sonic Rings`,
`Teleport Out`, `Melee Damage`, `Expansion Explosion`, `Disintegration`,
`HQ Damage Intanced`, `Bullet Hit Fan Fountain`, `plane collision effect`,
`HUD FX`, `Confetti`, `worker VFX`, `birds`, `Worldspace Examples`, `Mist`,
`Birth`, `Death Legacy`.

---

## 3. Bundles

Les VFX sont répartis dans des bundles Addressables. Top bundles :

| Bundle | Entrées VFX |
|---|---:|
| `332d21f96681444d9c4411dd5fdf6ecd.bundle` | 63 |
| `3e0c18da02498fcf9a28dc4d6e65854b.bundle` | 7 |
| `778345ca1f1c553d31efe497853950ef.bundle` | 5 |
| `845710481a49453be54f699508782f6b.bundle` | 5 |
| `53ca84d66146b88420cc651e4f1e1193.bundle` | 4 |
| `7109ff765ba1e87e7028140b1bca99c6.bundle` | 4 |

Les tables d'événements vivent dans `22afcd27e427dc74c718d35a50f695e4.bundle` :

```text
EventCollectionTable.asset
EventCollectionLabelTable.asset
EventRequirementTable.asset
EventRequirementDataTable.asset
AlertEventRequirementTable.asset
AlertEventTable.asset
SoundEventLimiterTable.asset
```

### 3.1 Addressables vs export

| Espace | Exemple | Usage |
|---|---|---|
| GUID export (AssetRipper) | `31a687e3be1413e47a5488f173651893` | fichiers `.meta` |
| Adresse catalogue | `Assets/RGame/Content/VFX/...` | chargement Addressables |
| GUID catalogue | `60dca22f7df858242b36f138e37f82ac` | clé de bundle |
| Bundle | `c072a1a956f8f9f33c43dc30422eafb5.bundle` | fichier |

Ne pas confondre : une référence de prefab dans un asset utilise le **GUID
export** (`{fileID, guid}`), tandis que le chargement runtime utilise
l'**adresse**.

---

## 4. Résolution d'un VFX

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# par nom de prefab
Select-String -Path 'assets_map.json' -Pattern 'VFX_PredatorDeath'

# par catégorie
Select-String -Path '_catalog_guid_addr.tsv' -Pattern 'Content/VFX/02_Impact/'

# bundle d'une entrée
Select-String -Path 'assets_map.json' -Pattern 'PredatorDeath'
```

Exemple réel :

```text
Assets/RGame/Content/VFX/02_Impact/Graphs/Generic_Splash_VFG.vfx
  -> catalogue 0089921b3ee98fb4a9153696fe70e8f6
```

---

## 5. Données d'événements

- `EventCollectionTable.asset` : 34 `EventConfigAsset` ;
- `*-Events-*.asset` : `HQ-Events-Default`, `Worker-Events-Default`,
  `HQ-Events-Legacy-Elite`, etc. ;
- un `EventConfigAsset` référence des prefabs VFX par GUID export.

Exemple :

```yaml
_visualEffects:
- {fileID: 6514724804207875695, guid: 2a9cb7b0805e64f458310d1cf71b0b76, type: 2}
```

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| chercher un VFX par nom de fichier | les prefabs ont des noms courts (`VFX_...`) |
| un seul bundle VFX | 20+ bundles |
| GUID export = adresse | deux espaces différents |
| `.prefab` = graphe | le graphe est `.vfx`, le prefab l'instancie |
| `Deprecated/` utilisé | non, conservé pour référence |
| assets absents de l'export | vérifier les bundles (leçon `scanline_distorted`) |

## 7. Vérifications

```powershell
python -u -c "import collections,json;d=json.load(open('assets_map.json',encoding='utf-8-sig'));print(sum(1 for k in d if '/VFX/' in k))"
Select-String -Path '_catalog_guid_addr.tsv' -Pattern '/VFX/' | Measure-Object
```

Voir aussi : [11_scenes_et_chargement.md](11_scenes_et_chargement.md),
[13_recettes.md](13_recettes.md).