# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/Assembly-CSharp/` | scripts globaux | `work/DiffableCs/` |
| `DiffableCs/Assembly-CSharp-firstpass/` | utilitaires first-pass | `work/DiffableCs/` |

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_asm_types.py` | fige les **13 types** uniques | `serveur/analysis/` (nouveau) |
| `_asm_services_check.py` | couverture services | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py "(global)"` | types non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

`_audit_roadmap_types.py "(global)"` liste 92 types, dont 77 occurrences non
mentionnées — mais seulement **13 noms uniques** : les 15 `MonoScriptData` et
51 `__StaticArrayInitTypeSize` sont **dupliqués dans chaque assembly**.

`_asm_types.py` fige ces **13 noms** (10 scripts + 3 types générés).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les types générés (`MonoScriptData`, `__StaticArrayInitTypeSize`,
  `__JobReflectionRegistrationOutput__*`) sont documentés **une fois** ; ils
  sont identiques dans tous les assemblies.

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_asm_types.txt` | 13 types | `python -u _asm_types.py` |
| `_dis_asm.txt` | `Setup`, `Render`, `InstantiateNewEffect`, `SetColor` | `python -u il2cpp_disasm.py 0x1807CE4A0 0x1807CE680 0x1807CFA50 0x1807CEEC0` |

---

## 5. Voir aussi

- [`01_scripts_globaux.md`](01_scripts_globaux.md)
- [`08_verifications.md`](08_verifications.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)