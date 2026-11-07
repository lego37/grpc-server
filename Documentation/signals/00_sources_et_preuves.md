# 00 — Sources, outils et conventions de preuve

**Rôle** : dire **exactement** d'où vient chaque affirmation de ce dossier, avec
les commandes qui la reproduisent.

---

## 1. Binaires et dumps

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` (seule source de comportement) | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, génériques construits, `MethodInfo`, `TypeInfo`, littéraux | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signature de **toutes** les méthodes **non génériques** | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/SignalRouter.cs` | champs (`//Field offset`) du routeur et de `HandlerCollection<T>` | `work/DiffableCs/` |
| `DiffableCs/RGame/Uncapped/Signals/*.cs` | 84 fichiers, 86 types, champs + `//Field offset` | `work/DiffableCs/` |
| `pdb`/symboles natifs | **absents** ; adresses issues de `il2cpp.json` | — |

**Identité du build** : voir le hash SHA-256 dans
[`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).
Le présent dossier s'appuie sur le build `37822` (même que LOT-01/LOT-02).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage **managé annoté** (noms de `call`, chaînes, `TypeInfo`) | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes **génériques** via `il2cpp.json` (`addressMap`) | `serveur/analysis/` |
| `_signals_map.py` | **producteurs/abonnés** : scanne les corps à la recherche des `MethodInfo*` de `PostSignal<S>` / `AddSignalReceiver<S>` / `RemoveSignalReceiver<S>` | `serveur/analysis/` (nouveau, LOT-03) |
| `_signals_report.py` | synthèse par signal : champs + producteurs/abonnés, joint `_signals_map.tsv` | `serveur/analysis/` (nouveau, LOT-03) |
| `_il2cpp_type_refs.py` | méthodes qui chargent le `TypeInfo` d'un type (retrouver un usage) | `serveur/analysis/` |
| `_check_fences.py` | parité des fences Markdown | `serveur/analysis/` |
| `_audit_roadmap_types.py` | couverture des types d'un lot | `serveur/analysis/` |

### 2.1 Pourquoi un nouvel outil (`_signals_map.py`)

Un abonnement/poste de signal passe par une méthode **générique** dont le corps
est **partagé** (`AddSignalReceiver<T>` n'a **qu'une** adresse pour tous les `T` :
`0x1811F2090` ; `RemoveSignalReceiver<T>` : `0x1811F4D00`). On ne peut donc pas
retrouver l'appelant en cherchant un `call` par signal.

La table `il2cpp.json → addressMap.methodInfoPointers` donne, pour **chaque
instantiation** `PostSignal[S]` / `AddSignalReceiver[S]` / `RemoveSignalReceiver[S]`,
un `MethodInfo*` avec sa `dotNetSignature`. L'appelant charge ce pointeur par
une instruction RIP-relative avant l'appel. `_signals_map.py` scanne donc les
corps à la recherche de ces références RIP-relative : le couple
`(MethodInfo cible → opération, signal)` identifie **exactement** producteur,
abonné et désabonné. 326 `MethodInfo` cibles, 51 153 méthodes scannées,
68,8 s.

---

## 3. Conventions d'adresse

- `VA = 0x180000000 + RVA` ; vérifiable avec `il2cpp_disasm.py`.
- Format des chaînes de `il2cpp.json` : `Uncapped.SignalRouter+HandlerCollection\`1`
  (le `` ` `` devient `\u0060`, `+` devient `\u002B`).
- **Plusieurs méthodes peuvent partager une VA** (`identical code folding`) :
  c'est le cas de toutes les instantiations de `AddSignalReceiver<T>`. Ne jamais
  conclure « alias » d'un dump qui concatène deux fonctions voisines : toujours
  délimiter la fonction (voir méthode LOT-02). Ici les VAs sont issues de
  `il2cpp.json` (donc bornées par la table), pas d'un dump brut.

---

## 4. Niveaux de preuve

| Niveau | Sens |
|---|---|
| **prouvé** | lu dans le désassemblage `GameAssembly.dll`, un `MethodInfo`/`TypeInfo` de `il2cpp.json`, ou un `//Field offset` de `DiffableCs` |
| **observé** | journal, capture, test runtime |
| **inféré** | déduction concordante, sans observation directe |
| **reconstruction** | code Unity 6 / FrontEmu, pas le retail |

**État** : aucune affirmation de ce dossier n'est « inférée ». Le seul point qui
l'était (`../RGame/03` §8 : ordre de distribution) est désormais **prouvé** par
`HandlerCollection<T>.Handle` (`0x1817E67A0`).

---

## 5. Artefacts de travail produits (reproductibles)

| Fichier | Contenu | Commande |
|---|---|---|
| `serveur/analysis/_signals_map.tsv` | 628 lignes `caller_va / group / sig / kind / signal` | `python -u _signals_map.py > _signals_map.tsv` |
| `serveur/analysis/_signals_map.log` | journal : 326 cibles, 51 153 méthodes, 68,8 s | — |
| `serveur/analysis/_signals_report.tsv` | 86 lignes, par signal | `python -u _signals_report.py > _signals_report.tsv` |
| `serveur/analysis/_dis_sig_core.txt` | ctor `SignalRouter`, `PostSignal(Object)`, `AddSignalReceiver<MapLoadedSignal>`, `Handle` | `python -u il2cpp_disasm.py 0x183E57DA0 0x183E57C80 0x1811F2090 0x1817E67A0 > _dis_sig_core.txt` |
| `serveur/analysis/_dis_sig_handlercoll.txt` | `Add`, `Remove`, `Handle`, `HandlePendingCollectionChanges`, `IHandlerCollection.Handle` | `python -u il2cpp_disasm.py 0x1817E63F0 0x1817E65F0 0x1817E6BC0 0x1817E6980 > _dis_sig_handlercoll.txt` |
| `serveur/analysis/_dis_sig_remove.txt` | `RemoveSignalReceiver<T>` | `python -u il2cpp_disasm.py 0x1811F4D00 > _dis_sig_remove.txt` |

> Les redirections PowerShell écrivent en UTF-16 ; chaque fichier a une copie
> `.u8.*` en UTF-8 (lisible, versionnée) : `_dis_sig_*.u8.txt`,
> `_signals_map.u8.tsv`, `_signals_report.u8.tsv`.

---

## 6. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)
- [`../collections/00_sources_et_preuves.md`](../collections/00_sources_et_preuves.md)
