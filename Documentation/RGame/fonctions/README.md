# Fonctions managées `RGame` — comportement et réimplémentation

**But** : documenter **ce que fait réellement chaque méthode** de l'assembly
`RGame` (pas seulement son nom), ses entrées/sorties, son algorithme, et
**comment la réimplémenter proprement**.

**Source** : `GameAssembly.dll` build `37822` (SHA-256
`E59D08C0...4C7C2BDF80C4E758`), désassemblé avec
[`../../IA_Navigation_Collisions/outils/`](../../IA_Navigation_Collisions/outils/README.md)
et `serveur/analysis/il2cpp_disasm.py` (annoté par `il2cpp.json`).
Les corps IL de `RGame.dll` exporté sont des **stubs** : la preuve est ici.

**Conventions d'adresses** : ce dossier donne des **RVA** (comme les fiches
`RGame/`) ; VA absolue = `0x180000000 + RVA`. Les offsets `+0x...` sont des
offsets de champ managé (dump `DiffableCs`).

---

## Template d'une fiche

```markdown
# <Sous-système> — <rôle en une phrase>

**Niveau** : prouvé / observé / inféré
**Sources** : fichiers, adresses

## 1. Rôle et frontière
## 2. Cartographie (types, champs, offsets)
## 3. Flux d'exécution (ordre, méthode par méthode)
## 4. Comportement de chaque méthode (E/S, algorithme)
## 5. Dépendances (méthodes appelées)
## 6. Points d'entrée (où intervenir)
## 7. Contraintes
## 8. Exemples techniques (signatures, pseudo-code de réimplémentation)
## 9. Preuves
```

---

## Index et avancement

| # | Sous-système | Fiche | État |
|---:|---|---|---|
| 1 | Boot, `RGameInit`, `RGameSingleton.Init`, `ServiceManager` | [`01_boot_et_init.md`](01_boot_et_init.md) | **complet** |
| 2 | FSM (14 états : `TransitionIn/Update/TransitionOut`) | [`02_fsm_etats.md`](02_fsm_etats.md) | **complet** |
| 3 | Pont `Simulation` (monde natif, thread, frames, replay) | [`03_pont_simulation.md`](03_pont_simulation.md) | **complet** |
| 4 | Carte (`MapManager`, `Map`, `MapMeta`) | [`04_carte.md`](04_carte.md) | **complet** |
| 5 | Réseau client (`FrontServerIntegration`, `GameServerIntegration`) | [`05_reseau_client.md`](05_reseau_client.md) | **complet** |
| 6 | Gameplay (`RGameInstance`, `UnitManager`, caméra, entrées, FOW, IA) | [`06_gameplay.md`](06_gameplay.md) | **complet** |
| 7 | Replay (`Replay`, états, smoke tests) | [`07_replay.md`](07_replay.md) | **complet** |
| 8 | Données et progression (`StaticGameData`, tables) | [`08_donnees_et_progression.md`](08_donnees_et_progression.md) | **complet** |
| 9 | Plateforme (Steam, audio, télémétrie) | [`09_plateforme.md`](09_plateforme.md) | **complet** |

> Chaque fiche est fondée sur le **désassemblage annoté** de `GameAssembly.dll`
> (`il2cpp_disasm.py`), qui annote chaque `call` avec le nom et la signature
> de la méthode cible issu de `il2cpp.json`.

---

## Outils de reproduction

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# signatures + RVA de toutes les méthodes
Select-String -Path names_index.tsv -Pattern '^[0-9a-f]+\tSimulation\.'

# désassemblage annoté (noms + chaînes) d'une méthode par RVA
python il2cpp_disasm.py 0x3e67540

# extraire la trace compacte (appels annotés dans l'ordre)
python C:\Users\lego37\AppData\Local\Temp\opencode\trace_dis.py <dump.txt>
```

`il2cpp_disasm.py` s'appuie sur `il2cpp.json`
(`serveur/Il2CppInspector_output/`) et `paths.py`.

---

## Anti-répétition

1. **Les corps IL de `RGame.dll` sont des stubs** : ne jamais conclure depuis
   eux. La preuve est dans `GameAssembly.dll`.
2. **Ghidra n'importe pas `GameAssembly.dll`** (121 Mo, > délai) : utiliser
   `il2cpp_disasm.py` (Capstone + index IL2CPP).
3. **Un `call` sans `;=` n'est pas forcément une méthode inconnue** : il peut
   s'agir d'un thunk IL2CPP (`0x18061CC00` = class-init) ou d'un appel virtuel
   `call rax`. Ne pas confondre.
4. Voir [`../../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../../LEDGER/02_erreurs_a_ne_pas_repeter.md).