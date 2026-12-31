# Stack Steam native — documentation complète

**Rôle** : documenter **de bout en bout** la pile Steam du client retail
(`37822`) : du `steam_api64.dll` jusqu'aux `EntitlementConfig` de la boutique et
de la collection, en passant par le proxy maison, Facepunch.Steamworks et
`Uncapped.SteamInventory`. Objectif : **pouvoir écrire du code** (ajouter un
itemdef, un bundle, un générateur, une monnaie, un service) sans relire le
binaire.

**Périmètre** : `steam_api64.dll` (Valve), proxy `relay/shim`, Facepunch
(`Steamworks.*`), `Uncapped.SteamInventory`, `EntitlementConfig`,
`RuntimeBundle`, `RuntimeGeneratorStats`, `SteamDigitalCurrencyTypeExtensions`,
et les écrans qui les consomment (boutique, collection, craft, battlepass).

**Hors périmètre** : le backend retail (non livré), les protocoles gRPC
(`reseau_et_steam/`), les systèmes de gameplay (`systems/`).

---

## Avancement

| Fiche | Sujet | Statut |
|---|---|---|
| [`00_sources_et_preuves.md`](00_sources_et_preuves.md) | sources, build, méthode | **complet** |
| [`01_cartographie_stack.md`](01_cartographie_stack.md) | couches, types, offsets, VAs | **complet** |
| [`02_flux_execution.md`](02_flux_execution.md) | boot → login → inventaire → définitions → UI | **complet** |
| [`03_dependances.md`](03_dependances.md) | qui appelle quoi, ordre, threads | **complet** |
| [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md) | où intervenir, comment étendre | **complet** |
| [`05_contraintes.md`](05_contraintes.md) | ABI, IL2CPP, encodages, Unity | **complet** |
| [`06_recettes.md`](06_recettes.md) | build, install, génération, ajout d'items | **complet** |
| [`07_pieges_et_limites.md`](07_pieges_et_limites.md) | erreurs à ne pas refaire | **complet** |
| [`08_verifications.md`](08_verifications.md) | commandes et sorties attendues | **complet** |
| [`services/`](services/README.md) | 13 fiches de service | **complet** |
| [`fonctions/`](fonctions/README.md) | 4 fiches de fonction | **complet** |

## Conventions

- `VA = 0x180000000 + RVA` (toujours 9 chiffres hex : `0x183E812B0`).
  Une VA tronquée échoue silencieusement.
- `+0xNN` = offset de champ IL2CPP, vérifié par `il2cpp_field_get_offset` ou
  par le getter (`mov eax,[rcx+0x38]`).
- **prouvé** = lu dans le binaire/asset/dump ; **mesuré** = observé en
  exécution (journal/Frida) ; **reconstruction** = code que nous écrivons.
- Les sources de vérité sont listées dans
  [`00_sources_et_preuves.md`](00_sources_et_preuves.md).

## Démarrage rapide

```powershell
# lancer le jeu avec le pont
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
powershell -File lancer_battle_aces.ps1 -Force

# verifier le pont
Get-Content "$env:LOCALAPPDATA\BattleAcesRelay\steam_api64_relay.log" -Tail 20
```

Voir [`06_recettes.md`](06_recettes.md) pour build/installation et
[`08_verifications.md`](08_verifications.md) pour les attendus.