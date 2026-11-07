# 00 — Sources, outils et preuves

**Rôle** : dire d'où vient chaque affirmation de ce dossier, comment la
revérifier en une commande, et quelles limites de méthode s'appliquent.

**Niveau de preuve global** : **prouvé** pour les structures, les offsets, les
algorithmes de `Lookup`/`Add`/`Remove`/`Fill`, les constructeurs et l'ordre de
remplissage des buffers de frame. **Aucune** affirmation de ce dossier n'est
marquée « inférée » : les points qui l'étaient ont été prouvés par
désassemblage ou reformulés en faits observés.

---

## 1. Les sources

| # | Source | Chemin | Contenu | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `work/DiffableCs/RGame.Collections/Uncapped/Collections/`, `work/DiffableCs/RGame/Uncapped/Collections/` | types, champs (`Field offset`), signatures | **corps vides** (stubs IL) ; offsets absents pour les génériques |
| S1b | Dump API compacté | `%TEMP%/opencode/_collections_api.txt` | types + champs + offsets + méthodes | produites par `dump_collections.py` + `compact_collections.py` |
| S2 | Binaire natif | `GameAssembly.dll` build `37822` | corps réels | pas de noms sans index |
| S3 | Index de noms | `serveur/analysis/names_index.tsv` | `RVA \t nom \t signature` | alias de code fusionné ; backtick encodé `\u0060` |
| S4 | Métadonnées IL2CPP | `serveur/analysis/Il2CppInspector_output/il2cpp.json` | résolution `TypeInfo`/chaînes | — |
| S5 | Désassemblages produits | `serveur/analysis/_dis_coll_core.txt`, `_dis_coll_fill.txt`, `_dis_coll_ctor.txt`, `_dis_coll_cab2.txt`, `_dis_coll_misc3.txt`, `_dis_coll_nsds.txt`, `_dis_coll_ops.u8.txt`, `_dis_coll_ops2.u8.txt`, `_dis_coll_batchA.u8.txt`, `_dis_coll_update.u8.txt`, `_coll_ctor.u8.txt` | preuves horodatées | artefacts générés (UTF-16) ; conversions `*.u8.txt` |
| S6 | Désassemblages bruts LOT-02 | `%TEMP%/opencode/_collections_dis.txt`, `_collections_dis2.txt` | 140 + 16 méthodes | `_collections_dis3.txt` **vide** (noms génériques non indexés) |
| S7 | Dumps résumés | `%TEMP%/opencode/_collections_methods.txt`, `_collections_methods2.txt` | calls/types/consts/strs par méthode | — |
| S8 | **Carte d'adresses IL2CPP** | `serveur/Il2CppInspector_output/il2cpp.json` (clé `addressMap`) | `methodDefinitions`, `constructedGenericMethods` : nom + signature + **`virtualAddress`** pour **chaque** méthode, y compris les **instanciations génériques** | 298 Mo ; à parcourir en flux (prettifié) |
| S9 | Champs managés (`Field offset`) | `DiffableCs/RGame/Uncapped/EntityConfig.cs` | nom ↔ offset des champs | offsets relatifs à l'objet (base `+0x10`) |

**S1 est le point de départ, jamais la preuve du comportement.** Exemple :
`SparseDataSet<T>` a des corps vides dans `DiffableCs` et des offsets à `0x0`,
mais le natif montre `ComponentBuffer<Range>.Fill_Unchecked` écrivant
`_values` à `+0x10` et lisant `_ids` à `+0x18`.

---

## 2. Les outils

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis` sauf mention contraire.

| Outil | Usage | Exemple |
|---|---|---|
| `il2cpp_disasm.py` | désassembler une ou plusieurs VA, avec annotations | `python -u il2cpp_disasm.py 0x183781CE0` |
| `_method_index.py --rva` | retrouver le nom d'une adresse | `python -u _method_index.py --rva 0x183787770` |
| `_method_index.py --contains` | lister les méthodes d'une chaîne | `python -u _method_index.py --contains NativeSparseDataSet` |
| `find_group.py` | adresses des méthodes (y compris génériques) depuis `il2cpp.json` | `python -u find_group.py RingBuffer` |
| `_audit_roadmap_types.py` | vérifier qu'un lot couvre bien les types | `python -u _audit_roadmap_types.py Uncapped.Collections Uncapped.Collections.ComponentBuffers` |
| `_audit_doc_coverage.py` | mesurer la couverture documentaire | `python -u _audit_doc_coverage.py` |
| `_check_ui_links.py` | vérifier les liens Markdown | `python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'` |
| `%TEMP%/opencode/dump_collections.py` | regénérer l'API des 53 fichiers | `python -u dump_collections.py` |
| `%TEMP%/opencode/summarize_collections.py` | résumé calls/types/consts par méthode | `python -u summarize_collections.py` |

