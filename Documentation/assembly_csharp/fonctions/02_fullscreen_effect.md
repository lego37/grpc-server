# fonctions/02 — Sélecteur plein écran

**Rôle** : prouver l'instanciation/suppression des effets plein écran.
**État** : **complet**.

---

## 1. `InstantiateNewEffect(int index)` — `0x1807CFA50`

```text
RemoveEffect()                       -> 0x1807CFE80
instancie effectPrefabs[index]       -> prefab
met à jour infoText / infos
```

## 2. `SwitchEffect` — `0x1807CF140`

```text
change fullscreenEffect (index) puis demande une mise à jour
```

## 3. `RemoveEffect` — `0x1807CFE80`

```text
détruit le prefab courant (prefab)
```

## 4. `Update` — `0x1807CF340`

```text
lit horizontalAxis / verticalAxis -> SwitchEffect
lit spaceToggle -> toggle
applique dayVolumeProfile / nightVolumeProfile selon timeOfDay
```

## 5. Réimplémentation

```csharp
void InstantiateNewEffect(int index)
{
    RemoveEffect();
    prefab = Instantiate(effectPrefabs[index], transform);
    infoText.text = infos;
    needUpdate = false;
}

void RemoveEffect()
{
    if (prefab != null) Destroy(prefab);
    prefab = null;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `InstantiateNewEffect` | prouvé | `0x1807CFA50` |
| `SwitchEffect` / `RemoveEffect` | prouvé | `0x1807CF140` / `0x1807CFE80` |
| `Update` | prouvé | `0x1807CF340` |

**État** : complet.

---

## 7. Voir aussi

- [`../03_fullscreen.md`](../03_fullscreen.md)
- [`../services/02_fullscreen_et_infra.md`](../services/02_fullscreen_et_infra.md)