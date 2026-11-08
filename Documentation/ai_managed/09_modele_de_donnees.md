# 09 — Modèle de données (profils, configs, decks)

**Rôle** : décrire les données d'un profil IA et leur conversion proto.

---

## 1. `AIProfile` (`IntegerElement<AIProfile, AIProfileTable>`)

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `Enable` | bool |
| `0x1C` | `GameMode` | `CommonPb.GameMode` |
| `0x20` | `Name` | string |
| `0x28` | `AIConfigDefinition` | `AIConfigDefinition` |
| `0x30` | `AIFuzzyTuning` | `AIFuzzyTuning` |

Statique : `IsAITypeKey` (`IntKey<AIProfile>`). Méthodes : `GetName`,
`ToProto()` (`0x183E1C5B0`) → `AIConfigDefinition.ToProto`.

`AIProfileTable : IntTable<AIProfile, AIProfileTable>` (catalogue).

---

## 2. `AIConfigDefinition` (`ScriptableObject`)

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `_losingAI` | bool |
| `0x20` | `ProfileRating` | `AIRating` |
| `0x30` | `_cheatModifiersByRating` | `AICheatModifierByRating[]` |
| `0x38` | `_cheatModifiersByDifficultyLevel` | `AICheatModifierByDifficultyLevel[]` |
| `0x40` | `_decks` | `AIDeck[]` |

`ToProto()` (`0x183DFFB30`) construit un `AIConfig` : `AIRating`,
`AICheatModifierByRating`, `AICheatModifier`, `AIDeck` +
`Deck.ToProtoBuildtime(Cosmetics)`.

---

## 3. `AIRating` (struct)

| Offset | Champ | Type |
|---:|---|---|
| `0x0` | `MMR` | double |
| `0x8` | `Variance` | double |

`ToProto()`.

---

## 4. `AICheatModifier` et variantes

| Type | Champ | Offset |
|---|---|---|
| `AICheatModifier` | `ResourceMultiplier` | `0x10` |
| | `UnitDamageMultiplier` | `0x14` |
| | `UnitHealthMultiplier` | `0x18` |
| `AICheatModifierByDifficultyLevel` | `DifficultyLevel` | `0x10` |
| | `CheatModifier` | `0x18` |
| `AICheatModifierByRating` | `Rating` | `0x10` |
| | `CheatModifier` | `0x20` |

Chacun a `ToProto()`.

---

## 5. `AIDeck`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `Type` | `AIDeck.DeckType` (`Custom=0`, `CharacterPreset=1`, `DeckPreset=2`) |
| `0x18` | `_deck` | `Deck` |
| `0x20` | `_characterPreset` | `IntKey<AICharacter>` |
| `0x24` | `_deckPreset` | `IntKey<AIDeckPreset>` |
| `0x28` | `_deckPreview` | `Deck` |

Méthodes : `GetDeck()` (`0x1837B6BA0`), `GetDeckByCharacterId`,
`GetDeckByPresetId`, `ToProto()` (`0x1837B6AA0`).

`AIDeckPreset : IntegerElement<AIDeckPreset, AIDeckPresetTable>` →
`Definition` (`AIDeckPresetDefinition`) ; `AIDeckPresetDefinition._deck`
(`+0x10`).

---

## 6. `AICharacter`

`AICharacter : IntegerElement<AICharacter, AICharacterTable>` :
`AICharacterDefinition` (`+0x18`), `GetName`, `ToProto()`.

`AICharacterDefinition` (`ScriptableObject`) : `CharacterName`
(`LocalizedString`, `+0x18`), `Deck` (`+0x20`), `Cosmetics` (`+0x28`),
`ToProto()`.

---

## 7. `AIProfilesByGameMode` et sélection

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_gameMode` | `GameMode` |
| `0x18` | `_opponentAIProfilesByWeight` | `AIProfileByWeight[]` |
| `0x20` | `_teammateAIProfilesByWeight` | `AIProfileByWeight[]` |
| `0x28` | `_provingGroundsProfiles` | `AIProvingGroundsProfile[]` |

`AIProfileByWeight` : `_aiProfilesByGameMode`@`0x10`,
`AiProfile`@`0x18`, `_weight`@`0x1C`, `Weight`, `ToProto()`.

`AIProvingGroundsProfile` : `Wins`@`0x10`, `AiProfile`@`0x14`.

`ToProto()` (`0x183E0BF50`) → `AIConfigsByGameMode`.

---

## 8. `AIManagementConfigDefinition`

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `_profilesByGameMode` | `AIProfilesByGameMode[]` |
| `0x20` | `_nameConfig` | `AIPlayerNameManagementConfigDefinition` |
| `0x28` | `_characterPresets` | `AICharacterTable` |
| `0x30` | `_randomizeCosmeticOptions` | `AICosmeticCollection` |
| `0x38` | `_abTestingBotConfig` | `ABTestingBotConfigDefinition` |

`ToProto()` (`0x183E0C640`) → `AIManagementConfig` :
`AIConfigsByGameMode.ToProto()`, `AIPlayerNameConfig.ToProto()`,
`AICharacter.ToProto()`, `AICosmeticCollection.ToProto()`,
`ABTestingBotConfig.ToProto()`.

---

## 9. Autres données

| Type | Champs | Rôle |
|---|---|---|
| `AICosmeticCollection` | `repeat`@`0x10` + 12 tableaux `IntKey<CosmeticItem>[]` (`Banner`@`0x18`…`EmoteWellPlayed`@`0x70`) | cosmétiques aléatoires |
| `AIPlayerNameManagementConfigDefinition` | `_nameCategoryWeightsByRegion`@`0x18`, 9 tableaux de noms (`_englishNames`@`0x20`…`_thaiNames`@`0x60`) | noms de bots |
| `AIS_EnabledConfig` | `TimeLimit`@`0x0`, `PayLimit`@`0x1`, `TrackingReport`@`0x2`, `SocialAuthZ`@`0x3` | flags de service |

---

## 10. Réimplémentation (extrait)

```csharp
public class AIProfile : IntegerElement<AIProfile, AIProfileTable>
{
    public static readonly IntKey<AIProfile> IsAITypeKey;
    public bool Enable;                       // 0x18
    public GameMode GameMode;                 // 0x1C (CommonPb)
    public string Name;                       // 0x20
    public AIConfigDefinition AIConfigDefinition; // 0x28
    public AIFuzzyTuning AIFuzzyTuning;       // 0x30

    public override string GetName() => Name;
    public AIConfig ToProto() => AIConfigDefinition.ToProto(); // 0x183E1C5B0
}
```

## 11. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_ai_api.txt` |
| `AIProfile.ToProto` → `AIConfigDefinition.ToProto` | prouvé | `0x183E1C5B0` |
| `AIConfigDefinition.ToProto` | prouvé | `0x183DFFB30` |
| `AIManagementConfigDefinition.ToProto` | prouvé | `0x183E0C640` |
| `DeckType` | prouvé | `AIDeck.cs` |

**État** : complet.

---

## 12. Voir aussi

- [`10_regles_et_organizers.md`](10_regles_et_organizers.md)
- [`../IA_Navigation_Collisions/03_profils_et_assets_ia.md`](../IA_Navigation_Collisions/03_profils_et_assets_ia.md)