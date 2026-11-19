# Preuves, versions et conventions

## 1. Build de référence

| Élément | Valeur | Source |
|---|---|---|
| Build | `37822` | build retail |
| Moteur | Unity `2022.3.40f1`, IL2CPP | `globalgamemanagers` / logs |
| Rendu | HDRP Medium, D3D11 | build retail |
| Projet de reconstruction | Unity `6000.6.7f1`, HDRP `17.6` | `unity/ripped_2026_2_0_0_level2_u6` |
| `RGame.dll` exporté | corps IL **stubs** | `serveur/analysis/uint32_test/RGame.dll` |

## 2. Hashes et tailles vérifiés (2026-11-05)

| Fichier | Taille (o) | SHA-256 |
|---|---:|---|
| `GameAssembly.dll` | 121 248 256 | `E59D08C01479B27404778048D7E13546DBF3771F6B3912744C7C2BDF80C4E758` |
| `Simulation.dll` | 4 751 872 | `107BB83DC416A16492277392C50104660E34C48911345AE2E0D5AFE3929A07FB` |
| `aiprogram.dll` | 3 616 256 | `14B504D4946FE60D0D62E1E8B8A641B4C1BBD07277D1BBCA09E0151512FF19CA` |
| `fuzzylogicai.dll` | 1 545 216 | `C02FB29F538F584AF841D8C1F4695DDC33B34D8E552555D908CFAC158DE2ECCA` |

> Toute adresse d'une fiche n'est valide que pour **ce** build. Vérifier le hash
> avant de réutiliser une VA.

**Build non modifié `E:\Battle Aces (Beta)\default`** (vérifié le 2026-11-05) :
`GameAssembly.dll` = `E59D08C0...4C7C2BDF80C4E758`, `Simulation.dll` =
`107BB83D...E3929A07FB`, `aiprogram.dll` = `14B504D4...1512FF19CA`. **Identiques**
au build de travail : toutes les adresses et fiches de ce dépôt s'appliquent aux
deux copies.

## 3. Conventions d'adresses

- `GameAssembly.dll`, `Simulation.dll`, `aiprogram.dll` sont chargés à
  `0x180000000`.
- Les fiches `HDRP` et `IA_Navigation_Collisions` utilisent des **VA absolues**
  (`0x18...`, `0x183...`).
- Les fiches `RGame` utilisent des **RVA** (`0x3...`) : absolu =
  `0x180000000 + RVA`.
- Les offsets `+0x...` sont des offsets de champ managé (dump `DiffableCs`).
- Ne jamais mélanger VA, RVA et offset de fichier.

## 4. Outils et emplacements

