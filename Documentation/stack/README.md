# Stack du jeu — documentation par service

**Rôle** : documenter **tout ce qui se charge et s'exécute** dans Battle Aces
(`37822`), **service par service**, de façon suffisamment précise pour **écrire
du code** (émulateur, patch, reconstruction) sans relire le binaire.

**Périmètre** : du démarrage Unity jusqu'aux services de jeu et de méta :
chargement, transport gRPC, services backend, données, simulation, présentation.

**Ce dossier ne remplace pas** les fiches de domaine (`systems/`, `ui_menus/`,
`steam/`, …) : il décrit le **câblage et l'ordre**, et renvoie aux fiches
vérifiées pour le détail d'un composant.

---

## Conventions

- `VA = 0x180000000 + RVA` (toujours 9 chiffres hex). Une VA tronquée échoue
  silencieusement.
- `+0xNN` = offset de champ IL2CPP, vérifié par `il2cpp_field_get_offset` ou par
  le getter (`mov eax,[rcx+0xNN]`).
- **prouvé** = lu dans le binaire/asset/dump ; **mesuré** = observé
  (journal/Frida) ; **reconstruction** = code que nous écrivons.
- Tout fait « inféré » doit être converti en **prouvé** ou en **mesure** avant
  d'être écrit ici (règle du projet).

## Inventaire des services

| # | Service | Dossier | Statut |
|---:|---|---|---|
| 00 | Chargement / bootstrap | [`services/00_loader.md`](services/00_loader.md) | **complet** |
| 01 | Front (session, profil, salon) | [`services/01_front.md`](services/01_front.md) | **complet** |
| 02 | Game (partie, commandes) | [`services/02_game.md`](services/02_game.md) | **complet** |
| 03 | Discovery (environnements) | [`services/03_discovery.md`](services/03_discovery.md) | **complet** |
| 04 | Account (identité, droits) | [`services/04_account.md`](services/04_account.md) | **complet** |
| 05 | Data (persistance, social) | [`services/05_data.md`](services/05_data.md) | **complet** |
| 06 | External (tiers) | [`services/06_external.md`](services/06_external.md) | **complet** |
| 07 | GameManager (allocation) | [`services/07_game_manager.md`](services/07_game_manager.md) | **complet** |
| 08 | Matchmaking | [`services/08_matchmaking.md`](services/08_matchmaking.md) | **complet** |
| 09 | Party (groupe) | [`services/09_party.md`](services/09_party.md) | **complet** |
| 10 | Reward (récompenses) | [`services/10_reward.md`](services/10_reward.md) | **complet** |
| 11 | BI / télémétrie | [`services/11_bi_telemetry.md`](services/11_bi_telemetry.md) | **complet** |
| 12 | Données statiques (tables/assets) | [`services/12_donnees_statiques.md`](services/12_donnees_statiques.md) | **complet** |
| 13 | Simulation (natif) | [`services/13_simulation.md`](services/13_simulation.md) | **complet** |
| 14 | Présentation (scènes, HDRP) | [`services/14_presentation.md`](services/14_presentation.md) | **complet** |
| 15 | Émulation backend (8 servicers) | [`services/15_backend_emulation.md`](services/15_backend_emulation.md) | **complet** |
| 16 | Validation multijoueur (2–4 clients) | [`services/16_multijoueur_validation.md`](services/16_multijoueur_validation.md) | **complet** |

> Le statut est mis à jour **dans le même commit** que la fiche. Un service
> « à faire » n'a pas de fiche : il ne doit pas être cité comme documenté.

## Transverses

| Fiche | Sujet | Statut |
|---|---|---|
| [`00_sources_et_preuves.md`](00_sources_et_preuves.md) | sources, build, outils | **complet** |
| [`01_boot_et_chargement.md`](01_boot_et_chargement.md) | ordre de démarrage, VAs | **complet** |
| [`02_transport_et_services.md`](02_transport_et_services.md) | gRPC, canaux, configs | **complet** |
| [`03_ce_qui_charge.md`](03_ce_qui_charge.md) | inventaire des DLL, scènes, tables, systèmes | **complet** |
| [`04_runtime_et_boucles.md`](04_runtime_et_boucles.md) | runtime Unity + boucles de partie (ordre, threads) | **complet** |
| [`05_audit_inference.md`](05_audit_inference.md) | audit des mentions « inféré » (tracker) | **vivant** |

## Reprise entre sessions

1. Lire **ce fichier** puis [`../LEDGER/07_plan_de_completion.md`](../LEDGER/07_plan_de_completion.md)
   (section « Stack du jeu »).
2. Prendre le premier service « à faire ».
3. Ne jamais réécrire un fait sans re-vérifier sa VA (les builds changent).
4. Mettre à jour le tableau + `LEDGER/01` dans le même commit.

## Démarrage rapide

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
powershell -File lancer_battle_aces.ps1 -Force
Get-Content "$env:LOCALAPPDATA\BattleAcesRelay\steam_api64_relay.log" -Tail 20
```