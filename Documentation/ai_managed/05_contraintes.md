# 05 — Contraintes

**Rôle** : ce que la pile IA managée impose.

---

## 1. Contraintes Unity

| Contrainte | Détail |
|---|---|
| `ScriptableObject` | `HQRule`, `UnitRule`, `UnitAbilityRule`, `TacticalGroupRule`, `*Rules`, `AIProfileObject`, `AIFuzzyTuning`, `AIManagementConfigDefinition` |
| `[SerializeReference]` | `AIFuzzyTuning.Rules` (`IRuleOrganizer[]`) et `AIProfileObject.Rules` |
| `[CreateAssetMenu]` | `AIProfileObject`, `HQRule`, `HQRuleEntries`, `HQRules`, `AIFuzzyTuning`, ... |
| `LocalizedString` | `AICharacterDefinition.CharacterName` |
| `IntTable` | `AIProfileTable`, `AICharacterTable`, `AIDeckPresetTable` |

La sérialisation `[SerializeReference]` conserve le **type concret** des
organisers : renommer/supprimer une classe casse les assets.

## 2. Contraintes FlatBuffers

| Contrainte | Détail |
|---|---|
| builder | `FlatBufferBuilder` ; `StartTable`/`EndTable`/`AddOffset`/`PutUint` |
| vecteurs | `StartVector` + `AddOffset` |
| taille | `ToSizedArray()` puis `GCHandle.Alloc(Pinned)` |
| schéma | `Uncapped.Flatbuffers.*` est **généré** (flatc) |
| types | `HQFuzzyInput`, `UnitGroupInput`, `TacticalGroupInput`, `FuzzySetId`, `OperatorMode`, `AIUnitDataFloat/Tag` |
| nesting | `FlatBuffers: object serialization must not be nested` |

## 3. Contraintes P/Invoke

| Contrainte | Détail |
|---|---|
| DLL | `AIProgram.PluginOptions` + `PluginIdx` ; `SetFuzzyLogicDll` |
| handles | `ulong worldHandle` obtenu par `AICreateWorld` |
| armées | `AIAddAIArmyId` / `AIRemoveAIArmyId` |
| buffers | `IntPtr` + taille ; buffer d'input `4096` (`AIPlayerProcess.InputActionMemoryBufferSize`) |
| log | `AISetLogCallBack` / `AISetLogFlags` |
| cycle | `AIInit` → `AICreateWorld` → boucle → `AIDestroyWorld` → `AIDestroy` |

## 4. Contraintes de règles

| Contrainte | Détail |
|---|---|
| `Enable` | une règle désactivée est filtrée (`IRuleSet.Enabled`) |
| `SharedRuleInputs` | concaténés **après** `RuleInputs` (HQ/Tactical) |
| `RuleEntry` | `Input`, `SetId`, `A/B/C/D`, `Operator` |
| `CrispOutputs` | spécifiques à `TCrispOutType` |
| `Id` | `IRuleId.Id` (uint) ; unicité par tuning |
| `GetAllRules` | ordre Unit → HQ → UnitAbility → Tactical |

## 5. Contraintes de profil

| Contrainte | Détail |
|---|---|
| `AIProfile.GameMode` | protobuf `CommonPb.GameMode` (7 valeurs) — pas `Uncapped.UI.GameMode` |
| `AIDeck.Type` | `Custom` / `CharacterPreset` / `DeckPreset` |
| `AIConfigDefinition` | ratings + cheats + decks |
| `AIFuzzyTuning` | `AllowedUnits` (`IntKey<UnitType>[]`) |
| `AIProfileTable` | index entier (1..63) |

## 6. Limites connues

- Le moteur flou natif (algorithmes, membership functions, défuzzification) est
  **hors périmètre** : voir
  [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md).
- Les corps de `RGame.dll` exportés sont vides : comportement prouvé par
  désassemblage.
- `BuildFuzzyRules<TInput,TOutput>` est générique : corps partagé ; on documente
  la structure, pas chaque opérande.
- Le schéma flatbuffer exact (field ids) est généré ; on documente les types
  sérialisés, pas le `.fbs`.
- Les commandes émises par `AIPlayerProcess` dépendent de LOT-04
  (`AbilityGroup`, `ActiveAbilityGroup`).

## 7. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`11_lien_natif.md`](11_lien_natif.md)
- [`../IA_Navigation_Collisions/02_moteur_fuzzy.md`](../IA_Navigation_Collisions/02_moteur_fuzzy.md)