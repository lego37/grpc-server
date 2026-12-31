# 09 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de shader

| Piège | Réalité prouvée | Parade |
|---|---|---|
| le shader est inclus d'office | il faut `Hidden/InanEvin/RichFX/<Effet>` dans le build | vérifier les always-included shaders |
| nom de shader libre | le motif est fixe `Hidden/InanEvin/RichFX/<Effet>` | respecter le motif |
| `Shader.Find` suffit | `BloomStreak` utilise `CoreUtils.CreateEngineMaterial` | suivre le type |
| le matériau fuit | `Cleanup` doit le détruire | `CoreUtils.Destroy(m_Material)` |

## 2. Pièges de paramètres

| Piège | Détail |
|---|---|
| un effet inactif | `IsActive()` dépend d'un paramètre (souvent `enabled`/`intensity`) |
| paramètres à `+0x48` | les `VolumeParameter` commencent après la base |
| `GradientParameter` non rafraîchi | `OnEnable` doit être déclenché |
| `Recolor` cache son gradient | `_cachedGradient`/`_cachedColorKeys` à invalider |

## 3. Pièges de données

| Piège | Détail |
|---|---|
| `ColorPalette` (CGA) ≠ `ColorPalettes` | l'un est un enum, l'autre une table `Vector4[]` |
| `DitherType` ≠ texture | le type choisit le motif de Bayer |
| `EdgeSource` | `Color`/`Depth`/`Normal` : nécessite les buffers HDRP |
| `AspectRatioType.Custom` | exige `customAspect` |

## 4. Pièges de code

| Piège | Détail |
|---|---|
| `ShaderIDs` / `IDs` sont multiples | classes **imbriquées**, une par fichier |
| `BloomStreak` stateful | `_pyramids` doit être libéré (`Release`) |
| `Glitch` stateful | `_prevTime`/`_blockSeed*` évoluent par frame |
| `RichFXExampleSceneController` | scène de démo, pas de runtime de jeu |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| shaders RichFX (HLSL/ShaderGraph) | non fournis dans `DiffableCs` | assets/bundles |
| pipeline HDRP complet | hors périmètre | [`../HDRP/`](../HDRP/README.md) |
| corps `RGame.dll` | stubs | désassembler |

## 6. Voir aussi

- [`01_cartographie.md`](01_cartographie.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)