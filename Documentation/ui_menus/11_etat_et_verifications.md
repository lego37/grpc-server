# 11 — État, preuves et vérifications

Dernière mise à jour : 2026-11-01.

Statut : **vivant**. Cette fiche consigne ce qui est prouvé, comment le
revérifier, ce qui reste ouvert et l'état du dépôt. Elle ne remplace pas les
fiches thématiques : elle donne les points de contrôle.

## 1. Vue d'ensemble

| Question | Réponse | Fiche |
|---|---|---|
| Quel build est analysé ? | retail Unity `2022.3.40f1`, IL2CPP, build `37822` | [01_pile_retail.md](01_pile_retail.md) |
| Comment le menu apparaît-il ? | `RGameInit` → `PersistentManagersSO` → `RGameManagers` → `UIMenuController.Initialize` → `UpdateVisibility(true)` → `MainMenu` | [02_boot.md](02_boot.md) |
| Comment navigue-t-on ? | `GlobalMenuFlowGraph`, 31 nœuds, 35 arêtes, `ButtonId` | [03_flow_graph.md](03_flow_graph.md) |
| Où vont les écrans ? | canvas `Popup/Menu/Dialog/Notification/World*` ; cockpit absent, repli `UIMenuCanvas` | [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md) |
| Comment les écrans vivent-ils ? | `UIPoolManager`, `UIObjectPool`, `UILifecycleOwner`, `ShowUIObject.Show` | [05_runtime.md](05_runtime.md) |
| Comment les données arrivent-elles ? | ViewModels Bindy, `_bindings`, modèles injectés | [06_viewmodels_bindy.md](06_viewmodels_bindy.md) |
| Où sont les assets et les textes ? | Addressables, 133 bundles, 29 collections de localisation | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) |
| Comment recréer un écran ? | recette en 4 phases + checklist | [08_recette_menu.md](08_recette_menu.md) |
| Qu'est-ce qui a échoué ? | Frida UI, UnityPy massif, stubs 2022, SmartSteamEmu, clavier | [09_echecs_et_pieges.md](09_echecs_et_pieges.md) |
| Quels outils utiliser ? | `unity_rect_dump.py`, `unity_bindy_dump.py`, `_parse_flow_2026.py`, etc. | [10_outils.md](10_outils.md) |
| Comment le menu est-il dessiné ? | shaders UI, matériaux, composition HDRP, transitions Doozy | [shaders/README.md](shaders/README.md) |
| Comment refaire un service ? | bootstrap, tables, Addressables, localisation, pools, canvas, notifications | [services/README.md](services/README.md) |

## 2. Preuves des affirmations majeures

