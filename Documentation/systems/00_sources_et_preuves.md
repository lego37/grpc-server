# 00 — Sources, outils et preuves

**Rôle** : dire d'où vient chaque affirmation de ce dossier, comment la
revérifier en une commande, et quelles limites de méthode s'appliquent.

**Niveau de preuve global** : **prouvé** pour les signatures, les offsets, les
ordres d'appel et les abonnements ; **inféré** pour deux points explicitement
marqués (voir §6).

---

## 1. Les sources

| # | Source | Chemin | Contenu | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `work/DiffableCs/RGame/Uncapped/Systems/` | types, champs (+offsets), signatures | **corps vides** (stubs IL) |
| S2 | Binaire natif | `GameAssembly.dll` (build `37822`) | corps réels | pas de noms sans index |
| S3 | Index de noms | `serveur/analysis/names_index.tsv` | `RVA \t nom \t signature` | alias de code fusionné |
| S4 | Métadonnées IL2CPP | `serveur/analysis/Il2CppInspector_output/il2cpp.json` | résolution des `TypeInfo` et des chaînes | — |
| S5 | Désassemblages produits | `serveur/analysis/_dis_sys_*.txt`, `_extract/` | preuves horodatées | artefacts générés |
| S6 | Documentation existante | `../RGame/`, `../vfx/`, `../HDRP/` | contrats déjà établis | ne pas dupliquer |

**S1 est le point de départ, jamais la preuve du comportement.** Exemple :
`FundSystem.Sim_FrameUpdatedEvent` a un corps vide dans `DiffableCs`, mais le
natif montre `MapSystem.TryGetMapBaseFund(...)` puis
`SetRemainingResources(float)`.

---

## 2. Les outils

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis` sauf mention contraire.

| Outil | Usage | Exemple |
|---|---|---|
| `_method_index.py` | lister les méthodes d'une classe et leurs RVA | `python -u _method_index.py FundSystem.` |
| `_method_index.py --rva` | retrouver le nom d'une adresse | `python -u _method_index.py --rva 0x183C252C0` |
| `il2cpp_disasm.py` | désassembler une ou plusieurs VA, avec annotations | `python -u il2cpp_disasm.py 0x183DE1510` |
| `_sys_extract.py` | désassembler **toutes** les méthodes d'une classe + squelette | `python -u _sys_extract.py FundSystem` |
| `_il2cpp_type_refs.py` | trouver qui référence un `TypeInfo` | `python -u _il2cpp_type_refs.py --all FundSystem` |
| `_audit_roadmap_types.py` | vérifier qu'un lot couvre bien les types | `python -u _audit_roadmap_types.py Uncapped.Systems` |
| `_audit_doc_coverage.py` | mesurer la couverture documentaire | `python -u _audit_doc_coverage.py` |

### 2.1 `_sys_extract.py`

Produit deux fichiers par classe dans `_extract/` :

```text
FundSystem.dis.txt    # désassemblage complet de toutes les méthodes
FundSystem.skel.txt   # en-têtes + lignes annotées « ;= ... » seulement
```

Le squelette suffit dans la majorité des cas : il donne la séquence
`TypeInfo` / appels (`;= TypeInfo:...`, `;= Void Method(...)`) qui décrit le
flux. Le `.dis.txt` sert quand un test de branche ou un offset de champ est
nécessaire.

### 2.2 Sortie du désassembleur

| Annotation | Sens |
|---|---|
| `;= TypeInfo:X` | chargement du `TypeInfo` de `X` (initialisation de type) |
| `;= Void Foo(Bar)` | appel de `Foo` (cible résolue par `il2cpp.json`) |
| `;= \"texte\"` | chaîne littérale (souvent un message de log) |

---

## 3. Conventions

### 3.1 Adresses

| Forme | Sens |
|---|---|
| `0x183C252C0` | VA absolue (base IL2CPP `0x180000000`) |
| `3c252c0` | RVA, telle que dans `names_index.tsv` |
| `+0x10` | offset de champ, tel que dans `DiffableCs` |

### 3.2 Encodage des dumps

`il2cpp_disasm.py` écrit en **UTF-16LE** quand sa sortie est redirigée par
PowerShell. Les scripts de ce dossier relisent avec `encoding='utf-16'`.
Les preuves versionnées sont converties en UTF-8 (`*.u8.txt`).

### 3.3 Alias de code

Plusieurs méthodes peuvent partager une même VA (*identical code folding*).
Conséquence : un `### Nom()` peut afficher un nom d'une autre classe pour la
même adresse. Le **corps** est identique ; c'est le nom affiché qui peut
tromper. Toujours recouper avec `_method_index.py --rva`.

Exemple vérifié : `ProfilingSystem` extrait des méthodes dont l'en-tête affiche
`CameraStackingCompositing+<>c()` (adresse partagée), sans rapport avec le
système.

---

## 4. Preuves des faits structurants

