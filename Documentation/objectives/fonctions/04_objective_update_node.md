# fonctions/04 — `ObjectiveUpdateNode` (attente de statut)

**Rôle** : prouver le nœud d'attente central des objectifs.

**État** : **complet**.

---

## 1. Rôle

`ObjectiveUpdateNode : WaitUnit` suspend le graphe jusqu'à ce que l'objectif
actif ne soit plus `Pending`, puis expose son `ObjectiveStatus`.

## 2. Membre

| Membre | Offset | Rôle |
|---|---|---|
| `Status` (`ValueOutput`) | `+0xA0` | statut exposé |
| `_objectiveOwner` | `+0xA8` | owner |
| `_result` | `+0xB0` | statut mémorisé |

## 3. Algorithmes

- `Definition()` (`0x183D95C30`) : déclare `Status` (`ValueOutput`) +
  héritage `WaitUnit`.
- `GetStatus(Flow)` (`0x180929E70`) : lit `_result`.
- `Await(Flow)` (`0x183D95D40`) → `d__7.MoveNext` (`0x183D95E40`) :

```csharp
protected override IEnumerator Await(Flow flow)
{
    var owner = _objectiveOwner ?? ObjectiveOwnerFromContext(flow);
    while (owner.GetObjectiveStatus() == ObjectiveStatus.Pending)
        yield return null;                 // attend une frame
    _result = owner.GetObjectiveStatus();
    yield return null;
}
```

`ObjectiveOwner.GetObjectiveStatus()` (`0x183D77FD0`) retourne `_activeObjective`
évalué (conditions + historique).

## 4. Utilisation dans les graphes

`ObjectiveStage` (macro) enchaîne :

```text
GraphInput(Start) -> EnterObjective -> ObjectiveUpdateNode -> ExitObjective -> GraphOutput
```

C'est la **séquence de base** de tout objectif.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Status` `+0xA0` | prouvé | `_objectives_api.txt` |
| `Await` `0x183D95D40` / `MoveNext` `0x183D95E40` | prouvé | désassemblage |
| boucle sur `Pending` | prouvé | `MoveNext` compare `ObjectiveStatus` |
| usage dans `ObjectiveStage` | prouvé | `_objectives_graph.txt` |

**État** : complet.

---

## 6. Voir aussi

- [`../services/05_unites_objectif_et_attente.md`](../services/05_unites_objectif_et_attente.md)
- [`../10_assets_et_graphes.md`](../10_assets_et_graphes.md) §5