| Affirmation | Preuve | Où |
|---|---|---|
| `MainMenu` est l'écran principal réel | `UIPrefabTable` id `1`, prefab `MainMenu.prefab`, `UIMenuController._showMainMenu` id `1` | export 2026, `RGameManagers.unity` |
| le nœud `MainMenu` n'affiche rien | `Show UI Object_0.asset` : `ShowUIObject: []` | `_flow_2026.json` |
| le menu est affiché par le contrôleur | `UIMenuController.UpdateVisibility(true)` → `_showMainMenu.Show(_pool)` à `0x183D50D29` | désassemblage `_dis_menucontroller*.txt` |
| 31 nœuds, 35 arêtes | `_flow_2026.json` : `len(nodes)=31`, `len(edges)=35` | dump du 30/10 |
| 20 instructions d'affichage | 21 nœuds `Show UI Object`, dont `MainMenu` avec 0 entrée | `_flow_2026.json` |
| 131 entrées de prefabs | `_uiprefab_table.json` : `len=131` | dump |
| 18 295 paires GUID → adresse | `_catalog_guid_addr.tsv` : 18 295 lignes | dump |
| 133 bundles, 6 411,4 Mo | `Get-ChildItem` sur `StandaloneWindows64` | vérifié le 30/10 |
| 29 collections de localisation | `_dump_loc_folders.py` | dump |
| 1 506 lignes `m_Id`, 1 504 IDs uniques, 1 503 clés, 13 973 entrées | `_count_loc_exact.py`, `_loc_audit.py` | dumps |
| 16 locales, dont 7 partielles | `_dump_loc_locales.py`, `_dump_loc_partial.py` | dump |
| `UIMenuCanvas` est world-space | `Canvas.m_RenderMode: 2`, taille 2086,9565 × 1173,913 | `RGameManagers.unity` 2026 |
| cockpit absent | GUID `b0e7222a...` ni catalogue, ni export, ni container, ni aucun bundle (scan brut des deux builds) | `_catalog_guid_addr.tsv`, `CockpitScene.asset` |
| `PlayMainScreen` non utilisé | id `15` absent du flow graph, aucun autre prefab ne le référence | `_flow_2026.json`, grep des prefabs |
| bindings deck / boutique / battlepass | `_bind_editdeck_full.json`, `_bind_shop_full.json`, `_bind_battlepass_full.json` : 68/156/329, 17/35/36, 57/142/187 | [14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) |
| bindings des 22 dialogues secondaires | `_bind_dialogs_full.json` : 22/22 prefabs, 134 composants, 299 liaisons, 415 cibles | [15_dialogues_secondaires.md](15_dialogues_secondaires.md) |
| localisation auditée | `_loc_audit.json` : 29 tables, 1 504 IDs uniques, 1 503 clés, 13 973 entrées, 83 orphelines | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) |
| 5 collections exportées | `_loc_ui_menus.json` : `OptionsMenu`, `PlayMain`, `EditDeck`, `Shop`, `Battlepass`, 629 clés | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) |
| 29 collections exportées | `_loc_all.json` : 1 503 clés, 16 locales, 1 384 173 octets | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) § 5.5 |
| 83 orphelines classées | `_loc_orphans.json` : 80 obsolètes, 3 doublons, IDs non inversibles | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) § 5.6 |
| `-516581233` = `BattlepassFinalRewardVM` | composant `114500795986809160` : `_bindings` + `_battlepassVM` seuls, aucun champ de `ProgressionRewardItemVM` | `BattlepassMainScreen.prefab` |
| polices Tomorrow | assets `Tomorrow-*.asset` + GUID dans les prefabs | export 2026 |
| trois tables de popups résolues | `.meta` + `RGameManagers.unity` : `PopUpTitleTable`, `PurchaseErrorStringTable`, `ServerErrorStringTable` | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) § 5.3 |
| 12 + 37 + 1 tables | IL de `LoadAllPreMenuTable` (12), `LoadAll` (37), `LoadInBackground` (`LargeGroupAudioTable`) | [services/02_tables_de_donnees.md](services/02_tables_de_donnees.md) |
| 8 buckets mémoire | `RGameConsts.AssetMemoryBucket` : `Global=0` … `FTUE=7` | [services/03_addressables_et_memoire.md](services/03_addressables_et_memoire.md) |
| 10 canvas, 9 sorting layers | `RGameManagers.unity` + `TagManager.asset` : render mode, layer, ordre, plane, canaux `25` | [services/12_canvas_et_rendu.md](services/12_canvas_et_rendu.md) |
| localisation runtime | `LocalizeStringBindTMP`, `LocalizeStringArgumentBindReceiver`, `LocalizationUtilities` | [services/04_localisation_service.md](services/04_localisation_service.md) |
| 2 pools concrets | `UIObjectModalPool` et `UIObjectCollectionPool` (seules sous-classes de `UIObjectPool`) | [services/06_uipoolmanager_et_pools.md](services/06_uipoolmanager_et_pools.md) |
| cycle de vie UI | `UILifecycleOwner.TransitionIn` → `UIContainer.InstantHide(false)` + `Show()` ; `UpdateSerializableModel` → `ISerializableModelReceiver` | [services/07_uilifecycleowner_et_viewmodels.md](services/07_uilifecycleowner_et_viewmodels.md) |
| 131 entrées de catalogue : 82 modales, 49 non modales, 1 debug | `_uiprefab_table_retail_named.json` | [services/05_uiprefabtable_et_catalogue.md](services/05_uiprefabtable_et_catalogue.md) |
| RenderTextures de prévisualisation retrouvées | UnityPy : `CosmeticPreviewRenderTexture` 1440² (GUID `962a4f0a…`), `UnitPreviewRT` 1024² (GUID `39e9649b…`), `MinimapFogOfWar` 256² ×2 | [14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) § 5.6 |

