# 06 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges quêtes

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `QuestUtil.GetResultCount` renvoie tout | il **filtre** via `IQuestFilter` | passer le bon filtre |
| `QuestItem` est une quête runtime | c'est un **asset** (`QuestDefinition`) | `ToProto()` pour l'envoi |
| `QuestProgressModel` est dans `Uncapped` | c'est un type `Uncapped.UI` | voir `ui_vm/` |

## 2. Pièges alertes

| Piège | Détail |
|---|---|
| `AlertContext.Create` alloue | il **pool** (`GenericPool<AlertContext>`) ; ne pas `new` |
| `AlertEventCreator` s'abonne une fois | `Initialize` abonne, `Release` désabonne |
| `AlertEventCreator` a ~24 requirements | ce sont des `IntKey<AlertEventRequirementElement>` (tables LOT-11) |
| `AlertManagerEventConfig.HasProperty` | dépend des `IAudioProperty` fournies |
| `AlertPrefabsConfig.OnValidate` | valide en éditeur, pas au runtime |
| `AlertType` couvre tech et ping | `Tech*` (9–16) et `Ping*` (17–23) |

## 3. Pièges pings

| Piège | Détail |
|---|---|
| `PingType.CadenceType` = flags | `None=0`, `Global=2`, `Additional=4` (pas 1 !) |
| `PingType.DetermineCastPosition` | renvoie `Vector3?` (nullable) |
| `PingType` a une `CastableCondition` | `ICastableCondition` (LOT-11) |
| `PlayerPingSignal` vs `AlertPingSignal` | l'un porte le joueur, l'autre non |

## 4. Pièges joueur/social

| Piège | Détail |
|---|---|
| oublier `Reset()` | `LocalPlayerInfoCache`/`PlayerMatchEntry` gardent l'état de la partie précédente |
| `PartyInvite` compare par valeur | `Equals`/`GetHashCode` surchargés |
| `FTUEArmyToProto.Inject` | requis avant `UpdateDynamicConfig` |
| `TailoredUXResponseHandler` | s'abonner dans `Initialize`, désabonner dans `Release` |
| `UIPlayerFunds` | `_notEnoughSecdonaryFundTween` (faute présente dans le binaire) |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| manager/filtres de quête | LOT-11 | [`../conditions/`](../conditions/README.md) |
| protos `*Pb` | LOT-15 | roadmap |
| récompenses d'UI | LOT-12 | [`../ui_vm/`](../ui_vm/README.md) |
| audio annonceur | LOT-07 | [`../audio/`](../audio/README.md) |
| corps `RGame.dll` | stubs | désassembler |

## 6. Voir aussi

- [`02_alertes_et_pings.md`](02_alertes_et_pings.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)