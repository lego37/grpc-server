# 01 — Scripts globaux

**Rôle** : décrire les petits scripts de scène de `Assembly-CSharp`.

---

## 1. `CustomizeHighlightColor`

`MonoBehaviour`.

| Offset | Champ |
|---:|---|
| `0x20` | `selectionColor` (`Color`) |

Méthodes : `Start` (`0x1807CEEB0`), `OnValidate` (`0x1807CEEB0`),
`SetColor` (`0x1807CEEC0`).

```csharp
// reconstruction
void Start() => SetColor();
void OnValidate() => SetColor();

void SetColor()
{
    // applique selectionColor à l'élément de surbrillance
}
```

## 2. `SamplesShowcase`

`MonoBehaviour` de démonstration.

| Offset | Champ |
|---:|---|
| `0x20` | `headline` (string) |
| `0x28` | `headlineColor` (`Color`) |
| `0x38` | `linkColor` (`Color`) |
| `0x48` | `SamplesDescriptions` (`TextAsset`) |
| `0x50` | `samplesPrefabs` (`GameObject[]`) |
| `0x58` | `currentIndex` (int) |
| `0x60` | `currentPrefab` (object) |
| `0x68` | `prefabIndex` (int) |
| `0x70` | `instantiatedPrefab` (`GameObject`) |
| `0x78` | `needUpdate` (bool) |

Méthodes : `Start` (`0x1806AF170`, corps vide partagé), `OnValidate`
(`0x1807CD980`), `Update` (`0x1807CD990`), `SwitchEffect` (`0x1807CDAC0`),
`InstantiateSample(int)` (`0x1807CDB00`), `CleanChildren` (`0x1807CDF30`).

`Update` change d'échantillon (index), `InstantiateSample` instancie le prefab
courant, `CleanChildren` détruit les enfants avant ré-instanciation.

## 3. `InteractiveSquishSSU`

`MonoBehaviour`.

| Offset | Champ |
|---:|---|
| `0x20` | `squishSpeed` (float) |
| `0x24` | `staySquished` (bool) |
| `0x28` | `squishDuration` (float) |
| `0x30` | `mat` (`Material`) |
| `0x38` | `currentSquish` (float) |
| `0x3C` | `lastTriggerStayTime` (float) |

Méthodes : `Start` (`0x1807D0650`), `OnTriggerStay2D` (`0x1807D0750`),
`Update`, `UpdateSquish`, `OnTriggerEnter2D`.

Effet de shader « squish » déclenché par un trigger 2D.

## 4. `LinkDirectionalToCustomNightSky`

`MonoBehaviour`.

| Offset | Champ |
|---:|---|
| `0x20` | `SkyMat` (`Material`) |
| `0x28` | `Dir` (`Vector3`) |
| `0x34` | `update` (bool) |

`Update()` (`0x1807D03D0`) : quand `update` est vrai, transmet la direction de
la lumière directionnelle au matériau de ciel (`SkyMat`).

---

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_asm` / sources |
| `CustomizeHighlightColor.SetColor` | prouvé | `0x1807CEEC0` |
| `SamplesShowcase` méthodes | prouvé | `0x1807CDB00` / `0x1807CDF30` |
| `InteractiveSquishSSU` | prouvé | `0x1807D0750` |
| `LinkDirectionalToCustomNightSky.Update` | prouvé | `0x1807D03D0` |

**État** : complet.

---

## 6. Voir aussi

- [`services/01_scripts_et_colorblind.md`](services/01_scripts_et_colorblind.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)