Les dumps cités sont dans `serveur/analysis/`. Les désassemblages sont des
fichiers `_dis_*.txt`, produits par `il2cpp_disasm.py` sur les adresses du
dump IL2CPP.

## 3. Limites (registre : ../../LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../LEDGER/04_points_ouverts.md).



| Sujet | État | Pourquoi | Impact |
|---|---|---|---|
| `PlayMainScreen` | hérité (**limite**) | id `15`, aucun lien entrant | nul pour le menu actuel |
| contenu des 29 tables de localisation | exporté et audité | 1 503 clés, 16 locales, 83 orphelines classées | textes et libellés |
| sprites et matériaux non addressables | partiellement résolus | pas tous dans l'export | visuel |
| condition exacte de la UI 3D | **résolue** | `MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`) teste le handle de scène cockpit (`+0x40` → `[+0x10] != null`) ; le booléen `[+0x30][+0x10]` d'`UIMenuController` est ce handle | — |
| scène cockpit | absente | GUID absent du catalogue, de l'export et de **tous** les bundles (scan brut des deux builds) | nul, repli canvas |
| déclencheurs des dialogues secondaires | **prouvés** pour `33`, `35`, `37`, `41` (modèle/type unique, désassemblage) ; **absents** pour `38`, `43`, `44`, `45`, `75` | scan `_prefabKey` + `TypeInfo` IL2CPP + modèles uniques | comportement exact : les 5 restants ne s'ouvrent jamais dans ce build |
| usage de `89` par les popups d'achat et serveur | **prouvé** (01/11) | désassemblage : `GetTitle(PurchaseError)`/`GetTitle(ServerError)` puis `ShowSimpleDialog` → `_simpleDialog` id `89` | — |
| `ImageLocalization` | 0 clé | collection vide | aucun texte |
| mapping `CanvasType → racine` | **prouvé** (01/11) | `switch` natif de `RGameSingleton.GetCanvasRoot` : `Popup→[+0xE8]`, `Menu→[+0xC8]`, `Dialog→[+0xD0]`, `Notification→[+0xF0]`, `World*→IMenuSceneManager[+0xF8]`, `>6→NotImplementedException` | — |
| choix du type de pool | **prouvé** : `UIPrefabType.PoolInfo.IsModal` (offset `0x2C`) → `UIObjectModalPool`, sinon `UIObjectCollectionPool` (`UIPoolManager.Init` `0x183D5C410`) | `Init` construit `UIObjectCollectionPool` et `UIObjectModalPool` ; seules deux sous-classes | comportement modal/collection |
| affectation concrète des buckets | **limite de méthode** | l'enum `RGameConsts.AssetMemoryBucket` est prouvé ; la constante passée à `LoadAsset` est inlinée par appel (aucun symbole nominatif) | granularité de libération |

Ces points ne bloquent pas la reconstruction structurelle. Ils bloquent une
fidélité pixel ou un comportement exhaustif.

## 4. État du dépôt

Contrôle du 30/10/2026, après le commit `1512127` :

| Élément | Valeur |
|---|---|
| branche | `dev` |
| HEAD au contrôle | `1512127 docs ui: exporte les 29 collections et classe les orphelines` |
| commits effectués pendant la campagne | 3 de contenu (`a063032`, `511c791`, `1512127`), plus les mises à jour de cette fiche |
| fichiers encore indexés hors commit | 137 |
| répartition | 128 `serveur/frontemu_correction_test`, 5 `serveur/frontemu`, 3 `serveur/analysis`, 1 `prompt_en_cours.txt` |
| fichiers non suivis | 0 |

