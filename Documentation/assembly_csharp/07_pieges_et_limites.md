# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges colorblind

| Piège | Réalité prouvée | Parade |
|---|---|---|
| le shader est toujours trouvé | `Shader.Find` peut renvoyer `null` | vérifier et logger |
| l'effet est toujours actif | `IsActive` dépend de `m_Material` et `intensity` | tester `intensity > 0` |
| un seul keyword à la fois | un keyword `_TYPE_*` par type | ne pas en activer plusieurs |
| le matériau fuit | `Cleanup` doit libérer | `CoreUtils.Destroy(m_Material)` |

## 2. Pièges plein écran / démo

| Piège | Détail |
|---|---|
| `effectPrefabs` vide | `InstantiateNewEffect` échoue |
| index hors bornes | clamps par `numberOfEffects` |
| profils jour/nuit oubliés | `dayVolumeProfile`/`nightVolumeProfile` |
| `directionalLight` absente | bascule jour/nuit impossible |
| `infoText` null | mise à jour d'info ignorée |

## 3. Pièges scripts de scène

| Piège | Détail |
|---|---|
| `CustomizeHighlightColor` | nécessite un renderer de surbrillance |
| `InteractiveSquishSSU` | trigger 2D (`Collider2D`) requis |
| `LinkDirectionalToCustomNightSky` | `update` doit être vrai pour transmettre la direction |
| `SamplesShowcase` | instancie/détruit : risque de doublons si `CleanChildren` omis |

## 4. Pièges d'infrastructure générée

| Piège | Détail |
|---|---|
| éditer `MonoScriptData` | généré par Unity, écrasé à la compilation |
| éditer `__StaticArrayInitTypeSize` | idem |
| éditer `__JobReflectionRegistrationOutput` | généré par DOTS/Burst |
| croire que ces types sont du gameplay | non |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| système HDRP complet | hors périmètre | [`../HDRP/`](../HDRP/README.md) |
| namespace `Folder` (4 types) | utilitaire → LOT-20 | roadmap |
| `GUITHREADINFO` | **n'existe pas** dans `DiffableCs` | — |
| corps `RGame.dll` | stubs | désassembler |

## 6. Voir aussi

- [`02_colorblindness.md`](02_colorblindness.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)