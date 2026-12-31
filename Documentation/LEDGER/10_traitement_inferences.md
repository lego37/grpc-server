# 10 — Traitement des mentions « inféré » résiduelles (audit `stack/05`)

**Rôle** : checklist persistante du lot de conversion « inféré → prouvé / mesuré /
limite ». Une ligne par `claim` du tracker [`../stack/05_audit_inference.md`](../stack/05_audit_inference.md).

**Règles** :
- **prouvé** = lu dans `GameAssembly.dll` (désassemblage Capstone/REA) ou dans un
  asset (GUID/offset) ; **mesuré** = journal/Frida ; **limite** = impossibilité
  externe (backend non livré) ou sémantique native sans symboles, avec preuve
  d'épuisement (`04_points_ouverts.md` §2, §3.12–13).
- On ne supprime jamais un fait : on le requalifie avec sa preuve.

Colonnes : `#` (ordre du tracker), `Fichier:Ligne`, `Disposition`, `Preuve`.

| # | Fichier:Ligne | Disposition | Preuve |
|---:|---|---|---|
| 1 | `README.md`:110 | limite (externe) | backend non livré ; `04` §2 |
| 2 | `HDRP/01_pile_et_boot.md`:181 | prouvé | chaîne `Context+0x18 → PlayerGameInstance+0x30 → Simulation+0x10 → IsCatchingUp+0x1B0` (`0x3DEE6B0`) |
| 3 | `HDRP/02_simulation_native.md`:100 | prouvé | table d'exports de `fuzzylogicai.dll` vs `aiprogram.dll` |
| 4 | `HDRP/02_simulation_native.md`:201 | prouvé | `Simulation.CreateGame` `0x3E67540` (SimInit/SimCreateWorld) |
| 5 | `HDRP/09_etat_et_limites.md`:148 | section retirée | items résolus |
| 6 | `rgame_generated/01_modele_des_echanges.md`:64 | limite (externe) | backend non livré |
| 7 | `rgame_generated/01_modele_des_echanges.md`:238 | limite (externe) | idem |
| 8 | `rgame_generated/04_common_et_config.md`:581 | limite (externe) | `ServiceDataConfig` jamais sur le fil |
| 9 | `rgame_generated/05_services_serveur_et_bi.md`:51 | limite (externe) | backend non livré |
| 10 | `rgame_generated/05_services_serveur_et_bi.md`:751 | limite (externe) | idem |
| 11 | `rgame_generated/05_services_serveur_et_bi.md`:756 | limite (externe) | `DispatchBase` sans référent |
| 12 | `rgame_generated/07_messages_sans_descripteur.md`:311 | limite (externe) | idem |
| 13 | `services/01_front_service.md`:444 | limite (externe) | backend non livré |
| 14 | `services/02_game_service.md`:367 | limite (externe) | idem |
| 15 | `services/03_account_service.md`:234 | limite (externe) | idem |
| 16 | `services/03_account_service.md`:380 | limite (externe) | idem |
| 17 | `services/04_data_service.md`:288 | limite (externe) | idem |
| 18 | `services/05_discovery_service.md`:178 | limite (externe) | idem |
| 19 | `services/06_external_service.md`:308 | limite (externe) | idem |
| 20 | `services/07_game_manager_service.md`:213 | limite (externe) | idem |
| 21 | `services/08_game_manager_internal_game_service.md`:220 | limite (externe) | idem |
| 22 | `services/09_matchmaking_service.md`:293 | limite (externe) | idem |
| 23 | `services/10_party_service.md`:345 | limite (externe) | idem |
| 24 | `services/11_reward_service.md`:827 | limite (externe) | idem |
| 25 | `services/README.md`:50 | méthode (définition) | explication de la convention |
| 26 | `RGame/03_services_et_composition.md`:158 | prouvé | ordre `ProcessUpdate` `0x3E38240`/`0x3E4E020` |
| 27 | `RGame/03_services_et_composition.md`:312 | prouvé | ordre `Inject → Create → Initialize` |
| 28 | `RGame/04_reseau_front_et_game.md`:332 | prouvé | `ProcessEndOfGameResponse` `0x3E51620` |
| 29 | `RGame/04_reseau_front_et_game.md`:428 | limite (native/externe) | politique de retry non câblée |
| 30 | `RGame/05_partie_simulation_et_gameplay.md`:91 | prouvé | `SimThread` `0x3E61A90` + `DefaultSimTickRate` |
| 31 | `RGame/05_partie_simulation_et_gameplay.md`:210 | limite (native) | filtres consommés par `Simulation.dll` |
| 32 | `RGame/05_partie_simulation_et_gameplay.md`:409 | prouvé | `systems/fonctions/01_initsystems.md` |
| 33 | `RGame/06_donnees_tables_et_progression.md`:241 | limite (méthode) | lecture champ par champ non tracée |
| 34 | `RGame/08_ui_et_viewmodels.md`:388 | prouvé | `UILifecycleOwner.Initialize` `0x3C8E8A0` |
| 35 | `RGame/10_plateforme_audio_et_telemetrie.md`:122 | mesuré | `ba_thread.js` tid 10116 |
| 36 | `RGame/README.md`:110 | prouvé | `--ReplayFiles` etc. (littéraux metadata) |
| 37 | `RGame/fonctions/09_plateforme.md`:167 | mesuré | `ba_thread.js` tid 10116 |
| 38 | `signals/07_pieges_et_limites.md`:64 | méthode (tableau de correction) | ligne déjà « prouvé » |
| 39 | `steam/06_craft_et_doublons.md`:136 | limite | LOT-26 (`steam_stack/services/11`) |
| 40 | `ui_menus/02_boot.md`:6 | prouvé | `UIMenuController.UpdateVisibility` `0x3D509C0` |
| 41 | `ui_menus/05_runtime.md`:83 | prouvé | `FeatureToggles.Is3dUIEnabled` (+0x30/+0x10) |
| 42 | `ui_menus/11_etat_et_verifications.md`:84 | limite (méthode) | bucket par appel inliné |
| 43 | `ui_menus/15_dialogues_secondaires.md`:800 | prouvé | script `Doozy.UIManager.UIContainer` |
| 44 | `ui_menus/services/03_addressables_et_memoire.md`:52 | limite (méthode) | bucket par appel inliné |
| 45 | `ui_menus/services/06_uipoolmanager_et_pools.md`:141 | prouvé | `UIPoolManager.Init` `0x3D5C410` (`PoolInfo.IsModal` +0x2C) |
| 46 | `ui_menus/services/08_uimenucontroller_et_navigation.md`:70 | prouvé | `FeatureToggles.Is3dUIEnabled` |
| 47 | `ui_menus/services/README.md`:122 | prouvé | idem 45/46 |
| 48 | `ui_menus/services/README.md`:124 | prouvé | idem 45 |

