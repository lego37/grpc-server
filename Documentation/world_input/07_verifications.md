# 07 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types et API

```powershell
python -u _world_types.py     # 13 types
```

Attendu : `MapMarkerDefExtension`, `MapEventOwner`, `CameraShakeEventData`,
`SignalInputAction`, `SignalInputSubscriber`, `InputActionElement`,
`InputActionBindingPair`, `BindButtonToInputAction`, `ColliderFilter`,
`ColliderFilterComponent`, `MapInputCastPositionResolver`,
`MapTechBuildingPositionResolver`, `PresentationEventMarker`.

---

## 3. Marqueur

```powershell
python -u il2cpp_disasm.py 0x183B174D0 > _dis_world.txt
```

Attendu : `Predicate<Marker>`, `UnitHitTestUtility`, message
`0x186AEE268`.

---

## 4. Entrée → signal

```powershell
python -u il2cpp_disasm.py 0x183B7EF50 0x183B7F020
```

Attendu : `SignalInputAction.Subscribe` / `Unsubscribe`.

---

## 5. Shake

```powershell
python -u il2cpp_disasm.py 0x183BBC350
```

Attendu : `CameraShakeEventData.Trigger(EventContext)`.

---

## 6. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _world_types.txt
```

Attendu : `TOTAL 13 types, 0 absents de la documentation`.

---

## 7. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 8. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 13, 0 absent |
| marqueur | `FindMarker` `0x183B174D0` |
| entrée → signal | `Subscribe` `0x183B7EF50` |
| shake | `Trigger` `0x183BBC350` |

---

## 9. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`05_recettes.md`](05_recettes.md)