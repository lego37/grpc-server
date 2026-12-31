# fonctions/03 — Conversions `ToProto` (profils, configs, management)

**Rôle** : prouver la conversion des assets IA en protobuf.
**État** : **complet**.

---

## 1. `AIProfile.ToProto()` — `0x183E1C5B0`

```text
jmp 0x183DFFB30   ; AIConfigDefinition.ToProto()
```

## 2. `AIConfigDefinition.ToProto()` — `0x183DFFB30`

```text
new AIConfig()                                    0x18399E4F0
AIRating (0x186AD1850)
AICheatModifierByRating (0x186AD1888) -> AICheatModifier (0x186AD18B0)
AICheatModifierByDifficultyLevel -> AICheatModifier
AIDeck (0x186AD1800) -> GetDeck() 0x1837B6BA0
                     -> Deck.ToProtoBuildtime(Cosmetics) 0x183CD43C0
```

## 3. `AIManagementConfigDefinition.ToProto()` — `0x183E0C640`

```text
new AIManagementConfig()                          0x1839B0CA0
AIConfigsByGameMode.ToProto()                     0x183E0BF50
AIPlayerNameConfig.ToProto()                      0x183E0CF70
AICharacter.ToProto()                             0x183E1C110
AICosmeticCollection()                            0x183999180
   -> AddToList(IntKey<CosmeticItem>[], RepeatedField<uint>)  0x183E00490 (x12)
ABTestingPostPGBotConfig.ToProto()                0x183E0B130
ABTestingInPGBotConfig.ToProto()                  0x183E0B8A0
```

## 4. Autres conversions

| Méthode | VA / rôle |
|---|---|
| `AIDeck.ToProto()` | `0x1837B6AA0` |
| `AICheatModifier.ToProto()` | `0x1837B67C0` |
| `AICheatModifierByDifficultyLevel.ToProto()` | signature |
| `AICheatModifierByRating.ToProto()` | signature |
| `AIProfileByWeight.ToProto()` | signature |
| `AICosmeticCollection.ToProto()` | signature |
| `AIPlayerNameManagementConfigDefinition.ToProto()` | signature |
| `AICharacterDefinition.ToProto()` / `AICharacter.ToProto()` | signature |

## 5. Réimplémentation

```csharp
public AIConfig ToProto()                       // AIConfigDefinition
{
    var cfg = new AIConfig();
    cfg.Rating = ProfileRating.ToProto();
    cfg.CheatModifiersByRating = _cheatModifiersByRating.Select(c => c.ToProto()).ToList();
    cfg.CheatModifiersByDifficulty = _cheatModifiersByDifficultyLevel.Select(c => c.ToProto()).ToList();
    cfg.Decks = _decks.Select(d => d.ToProto()).ToList();
    return cfg;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `AIProfile.ToProto` → `AIConfigDefinition.ToProto` | prouvé | `0x183E1C5B0` |
| `AIConfigDefinition.ToProto` | prouvé | `0x183DFFB30` |
| `AIManagementConfigDefinition.ToProto` | prouvé | `0x183E0C640` |
| `AIDeck.GetDeck`/`ToProto` | prouvé | `0x1837B6BA0` / `0x1837B6AA0` |

**État** : complet.

---

## 7. Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../services/04_profils_et_config.md`](../services/04_profils_et_config.md)