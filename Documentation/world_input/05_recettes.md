# 05 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier

```powershell
python -u _world_types.py                # 13 types -> _world_types.txt
```

## 2. Prouver la résolution de marqueur

```powershell
python -u il2cpp_disasm.py 0x183B174D0 > _dis_world.txt
```

Attendu : `Predicate<Marker>` (`0x186AEE240`), `UnitHitTestUtility`
(`0x186AD26A8`), message `"map require MapMarkerList for MoveTo script node to
function"` (`0x186AEE268`).

## 3. Prouver le lien entrée → signal

```powershell
python -u il2cpp_disasm.py 0x183B7EF50 0x183B7F020
```

Attendu : `SignalInputAction.Subscribe` / `Unsubscribe`.

## 4. Prouver le shake caméra

```powershell
python -u il2cpp_disasm.py 0x183BBC350
```

Attendu : `CameraShakeEventData.Trigger(EventContext)`.

## 5. Résoudre un marqueur

```csharp
Marker? m = MapMarkerDefExtension.FindMarker(mapMarkerDef, simulation,
                                             povArmyId, povAllianceId); // 0x183B174D0
if (m.HasValue) { /* utiliser m.Value */ }
```

## 6. Brancher une entrée sur un signal

```csharp
var sia = new SignalInputAction
{
    StreamId = playerInput,                  // 0x10
    InputAction = inputActionReference,      // 0x18
};
sia.Subscribe();      // 0x183B7EF50
// ...
sia.Unsubscribe();    // 0x183B7F020
```

## 7. Déclencher un shake caméra

```csharp
var shake = new CameraShakeEventData
{
    ShakeDuration = 0.4f,     // 0x18
    ShakeAmount = 0.2f,       // 0x1C
    DecreaseFactor = 2f,      // 0x20
};
shake.Trigger(eventContext);  // 0x183BBC350
```

## 8. Filtrer un collider

```csharp
var filter = new ColliderFilter(collider);         // 0x10 + 0x18
var flags = filter.ColliderFlags;                  // 0x1806F9DB0
bool isClick = (flags & ColliderFilter.Flags.Click) != 0;
```

## 9. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _world_types.txt   # 13, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py
```

---

## 10. Voir aussi

- [`07_verifications.md`](07_verifications.md)
- [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md)