# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre l'IA managée.

---

## 1. Changer le profil d'une armée

```csharp
AIManager ai = ...;                              // deps.AIManager
IntKey<AIProfile> profile = ...;                 // AIProfileTable
ai.SetDefaultAIOverride(armyId, profile);        // défaut
ai.SetDebugAIOverride(armyId, profile);          // debug
AIProfile active = ai.ActiveAIProfile(armyId);   // 0x183B93B80
```

## 2. Ajouter une règle HQ/Unit/Tactical

1. créer un asset `HQRule` / `UnitRule` / `UnitAbilityRule` /
   `TacticalGroupRule` (`[CreateAssetMenu]`) ;
2. renseigner `Comment`, `RuleInputs`, `Enable`, `CrispOutputs` (et
   `SharedRuleInputs` pour HQ/Tactical) ;
3. l'ajouter à une collection `HQRules` / `UnitRules` / `UnitAbilityRules` /
   `TacticalGroupRules` ;
4. référencer la collection via le bon organiser dans `AIFuzzyTuning.Rules` :
   `HQRuleSingle`, `HQRuleGroup`, `HQRuleInlineGroup`, `UnitRuleSingle`,
   `UnitRuleGroup`, `UnitAbilityRuleGroup`, `TacticalRuleGroup` ;
5. ou référencer directement les `HQRule[]` via `HQRuleInlineGroup`.

## 3. Ajouter un organiser

Implémenter `IRuleOrganizer` :

```csharp
public sealed class MyOrganizer : IRuleOrganizer
{
    [SerializeReference] public HQRule[] Rules;   // ou une autre source

    public IEnumerable<IRuleId> GetRules()
    {
        foreach (var r in Rules) yield return r;   // HQRule : IRuleId
    }
}
```

Puis l'ajouter à `AIFuzzyTuning.Rules` (`[SerializeReference]`).

## 4. Ajouter un type de règle

1. définir les enums `*Input` et `*Output` (flatbuffers) ;
2. créer `MyRule : ScriptableObject, IRuleSet<MyInput, MyOutput>, IRuleId` avec
   `RuleInputs`, `Enable`, `CrispOutputs`, `Id`, `DebugName`, `FileName` ;
3. ajouter une collection `MyRules` + un organiser `MyRuleGroup` ;
4. ajouter une méthode `GetMyRules()` dans `AIFuzzyTuning` et l'appeler dans
   `BuildFlatBuffer` (sinon les règles ne partent jamais au natif).

> Le moteur natif doit connaître le nouveau type : `AIUpdateRule` transporte un
> flatbuffer dont le schéma est côté DLL.

## 5. Changer la DLL / le tuning

```csharp
AIProgram.SetFuzzyLogicDll(index);   // 0x183DAEC90
// "Dll switch failed: invalid index" / "Restart game in editor to apply the changes"
```

`AIProgram.PluginOptions` liste les DLL ; `PluginIdx` est l'index actif.

## 6. Déclencher un re-push des règles

```csharp
AIManager ai = ...;
ai.UpdateAIRuleData(armyId, tuning);   // 0x183B96720
// -> BuildFlatBuffer -> AIProgram.AIUpdateRule
```

## 7. Ajouter un joueur IA

| Méthode | VA | Usage |
|---|---|---|
| `AIManager.AddLocalAI(...)` | `0x183B99170` | bot local |
| `AIManager.AIHostGame(...)` | `0x183B98830` | hôte |
| `AIManager.AddSpyArmy(uint)` | `0x183B98F90` | observation |
| `AIManager.RequestAIWithProfile(handle, armyId, seq)` | `0x183B98580` | profil explicite |
| `AIPlayerProcess.Init(...)` | `0x183B7A0D0` | bas niveau |

## 8. Étendre le runtime

- `AIPlayerProcess.UpdateAI` (`0x183B7B3A0`) : boucle de lecture d'input ;
- `AIPlayerProcess.AIUpdateSimData` (`0x183B7AE80`) : pousse la frame ;
- `AIManager.BuildFlatBuffer` (`0x183B94650`) : ajouter un type de règle ;
- `AIProgram` : ajouter un delegate si la DLL expose une nouvelle API.

## 9. Ne pas faire

- modifier `AIFuzzyTuning.Rules` sans re-pousser (`UpdateAIRuleData`) ;
- supposer qu'une règle désactivée est ignorée : `Enable` est lu par
  `IRuleSet.Enabled` et filtré dans `BuildFuzzyRules` ;
- oublier `SharedRuleInputs` : `HQRule.Rules` concatène `RuleInputs` + partagés ;
- éditer `Uncapped.Flatbuffers.*` (généré) ;
- appeler `AIProgram` avant `AICreateWorld` (handle nul).

---

## 10. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`10_regles_et_organizers.md`](10_regles_et_organizers.md)
- [`11_lien_natif.md`](11_lien_natif.md)