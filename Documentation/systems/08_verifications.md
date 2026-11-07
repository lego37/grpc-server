# 08 — Vérifications

**Rôle** : commandes reproductibles et résultats attendus pour chaque
affirmation structurante de ce dossier.

Toutes les commandes partent de `E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Ordre d'enregistrement

```powershell
python -u il2cpp_disasm.py 0x183DE1510 > _dis_sys_init.txt
python -u _method_index.py RGameInstance.InitSystems
```

Attendu :

- **31** `call ...System(IGameDependenciesProvider)` ;
- ordre : `DirectionalSector` → `Representative` → `Map` → `Fund` →
  `SpawnWorker` → `ExpansionCreated` → `Activation` → `Health` → `UnitFade` →
  `Tech` → `SelectionCircle` → `KillStreak` → `UnitInterpolation` → `Time` →
  `Timeline` → `RangePreview` → `BalanceOfPower` → `FixedRotation` → `Capacity` →
  `Tracer` → `Light` → `InstancedVFX` → `LargeGroupAudio` → `Emote` → `Spray` →
  `ConditionStatsTracking` → `LightLimiter` → `DeathSpawnPrefab` →
  `DynamicResolution` → `PresentationLabels` → `FrameRateLimiter`.

---

## 2. Champs dédiés

```powershell
python -u -c "
t=open('_dis_sys_init.u8.txt',encoding='utf-8').read().splitlines()
import re
for l in t:
    m=re.search(r'mov qword ptr \[r14 \+ (0x[0-9a-f]+)\],',l)
    if m: print(l.strip())
"
```

Attendu : `+0x28` (Map), `+0x68` (DirectionalSector), `+0x70` (Representative),
`+0x30` (Tech), `+0x38` (SelectionCircle), `+0x40` (KillStreak), `+0x60`
(UnitInterpolation), `+0x58` (RangePreview), `+0x50` (Emote), `+0x48` (Spray),
`+0x78` (FrameRateLimiter), `+0x90`, `+0x98`.

---

## 3. Calcul de `_maxJobSteps`

```powershell
python -u il2cpp_disasm.py 0x183DE4080 0x1813A2650
```

Attendu : lambda `IJobUpdate.MaxSteps` (`0x183DE4080`) et
`ActiveLinqExtensions.Max<int,...>` (`0x1813A2650`).

---

## 4. Boucle `ProcessUpdate`

```powershell
python -u il2cpp_disasm.py 0x183DE3A20
```

Attendu :

- `PresentationTime` offsets `+0x14/+0x18/+0x1c/+0x20` ;
- `PresentAvailableSimFrame` (`0x183E65C70`) ;
- boucle `step` externe, `_jobUpdateSteps` interne ;
- `ScheduleBatchedJobs` (`0x18501C230`) **dans** la boucle ;
- boucle `_updateSystems`.

---

## 5. `ProcessLateUpdate`

```powershell
python -u il2cpp_disasm.py 0x183DE3CC0
```

Attendu : appel `SelectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals`
(`0x183C4A970`) **avant** la boucle `_lateUpdateSystems`.

---

## 6. `ResetSystems`

```powershell
python -u il2cpp_disasm.py 0x183DE2810
```

Attendu : boucle sur `_gameplaySystems` (`+0x88`) appelant `Reset(mode)`, puis
`UnitManager.Reset()` (`0x183C05BC0`).

---

## 7. `SetTimeScale` et `GetSystem<T>`

```powershell
python -u il2cpp_disasm.py 0x183DE3A00 0x181583420
```

Attendu : écriture `[presentationTime+0x10]` ; parcours de `_gameplaySystems`
avec prédicat `is T`.

---

## 8. Construction d'un système

```powershell
python -u _sys_extract.py FundSystem
python -u _sys_extract.py HealthSystem
python -u _sys_extract.py UnitInterpolationSystem
```

Attendu : `_extract/<Classe>.skel.txt` contient les abonnements et les appels
documentés dans la fiche.

---

## 9. Vérifier qu'un système est un no-op

```powershell
python -u _method_index.py --rva 0x186AF170
python -u _method_index.py --rva 0x1806AF170
```

Attendu : adresse partagée par de nombreux stubs (corps vide). Les fiches
signalent `EMPTY` pour `LateUpdate`/`Reset` concernés.

---

## 10. Couverture documentaire du lot

```powershell
python -u _audit_roadmap_types.py Uncapped.Systems Uncapped.Systems.Settings
```

Attendu : `TOTAL 105 types, 0 absents de la documentation`.

---

## 10b. Preuve runtime du slot vtable

```powershell
# jeu au menu (GameAssembly.dll chargé)
$env:BA_RUN_MS='40000'
node 'E:\Battle Aces (Beta)\work\serveur\analysis\frida_run.mjs' `
     'E:\Battle Aces (Beta)\work\serveur\analysis\ba_vtable.js' `
     'E:\Battle Aces (Beta)\work\serveur\frontemu\frida_vtable3.log'
```

Attendu :

```text
FrontServerIntegration  offsets ["0x228"]  slot228 3e38240
GameServerIntegration   offsets ["0x228"]  slot228 3e4e020
```

Les candidats concurrents tombent sur d'autres offsets : `0x1E8`
(`CleanupServiceConnection`), `0x238` (`ProcessRequestStream`), `0x218`
(`HandleApplicationQuit`).

---

## 11. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
```

Attendu : `broken 0`.

---

## 12. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| systèmes enregistrés | 31 |
| `_updateSystems` | 6 |
| `_lateUpdateSystems` | 7 |
| `IJobUpdate` enregistrés | 2 |
| `_maxJobSteps` | 3 (prouvé : max(3, 2)) |
| `LateUpdate` vides | 3 (`DirectionalSector`, `Representative`, `LargeGroupAudio`) |
| `Reset` vides | 3 (`BalanceOfPower`, `DynamicResolution`, `Profiling`) |
| types du lot | 105, 0 absent |

---

## 13. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)
- [`../vfx/15_verifications.md`](../vfx/15_verifications.md)