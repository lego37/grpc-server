# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _ai_types.py                 # 57 types -> _ai_types.txt
python -u _ai_extract.py > _ai_api.txt
python -u _ai_table.py                 # -> _ai_table.md
python -u _ai_u8.py                    # conversions UTF-8
```

---

## 2. Prouver le lien natif

```powershell
python -u il2cpp_disasm.py 0x183B96720 > _dis_ai_update.txt
```

Attendu : `FlatBufferBuilder` (`0x180AF6870`), `BuildFlatBuffer`
(`0x183B94650`), `ToSizedArray` (`0x180AF4B60`), `GCHandle.Alloc`
(`0x183473550`), `TypeInfo:AIProgram`, messages
`"AI profile for army {0} does not exist"` / `"missing setting"`.

---

## 3. Prouver la sérialisation

```powershell
python -u il2cpp_disasm.py 0x183B94650 0x1837B7B90 > _dis_ai_build.txt
```

Attendu : `GetUnitRules` (`0x1837B73F0`), `GetHQRules` (`0x1837B74A0`),
`GetUnitGroupAbilityRules` (`0x183B7550`), `GetTacticalGroupRules`
(`0x183B7600`), `CreateFuzzySet` (`0x1839F5BA0`), `CreateAIUnitDataFloat`
(`0x1839F5FE0`), `CreateAIUnitDataTag` (`0x1839F6180`), `CreateFuzzy`
(`0x1839F72A0`).

---

## 4. Prouver les organisers et `get_Rules`

```powershell
python -u il2cpp_disasm.py 0x183DA65E0 0x183DA6D00 > _dis_ai_org.txt
```

Attendu : `AIProfileOrganizer.GetRules` (`0x183DA65E0`) et
`HQRule.get_Rules` (`0x183DA6D00`) qui construit une
`List<RuleEntry<HQFuzzyInput>>`.

---

## 5. Reproduire l'assemblage d'un tuning

```csharp
var tuning = ScriptableObject.CreateInstance<AIFuzzyTuning>();
tuning.Rules = new IRuleOrganizer[]
{
    new HQRuleSingle { Rule = hqRule },
    new UnitRuleGroup { Rules = unitRules },
    new UnitAbilityRuleGroup { Rules = unitAbilityRules },
    new TacticalRuleGroup { Rules = tacticalRules },
};
tuning.AllowedUnits = new[] { new IntKey<UnitType>(1) };
```

`AIFuzzyTuning.GetAllRules()` énumère Unit → HQ → UnitAbility → Tactical.

## 6. Reproduire le push natif

```csharp
var builder = new FlatBufferBuilder(1024);
aiManager.BuildFlatBuffer(builder, tuning);        // privé en retail
byte[] bytes = builder.ToSizedArray();
var handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
AIProgram.AIUpdateRule(aiWorld, armyId, handle.AddrOfPinnedObject(), (uint)bytes.Length);
handle.Free();
// ou, depuis le jeu :
aiManager.UpdateAIRuleData(armyId, tuning);        // 0x183B96720
```

## 7. Reproduire un profil

```csharp
var profile = new AIProfile
{
    Enable = true,
    GameMode = GameMode.Mode1Vai,
    Name = "Normal 1vAI",
    AIConfigDefinition = aiConfig,     // AIConfigDefinition
    AIFuzzyTuning = tuning,            // AIFuzzyTuning
};
var table = ScriptableObject.CreateInstance<AIProfileTable>();
// ajouter profile à table._elements (éditeur) -> table.RebuildFastLookup()
```

## 8. Reproduire un deck IA

```csharp
var deck = new AIDeck
{
    Type = AIDeck.DeckType.DeckPreset,
    // _deckPreset = new IntKey<AIDeckPreset>(id)
};
Deck resolved = deck.GetDeck();        // 0x1837B6BA0
```

## 9. Reproduire le runtime

```csharp
// 1. init
aiManager.Init(deps, menuDeps, clientGlobal, globalConfig, mapManager);
aiManager.InitForGame(playerSimulation, serverManager);

// 2. joueur
var proc = aiManager.AddLocalAI(handle, address, port, gameName,
    playerSimulation, deck, cosmetics, AIType.Dll, armyId);

// 3. règles
aiManager.UpdateAIRuleData(armyId, tuning);

// 4. boucle (gérée par AIManager.ProcessUpdate)
```

## 10. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _ai_types.txt   # 57, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py                                     # odd_fences 0
```

---

## 11. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)
- [`11_lien_natif.md`](11_lien_natif.md)