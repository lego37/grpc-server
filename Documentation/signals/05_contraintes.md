# 05 — Contraintes

**Rôle** : ce que le bus impose au code appelant et ce qu'il **ne** protège pas.

---

## 1. Contraintes de type

| Contrainte | Détail | Preuve |
|---|---|---|
| un type = une collection | `_typeLookup` est indexé par `System.Type` exact | ctor `0x183E57DA0`, `AddSignalReceiver` `0x1811F2090` |
| pas d'héritage de signaux | un `struct` ne peut pas hériter ; la classe `CinematicFinishedSignal` n'est pas dérivée | `DiffableCs` |
| `struct` ou `class` | 81 `struct`, 1 `class`, 2 `enum` imbriqués | [`01_cartographie_stack.md`](01_cartographie_stack.md) §3 |
| `readonly` recommandé | 40 types portent `[IsReadOnly]` ou des champs `readonly` | `DiffableCs` |
| champs sans offset garanti | les signaux avec propriétés get-only exposent des **backing fields** privés (`<X>k__BackingField`) ; l'offset est celui du backing field | `DiffableCs` (`//Field offset`) |

---

## 2. Contraintes mémoire et allocation

| Chemin | Allocation | Remarque |
|---|---|---|
| `PostSignal<T>` | **aucune** (struct par valeur) | pas de box |
| `PostSignal(object)` | **boxing** du struct | à éviter sur les chemins chauds |
| `AddSignalReceiver<T>` | `HandlerCollection<T>` + `List` au premier abonné | coût unique par type |
| `RemoveSignalReceiver<T>` | aucune si le type existe | no-op sinon |
| `Handle` | **aucune** allocation (énumérateur `struct`) | `List<T>.Enumerator` |
| Add/Remove pendant `Handle` | `CollectionChange<T>` + entrée de `List` | allocation différée |

**Conséquence** : le chemin nominal (poster un struct à des abonnés existants)
est **sans allocation** ; seul le premier abonnement d'un type alloue.

---

## 3. Thread et réentrance

| Contrainte | Réalité |
|---|---|
| thread | `_typeLookup`, `_handlerCollections`, `_handlers`, `_handlingCount` **ne sont pas synchronisés** ; le bus est prévu pour le thread principal Unity |
| réentrance | `Handle` peut être rappelé pendant `Handle` (même signal ou autre) ; `_handlingCount` est un compteur, pas un verrou |
| modification pendant l'itération | gérée : Add/Remove sont **différés** (voir [`02_flux_execution.md`](02_flux_execution.md) §6) |
| exception d'un handler | interrompt la distribution des suivants ; `_handlingCount` est décrémenté et les changements en attente sont appliqués (bloc `finally`) |
| ordre | **ordre d'abonnement** ; aucun tri ni priorité |

---

## 4. Contraintes de durée de vie

- Le routeur garde des **delegates forts**. Un abonné qui ne se désabonne pas
  est retenu (mémoire managée) ; son handler peut être appelé après la
  destruction de l'objet Unity s'il n'a pas été retiré.
- Les signaux transportent des **références** (`Transform`, `VisualEffect`,
  `UIEmoteDisplay`, ViewModels) : leur validité n'est pas vérifiée par le bus.
  Le handler doit tester `null` / l'état Unity.
- Un signal `struct` est **copié** à la publication : muter le struct après
  `PostSignal` ne change rien pour les handlers.

---

## 5. Contraintes Unity

| Sujet | Détail |
|---|---|
| moteur | le routeur est du **C# pur** (aucune dépendance `UnityEngine`) |
| types portés | beaucoup référencent Unity (`Light`, `Transform`, `VisualEffect`, `Vector3`, `GameObject` via les VM) ; le bus ne les sérialise pas |
| thread Unity | les handlers UI doivent s'exécuter sur le thread principal ; ne pas poster depuis un job/worker |
| scènes | les abonnés UI sont détruits au changement de scène ; leurs `Release` doivent retirer les handlers (voir [`02`](02_flux_execution.md) §9) |
| Addressables | les signaux peuvent porter des handles/objets chargés (`VideoPlayerCanvasController`, `AbilityGroup`) ; le bus ne participe pas au chargement |

---

## 6. Contraintes de contrat

| Contrat | Conséquence |
|---|---|
| type non enregistré | `PostSignal` **no-op** (pas d'exception, pas de log) |
| handler en double | ajouté deux fois → appelé deux fois (aucune déduplication) |
| retrait d'un handler absent | `List.Remove` renvoie `false`, aucune exception |
| `PostSignal(null)` | ignoré |
| `PostSignal(object)` mauvais type | `InvalidCastException` à l'unbox (voir §2) |
| ordre | dépend de l'ordre des `AddSignalReceiver`, pas de la déclaration |

---

## 7. Limites du build `37822`

- Deux signaux déclarés sont **absents** du binaire (code mort) :
  `UIPostGamePGRewardDismissSignal`, `UIPostGamePGUnitChoicePopupSignal`.
- Les signaux **génériques** (`UIObjectRequestSignal<T>`) n'ont pas de
  `MethodInfo` par `T` : la carte des producteurs/abonnés les couvre via leur
  usage (`UIObjectAccessorComponent<T>`) mais pas par une entrée dédiée.
- Aucun symbole natif (pas de PDB) : les noms viennent d'`il2cpp.json`.

---

## 8. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`02_flux_execution.md`](02_flux_execution.md)
- [`../collections/05_contraintes.md`](../collections/05_contraintes.md)