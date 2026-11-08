# 03 — Sélecteur plein écran (`FullscreenSamplesEffectSelection`)

**Rôle** : décrire le sélecteur de démonstrations plein écran.

---

## 1. `FullscreenSamplesEffectSelection`

`MonoBehaviour`.

| Offset | Champ |
|---:|---|
| `0x20` | `fullscreenEffect` (`FullscreenEffectsEnum`) |
| `0x24` | `numberOfEffects` (int) |
| `0x28` | `prefabPath` (string) |
| `0x30` | `effectPrefabs` (`GameObject[]`) |
| `0x38` | `prefab` (`GameObject`) |
| `0x40` | `prefabToInstantiate` (object) |
| `0x48` | `infos` (string) |
| `0x50` | `needUpdate` (bool) |
| `0x58` | `infoText` (`TextMesh`) |
| `0x60` | `toggleEffect` (bool) |
| `0x61` | `horizontalAxisInUse` (bool) |
| `0x62` | `verticalAxisInUse` (bool) |
| `0x64` | `horizontalAxis` (float) |
| `0x68` | `verticalAxis` (float) |
| `0x6C` | `spaceToggle` (bool) |
| `0x6D` | `useAttachedDayNightProfile` (bool) |
| `0x70` | `timeOfDay` (`TimeOfDayEnum`) |
| `0x78` | `sceneVolume` (`Volume`) |
| `0x80` | `dayVolumeProfile` (`VolumeProfile`) |
| `0x88` | `nightVolumeProfile` (`VolumeProfile`) |
| `0x90` | `directionalLight` (`Light`) |

Méthodes : `SwitchEffect` (`0x1807CF140`), `OnValidate` (`0x1807CF320`),
`Update` (`0x1807CF340`), `InstantiateNewEffect(int)` (`0x1807CFA50`),
`RemoveEffect` (`0x1807CFE80`).

## 2. Comportement

```text
Update
  - lit les axes horizontaux/verticaux (changement d'effet)
  - espace = toggle
  - met à jour infoText / profiles jour-nuit
SwitchEffect
  - instancie le prefab de l'effet courant (effectPrefabs)
InstantiateNewEffect(index)
  - RemoveEffect() puis instantiation du prefab[index]
RemoveEffect
  - détruit le prefab courant
OnValidate
  - borne/valide les paramètres en éditeur
```

`dayVolumeProfile`/`nightVolumeProfile` + `directionalLight` permettent de
basculer l'éclairage jour/nuit (`useAttachedDayNightProfile`).

## 3. `FullscreenEffectsEnum` (enum)

Énumère les effets plein écran disponibles (valeurs définies dans le fichier
source ; utilisées comme index dans `effectPrefabs`).

## 4. `TimeOfDayEnum` (enum)

Moment de la journée (jour/nuit) pour le profil de Volume.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_asm` / source |
| `InstantiateNewEffect` | prouvé | `0x1807CFA50` |
| `SwitchEffect` / `RemoveEffect` | prouvé | `0x1807CF140` / `0x1807CFE80` |

**État** : complet.

---

## 6. Voir aussi

- [`services/02_fullscreen_et_infra.md`](services/02_fullscreen_et_infra.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)