| Fait | Preuve | Où |
|---|---|---|
| 31 systèmes enregistrés, dans cet ordre | `RGameInstance.InitSystems` `0x183DE1510` | `_dis_sys_init.txt` |
| champs dédiés de `RGameInstance` | mêmes stores `[r14+0x28..0x78]` | `_dis_sys_init.assign.txt` |
| `_maxJobSteps = Max(x => x.MaxSteps)` | lambda `0x183DE4080` + `ActiveLinqExtensions.Max` `0x1813A2650` | `_dis_sys_init.txt` |
| boucle jobs : steps **externes**, systèmes **internes** | `ProcessUpdate` `0x183DE3A20` | `_dis_sys_loop.txt` |
| `ProcessLateUpdate` traite d'abord les cercles de sélection | `0x183DE3CFE` → `0x183C4A970` | `_dis_sys_loop.txt` |
| `ResetSystems` = boucle `IGameplaySystem.Reset(mode)` puis `UnitManager.Reset()` | `0x183DE2810`, `0x183C05BC0` | `_dis_sys_loop.txt` |
| `PresentationTime.Update(dt)` : `Delta`, `DeltaUnmodified`, `Now`, `NowUnmodified` | `0x183DE3A20` + offsets `PresentationTime` | `_dis_sys_loop.txt` |
| `RGameInstance.SetTimeScale` écrit `PresentationTime.TimeScale` | `0x183DE3A00` | `_dis_sys_misc2.txt` |
| `GetSystem<T>` = premier `_gameplaySystems` dont `x is T` | `0x181583420` | `_dis_sys_misc2.txt` |
| `Simulation` expose 5 événements consommés par les systèmes | `Simulation.cs` | S1 |

---

## 5. Comment une fiche système a été écrite

1. Lire le `.cs` (`_extract/<Classe>.cs.txt`) : interfaces, champs, méthodes.
2. Lire le squelette (`_extract/<Classe>.skel.txt`) : abonnements du
   constructeur, appels des handlers.
3. Pour chaque méthode publique ou handler, ouvrir le `.dis.txt` si le
   squelette ne suffit pas (branches, offsets, constantes).
4. Marquer chaque affirmation (`prouvé` / `inféré`).
5. Écrire la recette correspondante dans
   [`06_recettes.md`](06_recettes.md) et la vérification dans
   [`08_verifications.md`](08_verifications.md).

---

## 6. Limites de méthode (explicites)

| Sujet | Statut | Raison |
|---|---|---|
| contenu exact des `RenderData` envoyés à `ProgressBarCustomPass` | **prouvé partiellement** | la structure est connue (`ProgressBarCustomPass.RenderData`), les valeurs dépendent des buffers de frame |
| deux appels `ProcessUpdate` de `ServiceManager` | **inféré** | slot vtable `+0x228` ; signatures compatibles avec `GameServerIntegration.ProcessUpdate()` / `FrontServerIntegration.ProcessUpdate()` ; traité dans `reseau_et_steam/` |
| `MapSystem.TryGetMapBaseFund` : sémantique métier | **prouvé** pour l'appel, **inféré** pour l'unité (or/minute) | dépend de `MapBaseFund` (flatbuffer) |
| comportement de `ProfilingSystem` (non enregistré) | **prouvé** pour ses méthodes, **inféré** pour son déclencheur | aucun `TypeInfo` dans `InitSystems` ; probablement instancié par l'outillage |
| valeurs de `DynamicResolutionSystem` (PID) | **prouvé** pour les appels, **inféré** pour les constantes | constantes dans les settings/HDRP |
| ordre exact des systèmes dans un même tableau (au-delà de l'ordre d'ajout) | **prouvé** | les tableaux sont construits par `OfType`, qui conserve l'ordre de la liste |
| `MaxSteps` des deux `IJobUpdate` | **prouvé** | `mov eax, 3` (`0x1806F8B00`) et `mov eax, 2` (`0x1806F7C10`) |
| taille de `_rayHitCache` | **prouvé** | `new RaycastHit[1]` (ctor `0x183C1AB10`) |
| pourcentage de vie | **prouvé** | `divss` `0x183C27529`, aucune interpolation |

**Aucune de ces limites ne bloque la reproduction** : elles portent sur des
valeurs d'exécution, pas sur le contrat ou l'ordre.

---

## 7. Vérifications rapides

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# ordre et constructeurs
python -u _method_index.py RGameInstance.InitSystems
python -u _method_index.py FundSystem.

# squelette d'un système
python -u _sys_extract.py FundSystem

# adresse -> nom (piège des alias)
python -u _method_index.py --rva 0x183C252C0

# couverture du lot
python -u _audit_roadmap_types.py Uncapped.Systems Uncapped.Systems.Settings
```

Attendu : `TOTAL 105 types, 0 absents` après ce lot.

---

## 8. Voir aussi

- [01_cartographie_stack.md](01_cartographie_stack.md)
- [02_contrat_et_ordre.md](02_contrat_et_ordre.md)
- [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)