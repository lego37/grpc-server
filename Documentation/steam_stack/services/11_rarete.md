# 11 — Rareté des objets

## Rôle

Afficher la rareté (bordure/couleur) d'un cosmétique ou d'une unité.

## Cartographie

| Élément | Offset / VA |
|---|---|
| `EntitlementConfig._rarity` | `+0x38` |
| `EntitlementConfig.get_Rarity` | `0x18094B440` (`mov eax,[rcx+0x38]`) |
| `CosmeticDefinition.ExplicitRarity` | `+0x28` |
| `CosmeticDefinition.IsRarityInferredFromEntitlement` | `0x183E0EB50` |
| `CosmeticDefinition.EntitlementKey` | `+0x54` |
| `EntitlementVM.Rarity` | lit `EntitlementConfig.Rarity` |

## Flux attendu

```text
CosmeticDefinition.IsRarityInferredFromEntitlement == true (EntitlementKey valide)
   -> EntitlementVM.Rarity = EntitlementConfig.Rarity
sinon
   -> EntitlementVM.Rarity = CosmeticDefinition.ExplicitRarity
```

## Défaut mesuré (2026-11-09)

- `EntitlementConfig._rarity` vaut **0 (None)** pour les **126** configs,
  même avec `tags=Common` seul (`ba_entcfg_fields.js`).
- Le client **ne demande jamais** `rarity` (`ba_getprop.js`), et la recherche
  faite sur `tags` renvoie **toujours `-1`** (`ba_rarity.js`) : l'appel
  `IndexOfOrdinal` reçoit la chaîne `tags` entière comme **aiguille**, pas
  comme botte de foin.
- Les 74 cosmétiques à entitlement ont tous `ExplicitRarity = 1`, mais
  `IsRarityInferredFromEntitlement` vaut `EntitlementKey.IsValid()` = **true**,
  donc `ExplicitRarity` est **court-circuité**.

Conséquence : le build affiche `None` (pas de bordure) pour tout cosmétique
possédant un entitlement — donc pour tous ceux que le pont sert.

## Correctif (reconstruction explicite)

`serveur/analysis/ba_rarity_fix.js` :

1. lit `SteamInventory.EntitlementCache` (statique `+0x40`) ;
2. pour chaque config où `[_rarity] == 0`, écrit `RarityType` (table par defid,
   défaut `Common = 1`) ;
3. s'attache à `OnSteamDefinitionsUpdated` (`0x183E812B0`) pour **réappliquer**
   après chaque reconstruction (les configs sont recréées à chaque 4702,
   ~7,5 s).

Mesure : `FIX total=126 fixed=126 sample=[[47,1],[48,1],[50,1]]`, réappliqué
à chaque `OnSteamDefinitionsUpdated`.

## Contraintes

- Les configs sont **recréées** à chaque `OnSteamDefinitionsUpdated` : un
  correctif ponctuel est écrasé.
- `_rarity` est un `int32` simple : l'écriture est sûre (pas d'allocation).
- La table `RARITY` du script est la seule source de vérité ; les valeurs retail
  restent inconnues (itemdefs Valve non livrés).

## Exemples techniques

```js
const cfg = e.add(0x10).readPointer();
if (cfg.add(0x38).readS32() === 0)
    cfg.add(0x38).writeS32(RARITY[key] ?? 1);   // Common
```

## Recette

```powershell
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_rarity_fix.js `
     serveur\frontemu\frida_rarity_fix.log
```

Attendu : `FIX total=126 fixed=126 sample=[[47,1],[48,1],[50,1]]`.

## Limites

- Reconstruction : ce n'est **pas** le mécanisme retail (inconnu).
- Sans le script, la rareté reste `None`.
- Une correction définitive demanderait de fournir l'`EntitlementDefinition`
  retail (absent du build) ou de patcher `get_Rarity` dans le binaire.

Voir aussi [`../../steam/17_proprietes_itemdefs.md`](../../steam/17_proprietes_itemdefs.md) §3.