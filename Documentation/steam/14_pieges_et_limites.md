# 14 — Pièges et limites

**Rôle** : erreurs fréquentes sur la couche Steam, et limites de ce qui est
prouvé.

---

## 1. Initialisation

| Piège | Réalité |
|---|---|
| `SteamInventory.Init` avant `SteamClient.Init` | aucun callback |
| oublier `RunCallbacks` | aucun événement Steam |
| `RunCallbacks` hors main thread | crash/undefined |
| `SteamClient.IsValid` non vérifié | accès invalide |
| re-init sans `Reset` | caches/abonnements dupliqués |

---

## 2. Authentification

| Piège | Réalité |
|---|---|
| attendre `check_client_version` | le client ne l'envoie pas |
| ticket 0 octet = succès | c'est un échec |
| App ID `480` = jeu | c'est un forçage de test |
| valider le ticket à chaque message | lié à la session |
| `SteamClient.initialized` faux | login debug |

---

## 3. Inventaire

| Piège | Réalité |
|---|---|
| inventaire local | il vient de Steam |
| `IsOwned` = `InventoryCache` seul | `PendingInventoryCache` compte |
| update à chaque frame | throttle `7.5 s` |
| ignorer `IsConnected` | inventaire vide |
| `inventory identical` = bug | normal |
| `GetTotalItemCount` par item | sommer les quantités |

---

## 4. Générateurs

| Piège | Réalité |
|---|---|
| 10 000 items en un appel | découpage à 200 |
| tirage = cosmétique direct | peut rendre un autre coffre |
| `Results` = liste | `Dictionary<InventoryItem,int>` |
| oublier `ContinuationResults` | coffres imbriqués perdus |
| ignorer `Mutex` | courses |

---

## 5. Craft / doublons

| Piège | Réalité |
|---|---|
| crafter > 50 | refus |
| `instances == 0` | refus |
| convertir sans protéger | `non_duplicable` |
| convertir les piles telles quelles | `SplitStacksIfNecessary` |
| rareté = id d'item | `EntitlementConfig.Rarity` |

---

## 6. Achat

| Piège | Réalité |
|---|---|
| payer dans le client | overlay Steam |
| résultat immédiat | callback micro-txn + relecture |
| `amount == 0` | refus |
| confondre `PurchaseItemStatus` / `CraftItemStatus` | deux enums |
| ignorer `PENDING_INVENTORY_ACTION_EXISTS` | double achat |
| relire trop tôt | délai `5 s` |

---

## 7. Remote storage

| Piège | Réalité |
|---|---|
| quota illimité | 10 fichiers / 1 000 000 octets |
| `Write` sans `MarkAsChanged` | rien écrit |
| lire un fichier absent | `FileExists` |
| ignorer `LastEdit` | `Read(onlyAcceptIfNewer)` |
| Cloud désactivé | `EvaluateIsCloudEnabled` faux |

---

## 8. Amis / presence

| Piège | Réalité |
|---|---|
| rich presence = texte | clés structurées |
| oublier `OnSteamConnected` | état perdu |
| `AtMainMenu` = défaut | posé par `EnterMainMenu` |
| join = matchmaking | invitation rich presence |
| `friendadd` = ami | dialogue overlay |
| `aliased_*` toujours | seulement si `IsAliased` |

---

## 9. Locale / watermark

| Piège | Réalité |
|---|---|
| `SteamUtils.Language` | le jeu utilise `GameLanguage` |
| locale Steam = ISO | `TryGetLocaleForSteamLanguageCode` |
| watermark = texte | couleurs |
| SteamID 64 dans le watermark | 32 bits |
| palette arbitraire | `WatermarkColorTable` |

---

## 10. Limites de preuve

| Sujet | Limite |
|---|---|
| `SteamClient.Init` | natif/très tôt, pas dans le managé décompilé |
| `RunCallbacks` | appelé par du code natif |
| `BattlePassRuntime.Init` | RVA aliasé (voir Warpath) |
| `UpgradeBattlePassLevel` | corps non récupérable |
| valeurs numériques | dans les assets / Steam |
| shim / SmartSteamEmu | artefacts de test, pas retail |

---

## 11. Erreurs d'outillage

| Erreur | Réalité |
|---|---|
| faire confiance à `names_index.tsv` | RVAs parfois faux |
| citer une VA sans vérifier | `il2cpp_disasm.py` doit afficher le bon nom |
| confondre export et catalogue | deux sources de GUID |
| oublier `0x180000000` | VA = base + RVA |

---

## 12. Voir aussi

- [02_initialisation_et_callbacks.md](02_initialisation_et_callbacks.md)
- [13_recettes.md](13_recettes.md)
- [15_verifications.md](15_verifications.md)
- [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md)