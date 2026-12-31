# 09 — Vérifications

**But** : permettre de rejouer toutes les mesures du domaine et de constater
qu'elles sont exactes, sans faire confiance au texte.

**Niveau** : **prouvé** (commandes exécutées le 2026-11-19).

---

## 1. Compter les fichiers et les dumps

```python
import os
assets = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
files = [os.path.join(dp, f) for dp, _, fs in os.walk(assets) for f in fs if f.endswith(".shader")]
dummy = [p for p in files if "DummyShaderTextExporter" in open(p, encoding="utf-8", errors="replace").read()]
big = [p for p in files if os.path.getsize(p) > 800]
print(len(files), len(dummy), len(big))
```

**Attendu** : `729 729 304`.

| Mesure | Attendu | Obtenu |
|---|---:|---:|
| fichiers `.shader` | 729 | 729 |
| contenant le marqueur de dump | 729 | 729 |
| taille > 800 octets | 304 | 304 |

---

## 2. Compter les noms distincts

```python
import re
name_re = re.compile(r'^Shader\s+"([^"]+)"', re.M)
names = set()
for p in files:
    m = name_re.search(open(p, encoding="utf-8", errors="replace").read(4096))
    if m:
        names.add(m.group(1).strip())
print(len(names))
```

**Attendu** : `540`.

> Piège : lire seulement les 4 premiers Ko suffit pour le **nom** (il est en
> tête), mais **pas** pour le marqueur de dump (parfois en fin de fichier).

---

## 3. Vérifier les familles

```python
from collections import Counter
# reprendre family() de 07_inventaire_export.md
print(Counter(family(n) for n in names))
```

**Attendu** (noms) : `VFX Graph 284`, `Fallback 63`, `Shader Graph 63`,
`HLSL 59`, `RichFX 40`, `UI 21`, `HDRP 4`, `Fog 3`, `Graphy 2`, `Autodesk 1`
— total **540**.

---

## 4. Vérifier la duplication des noms

```python
from collections import Counter
print(Counter(per_file_names).most_common(3))
```

**Attendu** : `HDRP/Lit` 53, `Hidden/Core/FallbackError` 53,
`Hidden/HDRP/FallbackError` 53.

C'est la preuve que le nom n'est pas un identifiant unique ([08](08_pieges_et_limites.md) §1).

---

## 5. Vérifier qu'un bundle contient bien du DXBC

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_shader_inventory.py      # ~14 s
python -u _ui_shader_disasm.py         # ~20 s
Select-String -Path _ui_shader_asm_index.json -Pattern 'DXBC' | Select-Object -First 1
```

**Attendu** : index non vide, chaque passe avec un hash et une taille DXBC.

---

## 6. Vérifier le désassemblage

```powershell
Get-ChildItem _ui_shader_asm_annotated\*.asm | Measure-Object
Select-String -Path _ui_shader_asm_annotated\*.asm -Pattern 'dcl_|sample|mul ' -List |
  Select-Object -First 3 Path
```

**Attendu** : 392 fichiers `.asm` (mesure du domaine UI), instructions SM4/SM5
lisibles.

---

## 7. Vérifier les liens et la structure du domaine

```powershell
python C:\Users\lego37\AppData\Local\Temp\opencode\doccheck_repo.py
```

**Attendu** : 0 lien cassé, 0 tableau irrégulier, 0 fence impaire.

---

## 8. Ce que ces vérifications ne prouvent pas

- Elles ne prouvent pas qu'un shader reconstruit est **visuellement** identique :
  c'est le protocole de [06](06_recettes.md) §5.
- Elles ne prouvent pas l'absence d'un shader dans un bundle non extrait : le
  scan porte sur les bundles livrés.

---

## 9. Voir aussi

- [07_inventaire_export.md](07_inventaire_export.md) — les données
- [08_pieges_et_limites.md](08_pieges_et_limites.md) — les pièges
- [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md) — conventions de preuve