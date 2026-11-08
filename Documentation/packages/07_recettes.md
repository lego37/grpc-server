# 07 — Recettes reproductibles

Depuis `serveur/analysis`. Toutes les commandes sont idempotentes.

## R1 — Prouver qu'un composant est posé sur un asset

```powershell
# 1) scan complet (toutes les sources)
python -u _audit_prefab_scripts.py

# 2) lire le compteur d'une classe
python -u -c "import json;d=json.load(open('_audit_prefab_scripts.json',encoding='utf-8'));print(d['attached'].get('MagicaCloth'))"
# -> 5
```

## R2 — Localiser les usages d'un package

```powershell
python -u _lot22_locations.py MagicaClothV2
# ==============================================================================
# MagicaClothV2 : 5 classes, 21 instances
#      5  MagicaCloth
#         7109ff765ba1e87e...(3)
#         778345ca1f1c553d...(2)
#         GO: Magica Cloth, Magica Cloth, Magica Cloth
```

## R3 — Nommer les assets d'un bundle

```powershell
python -u _lot22_bundle_info.py > _lot22_bundles.txt   # lire m_Container
# ou, cible :
python -u -c "import UnityPy;e=UnityPy.load(r'...\7109ff765ba1e87e7028140b1bca99c6.bundle');
[print(c[0]) for o in e.objects if o.type.name=='AssetBundle' for c in (o.read().m_Container or [])]"
```

## R4 — Prouver l'usage par le code

```powershell
python -u _lot22_asm_refs.py ALINE UltEvents MEC Tommy MagicaClothV2
```

Puis **vérifier chaque nom non ambigu** :

```powershell
python -u _lot22_whois_type.py CommandBuilder PersistentArgument Plane RenderData
# CommandBuilder -> ALINE.dll/Drawing/CommandBuilder      (unique -> preuve)
# Plane          -> UnityEngine..., Silk.NET.Maths, ...     (ambigu -> ecarte)
```

## R5 — Rejouer la résolution d'un `MonoBehaviour`

```python
import UnityPy, struct
B = r"...\StandaloneWindows64\b4db037eef029a3807aada7f12f1ecdc.bundle"
env = UnityPy.load(B)
scripts = {}                       # (fichier, path_id) -> classe
for o in env.objects:
    if o.type.name == "MonoScript":
        scripts[(id(o.assets_file), o.path_id)] = o.read().m_ClassName
for o in env.objects:
    if o.type.name != "MonoBehaviour":
        continue
    raw = o.get_raw_data()
    fid = struct.unpack_from("<i", raw, 16)[0]      # m_Script.fileID
    pid = struct.unpack_from("<q", raw, 20)[0]      # m_Script.pathID
    f = o.assets_file
    if fid:                                          # externals[fid-1]
        import os
        name = os.path.basename(f.externals[fid-1].path)
        # ... retrouver le SerializedFile `name`
    print(os.path.basename(f.name), pid,
          scripts.get((id(f), pid)))
```

## R6 — Inventaire complet et verdicts

```powershell
python -u _lot22_report.py        # agrégat par assembly
python -u _lot22_inventory.py     # version + #scripts + #cls posees + verdict
```

## R7 — Vérifier qu'un package est bien **absent** (preuve négative)

```powershell
# a) aucun composant ?
python -u -c "import json;d=json.load(open('_audit_prefab_scripts.json',encoding='utf-8'));
t=d['tables'];import re;rx=re.compile('HonkPerf',re.I);
print([c for c in d['attached'] if rx.search(c)])"
# -> []

# b) aucun type reference ?
python -u _lot22_asm_refs.py HonkPerf.NET.Core HonkPerf.NET.RefLinq
# -> AUCUNE reference de type dans le jeu

# c) l'assembly est bien dans le build (contre-preuve de « package absent »)
python -u find_group.py HonkPerf | Select-Object -Last 1
```

## R8 — Restreindre le scan (débogage)

```powershell
python -u _audit_prefab_scripts.py --main        # data principale seule (~1 s)
python -u _audit_prefab_scripts.py --bundles     # bundles seuls (~5-8 min)
python -u _audit_prefab_scripts.py --root "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
```

## R9 — Vérifier la couverture documentaire

```powershell
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```
