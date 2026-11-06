# 10 — Pièges et limites

**Rôle** : regrouper les erreurs qui font perdre du temps, et les limites
réelles de ce qui est prouvé.

---

## 1. Erreurs de vocabulaire

| Erreur | Réalité |
|---|---|
| chercher un système « warpath » distinct | c'est le **battle pass** |
| chercher `WarpathRuntime` | la classe est `BattlePassRuntime` |
| chercher `SeasonPass` | c'est `BattlePassDefinition`/`ProgressionRuntime` |
| croire que « premium » est un produit séparé | c'est un `Entitlement` |

Preuve : localisations `Battlepass`, `BattlepassFeature` (`serveur/analysis/_loc_all.json`).

---

## 2. Erreurs de modèle

| Erreur | Réalité |
|---|---|
| `BattlePassRuntime` autonome | il hérite de `ProgressionRuntime` |
| `RequiresSubscription` lu du proto | il vaut `!isFree` |
| `RequiredLevel` lu du proto | il est recalculé (`index + 1`) |
| plusieurs récompenses = plusieurs paliers | `MergeRewardsByRequiredProgress` les fusionne |
| l'ordre du proto fixe les niveaux | c'est l'ordre du tableau `_items` |
| `Reward` = un seul entitlement | il en contient un tableau |

---

## 3. Erreurs de progression

| Erreur | Réalité |
|---|---|
| `CurrentLevel` 1-based | il est 0-based |
| `GetRewardItemForLevel(CurrentLevel)` = palier courant | c'est le **suivant** |
| seuils égaux acceptés | `AssignProgressionRequiredLevel` log une erreur |
| `TotalProgressToNextLevel` toujours > 0 | il vaut 0 au dernier palier |
| recalculer l'XP côté client | le serveur envoie l'état |

---

## 4. Erreurs de récompense

| Erreur | Réalité |
|---|---|
| « claim » = requête client | le serveur accorde, le client anime |
| `JustAcquired` persiste | vrai uniquement à la transition |
| appariement par position | appariement par `id` |
| `grantedReward` ignoré | il prime sur la récompense de config |
| `HasClaimedAllRewards` = au moins un | exige **tous** `Granted` |
| `Pending` = bug | état normal |

---

## 5. Erreurs de premium/achat

| Erreur | Réalité |
|---|---|
| premium = booléen de profil | entitlement Steam |
| `SubscriptionPrice` = prix en euros | `CostAmount` en monnaie du jeu |
| pass acheté via `StartPurchase` | via `CraftItems` |
| `IsSubscribed` vrai avant l'inventaire | faux tant que Steam n'a pas répondu |
| prix par niveau en euros | quantité de monnaie numérique |

---

## 6. Erreurs d'UI

| Erreur | Réalité |
|---|---|
| chercher une scène battle pass | c'est la scène de menu |
| charger `40` au boot | instancié à la demande |
| `41` = pass complet | `41` = niveaux, `70` = pass |
| `71` = achat | confirmation |
| oublier `SeasonProgressVM` | date de fin manquante |

---

## 7. Erreurs d'acquisition de cosmétiques

| Erreur | Réalité |
|---|---|
| entitlement = cosmétique | lien via `CosmeticDefinition.EntitlementKey` |
| coffre = cosmétique direct | peut rendre un autre coffre |
| doublons perdus | convertis en monnaie de rareté |
| loadout local | profil serveur (12 slots) |
| premium accordé localement | `IsSubscribed()` requis |

---

## 8. Limites de preuve

| Sujet | Limite | Contournement |
|---|---|---|
| `BattlePassRuntime.Init` | RVA aliasé (`845f80` = `DecalSystem.set_Handle`) | la vraie init est inlinée dans `SeasonRuntime.Init` `0x183E26BE0` |
| `UpgradeBattlePassLevel` | corps non récupérable de façon fiable (alias/inlining) | prix, solde et primitive `CraftItems` prouvés ; recette §4 de [06](06_premium_et_achat_de_niveaux.md) |
| valeurs numériques (seuils, ids) | dépendent des assets de la saison | lire `ProgressionDefinition._items` |
| `MockSeasonChestData` | données de test | ne pas confondre avec le serveur |
| noms de localisation | dépendent de la locale | utiliser `_loc_all.json` |

Ces limites sont **explicites** : elles n'empêchent pas la reproduction, mais
imposent de lire les assets pour les valeurs.

---

## 9. Erreurs d'outillage

| Erreur | Réalité |
|---|---|
| faire confiance à `names_index.tsv` | RVAs parfois faux |
| citer une VA sans vérifier | `il2cpp_disasm.py <VA>` doit afficher le bon nom |
| confondre export AssetRipper et catalogue Addressables | deux sources de GUID |
| oublier `0x180000000` | VA = base + RVA |

---

## 10. Voir aussi

- [04_progression_et_niveaux.md](04_progression_et_niveaux.md)
- [05_recompenses_et_claim.md](05_recompenses_et_claim.md)
- [06_premium_et_achat_de_niveaux.md](06_premium_et_achat_de_niveaux.md)
- [11_verifications.md](11_verifications.md)