Le commit `a063032` contient `Documentation/ui_menus` (fiches 01 à 15 et
README) et les outils/artefacts de `serveur/analysis`, **sauf** les trois
scripts antérieurs `export_replay.py`, `export_all_replays.py` et
`loc_ui_map.py`, volontairement laissés hors commit.

Le commit `511c791` résout les trois tables de `UIPopupController`, met à jour
les fiches `05`, `07`, `11`, `12` et `OUTILS_FR.md`, et archive
`_dialog_script_map_hc.json` avec son manifeste. Les notes des outils externes
(`Other Tools/.../README_BATTLE_ACES_FR.md`) sont hors de ce dépôt Git.

Le commit `1512127` ajoute `_loc_orphans.py`, l'export complet
`_loc_all.json` et le rapport `_loc_orphans.json`, puis met à jour les fiches
`07`, `10`, `11` et `OUTILS_FR.md`. Un commit de mise à jour de cette fiche
suit ces trois commits de contenu.

Les 137 fichiers restants sont des travaux antérieurs ou hors campagne :
`frontemu_correction_test`, résultats de `frontemu`, `prompt_en_cours.txt`
(à ne pas modifier) et les trois scripts ci-dessus.

```powershell
cd 'E:\Battle Aces (Beta)\work'
git status --short
git log -1 --oneline
```

## 5. État des processus

Contrôle du 30/10/2026 :

| Processus | PID | État |
|---|---:|---|
| Steam | 24676 | lancé, laissé en place pour les tests |
| FrontEmu (`front_emu.py`) | 51028 | écoute `0.0.0.0:10148`, `--feature-flags 15` |
| `Battle Aces.exe` | — | **non lancé** |
| `python run_mock_keep.py` | 39104 | sans rapport (mock) |
| `python -m relay` | 30056 | sans rapport (relais mock) |

FrontEmu est l'original dans `serveur/frontemu/`, non modifié par cette
campagne. Le lancement retail validé utilise le vrai Steam, l'App ID `480`
forcé, le relais `steam_api64.dll` et `-frontoverride`.

```powershell
Get-NetTCPConnection -LocalPort 10148 -ErrorAction SilentlyContinue
Get-Process | Where-Object { $_.ProcessName -match 'Battle|steam' }
```

## 6. Ce qui n'a pas été modifié

| Élément | Vérification |
|---|---|
| builds du jeu | aucun fichier écrit dans `Battle Aces (Beta) - free` |
| `prompt_en_cours.txt` | modification antérieure, non touchée |
| `serveur/frontemu/` original | non modifié |
| exports Unity | lus seulement |
| bundles | lus seulement |
| dépôt Git | 2 commits sur `dev` (`a063032`, `511c791`), aucun push |

Les scripts de cette campagne écrivent uniquement dans
`serveur/analysis/` (dumps) et `work/Documentation/ui_menus/` (fiches). Les captures et
journaux de test vont dans `retail/preuves/` et `demarrage/preuves/`.

## 7. Commandes de revérification

### 7.1 Table des prefabs

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json; d=json.load(open('_uiprefab_table.json',encoding='utf-8')); print(len(d)); print(d['1'])"
```

Attendu : `131`, puis l'entrée `MainMenu` avec
`Uncapped.UI.PlayScreenVM` et l'adresse du prefab.

### 7.2 Flow graph

```powershell
python -u -c "import json; d=json.load(open('_flow_2026.json',encoding='utf-8')); print(len(d['nodes']), len(d['edges']))"
```

Attendu : `31 35`.

### 7.3 Catalogue

```powershell
python -u -c "rows=[l for l in open('_catalog_guid_addr.tsv',encoding='utf-8') if l.strip()]; print(len(rows))"
```

Attendu : `18295`.

### 7.4 Canvas

```powershell
python serveur\analysis\unity_rect_dump.py `
  'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity' `
  --path UIMenuCanvas --components