### 2.1 Sortie du désassembleur

| Annotation | Sens |
|---|---|
| `;= TypeInfo:X` | chargement du `TypeInfo` de `X` |
| `;= Void Foo(Bar)` | appel de `Foo` (cible résolue par `il2cpp.json`) |
| `;= "texte"` | chaîne littérale (souvent un message d'exception) |
| `0x...` en colonne | valeur effective calculée d'un `[rip + ...]` |

### 2.2 Encodage

`il2cpp_disasm.py` écrit en **UTF-16LE** quand sa sortie est redirigée par
PowerShell. Les scripts de conversion de ce dossier relisent avec
`encoding='utf-16'` et réécrivent en UTF-8 (`*.u8.txt`).

### 2.3 Carte d'adresses IL2CPP (lève les limites « générique non indexé »)

`names_index.tsv` ne contient que les méthodes **non génériques**. Pour les
types génériques (`RingBuffer<T>`, `Pool<T>`, `PriorityQueue<,>`, …),
`serveur/Il2CppInspector_output/il2cpp.json` fournit la **table
d'adresses complète** :

```text
il2cpp.json
└─ addressMap
   ├─ methodDefinitions[]          { virtualAddress, name, signature, dotNetSignature, group }
   ├─ constructedGenericMethods[]  (idem, pour les instanciations génériques)
   ├─ functionAddresses[], typeInfoPointers[], methodInfoPointers[], ...
```

- `serveur/analysis/find_group.py <groupe>` : liste `adresse | dotNetSignature |
  group` filtré par **type** (grep linéaire, ne charge pas les 298 Mo).
  ```powershell
  python -u find_group.py RingBuffer
  python -u find_group.py "Collections/Pool"
  ```
- Le `group` d'une instanciation ressemble à
  `RGame.Collections.dll/Uncapped/Collections/RingBuffer\u00601[System/Object]`
  (`\u0060` = backtick, `\u002B` = `+`).
- Chaque `virtualAddress` est une **VA absolue** (`0x1_8…`) directement
  désassemblable par `il2cpp_disasm.py`.

Les corps des méthodes génériques de ce dossier ont été prouvés ainsi
(`RingBuffer<System.Object>`, `Pool<System.Object>`,
`PriorityQueue<System.Int32,System.Single>`, `FixedCapacityArray<System.Object>`,
`SparseDataSet<System.Int32>`, `NativeSparseDataSet<System.Single>`,
`OrderedDictionary<,>`, `ImmutableList<>`, `FastParallelArrayEnumerator<,>`).
Preuve de sortie : `serveur/analysis/_coll_generic_addrs.tsv`,
`_coll_addrs_summary.txt`, `_dis_coll_generics.u8.txt`.

---

## 3. Conventions

### 3.1 Adresses

| Forme | Sens |
|---|---|
| `0x183781CE0` | VA absolue (base IL2CPP `0x180000000`) |
| `3781ce0` | RVA, telle que dans `names_index.tsv` |
| `+0x10` | offset de champ, tel que dans `DiffableCs` ou lu dans le natif |

### 3.2 Alias de code (*identical code folding*)

Plusieurs méthodes peuvent partager une même VA. Un `### Nom()` peut donc
afficher un nom sans rapport avec la classe visée. Le **corps** est identique ;
c'est le nom affiché qui trompe. Toujours recouper avec
`_method_index.py --rva`.

Exemples vérifiés dans ce lot :

- `0x183C6C380` (`UnitSet.TryGet`) et `0x1825DF1E0` (`UnitSet.get_Item`)
  apparaissent dans `_collections_dis2.txt` suivis de plusieurs corps
  concaténés (UnityEngine.UI / Array.Copy) : seule la **première** fonction
  (tête de `.pdata`) est la bonne ;
- `0x183110D50` (`EntityComponentBuffers.SimFrameUpdate`) : **faux alias** —
  le corps réel au VA `0x183110D50` est bien `_lastFrameBuffers = last ;
  _currentFrameBuffers = current` (deux stores + barrière GC). La table
  `il2cpp.json` confirme l'adresse ; ne pas conclure à l'alias depuis un dump
  qui concatène des fonctions voisines ;
- `0x1804CB580` (`RingBuffer<T>.Pop`) n'a **pas** de nom dans l'index (code
  générique partagé) mais est appelé directement par
  `SimFrameCollection.PopFrame` (`jmp 0x1804CB580`), ce qui l'identifie.

### 3.3 Sémantique de `LookupResult`

Prouvé par les comparaisons `cmp eax, 3 / 1 / 2` dans
`AbstractSparseSet.Add` (`0x183781D0A`..`0x183781D2C`) :

| Valeur | Nom | Sens |
|---:|---|---|
| `0` | `NotFound` | id absent, place libre dans `_sparse` |
| `1` | `OutOfRange` | `(id & ValueMask) >= MaxValue` |
| `2` | `Collision` | id présent dans `_dense` mais valeur masquée différente |
| `3` | `Found` | id présent (`_dense[index] == id`) |

---

## 4. Preuves des faits structurants

| Fait | Preuve (VA) | Fichier |
|---|---|---|
| `Lookup` renvoie 0/1/2/3 | `0x183787770` (natif), `0x1837884C0` (managé) | `_dis_coll_core.txt` |
| `Add(item, out index)` : 3→`false`, 1→`ArgumentOutOfRangeException`, `Count>=Capacity`→`InvalidOperationException`, 2+masque→`SparseSetCollisionException` | `0x183781CE0` | `_dis_coll_core.txt` |
| `GetIndex` lève `KeyNotFoundException` | `0x183782430` | `_dis_coll_core.txt` |
| `TryFindIndex`/`Contains` = `Lookup == 3` | `0x183782500`, `0x183782540` | `_dis_coll_core.txt` |
| `SparseSet._dense @0x28`, `_sparse @0x30` | ctor `0x183787BB0`, `Lookup` `0x1837884C0` | `_coll_ctor.u8.txt`, `_dis_coll_core.txt` |
| `NativeSparseSet._dense @0x28` (`NativeArray`), `_sparse @0x38` | ctor `0x183787550`, `Lookup` `0x183787770` | `_coll_ctor.u8.txt` |
| `AbstractSparseSet` : `Count@0x10`,`Capacity@0x14`,`MaxValue@0x18`,`ValueMask@0x1C`,`_version@0x20` | ctor `0x183781C30` | `_dis_coll_misc3.u8.txt` |
| `AddUnchecked` écrit dense+sparse et `_version++` | `0x183787710` | `_coll_ctor.u8.txt` |
| `RemoveUnchecked` = swap-remove dense + maj sparse + `_version++` | `0x183787740` | `_coll_ctor.u8.txt` |
| `EntityIdSet.CreateVersionedId` = `(version<<20)|localId` | `0x1837863E0` | `_collections_dis2.txt` |
| `GetMaskedId` = `&0xFFFFF`, `GetVersionNum` = `>>20` | `0x1832B8EF0`, `0x1832B8EE0` | `_collections_methods.txt` |
| `UnitSet` : `_units@0x10`,`_entityIds@0x18`,`_version@0x20` ; Add = `_entityIds.Add` puis `_units[index]=unit` | `0x183C6C280` | `_collections_dis2.txt` |
| `ComponentArrayBuffer` : `_rangeBuffer@0x10`,`_allComponentValues@0x18`,`_version@0x20` | `0x182C1C3B0`, `0x182C1CCD0`, `0x182C1D010`, ctor `0x182C1D1C0` | `_dis_coll_cab2.u8.txt` |
| `FixedCapacityArray` : `Count@0x10`,`_data@0x18` | `0x182C1CA00`, `0x182C1D1C0` | `_dis_coll_cab2.u8.txt` |
| `ComponentBuffer<Range>.Fill_Unchecked` écrit `_values @0x10` | `0x183788600` | `_dis_coll_fill.txt` |
| `ComponentLookup.Rebuild` recrée 2048/2560/0xFFFFF | `0x183788CD0` | `_collections_dis2.txt` |
| `RingBuffer` : `_head@0x10`,`_tail@0x14`,`_mostRecent@0x18`,`_buffer@0x20`,`Count@0x28`,`WillOverwrite@0x2C` | `0x1804CB580` (Pop), ctor via `0x183789170` | `_coll_ctor.u8.txt` |
| `SimFrameCollection` : `_frames@0x10` ; `Current = _buffer[_mostRecent]` ; `Previous = _buffer[(_mostRecent-1) mod capacity]` | `0x183789170`, `0x183789110`, `0x183789090` | `_coll_ctor.u8.txt`, `_dis_coll_misc3.u8.txt` |
| `SimFrameComponentBuffers` : 30+ buffers et leurs offsets | dump managé + `0x18378B170` | `_collections_api.txt` |
| ordre de remplissage des buffers de frame | `0x18378B170` (`Update`) | `_collections_methods.txt` |
| messages d'erreur exacts de `UnitSelectionSet` | `0x183C661B0`, `0x183C66610`, `0x183C68F00` | `_collections_methods.txt` |
| `PickBestLeader`/`CalculateCentermostUnit` | `0x183C65CD0`, `0x183C650E0` | `_collections_dis2.txt` |
| `StreamSubsetByAbilityGroup` | `0x183C658A0` | `_collections_dis2.txt` |

---

## 5. Comment une fiche a été écrite

1. Lire le `.cs` de la source (`DiffableCs/...`) : interfaces, champs, méthodes.
2. Confronter aux offsets du dump API (`_collections_api.txt`).
3. Désassembler les méthodes non génériques et les **instanciations
   concrètes** des génériques (`il2cpp_disasm.py`), plus les appels aux
   méthodes génériques partagées (`RingBuffer.Pop`, `FixedCapacityArray`).
4. Marquer chaque affirmation (`prouvé` / `observé`).
5. Écrire la recette (`06_recettes.md`) et la vérification (`08_verifications.md`).

---

## 6. Limites de méthode (explicites)

| Sujet | Statut | Raison |
|---|---|---|
| corps des méthodes **génériques** (`RingBuffer<T>`, `Pool<T>`, `PriorityQueue<,>`, `FixedCapacityArray<T>`, `SparseDataSet<T>`, `NativeSparseDataSet<T>`, `OrderedDictionary<,>`, `ImmutableList<T>`, `FastParallelArrayEnumerator<,>`) | **résolu** | adresses des instanciations concrètes obtenues par `il2cpp.json` (`addressMap`), puis désassemblées (§2.3) |
| `EntityComponentBuffers.SimFrameUpdate` (`0x183110D50`) | **résolu** | corps = `_lastFrameBuffers = last ; _currentFrameBuffers = current` |
| sémantique du champ `EntityConfig+0x20` utilisé par `PickBestLeader` | **résolu** | c'est **`EntityConfig.LeaderPriority`** (dump managé) |
| axes exacts du `FlipPerspective` | **résolu** | vecteurs → **`(-x, y, -z)`** ; masque de signe `-0.0f` (`0x1864E5E00`) |
| valeurs runtime des buffers (positions, PV réels) | **runtime** | nécessite une capture de partie (mesure, pas description) |

**Aucune limite ne reste ouverte sur le contrat, les structures ou les
algorithmes** : les seules mesures restantes sont des **valeurs d'exécution**
(positions/PV réels), obtenues au runtime.

---

## 7. Vérifications rapides

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# structure d'un sparse set
python -u il2cpp_disasm.py 0x183781CE0 0x1837884C0 0x183787770

# entité versionnée
python -u il2cpp_disasm.py 0x1837863E0 0x1832B8EF0 0x1832B8EE0

# buffers de composants
python -u il2cpp_disasm.py 0x183788600 0x183788CD0 0x183789110

# couverture du lot
python -u _audit_roadmap_types.py Uncapped.Collections Uncapped.Collections.ComponentBuffers
```

Attendu : `TOTAL 77 types, 0 absents de la documentation` après ce lot.

---

## 8. Voir aussi

- [01_cartographie_stack.md](01_cartographie_stack.md)
- [07_pieges_et_limites.md](07_pieges_et_limites.md)
- [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
