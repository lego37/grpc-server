# 07 — Pièges et limites

**Rôle** : pièges vérifiés, alias de code, erreurs de lecture fréquentes, et
limites de méthode. À relire avant toute conclusion.

**Niveau** : **prouvé** (VAs), sauf mention.

---

## 1. Pièges de sémantique

| Symptôme | Cause réelle | Correctif |
|---|---|---|
| `get_Item` lève sur un id « normal » | `GetIndex` lève `KeyNotFoundException` si absent | tester `Contains`/`TryGetValue` d'abord |
| `Add` d'un id déjà présent ne change rien (id) | `AbstractSparseSet.Add` renvoie `false` et **ne crée pas** de doublon | `SparseDataSet.Add` écrit quand même la valeur (remplacement) |
| `SparseSetCollisionException` inattendue | deux valeurs distinctes ont la **même valeur masquée** (`valueMask`) | augmenter la capacité ou réduire le masque |
| `ArgumentOutOfRangeException` à l'ajout | `(id & ValueMask) >= MaxValue` (result `1` OutOfRange) | `MaxValue` doit couvrir la plage d'ids |
| `InvalidOperationException` à l'ajout | `Count >= Capacity` | augmenter `capacity` |
| `InvalidOperationException("Ring buffer is empty!")` | `Pop`/`Peek` sur anneau vide | utiliser `TryPopFrame`/`TryGet` |
| `InvalidOperationException("Cannot add item {0} to a full RingBuffer that does not permit overwrites")` | `Push` sur anneau plein sans `overwrite` | créer l'anneau avec `overwrite: true` |
| `OverflowException("Pool object count exceed hard upper limit.")` | `Pool.Get` au-delà de `MaxObjectCount` | augmenter `maxObjects` |
| `InvalidOperationException("SR.InvalidOperation_EmptyQueue")` | `PriorityQueue.Dequeue`/`Peek` vide | utiliser `TryDequeue`/`TryPeek` |
| `InvalidOperation_EnumFailedVersion` | mutation pendant une énumération | terminer l'énumération ou copier |
| `UnitSelectionSet.Count` renvoie une valeur fausse | pas de frame courante | obtenir une frame avant |
| leader = `0xFFFFFFFF` | aucune unité avec position | traiter la sentinelle |

---

## 2. Pièges d'offset / d'indexation

| Symptôme | Cause | Correctif |
|---|---|---|
| offsets génériques = `0x0` dans le dump | le dumper ne résout pas les génériques | utiliser `il2cpp.json` (`addressMap`) pour l'adresse de l'instanciation, puis désassembler |
| `_dense`/`_sparse` inversés | deux dispositions : `SparseSet` (`_dense@0x28`,`_sparse@0x30`) vs `NativeSparseSet` (`_dense@0x28` `NativeArray`, `_sparse@0x38`) | vérifier la classe |
| `_values` « introuvable » | non fourni pour `SparseDataSet<T>` générique | prouvé par `Fill_Unchecked` et `SparseDataSet<Int32>` (`@0x10`) |
| `_sparse` lu comme pointeur | `NativeArray<T>` = buffer+length, pas un `T[]` | lire buffer à `+0x00` et length à `+0x08` (`+0x10` dans le binaire) |
| capacité d'un `FixedCapacityArray<T>` | `Capacity == _data.Length`, pas une constante | lire `_data.Length` |
| `RingBuffer.Clear` ne remet pas `_mostRecent` à 0 | le binaire remet `head`+`tail` (écriture 64 bits) et `Count`, pas `_mostRecent` | ne pas supposer un anneau « vierge » après `Clear` |
| `RingBuffer.TryGet` renvoie `false` sur une entrée valide | le binaire compare l'index **physique** à `_tail` | utiliser l'itération `GetEnumerator` si `TryGet` est pris en défaut |

---

## 3. Alias de code (*identical code folding*)

| VA | Nom affiché trompeur | Réalité |
|---|---|---|
| `0x183C6C380` | `UnitSet.TryGet` suivi de corps UI | seule la 1re fonction (tête `.pdata`) est la bonne |
| `0x1825DF1E0` | `UnitSet.get_Item` suivi de `Array.Copy` | idem |
| `0x183110D50` | « corps d'événement UI » (faux) | **vrai corps** `EntityComponentBuffers.SimFrameUpdate` = 2 stores (confirmé par `il2cpp.json`) |
| `0x1804CB580` | `?` (sans nom dans `names_index`) | `RingBuffer<SimFrameComponentBuffers>.Pop` (cible du `jmp` de `PopFrame`) |
| `0x1832B8EF0` | `EntityIdSet.GetMaskedId` | aussi alias de `Unpack12_20Low` |
| `0x1806F9DB0` | `GetNumMipLevels` | alias de `get_MaxValue` (utilisé dans `Add`) |