```

Attendu : `UIMenuCanvas` avec `Canvas`, `CanvasScaler`, `GraphicRaycaster` et
les dimensions 2086,9565 × 1173,913.

### 7.5 Liaisons

```powershell
python serveur\analysis\unity_bindy_dump.py `
  'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab' `
  --path PlayScreenVM
```

Attendu : les champs `_playButton`, `_1v1Button`, `_1vAIButton`, `_2v2Button`,
`_2vAIButton`, `_surveyPrompt`.

### 7.6 Liens de la documentation

```powershell
cd 'E:\Battle Aces (Beta)\work\Documentation\ui_menus'
Select-String -Path *.md -Pattern '\]\(([^)#]+\.md)' -AllMatches |
  ForEach-Object { $_.Matches } | ForEach-Object { $_.Groups[1].Value } |
  Sort-Object -Unique
```

Chaque cible doit exister dans `work/Documentation/ui_menus/`. Les liens vers
`../demarrage/` ou `../../retail/` doivent être vérifiés depuis le fichier
qui les porte.

### 7.7 Atlas et sprites

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _extract_spriteatlas.py --list
python -u -c "import json; d=json.load(open('_spriteatlas_menu.json',encoding='utf-8')); print(d['sprite_count'])"
```

Attendu : 5 atlas (44, 135, 7, 399 et 228 sprites), puis `228`. Pour le
détail de la découpe et de `settingsRaw`, voir
[13_atlas_et_sprites.md](13_atlas_et_sprites.md).

### 7.8 Bindings des écrans deck, boutique et battlepass

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json; [print(f, len(json.load(open(f,encoding='utf-8')))) for f in ['_bind_editdeck_full.json','_bind_shop_full.json','_bind_battlepass_full.json']]"
```

Attendu : `68`, `17`, `57`. Les comptages de liaisons et de cibles sont
détaillés dans
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md).

### 7.9 Audit et export de localisation

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _loc_audit.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
python -u -c "import json; d=json.load(open('_loc_ui_menus.json',encoding='utf-8')); print(len(d['tables']), sum(len(t['keys']) for t in d['tables'].values()))"
python -u loc_export.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --out _loc_all.json
python -u _loc_orphans.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --out _loc_orphans.json
```

Attendu : `tables=29, ids=1504, raw_ids=1506, keys=1503,
locale_entries=13973, orphan_entries=83`, puis `5 629`, puis `tables=29,
clés=1503`, puis `orphelines=83 doublons=3 obsoletes=80`. Les détails sont
dans [07_donnees_et_localisation.md](07_donnees_et_localisation.md) § 5.5
et § 5.6.

### 7.10 Bindings des dialogues secondaires

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json; d=json.load(open('_bind_dialogs_full.json',encoding='utf-8')); print(d['totals'])"
python -u -c "import json; d=json.load(open('_bind_dialogs_full.json',encoding='utf-8')); [print(p['id'], p['components'], p['bindings'], p['targets']) for p in d['prefabs']]"
```

Attendu : `{'prefabs': 22, 'found': 22, 'components': 134, 'bindings': 299,
'targets': 415}`, puis les 22 lignes du tableau de
[15_dialogues_secondaires.md](15_dialogues_secondaires.md) § 1.

### 7.11 Tables de popups de `UIPopupController`

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Select-String -Path 'PopUpTitleTable.asset.meta','PurchaseErrorStringTable.asset.meta','ServerErrorStringTable.asset.meta' -Pattern '^guid:'
Select-String -Path 'RGameManagers.unity' -Pattern '22c2367473bfa8f4d9cfeacc02d2740d|88440368dd87c284f914fe6b20237367|aea32c21a87e7394eba5e443537e0f72'
```

Attendu : trois GUID, puis les champs `_popupTypeToTilteTable`,
`_purchaseErrorStringTable`, `_serverErrorStringTable`. Les clés résolues sont
dans [07_donnees_et_localisation.md](07_donnees_et_localisation.md) § 5.3.

## 8. Journal des vérifications

