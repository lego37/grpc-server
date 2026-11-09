# 03 — Dépendances

**Rôle** : montrer **qui dépend de quoi**, dans quel ordre cela doit être
initialisé, et ce qui casse si un maillon manque.

## 1. Graphe d'appels (sens « appelant → appelé »)

```text
Unity boot
  └─ SteamAPI_Init (proxy)
       └─ SteamAPI_ManualDispatch_GetNextCallback (proxy, boucle client)
            ├─ 4701 ─> Facepunch InventoryUpdated 0x180A5CD20
            │            └─ GetItems 0x180A98780
            │                 └─ SteamAPI_ISteamInventory_GetResultItems (proxy)
            │            └─ Uncapped.OnSteamInventoryUpdated 0x183E80F10
            │                 ├─ ValidateInventoryChanged 0x183E80B20
            │                 ├─ UpdateInventoryCache 0x183E7FFD0
            │                 │    └─ GetAllSteamworksInventoryItems 0x183E7???
            │                 ├─ SplitStacksIfNecessary 0x183E89D30
            │                 └─ publish SteamInventoryUpdatedSignal
            └─ 4702 ─> Facepunch b__3_1 0x180A5EFE0
                         └─ LoadDefinitions 0x180A5D370
                              ├─ GetDefinitions 0x180A5DC90
                              │    ├─ SteamAPI_ISteamInventory_GetItemDefinitionIDs (proxy)
                              │    └─ SteamAPI_ISteamInventory_GetItemDefinitionProperty (proxy)
                              └─ OnDefinitionsUpdated
                                   └─ Uncapped.OnSteamDefinitionsUpdated 0x183E812B0
                                        ├─ new EntitlementConfig(def) 0x183E74AF0
                                        │    ├─ GetProperty("tags"/"type"/"price_category")
                                        │    ├─ new RuntimeBundle(def) 0x183E78E40
                                        │    ├─ new RuntimeGeneratorStats(def) 0x183E79610
                                        │    └─ GetRecipes 0x180A94A70
                                        ├─ EntitlementCache.Add
                                        └─ publish SteamDefinitionsUpdatedSignal
```

## 2. Dépendances de données

| Donnée | Producteur | Consommateur | Si absent |
|---|---|---|---|
| items possédés (`GetResultItems`) | proxy | `InventoryCache` | `IsOwned` faux, login bloqué |
| liste des defs (`GetItemDefinitionIDs`) | proxy | `GetDefinitions` | `EntitlementCache` vide, boutique vide |
| propriétés (`GetItemDefinitionProperty`) | proxy | `RuntimeBundle`, `EntitlementConfig` | type/prix/contenu vides |
| callback 4701 | proxy | `OnSteamInventoryUpdated` | `HasReceivedFirstInventoryUpdate` jamais vrai |
| callback 4702 | proxy | `LoadDefinitions` | aucune `EntitlementConfig` |
| `EntitlementKey` (assets) | `CosmeticDefinition`/`UnitDefinition` | `PostLoadEntitlementAssignAs*` | entitlement non rattaché (`Other`) |

## 3. Ordre obligatoire

1. `SteamAPI_Init` doit renvoyer `true` **avant** tout appel d'inventaire.
2. `GetResultItems(NULL)` et `GetItemDefinitionIDs(NULL)` doivent renvoyer
   `true` (requêtes de taille) ; sinon Facepunch prend le chemin d'échec.
3. **4701 avant 4702** : l'inventaire doit être chargé avant les définitions
   (le client construit `EntitlementCache` à partir des defs, et l'UI lit les
   deux).
4. `EntitlementCache` doit être rempli **avant** l'ouverture de la boutique.

## 4. Dépendances statiques (ordre de classe)

- `SteamInventory` est `static` : son cctor initialise les dictionnaires ; lire
  `[klass+0xb8]+0x40` avant le cctor donne `null`.
- `StaticTables` contient les tables de jeu (`0x186B41368`) ; l'`EntitlementTable`
  **n'y est pas** (prouvé : 49 tables, aucune « Entitlement »). La rareté et les
  définitions d'entitlement ne viennent donc **pas** des assets locaux.

## 5. Dépendances externes

| Dépendance | Rôle | Panne |
|---|---|---|
| Steam client lancé | `SteamAPI_Init`, utilisateur actif | login impossible |
| `steam_api64_o.dll` (Valve) | relais des exports non surchargés | proxy inopérant |
| `steam_inventory.txt` | catalogue servi | 0 item / 0 def |
| FrontEmu | login, partie | pas de session |

## 6. Threads

- La pompe `ManualDispatch` tourne sur le **thread principal Unity**.
- `OnSteamInventoryUpdated`/`OnSteamDefinitionsUpdated` s'exécutent donc sur le
  thread principal : pas de verrou Unity à prendre côté jeu.
- Le proxy utilise `SRWLOCK` : `GetAllItems` prend le verrou exclusif, les
  lectures le partagé.
- Les agents Frida qui appellent des méthodes managées doivent être exécutés sur
  un thread attaché au GC IL2CPP (sinon crash) ; préférer lire les structures.

Voir [`05_contraintes.md`](05_contraintes.md) et
[`services/`](services/README.md).