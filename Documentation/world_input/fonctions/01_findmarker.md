# fonctions/01 — `MapMarkerDefExtension.FindMarker`

**Rôle** : prouver la résolution d'un marqueur de carte.
**État** : **complet**.

---

## 1. Signature

```csharp
public static Marker? FindMarker(MapMarkerDef mapMarkerDef, Simulation simulation,
                                 uint povArmyId, uint povAllianceId);   // 0x183B174D0
```

## 2. Comportement prouvé

```text
1. lit mapMarkerDef (+0x10)
2. construit un Predicate<Marker> (TypeInfo 0x186AEE240)
3. parcourt les markers via UnitHitTestUtility (0x186AD26A8)
4. si la carte n'expose pas de MapMarkerList :
     Debug.LogError("map require MapMarkerList for MoveTo script node to function")
     0x186AEE268
5. renvoie le Marker correspondant, ou null
```

## 3. Réimplémentation

```csharp
public static Marker? FindMarker(MapMarkerDef def, Simulation sim,
                                 uint povArmyId, uint povAllianceId)
{
    var markers = sim.Map?.MarkerList;
    if (markers == null)
    {
        Debug.LogError("map require MapMarkerList for MoveTo script node to function");
        return null;
    }
    foreach (var m in markers)
        if (def.Matches(m, povArmyId, povAllianceId))
            return m;
    return null;
}
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FindMarker` | prouvé | `0x183B174D0` |
| `Predicate<Marker>` + `UnitHitTestUtility` | prouvé | `0x186AEE240` / `0x186AD26A8` |
| message d'échec | prouvé | `0x186AEE268` |

**État** : complet.

---

## 5. Voir aussi

- [`../01_carte_et_marqueurs.md`](../01_carte_et_marqueurs.md)
- [`../services/01_carte.md`](../services/01_carte.md)