| Date | Vérification | Résultat |
|---|---|---|
| 30/10/2026 | `UIPrefabTable` | 131 entrées |
| 30/10/2026 | flow graph 2026 | 31 nœuds, 35 arêtes, 20 `ShowUIObject` |
| 30/10/2026 | catalogue | 18 295 paires |
| 30/10/2026 | bundles | 133, 6 411,4 Mo |
| 30/10/2026 | localisation | 29 collections, 16 locales |
| 30/10/2026 | atlas | 5 atlas, 18 pages, 813 sprites |
| 30/10/2026 | bindings deck / boutique / battlepass | 68/156/329, 17/35/36, 57/142/187 |
| 30/10/2026 | dialogues secondaires | 22 prefabs, 134 composants, 299 liaisons, 415 cibles |
| 30/10/2026 | liens d'ouverture des dialogues | 16 vers `31`, 5 vers `39`, 2 vers `71` (dont 1 auto-référence), 1 vers `88` |
| 30/10/2026 | `MenuSpriteAtlas` | 228 sprites, 13 pages |
| 30/10/2026 | `settingsRaw` Menu | 67 pour les 228 sprites, aucune rotation |
| 30/10/2026 | découpe atlas | `m_Rect` = `textureRect` sur 228/228 |
| 30/10/2026 | exports et atlas | 0 `.spriteatlas` dans les 3 exports ; page 12 identique |
| 30/10/2026 | canvas | `UIMenuCanvas` world-space confirmé |
| 30/10/2026 | processus | Steam + FrontEmu, pas de client |
| 30/10/2026 | liens de la documentation | 0 lien cassé (`_check_ui_links.py`) |
| 30/10/2026 | syntaxe des outils UI | `py_compile` OK |
| 30/10/2026 | localisation auditée | 29 tables, 1 504 IDs, 1 503 clés, 13 973 entrées, 83 orphelines |
| 30/10/2026 | export localisation | 5 tables, 629 clés, `_loc_ui_menus.json` |
| 30/10/2026 | export localisation complet | 29 tables, 1 503 clés, 16 locales, `_loc_all.json` |
| 30/10/2026 | orphelines de localisation | 83 : 80 obsolètes, 3 doublons, `_loc_orphans.json` |
| 30/10/2026 | tables de popups | 3 GUID résolus : `PopUpTitleTable`, `PurchaseErrorStringTable`, `ServerErrorStringTable` |
| 30/10/2026 | Git | 2 commits (`a063032`, `511c791`), 137 fichiers encore indexés, 0 non suivi |

## 9. Limites (registre : ../../LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../LEDGER/04_points_ouverts.md).



1. ~~Prouver les déclencheurs de `33`, `35`, `37`, `38`, `41`, `43`, `44`,
   `45` et `75`~~ — fait le 01/11 : `33`/`35`/`37`/`41` prouvés par modèle
   unique et désassemblage ; `38`/`43`/`44`/`45`/`75` n'ont aucun déclencheur
   (assets de catalogue non ouverts). Voir
   [15_dialogues_secondaires.md](15_dialogues_secondaires.md) § 8.
2. ~~Désassembler `HandleShowPurchaseErrorDialog` et
   `HandleShowServerErrorDialog`~~ — fait le 01/11 : les deux appellent
   `ShowSimpleDialog` (`_simpleDialog` id `89`) avec
   `PopupType.PurchaseError (0)` / `PopupType.ServerError (1)`.
3. Documenter la condition exacte de la UI 3D si un test retail permet de la
   lever.
4. Documenter les sprites hors atlas (icônes de données, portraits) et les
   matériaux non addressables.
5. Archiver les sondes `_peek_*` devenues inutiles, avec manifeste.
6. Rejouer les 5 dialogues « catalogueés mais non ouverts » (`38`, `43`, `44`,
   `45`, `75`) sur un build plus récent : soit ils ont été câblés depuis, soit
   ils restent des assets hérités.

Ne pas reprendre les sondes Frida d'UI ni la lecture intégrale de `2fa2…`.

Voir [12_glossaire.md](12_glossaire.md) pour les termes et
[10_outils.md](10_outils.md) pour les commandes.