**Progression** : **48/48** (vague 1) + **32/32** (vague 2, voir ci-dessous) —
**0** `claim` au tracker `stack/05`.

## Vague 1 — 48 claims du tracker initial (terminée)

Les 48 lignes ci-dessus ont été converties : `prouvé` (désassemblage/offset/
asset), `mesuré` (Frida) ou `limite` (backend non livré / natif / méthode).
Aucune n'est restée « inférée ».

## Vague 2 — affirmations révélées par un classifieur honnête (terminée)

Le premier classifieur utilisait la ligne **précédente**, ce qui masquait des
affirmations réelles (ex. `ui_menus/services/04` :152). Le classifieur a été
réécrit (`_audit_inference_doc.py`) pour ne juger que la **ligne courante**,
puis les 30 affirmations révélées ont été traitées :

| Fichier | Traitement |
|---|---|
| `HDRP/10_replays.md`, `HDRP/09` §5, `RGame/12` titres, `RGame/README` §, `stack/00`, `systems/00`, `ui_menus/01`, `ui_menus/04`, `reseau_et_steam/10` | légende / titre / règle → `methode` |
| `deck_unite/13`, `RGame/06` §(correction), `RGame/12` §10 | correction d'une affirmation résolue |
| `reseau_et_steam/rgame_generated/04` §bits, `.../06` §checksums | `limite (méthode/native)` |
| `RGame/02` (état legacy), `RGame/10` (`GetDisplayConfiguration`), `ui_menus` (boolean cockpit), `ui_menus/services/04` (localisation) | `prouvé` / `prouvé (négatif)` |
| `RGame/04` §checksums, `RGame/06` §conflit, `RGame/07` §lecteurs, `RGame/10` §télémétrie/crash, `RGame/11` §smoke | `limite` |

## Vague 3 — marqueurs secondaires (`probablement`, `hypothèse`, `à vérifier`)

- `probablement` : 22 → **0** ; `à vérifier` : 10 → **2** (faux positifs :
  description d'outil / « forcer le client à vérifier un certificat »).
- `hypothèse` (17) et `TODO` (10) restants = **faux positifs** documentés :
  « Ancienne hypothèse » (contradictions **résolues** de `reseau_et_steam/10`),
  hypothèses **mathématiques** (`IA/04` §formule), et la balise interne
  « limites de méthode, **pas des TODO** ».
- `partiel` (13) = sémantique de données (`GameData` partiel, `m_CommonParameters`
  partiel…), pas un statut de documentation.

> Mesure : `_audit_inferred.py` → `inferred 118` (tous en `methode`/`limite`),
> `probablement 0`, `a_verifier 2`, `hypothese 17`, `todo 10`, `partiel 13`,
> **0** `claim` au tracker.

## Vague 4 — re-audit 2026-11-19 (faux positifs lexicaux levés)

Re-exécution de `serveur/analysis/_audit_inference_doc.py` après correction de
la doc (tables, annexe unités) :

```text
claim=0  limite=0  methode=136
```

Les **3 anciennes `limite`** n'étaient pas des limites : le mot « inférence » y
désignait l'**inférence floue** (fuzzy sets), pas une affirmation non prouvée.
Elles sont dans :

| Fichier | Ligne | Sens réel |
|---|---:|---|
| `ai_managed/00_sources_et_preuves.md` | 55 | moteur flou **natif** (fuzzy sets) |
| `ai_managed/03_dependances.md` | 67 | idem (cellule de tableau) |
| `ai_managed/README.md` | 25 | « ce n'est **pas** le moteur flou natif » |

Le classificateur a donc été corrigé (exclusion `moteur flou` / `fuzzy` /
`inférence floue`) et le tracker régénéré. **Aucune limite de documentation
ne subsiste** au sens du tracker ; les vraies impossibilités externes restent
listées dans [`04_points_ouverts.md`](04_points_ouverts.md) §2 (backend non livré,
ordres d'appels serveur) et sont, elles, prouvées par épuisement (§3.12–13).

---

## Désassemblages de référence

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x183DEE6B0 0x183D5C410 0x183C8E8A0 0x183E38240 0x183E4E020
python disasm_range.py 0x183D50CB6 0x183D50D90
```
