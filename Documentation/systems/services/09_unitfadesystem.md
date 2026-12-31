# 09 — `UnitFadeSystem`

**Identité** : `Uncapped.Systems.UnitFadeSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/UnitFadeSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C51CC0`, `Reset` `0x183C52FC0`,
`Sim_FrameUpdatedEvent` `0x183C52280`,
`ApplyFadeFactorToMaterial` `0x183C52A20`,
`UnitManager_UnitsInitialized` `0x183C52C40`,
`UnitManager_UnitsReleased` `0x183C52DB0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il applique un **facteur de fondu** aux matériaux des unités : unités dans le
brouillard (`UnitInFogLabel`), unités mortes (fondu de sortie), unités
sélectionnées/masquées.

Il **possède** : `_fadeRecords` (facteur courant par entité),
`_unitMaterials` (liste des `MaterialPropertyEffectComponent` par entité).
Il **ne possède pas** : le calcul de visibilité (`FogOfWarManager`), les
matériaux eux-mêmes (`MaterialPropertyEffectComponent`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_settings` | `UnitFadeSystemSettings` |
| `+0x18` | `_simulation` | `Simulation` |
| `+0x20` | `_signalRouter` | `SignalRouter` |
| `+0x28` | `_presentationComponentBuffers` | `PresentationComponentBuffers` |
| `+0x30` | `_presentationLabelCache` | `PresentationLabelCache` |
| `+0x38` | `_fadeRecords` | `ComponentBuffer<UnitFadeRecord>` |
| `+0x40` | `_unitMaterials` | `SparseDataSet<IReadOnlyList<MaterialPropertyEffectComponent>>` |

`UnitFadeSystemSettings` :

| Champ | Type | Sens |
|---|---|---|
| `UnitInFogLabel` | `IntKey<PresentationLabel>` | label « dans le brouillard » |
| `FadeFactorDecayPerSimFrame` | `float` | vitesse de retour à 1 |
| `FogFadeOutShaderProperty` | `IntKey<MaterialPropertyName>` | propriété shader |

`UnitFadeRecord` (struct) : facteur courant (et éventuellement cible).

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C51CC0`

```text
UnitFadeSystem(deps):
    _settings        = deps.GlobalConfig.UnitFadeSystemSettings
    _simulation      = deps.Simulation
    _signalRouter    = deps.SignalRouter
    _presentationComponentBuffers = deps.PresentationComponentBuffers
    _presentationLabelCache = deps.PresentationLabelCache
    _fadeRecords     = new ComponentBuffer<UnitFadeRecord>(...)
    _unitMaterials   = new SparseDataSet<IReadOnlyList<MaterialPropertyEffectComponent>>(...)
    _simulation.FrameUpdatedEvent  += Sim_FrameUpdatedEvent
    _unitManager.UnitsInitialized  += UnitManager_UnitsInitialized
    _unitManager.UnitsReleased     += UnitManager_UnitsReleased
```

### 3.2 Par frame — `0x183C52280`

```text
pour chaque unité:
    labels = presentationLabelCache[entityId]        // CachedLabelSet<PresentationLabelType>
    dansBrouillard = labels.SetContains(UnitInFogLabel)   // 0x183C5288B
    si dansBrouillard:
        facteur = record.Fade - settings.FadeFactorDecayPerSimFrame
        facteur = max(facteur, 0)                    // comiss + movaps
        record.Fade = facteur
        ApplyFadeFactorToMaterial(entityId, facteur) // 0x183C5293A
    sinon:
        ApplyFadeFactorToMaterial(entityId, 1.0f)    // 0x183C52574 (lot d'ids)
```

**Preuves** : `IReadOnlySparseDataSet<CachedLabelSet<PresentationLabelType>>`,
`SetContains` (`0x18377FFB0`), `ApplyFadeFactorToMaterial`.

### 3.3 `ApplyFadeFactorToMaterial` — `0x183C52A20`

```text
pour chaque MaterialPropertyEffectComponent de l'entité:
    comp.SetFloatMaterialShaderParam(settings.FogFadeOutShaderProperty, facteur);
```

**Preuve** : `IReadOnlyList<MaterialPropertyEffectComponent>` puis
`SetFloatMaterialShaderParam` (`0x183BB01F0`).

### 3.4 `UnitManager_UnitsReleased` — `0x183C52DB0`

Applique un fondu de sortie (facteur → 0) avant de retirer l'entité des
buffers. C'est ce qui évite la disparition brutale d'un cadavre.

### 3.5 `Reset` — `0x183C52FC0`

Remet **tous** les facteurs à 1 (`ApplyFadeFactorToMaterial(id, 1)`) puis vide
les buffers. Une unité qui réapparaît n'est donc jamais invisible.

---

## 4. Dépendances

`PresentationLabelCache` (visibilité), `MaterialPropertyEffectComponent`
(matériaux), `PresentationComponentBuffers`, `SignalRouter`, `Simulation`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le label de brouillard | `UnitFadeSystemSettings.UnitInFogLabel` |
| changer la vitesse | `FadeFactorDecayPerSimFrame` |
| changer la propriété shader | `FogFadeOutShaderProperty` |
| fondu d'une unité précise | `ApplyFadeFactorToMaterial` |

---

## 6. Contraintes

- **Dépend du cache de labels** : si `PresentationLabelCache` n'est pas à jour,
  le fondu est faux d'une frame.
- **Matériaux instanciés** : le fondu passe par
  `MaterialPropertyEffectComponent`, jamais par `renderer.material` (fuite).
- **Reset** : remettre à 1 est obligatoire ; sinon une unité réutilisée reste
  invisible.

---

## 7. Exemples techniques

```csharp
// forcer une unité à disparaître
unitFade.ApplyFadeFactorToMaterial(entityId, 0f);
```

---

## 8. Recettes

**Observer** : envoyer une unité dans une zone non visible → fondu ; la ramener
→ retour à 1.

**Reproduire** : voir §3.2 ; la propriété shader est celle des
`MaterialPropertyTweenDefinition` (voir `../vfx/08`).

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| fondu par label de brouillard | prouvé | `SetContains` + settings |
| passe par `SetFloatMaterialShaderParam` | prouvé | `0x183BB01F0` |
| reset à 1 | prouvé | `0x183C52FC0` |
| formule de fondu | prouvé | brouillard : `fade -= FadeFactorDecayPerSimFrame`, clamp 0 (`0x183C528F2`→`0x183C52914`) ; sinon `1.0` (`0x183C52557`→`0x183C52574`) |

**État** : complet.