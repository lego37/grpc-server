# 07 — Pièges et limites

**Rôle** : pièges vérifiés, alias de code, erreurs de lecture fréquentes, et
limites de méthode. À relire avant toute conclusion.

**Niveau** : **prouvé** (VAs), sauf mention.

---

## 1. Pièges de sémantique

| Symptôme | Cause réelle | Correctif |
|---|---|---|
| `get_Item` lève sur un id « normal » | `GetIndex` lève `KeyNotFoundException` si absent | tester `Contains`/`TryGetValue` d'abord |
| un id ajouté disparaît | `Add` d'un id existant renvoie `false` **sans** écraser | utiliser `set_Item` pour remplacer |
| `SparseSetCollisionException` inattendue | deux valeurs distinctes ont la **même valeur masquée** (`valueMask`) | augmenter la capacité ou réduire le masque |
| `ArgumentOutOfRangeException` à l'ajout | `(id & ValueMask) >= MaxValue` (result `1` OutOfRange) | `MaxValue` doit couvrir la plage d'ids |
| `InvalidOperationException` à l'ajout | `Count >= Capacity` | augmenter `capacity` |
| `InvalidOperationException("Ring buffer is empty!")` | `Pop` sur anneau vide | utiliser `TryPopFrame` |
| `InvalidOperation_EnumFailedVersion` | mutation pendant une énumération | terminer l'énumération ou copier |
| `UnitSelectionSet.Count` renvoie une valeur fausse | pas de frame courante | obtenir une frame avant |
| leader = `0xFFFFFFFF` | aucune unité avec position | traiter la sentinelle |

---

## 2. Pièges d'offset / d'indexation

| Symptôme | Cause | Correctif |
|---|---|---|
| offsets génériques = `0x0` | le dump managé ne résout pas les génériques | désassembler une instanciation concrète |
| `_dense`/`_sparse` inversés | deux dispositions : `SparseSet` (`_dense@0x28`,`_sparse@0x30`) vs `NativeSparseSet` (`_dense@0x28` `NativeArray`, `_sparse@0x38`) | vérifier la classe |
| `_values` « introuvable » | non fourni pour `SparseDataSet<T>` générique | prouvé par `Fill_Unchecked` (`@0x10`) |
| `_sparse` lu comme pointeur | `NativeArray<T>` = buffer+length, pas un `T[]` | lire `[+0x00]` (buffer) et `[+0x08/0x10]` (length) |
| capacité d'un `FixedCapacityArray<T>` | `Capacity == _data.Length`, pas une constante | lire `_data.Length` |

---

## 3. Alias de code (*identical code folding*)

| VA | Nom affiché trompeur | Réalité |
|---|---|---|
| `0x183C6C380` | `UnitSet.TryGet` suivi de corps UI | seule la 1ʳᵉ fonction (tête `.pdata`) est la bonne |
| `0x1825DF1E0` | `UnitSet.get_Item` suivi de `Array.Copy` | idem |
| `0x183110D50` | `EntityComponentBuffers.SimFrameUpdate` = corps d'événement UI | corps réel fusionné/invisible |
| `0x1804CB580` | `?` (sans nom) | c'est `RingBuffer<T>.Pop` (appelé par `PopFrame`) |
| `0x1832B8EF0` | `EntityIdSet.GetMaskedId` | aussi alias de `Unpack12_20Low` |
| `0x1806F9DB0` | `GetNumMipLevels` | alias de `get_MaxValue` (utilisé dans `Add`) |

**Règle** : toujours recouper avec `python -u _method_index.py --rva <VA>` et
lire le **corps**, pas l'en-tête.

---

## 4. Pièges de buffers de frame

| Symptôme | Cause | Correctif |
|---|---|---|
| buffer vide | `Update()` non appelé | appeler `Update` avant lecture |
| positions en miroir | `FlipPerspective` a changé le signe | lire `_isPerspectiveFlipped` |
| `HealthBuffer` renvoie `(0,0)` | entité sans PV dans la frame | tester `TryGetValue` |
| `CommandsBuffer` décalé | `Fill_Unchecked` attend `ArrayRange` + lookup | vérifier le flatbuffer |
| `Negotiator`… | — | — |
| `ArmyResourcesBuffer` vide | type `SparseDataSet<ArmyResources>` (pas `ComponentBuffer`) | clé = armée, pas entité |

---

## 5. Pièges de sélection

| Symptôme | Cause | Correctif |
|---|---|---|
| « Gameplay Error (1) » | sélection mélange HQ et non-HQ | ne pas mélanger |
| « Gameplay Error (2) » | idem, côté retrait | idem |
| « Attempted to select an entity … whose type cannot be resolved » | `TypeBuffer` sans type pour l'entity | vérifier la frame / le `EntityConfig` |
| sous-ensemble par type incohérent | `_subsetsByType` n'a pas été mis à jour | passer par `Add`/`Remove` |
| ordre des types instable | `Dictionary<IntKey<UnitType>,…>` | trier explicitement |

---

## 6. Limites de méthode (explicites)

| Sujet | Limite | Impact |
|---|---|---|
| corps des génériques | non indexés | prouvés par instanciations concrètes |
| `EntityComponentBuffers.SimFrameUpdate` | VA fusionnée | comportement décrit par ses sorties |
| sémantique du champ `EntityConfig+0x20` | nom non résolu | utilisé comme score par `PickBestLeader` |
| axes exacts du `FlipPerspective` | `xorps` avec masque de signe | composantes recalculées |
| valeurs runtime | non capturées dans ce lot | nécessite une partie |

**Aucune de ces limites n'empêche d'écrire du code de lecture** : elles portent
sur des noms internes ou des valeurs d'exécution.

---

## 7. Erreurs de méthode déjà rencontrées (à ne pas répéter)

| Erreur | Correctif |
|---|---|
| chercher `SparseDataSet.Add` dans `names_index.tsv` | n'existe pas (générique) : passer par une instanciation concrète |
| croire que `_collections_dis3.txt` est vide par absence de méthode | c'est parce que les noms génériques ne sont pas indexés |
| conclure depuis `RGame.dll` | les corps sont des stubs : désassembler `GameAssembly.dll` |
| prendre `0x183789540` (`PopFrame`) pour la fin de l'anneau | `PopFrame` appelle `RingBuffer.Pop` (`0x1804CB580`) |
| supposer `Current` = `Previous` | `Current` = `_buffer[_mostRecent]`, `Previous` = `_buffer[(_mostRecent-1) mod capacity]` |

---

## 8. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`05_contraintes.md`](05_contraintes.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
