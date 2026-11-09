# 07 — Pièges et limites

**Rôle** : chaque erreur déjà rencontrée, avec le symptôme exact et le correctif.
À lire **avant** de diagnostiquer.

## 1. Proxy et inventaire

| Piège | Symptôme | Correctif |
|---|---|---|
| fichier écrit par `>` PowerShell | `inventory loaded: 0 item(s), 0 itemdef(s)` | écrire en **UTF-8 sans BOM** (`--out`) |
| `GetResultItems(NULL)` renvoie `false` | `ItemCount = 0`, login bloqué | renvoyer `true` avec `*count = n` |
| `GetItemDefinitionIDs(NULL)` renvoie `false` | boutique/collection vides, `EntitlementCache` vide | renvoyer `true` avec `*count = n` |
| n'émettre que 4701 | unités débloquées mais aucune `EntitlementConfig` | émettre **4701 puis 4702** |
| croire que 4702 = FullUpdate | mauvais callback, login bloqué | 4701 = FullUpdate, 4702 = DefinitionUpdate |
| `type` absent | `Enum.Parse` lève | toujours `type=Item` (ou Bundle/Generator) |
| `rarity=…` | sans effet (propriété jamais demandée) | ne pas l'utiliser |
| `tags=Common` | `_rarity` reste **0** (mesure) | la rareté n'est pas pilotable par itemdef dans ce build |
| oublier de recopier `steam_inventory.txt` | l'ancien catalogue reste | copier après chaque `install.ps1` |
| `install.ps1` sans `inventory_file` | chemin par défaut `<dll dir>\steam_inventory.txt` | copier au bon endroit |

## 2. Callbacks et dispatch

| Piège | Symptôme | Correctif |
|---|---|---|
| croire que `SteamAPI_RunCallbacks` est utilisé | aucun callback n'arrive | le client utilise le **dispatch manuel** |
| ne pas armer `g_pending_full_update` | aucun callback émis | armer dans `GetAllItems` |
| `FreeLastCallback` mal apparié | fuite/erreur | notre callback doit être le dernier servi |
| écrire 8 octets pour 4701 | toléré mais faux | 4701 = 4 octets, 4702 = 0 octet |

## 3. Frida / IL2CPP

| Piège | Symptôme | Correctif |
|---|---|---|
| `args[1]` pour `IsOwned` (statique) | clé lue = 0 | `args[0]` (premier paramètre) |
| `readUtf8String` sur une `System.String` | 1 caractère | `add(0x14).readUtf16String()` |
| getter fusionné (`identical code folding`) | nom trompeur (`get_height`) | vérifier l'**offset** retourné |
| appeler une méthode managée hors thread GC | crash | lire les structures, ne pas invoquer |
| offset `Dictionary._entries` supposé | access violation | résoudre via `il2cpp_field_get_offset` |
| stride d'entrée supposé | clés fausses | `Dictionary<IntKey,int>` : `0x18` ; `Dictionary<Type,…>` : `0x18` |

## 4. Catalogue Addressables

| Piège | Symptôme | Correctif |
|---|---|---|
| utiliser `_catalog_guid_addr.tsv` | GUID ↔ adresse **décalés** (Hunter attribué à `a2ac7356` = HeavyHunter) | `_catalog_parse.py` / `_catalog_guid_path.tsv` |
| regex sur `m_KeyDataString` | paires fausses | parser buckets + `m_EntryDataString` |
| offsets de bucket | 0 clé trouvée | l'offset pointe le **byte de type** (`lenOffset - 1`) |
| taille d'entrée | `internalId = -1` | `m_EntryDataString` = **7 int32** par entrée |
| GUID absent du catalogue = asset absent | faux pour les assets non-addressables | vérifier `.meta` + bundle (UnityPy) |
| GUID export ≠ GUID catalogue | les `.meta` d'AssetRipper sont parfois régénérés | se fier au **catalogue** pour les addressables |

## 5. Assets et définitions

| Piège | Symptôme | Correctif |
|---|---|---|
| chercher l'`EntitlementTable` | introuvable | elle n'existe ni dans S2, ni S3, ni au runtime |
| chercher des bundles/générateurs retail | aucun | ce build n'en a pas (`steam/16` §8.7) |
| prendre `MockShopData` pour un catalogue réel | ids factices `12,13,14,25` | reconstruction marquée |
| croire que `ExplicitRarity` est utilisé | `_rarity = 0` | `IsRarityInferredFromEntitlement` vrai dès qu'un entitlement existe |

## 6. Limites assumées

- Valeurs `type`/`tags`/`price_category` **retail** inconnues (itemdefs Valve
  non livrés) ; on connaît les valeurs **acceptées** et les formats.
- L'inventaire du proxy est statique (pas d'achat réel).
- Le backend retail (ordre front→backend) n'est pas observable.
- `SerializeResult` non implémenté.

Voir [`08_verifications.md`](08_verifications.md) et
[`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md).