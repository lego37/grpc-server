# 05 — Contraintes

**Rôle** : les contraintes techniques qui décident de ce qui **peut** marcher.

## 1. ABI Steam

- `SteamItemDetails_t` = **16 octets** exactement (vérifié par
  `_Static_assert` dans `proxy.c`).
- `SteamCallbackMsg_t` = **24 octets** (`sizeof` côté SDK ; le proxy écrit
  24 octets).
- Les exports plats sont `__cdecl` (pas de décoration) ; le proxy renvoie un
  export identique à l'original (1 065 exports vérifiés par
  `verify_proxy.py`).
- `SteamInventoryResult_t` = `int32`.
- `InventoryDefId` = `int32`.

## 2. IL2CPP

- Objet : `[0x00] = Il2CppClass*`, `[0x08] = monitor`, champs à partir de `0x10`.
- `Il2CppClass` : `name` à `+0x10`, `namespaze` à `+0x18`, `static_fields` à
  `+0xb8`.
- `System.String` : longueur `int32` à `+0x10`, **caractères UTF-16** à `+0x14`.
- Tableau : `bounds` `+0x10`, `max_length` `+0x18`, données `+0x20`.
- Les champs d'un type générique instancié ont les mêmes offsets que la
  définition générique.
- Beaucoup de getters triviaux sont **fusionnés** par `identical code folding`
  (même VA pour plusieurs noms) : toujours vérifier l'offset retourné, pas le
  nom affiché.

## 3. Encodages

| Contexte | Encodage | Piège |
|---|---|---|
| chaînes lues par Frida | UTF-16 (`readUtf16String`) | `readUtf8String` s'arrête au 1er octet nul |
| `steam_inventory.txt` | **UTF-8 sans BOM** | une redirection PowerShell `>` écrit de l'UTF-16 → **0 item** |
| propriétés d'itemdef | ASCII/UTF-8 | valeurs tronquées à 192 o dans le proxy |
| noms de fichiers du proxy | UTF-16 (`wchar_t`) | chemins longs |

## 4. Threads et GC

- La pompe callbacks tourne sur le **thread principal** ; ne pas bloquer.
- Les agents Frida qui **appellent** une méthode managée doivent tourner sur un
  thread attaché au GC IL2CPP. Lire les structures est sans risque ; appeler
  `il2cpp_runtime_invoke` hors thread attaché peut planter.
- Le proxy prend `SRWLOCK` ; `GetAllItems` en exclusif (mutation possible),
  le reste en partagé.

## 5. Unity / moteur

- Le client est IL2CPP AOT : pas de `System.Reflection.Emit`, pas de patch de
  code managé à chaud sans Frida.
- Les `ScriptableObject` sont chargés par Addressables ; les assets absents de
  S2 sont dans S3 (bundles).
- `Time.deltaTime` et le throttling (`IntervalRequestTime = 7.5 s`) sont
  côté client : le proxy doit répondre à **chaque** appel sans attendre.

## 6. Environnement

| Contrainte | Effet |
|---|---|
| Steam doit être lancé (utilisateur actif) | sinon `SteamAPI_Init` échoue |
| `steam_api64_o.dll` signé Valve présent | sinon le proxy refuse de s'installer |
| jeu fermé pendant `install.ps1` | `-StopGame` obligatoire |
| fichier d'inventaire à côté de la DLL | sinon 0 item (chemin par défaut) |
| AppID forcé 480 | sinon Valve renvoie de vrais itemdefs (aucun) |

## 7. Limites du proxy

- L'inventaire est **statique** : aucune mutation (`StartPurchase` ne donne
  rien). Une mutation demande de modifier `g_inventory_items` + réarmer le
  callback.
- Les valeurs de propriétés sont limitées à **192 octets** (`inventory_prop_t`)
  et 12 propriétés par def (`INVENTORY_MAX_PROPS`).
- 1024 items / 1024 defs / 256 handles de résultat maximum.
- `SerializeResult` renvoie `false` (pas de sérialisation Steam).

## 8. Limites du build (prouvées)

- `EntitlementTable` **jamais chargée** (49 tables, aucune « Entitlement »).
- Aucun bundle/générateur retail dans les assets.
- `EntitlementConfig._rarity` reste 0 (mesure).
- Boutique = `MockShopData` (ids factices).

Voir [`07_pieges_et_limites.md`](07_pieges_et_limites.md).