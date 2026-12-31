# fonctions/04 — Cache de labels (`PresentationLabelCache`)

**Rôle** : prouver la synchronisation simulation → présentation.
**État** : **complet**.

---

## 1. `PresentationLabelCache.SyncSimFedLabels` — `0x18377FCD0`

```csharp
public void SyncSimFedLabels();
```

Séquence prouvée :

```text
1. lit _simPresentationLabelsCache (LabelSetCache<SimPresentationLabelType>)
2. si le nombre de sets n'a pas changé (_lastSyncedSetCount) : retour rapide
3. sinon : pour chaque set de la simulation (index 0..n)
     - mappe vers un set de présentation (_simToPresSetMap)
     - met à jour _workingLabelSet
4. met à jour _lastSyncedSetCount
```

Appels : `ThrowArgumentOutOfRange_IndexException` (`0x1835BAE20`) en cas
d'index invalide.

## 2. Méthodes associées

| Méthode | VA | Rôle |
|---|---|---|
| `MapToPresentation(CachedLabelSet<SimPresentationLabelType>)` | `0x1837800D0` | mappe un set sim → présentation |
| `AddToSet(CachedLabel<PresentationLabelType>, CachedLabelSet<SimPresentationLabelType>)` | `0x183780090` | ajoute via mapping |
| `AddToSet(CachedLabel<PresentationLabelType>, CachedLabelSet<PresentationLabelType>)` | `0x183780160` | ajoute directement |
| `GetLabels(CachedLabelSet<PresentationLabelType>)` | `0x18377FF60` | renvoie `IReadOnlySparseSet` |
| `SetContains(CachedLabelSet<PresentationLabelType>, CachedLabel<PresentationLabelType>)` | `0x18377FFB0` | test |
| `SetContains(CachedLabelSet<SimPresentationLabelType>, CachedLabel<PresentationLabelType>)` | `0x183780010` | test via mapping |
| `Clear()` | `0x18377FEB0` | vide |
| `get_EmptySet()` | `0x18377F700` | set vide (`CachedLabelSet<PresentationLabelType>`) |

## 3. Champs

| Offset | Champ |
|---:|---|
| `0x10` | `_lastSyncedSetCount` |
| `0x18` | `_simToPresSetMap` (`List<int>`) |
| `0x20` | `_workingLabelSet` (`SparseSet`) |
| `0x28` | `_simPresentationLabelsCache` (`LabelSetCache<SimPresentationLabelType>`) |
| `0x30` | `_presentationLabelsCache` (`LabelSetCache<PresentationLabelType>`) |
| `0x38` | `_algebraComparer` (`LabelSetAlgebraComaprer`) |
| `0x40` | `_setAlgebra` (`List<LabelSetAlgebra>`) |

`LabelSetAlgebraComaprer.Compare` (`0x183780450`) trie les opérations
d'algèbre.

## 4. Réimplémentation

```csharp
public void SyncSimFedLabels()
{
    int count = _simPresentationLabelsCache.SetCount;
    if (count == _lastSyncedSetCount) return;
    for (int i = 0; i < count; i++)
    {
        var simSet = _simPresentationLabelsCache.GetSet(i);
        var presSet = MapToPresentation(simSet);
        _workingLabelSet = presSet;
        if (i < _simToPresSetMap.Count) _simToPresSetMap[i] = presSet.Index;
        else _simToPresSetMap.Add(presSet.Index);
    }
    _lastSyncedSetCount = count;
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `SyncSimFedLabels` | prouvé | `0x18377FCD0` |
| `MapToPresentation` / `AddToSet` | prouvé | `0x1837800D0` / `0x183780090` / `0x183780160` |
| `GetLabels` / `SetContains` | prouvé | `0x18377FF60` / `0x18377FFB0` / `0x183780010` |
| champs/offsets | prouvé | `_cond_api.txt` |

**État** : complet.

---

## 6. Voir aussi

- [`02_conditions_label.md`](02_conditions_label.md)
- [`../services/04_labels_et_caches.md`](../services/04_labels_et_caches.md)
