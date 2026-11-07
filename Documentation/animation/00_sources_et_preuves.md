# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | champs + offsets des 51 types | `work/DiffableCs/` |
| `DiffableCs/Animancer/` | bibliothèque Animancer (contrat) | `work/DiffableCs/` |
| Export Unity | assets (EventConfigAsset, clips, AnimatorController) | `unity/ripped_2026_2_0_0/ExportedProject/Assets` |

Build de référence : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes | `serveur/analysis/` |
| `_anim_discover.py` | découverte initiale des types | `serveur/analysis/` (nouveau) |
| `_anim_types.py` | fige les **51 types** dans `_anim_types.txt` | `serveur/analysis/` (nouveau) |
| `_anim_extract.py` | API (champs/offsets, méthodes) → `_anim_api.txt` | `serveur/analysis/` (nouveau) |
| `_anim_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture | `serveur/analysis/` |

### 2.1 Découpage du lot

Il n'y a pas de namespace `Uncapped.Animation` : les types sont dans
`Uncapped`. `_anim_types.py` applique une règle reproductible :

- scan de `DiffableCs/RGame/Uncapped/` (assembly `RGame`), **hors** `UI`
  (LOT-12), `Systems` (LOT-01), `Signals` (LOT-03) ;
- nom contenant `Animation|Animancer|Clip|Timeline|TriggerEvent|AnimatorParameter|AnimAttack|SoundClip|AudioContainerPlayable|OneOff|EventClipIndex|SyncAnimation|MixerClip|CullAnimation|VFXAnimation|CommonAnimation|UnitAnimation|EventOwnerAnimation|IAnimation|IClipConfig|IEventOwnerAnimation`.

Résultat : **51 types**.

Types **hors scoop direct** mais liés (en annexe) : `PlayAnimancerClipsAutoHide`,
`PlayAnimancerOnEnable` (`RGame.Util`), `AnimancerPerfRig`, `AnimancerTestRig`
(`Assembly-CSharp`), la bibliothèque `Animancer`.

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Un événement d'animation est porté par un `EventConfigAsset` (voir
  [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)) :
  ici on documente la partie **anime**.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_anim_types.txt` | 51 types | `python -u _anim_types.py` |
| `_anim_api.txt` / `.u8.txt` | API | `python -u _anim_extract.py > _anim_api.txt` |
| `_anim_table.md` / `.u8.md` | table | `python -u _anim_table.py > _anim_table.md` |
| `_dis_anim_core.txt` | `Trigger`/`Play`/`CreateEventHandle` | `python -u il2cpp_disasm.py 0x183BA20A0 0x183BA2110 0x183BA22C0 0x183BA3B30` |
| `_dis_anim_runtime.txt` | `Play`, `PlayInternal`, `CommonAnimationComponent.Play` | `python -u il2cpp_disasm.py 0x183BA3B30 0x183BA48B0 0x183B9C0F0 0x183BA4700` |
| `_dis_anim_sync.txt` | post-updaters, `OneOffAnimation.Play` | `python -u il2cpp_disasm.py 0x183BA9E40 0x183BAA220 0x183BA6280 0x183BA6420 0x183B1C450` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`10_animancer_et_bridge.md`](10_animancer_et_bridge.md)
- [`08_verifications.md`](08_verifications.md)