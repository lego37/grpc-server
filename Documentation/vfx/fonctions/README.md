# Fonctions VFX — index

**Rôle** : comportement **par méthode** de la pile VFX, avec signature,
algorithme prouvé, appelants et pièges.

| Fiche | Méthodes | VA |
|---|---|---|
| [01_event_pipeline.md](01_event_pipeline.md) | `EventRunner.Trigger*`, `EventHandleManager.TriggerUpdatableAndMonitorRequirement`, `VisualEffectEventConfig.Trigger/Play/CreateEventHandle` | `0x183BB8410`, `0x183BE5670`, `0x183BE5720`, `0x183BE55B0` |
| [02_visual_effect_manager.md](02_visual_effect_manager.md) | `VisualEffectManager.Init/PlayGlobalVisualEffect/PlayVisualEffectInstance/PlayLocalVisualEffect/ReclaimVisualEffects/AssignArmyColors`, `ActiveVisualEffect.IsFinished/Release` | `0x183C0DCC0`, `0x183C0E4B0`, `0x183C0E800`, `0x183C0FBA0`, `0x183C0E090`, `0x183C0FC80`, `0x183C0D740`, `0x183C0DB50` |
| [03_instanced_vfx.md](03_instanced_vfx.md) | `InstancedVFXSystem..ctor/LateUpdate/ExecuteRootedVFXSignal/OnRootedVFXEvent`, `VFXAttachBinder` | `0x183C28130`, `0x183C2AA70`, `0x183C29BF0`, `0x183C2CD70` |
| [04_tracer_system.md](04_tracer_system.md) | `TracerEffectEventConfig.Trigger/CreateEventHandle`, `TracerSystem..ctor/OnTracerEvent/LateUpdate/ProcessState/PlayHit` | `0x183E98A40`, `0x183E98A00`, `0x183C5E090`, `0x183C635B0`, `0x183C62990`, `0x183C61C90`, `0x183C604E0` |
| [05_spray_emote_decal.md](05_spray_emote_decal.md) | `SpraySystem.OnSpray/GetSprayTemplate`, `SprayFadeController.ScheduleFadeAndRelease`, `EmoteSystem.TriggerEmote`, `GroundDecalController.Awake` | `0x183C4DDC0`, `0x183C4D8F0`, `0x183CCC3A0`, `0x183C22D20`, `0x183B1BD70` |

---

## Conventions

- `VA = 0x180000000 + RVA`.
- **Prouvé** : lu dans le désassemblage.
- **Contrat** : signature + effets observables.
- Un VFX est **présentationnel** : il n'est jamais l'autorité.

---

## Voir aussi

- [../02_flux_execution.md](../02_flux_execution.md)
- [../03_evenements_et_eventowner.md](../03_evenements_et_eventowner.md)
- [../04_visual_effect_manager_et_pool.md](../04_visual_effect_manager_et_pool.md)