**Règle** : ne pas conclure à un alias depuis un dump qui concatène des
fonctions voisines. Recouper avec :
- `python -u _method_index.py --rva <VA>` (nom de l'index), **et**
- `python -u find_group.py <Type>` (`il2cpp.json` → adresse **de la bonne
  instanciation**).

---

## 4. Pièges de buffers de frame

| Symptôme | Cause | Correctif |
|---|---|---|
| buffer vide | `Update()` non appelé | appeler `Update` avant lecture |
| positions/rotations en miroir | `FlipPerspective` : vecteurs → `(-x, y, -z)` | lire `_isPerspectiveFlipped` |
| `HealthBuffer` renvoie `(0,0)` | entité sans PV dans la frame | tester `TryGetValue` |
| `CommandsBuffer` décalé | `Fill_Unchecked` attend `ArrayRange` + lookup | vérifier le flatbuffer |
| `ArmyResourcesBuffer` vide | type `SparseDataSet<ArmyResources>` (pas `ComponentBuffer`) | clé = armée, pas entité |
| `EntityComponentBuffers.State`/`PrevState` = `0xFFFFFFFF` | entité absente du `StateBuffer` (courante / précédente) | tester la sentinelle |

---

## 5. Pièges de sélection

| Symptôme | Cause | Correctif |
|---|---|---|
| « Gameplay Error (1) » | sélection mélange HQ et non-HQ | ne pas mélanger |
| « Gameplay Error (2) » | idem, côté retrait | idem |
| « Attempted to select an entity ... whose type cannot be resolved » | `TypeBuffer` sans type pour l'entity | vérifier la frame / le `EntityConfig` |
| sous-ensemble par type incohérent | `_subsetsByType` n'a pas été mis à jour | passer par `Add`/`Remove` |
| ordre des types instable | `Dictionary<IntKey<UnitType>,…>` | trier explicitement |

---

## 6. Limites de méthode (état réel : **aucune limite ouverte**)

| Sujet | Statut | Preuve |
|---|---|---|
| corps des **génériques** | **résolu** | `il2cpp.json` → instanciations concrètes, désassemblées (`_dis_coll_generics.u8.txt`) |
| `EntityComponentBuffers.SimFrameUpdate` | **résolu** | `0x183110D50` = `_lastFrameBuffers = last ; _currentFrameBuffers = current` |
| champ `EntityConfig+0x20` | **résolu** | **`LeaderPriority`** (dump managé) |
| axes du `FlipPerspective` | **résolu** | vecteurs → **`(-x, y, -z)`** (masque `-0.0f` `0x1864E5E00`) |
| valeurs runtime (positions, PV, statuts) | **mesure** | nécessite une partie (LOT runtime) |

---

## 7. Erreurs de méthode déjà rencontrées (à ne pas répéter)

| Erreur | Correctif |
|---|---|
| chercher `SparseDataSet.Add` dans `names_index.tsv` | n'existe pas (générique) : utiliser `il2cpp.json` (`find_group.py`) puis désassembler l'instanciation |
| croire que `_collections_dis3.txt` est vide par absence de méthode | les noms génériques ne sont pas dans l'index ; l'index d'adresses est `il2cpp.json` |
| conclure depuis `RGame.dll` | les corps sont des stubs : désassembler `GameAssembly.dll` |
| prendre `0x183789540` (`PopFrame`) pour la fin de l'anneau | `PopFrame` appelle `RingBuffer.Pop` |
| supposer `Current` = `Previous` | `Current` = `_buffer[_mostRecent]`, `Previous` = `_buffer[(_mostRecent-1) mod capacity]` |
| conclure « corps fusionné/invisible » sur `0x183110D50` | faux : le VA est correct, la fonction voisine avait été concaténée dans le dump |
| déduire « pas de corps » d'un dump qui enchaîne plusieurs fonctions | relire la tête de `.pdata` et recouper avec `il2cpp.json` |

---

## 8. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`05_contraintes.md`](05_contraintes.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