| Outil | Usage | Emplacement |
|---|---|---|
| REA (Ghidra MCP) | dossiers de fonctions, pseudocode, xrefs, RTTI | MCP `rea` / `rea-wsl` |
| `ba_rtti2.py` | vtables RTTI (COL / vtable) | `IA_Navigation_Collisions/outils/` |
| `ba_dis_range.py` | désassembler une plage | idem |
| `ba_hash_scan.py` | trouver les composants par hash EnTT | idem |
| `pdfunc.py` | bornes `.pdata` | idem |
| `vtdump.py` | lire une table de pointeurs | idem |
| pilotes Frida | dump runtime (graphe, composants, tick) | idem + `serveur/frontemu/ba_trace_asm.mjs` |
| FrontEmu | front gRPC de test | `serveur/frontemu/` |
| `il2cpp.json` | `addressMap` du code managé IL2CPP | `serveur/Il2CppInspector_output/` |
| `il2cpp_disasm.py` | désassemblage **managé annoté** (nom + signature de chaque `call`, chaînes) | `serveur/analysis/` |
| `names_index.tsv` | RVA + signature de **toutes** les méthodes managées | `serveur/analysis/` |
| `_catalog_guid_addr.tsv` / `_catalog_guid_path.tsv` | résolution GUID Addressables → adresse ou chemin | `serveur/analysis/` |
| `trace_dis.py` (temp) | extrait la trace compacte d'un dump `il2cpp_disasm` | `%TEMP%\opencode\` |
| `find_group.py` | adresses des méthodes (dont **génériques**) via `il2cpp.json` (`addressMap`) | `serveur/analysis/` |
| `_check_fences.py` | parité des fences Markdown de `Documentation/` (bloc de code non fermé) | `serveur/analysis/` |
| `_check_ui_links.py` | liens relatifs Markdown cassés d'un dossier de `Documentation/` | `serveur/analysis/` |
| `_check_doc_vas.py` | vérifie que chaque VA citée existe dans `names_index.tsv` (`--root`) | `serveur/analysis/` |
| `_audit_inferred.py` | recense les marqueurs d'inférence/travail non prouvé de `Documentation/` → `_audit_inferred.tsv` | `serveur/analysis/` |
| `_audit_inference_doc.py` | génère/classe le tracker `stack/05_audit_inference.md` (`claim`/`limite`/`methode`, jugement sur la **ligne courante**) | `serveur/analysis/` |
| `_claims_context.py` | affiche le contexte (±N lignes) de chaque `claim` du tracker | `serveur/analysis/` |
| `_audit_lot28.py` | matrice **domaine × thème du contrat** (LOT-28) → `_lot28_audit.tsv` | `serveur/analysis/` |
| `backend_services.py` | servicers gRPC des 8 services backend (LOT-24) + `BackendState` | `serveur/frontemu/` |
| `smoke_backend_services.py` | conformité des services backend (9/9) | `serveur/frontemu/` |
| `smoke_steam_inventory.py` | test ctypes du proxy : achat/consommation + `tags` (LOT-25/26) | `serveur/analysis/` |
| `_steam_itemdefs_from_cache.py` | extrait les **itemdefs réels** (raretés, prix, exchanges, bundles) du cache Steam (app 2820350) → `_steam_itemdefs_real.json` | `serveur/analysis/` |
| `_steam_itemdefs_real.json` | catalogue retail réel (168 itemdefs fusionnés C:/D:, 88 tags) | `serveur/analysis/` |
| `_battlepass_from_assets.py` | extrait les paliers réels du battle pass (`SeasonOneDefinition` + `CBT2*BattlePassDefinition`) → `_battlepass_real.json` | `serveur/analysis/` |
| `_provinggrounds_from_assets.py` | extrait la piste Proving Grounds réelle (`ProvingGroundsDefinition`, 6 paliers) → `_provinggrounds_real.json` | `serveur/analysis/` |
| `_dailylogin_from_assets.py` | extrait la piste Daily Login réelle (7 jours) → `_dailylogin_real.json` | `serveur/analysis/` |
| `smoke_proving_grounds.py` | piste PG 6 paliers (max 5), daily login track_id=1/7 jours, `end_of_game_response`, garde-fou `--pg-items 0` | `serveur/frontemu/` |
| `_quests_from_assets.py` | extrait les 65 quêtes réelles (`QuestTable` + `QuestDefinition`), le planning journalier (21) et hebdomadaire (3) → `_quests_real.json` + `_dailyquests_schedule.json` + `_weeklyquests_schedule.json` | `serveur/analysis/` |
| `reward_service.py` | RewardService monolithique (XP quêtes, notes Elo, login quotidien, idempotence, persistance `reward_state.json`) | `serveur/frontemu/` |
| `smoke_reward_service.py` | quêtes réelles, XP, `new_rewards`, idempotence, notes persistées, `process_game` (5/5) | `serveur/frontemu/` |
| `_battlepass_real.json` | 9 paliers gratuits + 11 payants (entitlements/seuils CBT2) | `serveur/analysis/` |
| `ba_purchase_test.js` | achat réel en jeu + lecture `InventoryCache` (LOT-25) | `serveur/analysis/` |
| `ba_exchange_test.js` | achat en monnaie du jeu (`ExchangeItems`) en jeu + `InventoryCache` ; `BA_TARGET`/`BA_CURRENCY`/`BA_DESTROY_QTY` (LOT-30/32) | `serveur/analysis/` |
| `inventory_probe.c` | test hors-ligne du proxy : `ExchangeItems` (destruction + grant + expansion de bundle) | `relay/shim/tests/` |
| `smoke_cosmetic_loadout.py` | persistance du loadout (in-process) : fusion / re-service / déséquipement (LOT-31) | `serveur/frontemu/` |
| `smoke_cosmetic_live.py` | persistance du loadout sur le serveur réel (gRPC `FrontConnection`) (LOT-31) | `serveur/frontemu/` |
| `_audit_roadmap_types.py` | couverture des types d'un lot (`TOTAL N types, 0 absents`) | `serveur/analysis/` |
| `_signals_map.py` | producteurs/abonnés d'un signal : scan des `MethodInfo*` de `PostSignal<S>` / `AddSignalReceiver<S>` / `RemoveSignalReceiver<S>` | `serveur/analysis/` (LOT-03) |
| `_signals_report.py` | synthèse par signal (champs + producteurs/abonnés) à partir de `_signals_map.tsv` | `serveur/analysis/` (LOT-03) |
| `_signals_table.py` | génère la table Markdown des 86 signaux | `serveur/analysis/` (LOT-03) |
| `_abilities_types.py` | fige la liste LOT-04 (118 types) | `serveur/analysis/` (LOT-04) |
| `_abilities_extract.py` | API (champs/offsets, méthodes) des types d'un lot | `serveur/analysis/` (LOT-04) |
| `_abilities_table.py` | table Markdown de la cartographie capacités | `serveur/analysis/` (LOT-04) |
| `_abilities_protos.py` | messages `GamePb` (champs + `FieldNumber`) | `serveur/analysis/` (LOT-04) |
| `_abilities_assets.py` / `_abilities_assets2.py` | inventaire des assets de capacités | `serveur/analysis/` (LOT-04) |
| `_objectives_types.py` | fige la liste LOT-05 (119 types) | `serveur/analysis/` (LOT-05) |
| `_objectives_extract.py` | API des types d'objectifs | `serveur/analysis/` (LOT-05) |
| `_objectives_table.py` / `_objectives_units.py` | tables Markdown (types, unités) | `serveur/analysis/` (LOT-05) |
| `_objectives_graph.py` | résumé des graphes Visual Scripting (états, transitions, unités) | `serveur/analysis/` (LOT-05) |
| `_objectives_assets.py` | inventaire des assets par **(fileID, GUID)** | `serveur/analysis/` (LOT-05) |
| `_anim_types.py` | fige la liste LOT-06 (51 types d'animation) | `serveur/analysis/` (LOT-06) |
| `_anim_extract.py` / `_anim_table.py` | API + table Markdown des types d'animation | `serveur/analysis/` (LOT-06) |
| `_audio_types.py` | fige la liste LOT-07 (79 types audio) | `serveur/analysis/` (LOT-07) |
| `_audio_extract.py` / `_audio_table.py` | API + table Markdown des types audio | `serveur/analysis/` (LOT-07) |
| `_audio_discover.py` | découverte initiale des types audio | `serveur/analysis/` (LOT-07) |
| `_audio_u8.py` | convertit les preuves audio UTF-16 en UTF-8 | `serveur/analysis/` (LOT-07) |
| `_entityconfig_types.py` | fige la liste LOT-08 (89 types) | `serveur/analysis/` (LOT-08) |
| `_entityconfig_extract.py` / `_entityconfig_table.py` | API + table Markdown | `serveur/analysis/` (LOT-08) |
| `_dis_fixed.py` | désassemblage à plage fixe (génériques) | `serveur/analysis/` (LOT-08) |
| `_entityconfig_u8.py` | conversions UTF-8 des preuves | `serveur/analysis/` (LOT-08) |
| `_fog_types.py` | fige la liste LOT-09 (33 types) | `serveur/analysis/` (LOT-09) |
| `_fog_extract.py` / `_fog_table.py` | API + table Markdown | `serveur/analysis/` (LOT-09) |
| `_fog_u8.py` | conversions UTF-8 des preuves | `serveur/analysis/` (LOT-09) |
| `_fog_shaders.py` | interface des compute shaders (bundles, `UnityPy`) | `serveur/analysis/` (LOT-09) |
| `_fog_shader_cbuffers.py` | constant buffers des compute shaders | `serveur/analysis/` (LOT-09) |
| `_ai_types.py` | fige la liste LOT-10 (57 types) | `serveur/analysis/` (LOT-10) |
| `_ai_extract.py` / `_ai_table.py` | API + table Markdown | `serveur/analysis/` (LOT-10) |
| `_ai_u8.py` | conversions UTF-8 des preuves | `serveur/analysis/` (LOT-10) |
| `_cond_types.py` | fige la liste LOT-11 (135 types) | `serveur/analysis/` (LOT-11) |
| `_cond_extract.py` / `_cond_table.py` | API + table Markdown | `serveur/analysis/` (LOT-11) |
| `_cond_u8.py` / `_cond_services_check.py` | conversions + couverture services | `serveur/analysis/` (LOT-11) |
| `_uivm_types.py` / `_uivm_common.py` | fige la liste LOT-12 (202 types) + decoupage par type | `serveur/analysis/` (LOT-12) |
| `_uivm_extract.py` / `_uivm_table.py` | API + table Markdown par type | `serveur/analysis/` (LOT-12) |
| `_uivm_u8.py` / `_uivm_services_check.py` | conversions + couverture services | `serveur/analysis/` (LOT-12) |
| `_world_types.py` | fige la liste LOT-13 (13 types) | `serveur/analysis/` (LOT-13) |
| `_world_services_check.py` | couverture services LOT-13 | `serveur/analysis/` (LOT-13) |
| `_quest_types.py` | fige la liste LOT-14 (20 types) | `serveur/analysis/` (LOT-14) |
| `_quest_extract.py` / `_quest_services_check.py` | API + couverture services | `serveur/analysis/` (LOT-14) |
| `rgame_generated_inventory.py` (étendu) | annexes protos : messages + oneofs + services + infra + usage client | `serveur/analysis/` (LOT-15) |
| `_replay_types.py` | fige la liste LOT-16 (3 types) | `serveur/analysis/` (LOT-16) |
| `_replay_services_check.py` | couverture services LOT-16 | `serveur/analysis/` (LOT-16) |
| `_asm_types.py` | fige la liste LOT-17 (13 types uniques) | `serveur/analysis/` (LOT-17) |
| `_asm_services_check.py` | couverture services LOT-17 | `serveur/analysis/` (LOT-17) |
| `_richfx_types.py` | fige la liste LOT-18 (60 types uniques) | `serveur/analysis/` (LOT-18) |
| `_richfx_extract.py` / `_richfx_table.py` | API (indentation) + table | `serveur/analysis/` (LOT-18) |
| `_richfx_services_check.py` | couverture services LOT-18 | `serveur/analysis/` (LOT-18) |
| `_fixed_types.py` | fige la liste LOT-19 (17 types) | `serveur/analysis/` (LOT-19) |
| `_fixed_extract.py` / `_fixed_services_check.py` | API + couverture services | `serveur/analysis/` (LOT-19) |
| `_utils_index.txt` | index des 334 méthodes LOT-20 (RVA, nom, signature) | `serveur/analysis/` (LOT-20) |
| `_utils_dis1…16.u8.txt` | désassemblages de preuve LOT-20 (annotés) | `serveur/analysis/` (LOT-20) |
| `_utils_summarize.py` | résumé compact (annotations + appels résolus + contrôle) d'un désassemblage | `serveur/analysis/` (LOT-20) |
| `_utils_callers.py` | appelants `E8` (RVA appelant → VA appelée → nom) | `serveur/analysis/` (LOT-20) |
| `_utils_dump_fuzzy.py` / `_utils_dump_fuzzy_raw.py` | dump typetree/attributs + brut hex des `ScriptableObject` fuzzy | `serveur/analysis/` (LOT-20) |
| `_utils_dump_fuzzy_refs.py` | résolution des `PPtr` d'un `AIArmyDebug` | `serveur/analysis/` (LOT-20) |
| `_utils_decode_fuzzy.py` | décodage binaire des listes sérialisées fuzzy | `serveur/analysis/` (LOT-20) |
| `_integ_inventory.py` | scan des usages tiers dans les assemblies de jeu | `serveur/analysis/` (LOT-21) |
| `_integ_methods.py` | index propre des méthodes par groupe exact | `serveur/analysis/` (LOT-21) |
| `_integ_vadump.py` | listes de VA par catégorie (tween/bindy/tf/misc/conv) | `serveur/analysis/` (LOT-21) |
| `_integ_dis_*.u8.txt` | désassemblages de preuve LOT-21 | `serveur/analysis/` (LOT-21) |
| `_integ_tf_sem.py` | rapport sémantique des transformeurs Bindy | `serveur/analysis/` (LOT-21) |
| `_integ_conv_report.py` | résumé `CanConvert`/`Convert` | `serveur/analysis/` (LOT-21) |
| `_integ_coverage_check.py` | couverture des 38 types hors namespaces auditables | `serveur/analysis/` (LOT-21) |
| `_audit_prefab_scripts.py` | scan des composants posés (data + 133 bundles) → `MonoScript` → classe/assembly | `serveur/analysis/` (LOT-22) |
| `_lot22_report.py` | agrégat classe → assembly | `serveur/analysis/` (LOT-22) |
| `_lot22_locations.py` | emplacements (bundle, GameObject) des packages surveillés | `serveur/analysis/` (LOT-22) |
| `_lot22_bundle_info.py` | contenu `AssetBundle.m_Container` des bundles concernés | `serveur/analysis/` (LOT-22) |
| `_lot22_asm_refs.py` | preuve code : types d'un assembly tiers cités par les sources de jeu | `serveur/analysis/` (LOT-22) |
| `_lot22_inventory.py` | inventaire final (version, #scripts, #classes posées, verdict) | `serveur/analysis/` (LOT-22) |
| `_lot22_whois_type.py` | homonymes : quels assemblies définissent un nom de type | `serveur/analysis/` (LOT-22) |
| `_lot22_magica_dump.py` | dump de la configuration sérialisée MagicaCloth2 | `serveur/analysis/` (LOT-22) |
| `_prefab_probe.py` | introspection d'un bundle (`BundleFile` / `SerializedFile`) | `serveur/analysis/` (LOT-22) |
| `_replay_cli_strings.py` | litt\u00e9raux CLI de `global-metadata.dat` (arguments `-replay*`) | `serveur/analysis/` (LOT-22) |
| `_lot23_inventory.py` | inventaire JSON des 276 types `Uncapped` restants | `serveur/analysis/` (LOT-23) |
| `_lot23_generate.py` | génère les 8 fiches de service `Uncapped` | `serveur/analysis/` (LOT-23) |
| `frontemu/tap.py` | interception JSONL + regles `drop`/`merge` des messages front/partie | `serveur/frontemu/` |
| `frontemu/tap_selftest.py` | test hors-ligne des regles du tap | `serveur/frontemu/` |
| `analysis/ba_asm_trace.js` | trace ASM (Stalker) d'une fonction + callees | `serveur/analysis/` |
| `analysis/_asm_summary.py` | cible ASM -> RVA -> nom (`names_index.tsv`) | `serveur/analysis/` |
| `_entitlements_cosmetics.py` | extrait `CosmeticDefinition.EntitlementKey` (export 2026) | `serveur/analysis/` (LOT-22/steam) |
| `_retail_cosmetic_ent.py` | revérifie une valeur dans les bundles retail | `serveur/analysis/` |
| `_il2cpp_keys.py` | schéma de clés d'`il2cpp.json` | `serveur/analysis/` (LOT-22) |
| `_entitlements_units.py` | extrait `UnitDefinition.EntitlementKey` (offset `0x140`, export 2026) | `serveur/analysis/` |
| `_steam_inventory_gen.py` | génère `steam_inventory.txt` (cosmétiques + unités + monnaie), `--out` UTF-8 | `serveur/analysis/` |
| `ba_unlock.js` | mesure Frida `GetUnitUnlockedFlags` + `SteamInventory.IsOwned` | `serveur/analysis/` |
| `ba_enttable.js` | dump de `StaticTables.Tables` et de l'`EntitlementTable` via l'API IL2CPP exportée | `serveur/analysis/` |
| `ba_entcache.js` | dump de `SteamInventory.EntitlementCache` (clés = itemdefs résolus) | `serveur/analysis/` |
| `ba_entcfg.js` | logge les `EntitlementConfig(InventoryDef)` construits | `serveur/analysis/` |
| `_shop_entitlements_check.py` | vérifie la couverture de `MockShopData.asset` par `steam_inventory.txt` (10/10 entrées résolvables) | `serveur/analysis/` |
| `_catalog_parse.py` | parse `catalog.json` (buckets + entrées) et résout une clé (adresse/GUID) → chemin | `serveur/analysis/` |
| `_catalog_dump.py` | régénère `_catalog_guid_path.tsv` (GUID → chemin) | `serveur/analysis/` |
| `_bundle_prefabs.py` | liste/inspecte les prefabs et matériaux d'un bundle (UnityPy) | `serveur/analysis/` |








| `Il2CppInspector.Redux.CLI.exe` | (re)produire `il2cpp.json`, dummy DLLs, stubs C#, scaffolding C++ | `serveur/Il2CppInspectorRedux.CLI-win-x64/` |
| UnityPy (`import UnityPy`) | lecture d'assets (bundles, `MonoBehaviour`, `m_Script`, GUID, `global-metadata.dat`) | Python installé (site-packages) |
| `DiffableCs/` (`//Field offset`) | nommer un offset de champ managé (ex. `EntityConfig+0x20` = `LeaderPriority`) | `work/DiffableCs/` |

### 4.1 Code managé générique (résolu)

`names_index.tsv` ne liste que les méthodes **non génériques**. Pour les
génériques (`RingBuffer<T>`, `Pool<T>`, `PriorityQueue<,>`, …) l'adresse du
corps est dans `il2cpp.json` → `addressMap.methodDefinitions` /
`constructedGenericMethods` :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u find_group.py "Collections/Pool"     # {VA, dotNetSignature, group}
python -u il2cpp_disasm.py 0x1822BB710         # désassembler le corps
```

Aucune limitation « non indexé » ne doit être écrite sans avoir tenté cette
voie (voir `AGENTS.md` §8).

## 5. Niveaux de preuve

| Niveau | Sens |
|---|---|
| **prouvé** | lu dans un binaire/asset/dump, ou observé en exécution |
| **observé** | journal, capture, test |
| **inféré** | déduction concordante, sans observation directe |
| **reconstruction** | code Unity 6 / FrontEmu, pas le retail |

## 6. Reproductibilité

Toute preuve doit citer :
1. le **fichier** (chemin exact) ;
2. la **commande** ou l'outil qui l'a produite ;
3. le **hash** du binaire si c'est du code natif.

Exemple :

```
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py \
  "…/Simulation.dll" 180175890 0x300
```

## 7. Artefacts absents (limites)

- Le **player retail complet** n'est pas dans le dépôt ; certaines preuves de
  chargement (ordre des DLL, `RGame.dll`) ne sont pas observables.
- Pas de **PDB** pour les DLL natives (noms issus de la RTTI/strings).
- Les **729/729 shaders** exportés sont des dumps (`//DummyShaderTextExporter`) ;
  le code réel est en DXBC dans les bundles.
- Certains **GUID Addressables** ne résolvent pas dans l'export.
