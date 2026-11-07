# 08 — Vérifications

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
python -u _anim_types.py     # 51 types
python -u _anim_extract.py > _anim_api.txt
```

Attendu : `51 types` ; API avec `AnimationEventConfig`, `AnimationEventRunTime`,
`CommonAnimationComponent`, clips, sync, composants.

---

## 3. `Trigger` ne joue pas le clip

```powershell
python -u il2cpp_disasm.py 0x183BA20A0 > _dis_anim_trigger.txt
```

Attendu : `jmp 0x183BB8410`
(`TriggerUpdatableAndMonitorRequirement(IUnitLoopingEventData, EventContext)`).

---

## 4. `CreateEventHandle` est poolé

```powershell
python -u il2cpp_disasm.py 0x183BA22C0 > _dis_anim_handle.txt
```

Attendu : `TypeInfo:UnsafeGenericPool<AnimationEventHandle>` +
`UnsafeGenericPool.Get` (`0x1817D2F30`).

---

## 5. `PlayInternal` utilise Animancer

```powershell
python -u il2cpp_disasm.py 0x183BA48B0 > _dis_anim_timeline.txt
```

Attendu : `AnimancerState Play(ITransition)` (`0x180700C80`),
`AnimancerState Play(AnimancerState, Single, FadeMode)` (`0x180700900`),
`set_NormalizedTime` (`0x18070D750`),
`CopyFrom(AnimancerEvent+Sequence+Serializable)` (`0x1806FDE30`),
`AnimationEventLabelDelegate` (`0x1822F6900`).

---

## 6. Choix single/random et modes de sync

```powershell
python -u il2cpp_disasm.py 0x183B9C0F0 > _dis_anim_play.txt
```

Attendu : `TypeInfo:AnimationEventSingleRunTime` (`0x186B02A40`),
`TypeInfo:AnimationEventRandomRunTime` (`0x186B02A50`),
`TypeInfo:AnimationSimSyncMode` (`0x186B02A48`), chaînes
`"Could not find expected tech progress! Animation: {0}"`,
`"No logic specified for sync mechanism: {0}"`.

---

## 7. Post-updaters

```powershell
python -u il2cpp_disasm.py 0x183BAA220 0x183BA6420 > _dis_anim_update.txt
```

Attendu :

- `AnimationEventPostUpdater.Update` : `NormalizedTimeD` (`0x18070D7A0`),
  `EventContext` poolé, `IEvent` déclenché ;
- `AnimationSyncPostUpdater.Update` : `NormalizedTimeD` puis
  `IAnimationSyncControl.OnAnimationSyncUpdate`.

---

## 8. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _anim_types.txt
```

Attendu : `TOTAL 51 types, 0 absents de la documentation`.

---

## 9. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py --root animation                                     # odd_fences 0
```

---

## 10. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 51, 0 absent |
| `Trigger` | pipeline d'événements (`0x183BB8410`) |
| handle | poolé |
| `PlayInternal` | Animancer (Play, NormalizedTime, Events) |
| single/random | `AnimationEventSingleRunTime` / `AnimationEventRandomRunTime` |
| sync modes | `None`/`SetupTime`/`Activation`/`TechTimer` |

---

## 11. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)