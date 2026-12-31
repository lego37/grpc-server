# services/04 — Profils, configurations, decks et personnages

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 20.

---

## Profils (5)

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AIProfile` | `IntegerElement<AIProfile, AIProfileTable>` | `Enable`@`0x18`, `GameMode`@`0x1C`, `Name`@`0x20`, `AIConfigDefinition`@`0x28`, `AIFuzzyTuning`@`0x30` | profil jouable |
| `AIProfileTable` | `IntTable<AIProfile, AIProfileTable>` | — | catalogue |
| `AIProfileByWeight` | class | `_aiProfilesByGameMode`@`0x10`, `AiProfile`@`0x18`, `_weight`@`0x1C` | sélection pondérée |
| `AIProfilesByGameMode` | class | `_gameMode`@`0x10`, `_opponentAIProfilesByWeight`@`0x18`, `_teammateAIProfilesByWeight`@`0x20`, `_provingGroundsProfiles`@`0x28` | par mode |
| `AIProvingGroundsProfile` | class | `Wins`@`0x10`, `AiProfile`@`0x14` | palier PG |

## Configuration (2)

| Type | Base | Champs (offset) | Conversion |
|---|---|---|---|
| `AIConfigDefinition` | `ScriptableObject` | `_losingAI`@`0x18`, `ProfileRating`@`0x20`, `_cheatModifiersByRating`@`0x30`, `_cheatModifiersByDifficultyLevel`@`0x38`, `_decks`@`0x40` | `ToProto()` → `AIConfig` (`0x183DFFB30`) |
| `AIManagementConfigDefinition` | `ScriptableObject` | `_profilesByGameMode`@`0x18`, `_nameConfig`@`0x20`, `_characterPresets`@`0x28`, `_randomizeCosmeticOptions`@`0x30`, `_abTestingBotConfig`@`0x38` | `ToProto()` → `AIManagementConfig` (`0x183E0C640`) |

## Personnages (3)

| Type | Base | Champs (offset) |
|---|---|---|
| `AICharacter` | `IntegerElement<AICharacter, AICharacterTable>` | `AICharacterDefinition`@`0x18` |
| `AICharacterTable` | `IntTable<AICharacter, AICharacterTable>` | — |
| `AICharacterDefinition` | `ScriptableObject` | `CharacterName`@`0x18` (`LocalizedString`), `Deck`@`0x20`, `Cosmetics`@`0x28` |

## Decks (4)

| Type | Base | Champs (offset) |
|---|---|---|
| `AIDeck` | class | `Type`@`0x10` (`DeckType`), `_deck`@`0x18`, `_characterPreset`@`0x20`, `_deckPreset`@`0x24`, `_deckPreview`@`0x28` |
| `AIDeckPreset` | `IntegerElement<AIDeckPreset, AIDeckPresetTable>` | `Definition`@`0x18` |
| `AIDeckPresetDefinition` | class | `_deck`@`0x10` |
| `AIDeckPresetTable` | `IntTable<AIDeckPreset, AIDeckPresetTable>` | — |

## Triche (3)

| Type | Champs (offset) |
|---|---|
| `AICheatModifier` | `ResourceMultiplier`@`0x10`, `UnitDamageMultiplier`@`0x14`, `UnitHealthMultiplier`@`0x18` |
| `AICheatModifierByDifficultyLevel` | `DifficultyLevel`@`0x10`, `CheatModifier`@`0x18` |
| `AICheatModifierByRating` | `Rating`@`0x10`, `CheatModifier`@`0x20` |

## Apparence / noms (2)

| Type | Champs (offset) |
|---|---|
| `AICosmeticCollection` | `repeat`@`0x10` + 12 tableaux (`Banner`@`0x18` … `EmoteWellPlayed`@`0x70`) |
| `AIPlayerNameManagementConfigDefinition` | `_nameCategoryWeightsByRegion`@`0x18` + 9 tableaux de noms (`_englishNames`@`0x20` … `_thaiNames`@`0x60`) |

## Rating (1)

`AIRating` (struct) : `MMR`@`0x0`, `Variance`@`0x8`, `ToProto()`.

---

## Comportement prouvé

- `AIProfile.ToProto` (`0x183E1C5B0`) délègue à `AIConfigDefinition.ToProto`.
- `AIConfigDefinition.ToProto` (`0x183DFFB30`) sérialise `AIRating`,
  `AICheatModifierByRating`, `AICheatModifier` et `AIDeck` (avec
  `Deck.ToProtoBuildtime(Cosmetics)`).
- `AIManagementConfigDefinition.ToProto` (`0x183E0C640`) agrège
  `AIConfigsByGameMode`, `AIPlayerNameConfig`, `AICharacter`,
  `AICosmeticCollection`, `ABTestingBotConfig`.
- `AIDeck.GetDeck` (`0x1837B6BA0`) résout selon `Type`.

## Réimplémentation

Voir [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §10.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_ai_api.txt` |
| conversions | prouvé | `0x183E1C5B0` / `0x183DFFB30` / `0x183E0C640` |
| `DeckType` | prouvé | `AIDeck.cs` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../fonctions/03_profils_to_proto.md`](../fonctions/03_profils_to_proto.md)