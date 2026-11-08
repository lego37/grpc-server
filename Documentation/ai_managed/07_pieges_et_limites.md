# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| les règles partent automatiquement | il faut `UpdateAIRuleData` | l'appeler après modification |
| `Enable` est cosmétique | `IRuleSet.Enabled` est filtré dans `BuildFuzzyRules` | vérifier le flag |
| `SharedRuleInputs` remplace `RuleInputs` | `get_Rules` **concatène** les deux | ne pas dupliquer |
| `GetAllRules` suit l'ordre des assets | ordre fixe Unit → HQ → UnitAbility → Tactical | ne pas s'y fier pour l'index |
| `AIProfile.GameMode` = `Uncapped.UI.GameMode` | c'est `CommonPb.GameMode` (7 valeurs) | utiliser le bon enum |
| `AIDeck` est toujours un `Deck` | `Type` = Custom/CharacterPreset/DeckPreset | appeler `GetDeck()` |
| `AIManager` est un `MonoBehaviour` | c'est un `ScriptableObject` | ne pas l'attacher |
| `AIProgram` est du C# pur | c'est un pont P/Invoke | vérifier la DLL |

## 2. Pièges d'assets

| Piège | Détail |
|---|---|
| `[SerializeReference]` | renommer `HQRuleSingle`/`HQRuleGroup` casse `AIFuzzyTuning.Rules` |
| `IntKey<>` | nécessite la table chargée (`AIProfileTable`, `AICharacterTable`, `AIDeckPresetTable`) |
| `AIProfileObject` | partagé entre profils : une modification impacte plusieurs IA |
| `AIFuzzyTuningOverride` | `FuzzySetTuningOverride`/`CrispValueTuningOverride` écrasent la base |
| `AllowedUnits` | restreint les unités ; un id absent = unité ignorée |

## 3. Pièges flatbuffers / natif

| Piège | Détail |
|---|---|
| buffer épinglé | `GCHandle` doit rester vivant pendant l'appel natif |
| taille | `ToSizedArray()` renvoie la taille exacte, pas la capacité |
| schéma | `Uncapped.Flatbuffers.*` est généré ; l'éditer casse l'alignement |
| nesting | `FlatBuffers: object serialization must not be nested` |
| world | `AIUpdateRule` avant `AICreateWorld` = handle invalide |
| DLL | `SetFuzzyLogicDll` doit être appelé au démarrage |
| armée | `AIAddAIArmyId` requis avant `AIUpdateRule` |

## 4. Pièges de runtime

| Piège | Détail |
|---|---|
| pause | `SetAllAIPause`/`SetAIPause` ; un bot pausé ne lit plus |
| timeout | `Join` a un `TimeOut` ; `AIStatus` reste `Connecting` si échec |
| input | `InputActionMemoryBufferSize = 4096` ; buffer trop petit = troncature |
| disparition | `DestroyAllAI(canRejoin)` ; `_noRejoin` |
| observateur | `AddSpyArmy` ne joue pas, il observe |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| moteur flou natif | hors périmètre | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| schéma `.fbs` | non fourni | types générés |
| `BuildFuzzyRules` générique | corps partagé | [`../collections/`](../collections/README.md) |
| unités/aptitudes | LOT-04 | [`../abilities/`](../abilities/README.md) |
| réseau | LOT-03/réseau | — |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

## 6. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `AIFuzzyTuning` contient les règles » | il contient des **organisers** qui les référencent |
| « `HQRule` est une règle native » | c'est un asset converti en flatbuffer |
| « le natif lit les `ScriptableObject` » | il reçoit des octets |
| « `AIProfile` est un `ScriptableObject` » | c'est un `IntegerElement` sérialisé |
| « `AIManager` est le moteur IA » | il orchestre ; le moteur est la DLL |
| « `AIProgram.PluginOptions` est décoratif » | il sélectionne la DLL |

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`11_lien_natif.md`](11_lien_natif.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)