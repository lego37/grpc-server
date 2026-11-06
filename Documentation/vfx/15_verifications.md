# 15 — Vérifications

**Rôle** : commandes reproductibles pour vérifier chaque affirmation VFX.

Toutes les commandes partent de `E:\Battle Aces (Beta)\work\serveur\analysis`
sauf mention contraire.

---

## 1. Inventaire des assets

```powershell
python -u -c "import collections,os;tsv='_catalog_guid_addr.tsv';v=[l.split('\t')[1] for l in open(tsv,encoding='utf-8') if len(l.split('\t'))>1 and '/VFX/' in l.split('\t')[1]];print('total',len(v));print(collections.Counter(os.path.splitext(p)[1] for p in v).most_common(10))"
```

Attendu : `total 1098`, `.png` 412, `.prefab` 266, `.vfx` 123.

## 2. Catégories

```powershell
python -u -c "import re,collections;tsv='_catalog_guid_addr.tsv';c=collections.Counter();[c.update([re.search(r'/VFX/([^/]+)/',l.split('\t')[1]).group(1)]) for l in open(tsv,encoding='utf-8') if len(l.split('\t'))>1 and '/VFX/' in l.split('\t')[1] and re.search(r'/VFX/([^/]+)/',l.split('\t')[1])];print(c.most_common(6))"
```

Attendu : `_Textures` 404, `_Geo` 140, `02_Impact` 55, `01_Tracers` 55,
`00_Muzzle FX` 53, `04_Death` 46.

## 3. Bundles

```powershell
python -u -c "import json,collections;d=json.load(open('assets_map.json',encoding='utf-8-sig'));c=collections.Counter(v for k,v in d.items() if '/VFX/' in k);print(c.most_common(3))"
```

Attendu : `332d21f9…` 63, `3e0c18da…` 7, `778345ca…` 5.

## 4. Scènes

```powershell
python -u -c "import os;b=r'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets';[print(n,t.count('!u!2083052967')) for dp,dn,fn in os.walk(b) for n in fn if n.endswith('.unity') for t in [open(os.path.join(dp,n),encoding='utf-8-sig',errors='replace').read()] if t.count('!u!2083052967')]"
```

Attendu : `RGame1v1` 73, `RGame2v2` 43, `RGameTemplate` 32,
`RGamePlaneLarge` 17, `RGamePlane` 8.

## 5. Tables d'événements

```powershell
python -u -c "import re;t=open(r'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\EventCollectionTable.asset',encoding='utf-8-sig').read();print('assets',t.count('EventConfigAsset:'))"
```

Attendu : `assets 34`.

## 6. Désassemblage managers

```powershell
python -u il2cpp_disasm.py 0x183C0DCC0 0x183C0E4B0 0x183C0E800 0x183C0FBA0
python -u il2cpp_disasm.py 0x183C0E090 0x183C0D740 0x183C0DB50
```

Attendu : `Init`, `PlayGlobalVisualEffect`, `PlayVisualEffectInstance`,
`PlayLocalVisualEffect`, `ReclaimVisualEffects`, `IsFinished`, `Release`.

## 7. Désassemblage systèmes

```powershell
python -u il2cpp_disasm.py 0x183C28130 0x183C2AA70 0x183C29BF0
python -u il2cpp_disasm.py 0x183C5E090 0x183C635B0 0x183C62990
python -u il2cpp_disasm.py 0x183C4DDC0 0x183C22D20
```

Attendu : `InstancedVFXSystem..ctor`/`LateUpdate`,
`TracerSystem..ctor`/`OnTracerEvent`/`LateUpdate`, `SpraySystem.OnSpray`,
`EmoteSystem.TriggerEmote`.

## 8. Preuve négative tracer

```powershell
python -u il2cpp_disasm.py 0x183E98A00
```

Attendu : `NotImplementedException()` (les tracers ne gèrent pas de handle
looping).

## 9. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| entrées VFX | 1 098 |
| graphes `.vfx` | 123 |
| prefabs VFX | 266 |
| `EventConfigAsset` | 34 |
| `VisualEffect` en scène | 173 |
| top bundle VFX | 63 entrées |
| `TracerEffectEventConfig.CreateEventHandle` | exception |

## 10. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root ../../Documentation/vfx ../../Documentation
```

Attendu : aucun lien cassé.

## 11. Voir aussi

- [00_sources_et_preuves.md](00_sources_et_preuves.md)
- [10_assets_et_addressables.md](10_assets_et_addressables.md)
- [`../steam/15_verifications.md`](../steam/15_verifications.md)