# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes de l'IA managée.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_regles_et_getrules.md](01_regles_et_getrules.md) | assemblage des règles | `AIProfileOrganizer.GetRules` `0x183DA65E0`, `HQRule.get_Rules` `0x183DA6D00`, `GetAllRules` `0x1837B7340` | **complet** |
| [02_updateairuledata.md](02_updateairuledata.md) | lien natif | `UpdateToDll` `0x183B6FC0`, `UpdateAIRuleData` `0x183B96720`, `BuildFlatBuffer` `0x183B94650` | **complet** |
| [03_profils_to_proto.md](03_profils_to_proto.md) | conversions | `AIProfile.ToProto` `0x183E1C5B0`, `AIConfigDefinition.ToProto` `0x183DFFB30`, `AIManagementConfigDefinition.ToProto` `0x183E0C640` | **complet** |
| [04_aiplayer_process.md](04_aiplayer_process.md) | joueur IA | `AIPlayerProcess.Init` `0x183B7A0D0`, `UpdateAI` `0x183B7B3A0` | **complet** |
| [05_ai_program.md](05_ai_program.md) | pont P/Invoke | `AIProgram` (15 delegates), `SetFuzzyLogicDll` `0x183DAEC90` | **complet** |

---

## Ordre de lecture

1. `01` (règles) ; 2. `02` (lien natif) ; 3. `03` (conversions) ;
4. `04` (joueur IA) ; 5. `05` (pont natif).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)