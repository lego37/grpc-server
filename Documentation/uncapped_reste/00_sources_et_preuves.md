# 00 — Sources et preuves

## 1. Périmètre mesuré

```powershell
python -u _audit_doc_coverage.py --missing Uncapped --limit 400
```

Sortie : `Uncapped : 1607 types, 276 absents de la documentation`.

Les 276 types sont répartis dans 7 assemblies (voir README). La liste brute est
`serveur/analysis/_cov_missing_u8.txt` ; l'inventaire complet (déclaration,
champs, membres, usage) est `serveur/analysis/_lot23_inventory.json`.

## 2. Sources de preuve

| Preuve | Fichier | Ce qu'elle donne |
|---|---|---|
| **Stub managé** | `DiffableCs/<assembly>/Uncapped/*.cs` | déclaration, champs + `//Field offset`, signatures, valeurs d'énumération |
| **`il2cpp.json`** | `serveur/Il2CppInspector_output/il2cpp.json` (`group`) | le type est **compilé** dans le build |
| **Sources de jeu** | `DiffableCs/RGame*`, `Assembly-CSharp*` | fichiers qui **citent** le type |
| **Désassemblage** | `serveur/analysis/il2cpp_disasm.py` | comportement des méthodes triviales |
| **Constantes .rdata** | `pefile` sur `GameAssembly.dll` | valeurs exactes des littéraux (`10.0`, `20.0`, `-96.0`, …) |

`VA = 0x180000000 + RVA`.

## 3. Outils LOT-23

| Outil | Rôle |
|---|---|
| `_audit_doc_coverage.py --missing Uncapped` | liste les types absents |
| `_lot23_inventory.py` | inventaire JSON (déclaration, membres, usage) |
| `_lot23_generate.py` | génère les 8 fiches de service |
| `find_group.py` | adresses des méthodes (VA) |
| `il2cpp_disasm.py` | désassemblage annoté |
| `pefile` | lecture des constantes flottantes |

## 4. Niveaux de preuve

| Niveau | Sens ici |
|---|---|
| **observé** | nature déduite du nom + des membres du stub (pas de comportement affirmé) |
| **prouvé** | comportement lu dans le désassemblage et/ou constantes lues dans `.rdata` |
| **compilé** | présence du `group` dans `il2cpp.json` |

**Aucune** phrase de ce dossier n'affirme un comportement non désassemblé : la
colonne « nature » est explicitement `observé`.

## 5. Reproduction

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\analysis"
python -u _audit_doc_coverage.py --missing Uncapped --limit 400
python -u _lot23_inventory.py
python -u _lot23_generate.py
```