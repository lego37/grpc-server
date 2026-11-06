# 10 — Outils d'analyse et de preuve

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour les outils utilisés dans cette campagne. Les sondes
ponctuelles sont documentées mais pas transformées en outils génériques.

Cette fiche dit **quel outil utiliser**, **comment l'appeler** et **ce qu'il
faut archiver**. Le mode d'emploi de référence du dépôt reste
`serveur/analysis/OUTILS_FR.md` ; il couvre aussi le réseau, Frida, les
replays et le protocole, qui ne sont pas repris ici.

## 1. Règles

1. **Ne rien supprimer.** Un outil qui ne sert plus va dans
   `serveur/analysis/_archive/AAAA-MM-JJ/`, sous son nom d'origine.
2. **Documenter avant d'archiver** : fichier, raison, date, condition de
   réutilisation. Voir `_archive/2026-10-28/README_FR.md`.
3. **Pas de chemin absolu vers le dépôt** dans les outils récents :
   `paths.py` (Python) et `frida_common.mjs` (Node) localisent le dépôt.
   Les chemins extérieurs restent surchargeables (`BA_GAME`,
   `BA_LOCALLOW`, `BA_FRIDA_HOME`).
4. **Ne pas modifier le build du jeu.** Les scripts lisent les bundles et les
   exports ; ils n'écrivent jamais dans `Battle Aces (Beta) - free`.
5. **Ne pas relancer les sondes Frida d'UI** : elles sont archivées et ont
   déjà fait crasher le client (voir [09_echecs_et_pieges.md](09_echecs_et_pieges.md)).
6. **Un outil = un usage.** Les scripts `_*` sont des sondes d'enquête : ils
   ont produit une preuve à un instant donné, pas des utilitaires à relancer
   à chaque test.

## 2. Où sont les outils

| Dossier | Contenu |
|---|---|
| `serveur/analysis/` | outils Python/Node, dumps, index IL2CPP |
| `serveur/analysis/_archive/` | outils et sondes retirés, avec manifeste |
| `serveur/frontemu/` | serveur, lanceur retail, tests de protocole |
| `demarrage/outils/` | captures et copie horodatée des journaux |
| `retail/preuves/AAAA-MM-JJ/` | journaux et captures de test retail |
| `work/Documentation/ui_menus/` | cette documentation |

Les scripts d'UI de cette campagne sont tous dans `serveur/analysis/` :

| Script | Rôle | Réutilisable |
|---|---|---|
| `unity_rect_dump.py` | hiérarchie et géométrie d'un prefab/scène | oui, en ligne de commande |
| `unity_bindy_dump.py` | liaisons Bindy d'un prefab | oui, en ligne de commande |
| `_extract_spriteatlas.py` | liste et extrait les `SpriteAtlas` du bundle | oui, en ligne de commande |
| `_parse_flow_2026.py` | reconstruit le flow graph 2026 | oui, mais chemins codés en dur |
| `_dump_table_entries.py` | lit `UIPrefabTable.asset` | sonde |
| `_fill_uiprefab_table.py` | injecte la table dans la fiche 04 | sonde, à usage unique |
| `_dump_canvas_tree.py` | arbre des canvas de `RGameManagers` | sonde |
| `_dump_canvas_summary.py` | résumé des composants de canvas | sonde |
| `_dump_loc_*` | statistiques de localisation | sondes |
| `_peek_*` | lectures ciblées d'un champ | sondes |
| `_ui_shader_inventory.py` | shaders, propriétés, mots-clés, passes | oui |
| `_ui_shader_disasm.py` | DXBC annoté par passe et par variante | oui |
| `_ui_ssu_param_blobs.py` | layouts SSU par variante de mots-clés | oui |
| `_ui_material_values.py` | valeurs de matériaux par famille | oui |
| `_ui_visual_inventory.py` | inventaire sprites / matériaux / textures | oui |
| `_ui_animation_inventory.py` | `UIAnimator`, canaux, réglages | oui |
| `_ui_showuiobject_refs.py` | qui ouvre quel `UIPrefabType` (`_prefabKey`) | oui |
| `_il2cpp_type_refs.py` | quelles méthodes référencent un `TypeInfo` (déclencheur code-only) | oui, si `il2cpp.json` est présent |
| `_ui_rendertextures.py` | RenderTexture des bundles (taille, format, mips, sRGB) | oui |
| `_check_ui_links.py` | liens relatifs de `Documentation/ui_menus/` et `Documentation/deck_unite/` (`--root`) | oui |

## 3. Lancer et prouver

### 3.1 Lanceur retail

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
.\lancer_battle_aces.bat
```

Variantes : `-Stop`, `-ServeurSeul`, `-Replay`, `-Port`, `-FeatureFlags`,
`-LogFile`. Le lanceur vérifie le registre Steam et le relais
`steam_api64.dll` avant de démarrer. Détail :
`demarrage/05_lancement_et_diagnostic_FR.md`.

`launch_test.ps1` est **déprécié** (SmartSteamLoader, registre détourné,
processus tués sans distinction). Il reste en place pour reproduire un test
ancien, pas pour le retail actuel.

### 3.2 Piloter à la souris

```powershell
$env:AUTOTEST_PID = '32508'   # toujours le définir
python serveur\analysis\autotest.py info
python serveur\analysis\autotest.py shot ecran.png
python serveur\analysis\autotest.py wclick 0.5 0.5
```

Commandes utiles : `info`, `shot`, `click`, `rclick`, `dclick`, `drag`,
`move`, `wclick`, `wmove`, `wdrag`, `wcrop`, `wait`, `focus`.

Le clavier synthétique est **inopérant** sur le retail : piloter à la souris.
`shot` réduit l'image de moitié ; `wcrop` attend des fractions `0..1`, pas des
pixels. Toujours mesurer sur la capture courante.

### 3.3 Journaliser le démarrage

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File `
  demarrage\outils\watch_log.ps1 `
  -Path "C:\...\ba_retail.log" `
  -Out "E:\...\capture.log" `
  -TimeoutSec 180
```

Le script suit le fichier en flux, préfixe chaque ligne par le temps écoulé
et ne modifie jamais la source. Il ouvre avec
`FileShare.ReadWrite | Delete` parce qu'Unity garde le journal ouvert.

### 3.4 Capture d'écran

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File `
  demarrage\outils\capture_ecran.ps1 -Out "E:\...\ecran.png"
```

Capture tout l'écran virtuel en PNG. Pour une preuve de démarrage, copier le
PNG dans `demarrage/preuves/AAAA-MM-JJ/`.

## 4. Analyser les prefabs et les scènes

### 4.1 `unity_rect_dump.py`

Dump compact des `RectTransform` d'un prefab ou d'une scène YAML AssetRipper.

```powershell
python serveur\analysis\unity_rect_dump.py `
  'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab' `
  --depth 4 --all --components
```

Options :

| Option | Effet |
|---|---|
| `--depth N` | profondeur maximale |
| `--path TEXTE` | ne garde que les nœuds dont le chemin contient `TEXTE` |
| `--all` | inclut les nœuds inactifs |
| `--components` | ajoute le nombre de composants et les scripts |
| `--json` | sortie JSON plate |

Sortie : `Nom anchor=(min)..(max) pos=(x,y) size=(w,h) pivot=(x,y) scale=(x,y)`.

Dumps produits : `_rect_mainmenu.txt`, `_rect_options.txt`,
`_rect_playmain.txt`.

### 4.2 `unity_bindy_dump.py`

Dump des liaisons Bindy : source, propriété, cibles, transformateurs.

```powershell
python serveur\analysis\unity_bindy_dump.py `
  'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab' `
  --path Menu
```

Options : `--path TEXTE`, `--json`.

Dumps produits : `_bind_mainmenu_full.txt` (41 378 octets),
`_bind_options_full.txt` (73 090 octets), `_bind_editdeck_full.json`
(86 512 octets), `_bind_shop_full.json` (12 920 octets) et
`_bind_battlepass_full.json` (58 307 octets).

### 4.3 Flow graph

```powershell
python serveur\analysis\_parse_flow_2026.py
```

Le script lit les assets `Show UI Object*.asset`, `Start.asset` et
`Play Sound*.asset` de l'export 2026, résout les `_prefabKey` dans
`_uiprefab_table.json`, puis écrit `_flow_2026.json`.

Sortie console : un bloc `NODE` par nœud (nom, `(id, type, canvas, chemin)`,
payloads) et un bloc `EDGES` (`from --[ButtonId]--> to`).

### 4.4 Table des prefabs

```powershell
python serveur\analysis\_dump_table_entries.py   # échantillon lisible
python serveur\analysis\_list_table_entries.py   # liste JSON
```

`_uiprefab_table.json` contient les 131 entrées résolues :

```json
{
  "1": {
    "guid": "134fd6c0ef2546649aab677c394d3c88",
    "type": "Uncapped.UI.PlayScreenVM",
    "addr": "Assets/RGame/Content/UI/Prefabs/Menu/MainMenu.prefab"
  }
}
```

La politique de pool (`IsModal`, capacités) n'est pas dans ce JSON : elle se
lit dans `UIPrefabTable.asset` et elle est reportée dans la fiche
[04_canvas_et_prefabs.md](04_canvas_et_prefabs.md).

`_fill_uiprefab_table.py` a injecté cette table dans
`04_canvas_et_prefabs.md` en remplaçant le marqueur
`<!-- UIPREFAB_TABLE -->`. Le marqueur a été consommé : **ne pas relancer le
script** sans le réinsérer, sinon l'assertion échoue.

### 4.5 Canvas

```powershell
python serveur\analysis\_dump_canvas_tree.py
python serveur\analysis\_dump_canvas_summary.py
```

`_dump_canvas_tree.py` produit la hiérarchie sous `MainCanvas` et
`_dump_canvas_summary.py` le résumé des canvas (type de rendu, caméra, plan,
tri, `CanvasScaler`). Les fichiers `_canvas_tree.txt` et
`_canvas_summary.txt` sont obtenus par redirection de la sortie :

```powershell
python serveur\analysis\_dump_canvas_tree.py > serveur\analysis\_canvas_tree.txt
python serveur\analysis\_dump_canvas_summary.py > serveur\analysis\_canvas_summary.txt
```

### 4.6 Catalogue et bundles

| Script | Sortie | Remarque |
|---|---|---|
| `_parse_guid_addr2.py` | `_catalog_guid_addr.tsv` | 18 295 paires GUID → adresse |
| `_parse_guid_addr.py` | première version | garder la dernière qui marche |
| `_scan_bundle_scenes.py` | scènes par bundle + `_bundle_containers_scenes_prefabs.json` | UnityPy, containers seulement |
| `_list_bundle_assets.py` | assets d'un bundle depuis `assets_map.json` | pas de lecture du bundle |
| `_resolve_uiprefab.py` | GUID → chemin d'export | résolution des prefabs |

Ne pas relire tout un bundle avec UnityPy : `2fa2…` fait 95 555
`MonoBehaviour` et provoque un `access violation`. Cibler par `container` ou
`PathID`.

### 4.7 Localisation

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u loc_export.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --list-tables
python -u loc_export.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --table OptionsMenu --table PlayMain --table EditDeck --table Shop --table Battlepass --out _loc_ui_menus.json
python -u _loc_audit.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --json _loc_audit.json
python -u loc_export.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --out _loc_all.json
python -u _loc_orphans.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --out _loc_orphans.json
```

| Script | Résultat |
|---|---|
| `loc_export.py` | exporte une ou toutes les tables en JSON ; `--table` est répétable, `--list-tables` liste les noms |
| `_loc_audit.py` | audite IDs, clés, entrées orphelines et valeurs vides ; `--json` écrit le détail |
| `_loc_orphans.py` | classe les orphelines en doublons d'une valeur courante et en obsolètes ; `--table` filtre |
| `_dump_loc_folders.py` | 29 collections, fichiers par dossier ; attention aux dossiers `EditDeck`/`DeckSlots` inversés |
| `_dump_loc_stats.py` | clés et entrées par collection |
| `_dump_loc_locales.py` | entrées par locale |
| `_dump_loc_partial.py` | locales partielles, collection par collection |
| `_count_loc_exact.py` | comptage brut : 29 collections, 1 506 lignes `m_Id`, 13 973 entrées |
| `_peek_loc_tables.py` | extrait YAML d'une table (`Menu`) |

`_count_loc_exact.py` compte les lignes `m_Id`, pas les IDs uniques : `Units`
en contient deux en double, d'où 1 504 IDs uniques et 1 503 clés uniques.
Les anciens `_dump_loc_*` codent la racine
`unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization` en dur ;
`loc_export.py`, `_loc_audit.py` et `_loc_orphans.py` prennent `--assets`.

Sans `--table`, `loc_export.py` exporte les 29 collections dans
`_loc_all.json` (1 503 clés, 16 locales). `_loc_orphans.py` ne corrige rien :
il lit `en-US`, compare chaque `m_Id` au `Shared Data` et sépare les valeurs
qui existent déjà sous une clé courante des valeurs réellement retirées. Les
`m_Id` viennent de `DistributedUIDGenerator` (12 bits de séquence, 10 bits de
machine) : ce ne sont pas des hashes, il est inutile de tenter de les inverser.
Pour retrouver un ancien libellé, partir de la valeur, pas de l'ID.

### 4.8 Vérifier les liens de la documentation

```powershell
python serveur\analysis\_check_ui_links.py
python serveur\analysis\_check_ui_links.py --root ui_menus deck_unite
```

Le script parcourt **récursivement** les dossiers passés à `--root` (par défaut
`ui_menus` **et** `deck_unite`, donc aussi `shaders/`, `services/`, `fonctions/`),
ignore les liens externes et les ancres, et signale toute cible relative
absente. Attendu : `checked N`, `broken 0`.

### 4.9 Lister et extraire les atlas

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# inventaire : 5 atlas, 18 pages, 813 sprites
python -u _extract_spriteatlas.py --list

# 228 PNG du MenuSpriteAtlas
python -u _extract_spriteatlas.py --atlas MenuSpriteAtlas --out C:/temp/menu

# métadonnées JSON des 228 sprites
python -u _extract_spriteatlas.py --atlas MenuSpriteAtlas --json _spriteatlas_menu.json
```

Le script lit le bundle
`2fa2b6e70fed51f3d26c422052c7443a.bundle`, pas l'export AssetRipper : les
objets `SpriteAtlas` n'existent que dans le bundle. Il utilise
`get_image_from_sprite` de UnityPy, donc le crop, la rotation et le masque
tight sont déjà gérés. Détail du format :
[13_atlas_et_sprites.md](13_atlas_et_sprites.md).

### 4.10 Dialogues secondaires

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
$a = 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
python -u _dump_dialog_bindings.py --assets "$a"
python -u _map_dialog_scripts.py --assets "$a" `
  --cs 'E:\Battle Aces (Beta)\work\DiffableCs' `
  --json _dialog_script_map.json
```

`_dump_dialog_bindings.py` résout les 22 dialogues de `_uiprefab_table.json`
par **basename** (repli `rglob`), car l'export 2026 est aplati à la racine
`Assets`. Il réutilise le parseur de `unity_bindy_dump.py` et produit
`_bind_dialogs_full.json` (22 prefabs, 134 composants, 299 liaisons,
415 cibles). Options : `--ids 31,33,35`, `--out essai.json`.

`_map_dialog_scripts.py` rapproche chaque `m_Script` des classes de
`DiffableCs` par recouvrement des champs `[SerializeField]`. Il produit
`_dialog_script_map.json` (2 704 328 o) et sa sortie console
`_dialog_script_map.txt` (1 815 614 o). Ce sont des **candidats
heuristiques** : deux classes qui partagent un champ peuvent être confondues.
Les noms des classes racines se lisent dans le champ `type` de
`_uiprefab_table.json`. Le fichier `_dialog_script_map_hc.json` a été généré
avec une regex erronée : **ne pas l'utiliser** comme preuve.

Détail des dialogues : [15_dialogues_secondaires.md](15_dialogues_secondaires.md).

### 4.11 Shaders, matériaux et animations

Chaîne d'analyse du rendu UI (détail : [shaders/README.md](shaders/README.md)) :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_shader_inventory.py                         # shaders, propriétés, mots-clés, passes
python -u _ui_shader_disasm.py                            # passe -> blob -> DXBC -> .asm annoté
python -u _ui_ssu_param_blobs.py --index --annotate       # layouts SSU par variante
python -u _ui_material_values.py                          # valeurs compactes par famille
python -u _ui_visual_inventory.py                         # sprites, matériaux, textures, RT
python -u _ui_animation_inventory.py                      # UIAnimator, canaux, réglages
```

| Outil | Répond à | Piège |
|---|---|---|
| `_ui_shader_inventory.py` | quels shaders, propriétés, mots-clés, passes | le `.shader` exporté est un aplat (`DummyShaderTextExporter`) |
| `_ui_shader_disasm.py` | passe → blob → DXBC → `.asm` annoté | `D3DDisassemble` exige un DXBC de taille exacte ; `_ClipRect` implicite non annoté |
| `_ui_ssu_param_blobs.py` | layouts SSU par variante | les offsets changent selon les mots-clés ; ne pas lire `m_CommonParameters` |
| `_ui_material_values.py` | valeurs par famille | un seul layout par shader ; ne pas clamper les couleurs HDR |
| `_ui_visual_inventory.py` | sprites, matériaux, textures, RT référencés | référence YAML ≠ instance |
| `_ui_animation_inventory.py` | `UIAnimator`, canaux, réglages | `UIAnimator` ≠ `UIContainer` ; `Doozy.Runtime.Reactor.Animators.UIAnimator` |

Sorties principales : `_ui_shaders_meta.json` (4,3 Mo), `_ui_shader_asm_index.json`
(627 ko), `_ui_ssu_param_blobs.json` (236 ko), `_ui_material_values.json`
(1,36 Mo), `_ui_visual_inventory.json` (552 ko), `_ui_animation_inventory.json`
(3,93 Mo), les 392 `.asm` dans `_ui_shader_asm_annotated/`.

### 4.12 Retrouver un déclencheur de dialogue

Deux outils complémentaires, à utiliser **dans cet ordre** :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# 1. qui ouvre quel id ? (ShowUIObject / ShowUIObjectComponent / ShowUIObjectNode)
python -u _ui_showuiobject_refs.py 33 35 37 38 41 43 44 45 75

# 2. qui référence ce type/model dans le binaire ? (Take<T>() code-only)
python -u _il2cpp_type_refs.py LootBoxInfoModel ShopOpenLootBoxModel
```

`_ui_showuiobject_refs.py` parcourt `.prefab`, `.unity` et `.asset`, lit les
blocs `_prefabKey: _id:` et rapporte fichier, GameObject, script porteur et
`_model.rid`. Sortie JSON : `--json _ui_showuiobject_refs.json`.

`_il2cpp_type_refs.py` scanne les corps de méthodes de `GameAssembly.dll`
(bornes `il2cpp.json`) et signale ceux qui chargent le `TypeInfo` d'un type.
C'est ce qui prouve un `Take<ViewModel>()` sans `_prefabKey` : le modèle
(`ViewModel<TModel>`) n'a qu'un consommateur, donc un seul `id`. Options :
`--filter REGEX` pour restreindre les classes, `--all` pour tout scanner.

**Résultat du 01/11** : `33`, `35`, `37`, `41` prouvés ; `38`, `43`, `44`,
`45`, `75` sans déclencheur (voir
[15_dialogues_secondaires.md](15_dialogues_secondaires.md) § 8).

### 4.13 Retrouver les RenderTextures des bundles

Les `.renderTexture` ne sont **pas** exportés par AssetRipper : il faut les
lire dans les bundles avec UnityPy.

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_rendertextures.py --filter Preview
python -u _ui_rendertextures.py --refs          # + PPtr vers GameObject/script
```

Le script parcourt les 133 bundles, ne lit que les objets `RenderTexture`,
rapporte nom, bundle, `path_id`, taille, format, AA, mips, sRGB et
`m_TextureSettings`, puis croise avec `_catalog_guid_addr.tsv` pour le GUID et
l'adresse catalogue. Avec `--refs`, il scanne les `MonoBehaviour`/`Camera` du
**même bundle** pour les `PPtr` vers la RT et rapporte script + GameObject
(les références cross-bundle ne sont pas résolues). Sortie :
`_ui_rendertextures.json`.

**Résultat du 01/11** : `CosmeticPreviewRenderTexture` 1440² (8 `RawImage`
`VideoPreview`/`VideoPreview_Glitch`), `UnitPreviewRT` 1024², `MinimapFogOfWar`
256² en deux copies. Détail :
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) § 5.6 et
[shaders/05_sg_ui_minimap.md](shaders/05_sg_ui_minimap.md) § 2.1.

**Limites d'exécution** : ne pas lire en masse les 95 555 `MonoBehaviour` du
bundle `2fa2…` (crash `access violation`). Cibler par type, `container` ou
`PathID`. Les dumps PowerShell sont en UTF-16LE : convertir avant
`json.load(..., encoding='utf-8')`.

Détail des pièges : [shaders/12_pieges_et_limites.md](shaders/12_pieges_et_limites.md).
Services : [services/README.md](services/README.md).

## 5. Dumps et leur régénération

| Fichier | Taille | Producteur | Contenu |
|---|---:|---|---|
| `_catalog_guid_addr.tsv` | 2 079 167 o | `_parse_guid_addr2.py` | 18 295 paires GUID/adresse |
| `_bundle_containers_scenes_prefabs.json` | 97 823 o | `_scan_bundle_scenes.py` | 933 entrées |
| `_uiprefab_table.json` | — | `_resolve_uiprefab2.py` | 131 entrées résolues |
| `_spriteatlas_menu.json` | 161 575 o | `_extract_spriteatlas.py` | 228 sprites du `MenuSpriteAtlas` |
| `_flow_2026.json` | — | `_parse_flow_2026.py` | nœuds, arêtes, `ButtonId` |
| `_bind_mainmenu_full.txt` | 41 378 o | `unity_bindy_dump.py` | liaisons du menu |
| `_bind_options_full.txt` | 73 090 o | `unity_bindy_dump.py` | liaisons des options |
| `_bind_editdeck_full.json` | 86 512 o | `unity_bindy_dump.py` | 68 composants, 156 liaisons de `EditDeckScreen` |
| `_bind_shop_full.json` | 12 920 o | `unity_bindy_dump.py` | 17 composants, 35 liaisons de `ShopMainScreen` |
| `_bind_battlepass_full.json` | 58 307 o | `unity_bindy_dump.py` | 57 composants, 142 liaisons de `BattlepassMainScreen` |
| `_bind_dialogs_full.json` | 154 634 o | `_dump_dialog_bindings.py` | 22 dialogues, 134 composants, 299 liaisons, 415 cibles |
| `_dialog_script_map.json` | 2 704 328 o | `_map_dialog_scripts.py` | candidats de classes par recouvrement de champs |
| `_dialog_script_map.txt` | 1 815 614 o | `_map_dialog_scripts.py` (console) | même contenu, lisible par prefab |
| `_dialog_script_map_hc.json` | 3 064 757 o | ancienne regex | **obsolète**, ne pas utiliser |
| `_dialogs_bindings_compact.txt` | 25 306 o | extraction depuis `_bind_dialogs_full.json` | toutes les liaisons des 22 dialogues (571 lignes) |
| `_dialogs_roots.txt` | 12 627 o | extraction | composants racine et champs sérialisés |
| `_dialogs_summary.txt` | 37 332 o | extraction | résumé lisible par dialogue |
| `_loc_ui_menus.json` | 321 069 o | `loc_export.py` | 5 tables, 629 clés, 16 locales |
| `_loc_audit.json` | 79 449 o | `_loc_audit.py` | 29 tables, 1 506 lignes `m_Id`, 1 504 IDs, 1 503 clés, 13 973 entrées |
| `_loc_all.json` | 1 384 173 o | `loc_export.py` | 29 tables, 1 503 clés, 16 locales |
| `_loc_all_export.log` | — | `loc_export.py` (console) | journal local de l'export complet, ignoré par Git (`*.log`) |
| `_loc_orphans.json` | 19 697 o | `_loc_orphans.py` | 83 orphelines : 80 obsolètes, 3 doublons |
| `_rect_mainmenu.txt` | — | `unity_rect_dump.py` | géométrie du menu |
| `_rect_options.txt` | — | `unity_rect_dump.py` | géométrie des options |
| `_rect_playmain.txt` | — | `unity_rect_dump.py` | géométrie de `PlayMainScreen` |
| `_canvas_tree.txt` | 12 276 o | `_dump_canvas_tree.py` | arbre des canvas |
| `_canvas_summary.txt` | 5 448 o | `_dump_canvas_summary.py` | résumé des canvas |
| `_ui_shaders_meta.json` | 4 290 127 o | `_ui_shader_inventory.py` | shaders, propriétés, mots-clés, passes |
| `_ui_shader_asm_index.json` | 627 005 o | `_ui_shader_disasm.py` | index des variantes désassemblées |
| `_ui_ssu_param_blobs.json` | 235 902 o | `_ui_ssu_param_blobs.py` | layouts SSU par variante |
| `_ui_material_values.json` | 1 360 624 o | `_ui_material_values.py` | valeurs de matériaux par famille |
| `_ui_visual_inventory.json` | 551 802 o | `_ui_visual_inventory.py` | sprites, matériaux, textures, RT |
| `_ui_animation_inventory.json` | 3 929 305 o | `_ui_animation_inventory.py` | 131 prefabs, 3 043 `UIAnimator` |
| `_ui_showuiobject_refs.json` | — | `_ui_showuiobject_refs.py` | ouvertures `_prefabKey` par id |
| `_ui_rendertextures.json` | — | `_ui_rendertextures.py` | RenderTexture des bundles (4 entrées) |
| `_ui_shader_asm_annotated/*.asm` | 392 fichiers | `_ui_shader_disasm.py` | désassemblage DXBC annoté |

Règle : un dump se régénère, il ne s'édite pas à la main. Si un dump est
cité dans une fiche, garder le script qui l'a produit. La plupart des dumps
texte sont des redirections de sortie (`python script.py > dump.txt`) ; seul
`_parse_flow_2026.py` écrit lui-même `_flow_2026.json`.

## 6. Sondes ponctuelles

Les scripts `_peek_*`, `_find_*`, `_scan_*`, `_probe_*`, `_check_*` et
`_cmp_*` sont des sondes. Elles ont répondu à une question précise :

| Sonde | Question |
|---|---|
| `_peek_uimenucanvas*.py` | dimensions, scale, caméra, `CanvasScaler` |
| `_peek_popup_login_dialog.py` | ids et canvas des modales de connexion |
| `_peek_playscreenvm_mainmenu.py` | champs de `PlayScreenVM` |
| `_peek_canvas_scaler.py` | réglages du scaler |
| `_dump_mainmenu_keynodes.py` | nœuds clés du menu |
| `_dump_mainmenu_root_2026.py` | composants racine 2026 |
| `_cmp_mainmenu_active.py` | comparaison des états 2022/2026 |
| `_list_options_tabs.py` | onglets des options |
| `_dump_options_names.py` | noms des nœuds d'options |
| `_peek_binding_yaml.py` | structure brute d'un binding |
| `_peek_scene_transform.py` | transform d'un nœud de scène |
| `_dump_all_show_buttons.py` | tous les `ButtonId` des nœuds |
| `_dump_play_sounds.py` | `_audioKey` des `Play Sound` |
| `_peek_script_guids.py` | `fileID`/GUID des scripts |
| `_peek_catalog_header.py` | structure du catalogue |
| `_guid_lookup.py` | résolution ponctuelle de GUID |

Elles ne sont pas maintenues : plusieurs codent un chemin absolu et un
échantillon d'ids. Les relire avant réutilisation, pas les lancer à
l'aveugle.

## 7. Outils archivés

`serveur/analysis/_archive/2026-10-28/` contient cinq sondes Frida d'UI :

| Fichier | Tentative | Résultat |
|---|---|---|
| `ba_shop_activate.js` | activer `ShopButtonContainer` | `access violation` |
| `ba_shop_hook.js` | hooker `SetActive` | aucun événement utile, crash au détachement |
| `ba_ui_methods.js` | lister les méthodes `Find*` | diagnostic seul |
| `ba_ui_find_test.js` | tester `FindObjectsOfType` | instable |
| `ba_ui_find_names.js` | `GameObject.Find` | `null` pour tous les noms |

Ne pas les relancer. Journaux :
`retail/preuves/2026-10-28/frida_*.log`.

Le manifeste complet (SSE, CreamAPI, `launch_test.ps1`) est dans
`_archive/2026-10-28/README_FR.md`.

## 8. Pièges d'exécution

### 8.1 PowerShell et les heredocs

`python -c "..."` avec des guillemets imbriqués est mal parsé par
PowerShell. Les scripts de cette campagne ont été écrits dans un `.py` avec
un here-string, puis exécutés :

```powershell
@'
print("bonjour")
'@ | Set-Content -Encoding UTF8 _exemple.py
python -u _exemple.py
```

Le `-u` évite la bufferisation et rend les erreurs visibles tout de suite.

### 8.2 Encodage

`Set-Content -Encoding UTF8` écrit un BOM en PowerShell 5.1. Les scripts
Python le tolèrent (`encoding='utf-8'`), mais les fichiers de documentation
accentués doivent être écrits avec l'éditeur, pas avec `Set-Content`.
Plusieurs journaux et README anciens sont en UTF-16 ou en ANSI : les lire
avec `Get-Content` peut afficher des caractères cassés sans que le fichier
soit corrompu.

La redirection `>` de PowerShell 5.1 écrit aussi en UTF-16LE. Un dump JSON
produit ainsi doit être converti en UTF-8 avant `json.load` ; sinon Python
signale `UnicodeDecodeError: 0xff in position 0`. Voir
[09_echecs_et_pieges.md](09_echecs_et_pieges.md), section 16.

### 8.3 Dépendances

| Outil | Dépendance |
|---|---|
| `unity_rect_dump.py`, `unity_bindy_dump.py` | Python 3 standard |
| `_parse_flow_2026.py`, `_dump_loc_*` | Python 3 standard |
| `_scan_bundle_*.py`, `_dump_level0*.py` | `UnityPy` |
| `il2cpp_disasm.py`, `find_*.py` | `il2cpp.json`, `names_index.tsv` |
| `autotest.py` | Windows, `ctypes` (aucune dépendance externe) |
| `watch_log.ps1`, `capture_ecran.ps1` | PowerShell + .NET |

Si `UnityPy` manque, les scripts d'assets échouent à l'import ; les scripts
YAML (`unity_rect_dump.py`, `unity_bindy_dump.py`, `_parse_flow_2026.py`)
continuent de fonctionner.

### 8.4 Chemins codés en dur

Les outils génériques (`unity_rect_dump.py`, `unity_bindy_dump.py`,
`autotest.py`, `paths.py`) acceptent un chemin ou passent par `paths.py`.
Les sondes `_*` codent souvent
`E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\...`. C'est assumé : ce sont
des preuves, pas des outils portables. Pour les réutiliser sur une autre
machine, remplacer la constante `root`/`p` en tête de fichier.

### 8.5 Ne pas confondre les exports

| Export | Usage |
|---|---|
| `ripped_2022_3_40f1` | prefabs, scènes, `fileID` de scripts |
| `ripped_2026_2_0_0` | `Show UI Object`, `Play Sound`, champs de contrôleurs |
| `ripped_2026_2_0_0_level2_u6` | variante Unity 6, à ne pas prendre pour le retail |

Un fichier de 404 octets dans l'export 2022 est un stub, pas une preuve
d'absence de champ. Vérifier la taille avant de conclure.

## 9. Choisir le bon outil

| Question | Outil |
|---|---|
| Où est ce nœud dans le prefab ? | `unity_rect_dump.py --path` |
| Quelles sont ses ancres et sa taille ? | `unity_rect_dump.py` |
| Quelles propriétés pilotent ce bouton ? | `unity_bindy_dump.py` |
| Quel écran ouvre ce bouton ? | `_parse_flow_2026.py` / `_flow_2026.json` |
| Quel prefab correspond à l'id `N` ? | `_uiprefab_table.json` |
| Dans quel canvas va cet écran ? | `_canvas_summary.txt` + `ShowUIObject._canvasLayer` |
| Où est cet asset dans les bundles ? | `_catalog_guid_addr.tsv` |
| Quel bundle contient ce prefab ? | `_bundle_containers_scenes_prefabs.json` |
| Quelle est la clé de localisation ? | `_dump_loc_stats.py` + `Shared Data.asset` |
| Le menu s'affiche-t-il au démarrage ? | `watch_log.ps1` + capture |
| Le bouton réagit-il ? | `autotest.py` + capture |

## 10. Dette et rangement

| Élément | État | Action |
|---|---|---|
| `launch_test.ps1` | déprécié, encore référencé | ne pas déplacer sans mettre à jour les README |
| sondes Frida d'UI | archivées le 28/10 | ne pas relancer |
| `d_*.txt` (~90 dumps) | historiques | archiver par lots si besoin |
| `il_cpp2il_patched2*.txt` | neuf variantes | garder la dernière |
| `_peek_*` / `_find_*` | sondes | archiver quand la question est close |
| `_fill_uiprefab_table.py` | à usage unique | ne pas relancer sans marqueur |
| sondes `_tmp_*` shaders/services (62 fichiers) | archivées le 01/11 dans `_archive/2026-11-01/` | manifeste dans le dossier ; les 4 dumps cités restent |
| captures intermédiaires | dans `%TEMP%` | garder seulement les preuves citées |

Avant tout déplacement massif : `git status` doit être lisible, et
`check_paths.py --strict` doit rester silencieux après l'opération.

Voir [11_etat_et_verifications.md](11_etat_et_verifications.md) pour l'état
courant et [09_echecs_et_pieges.md](09_echecs_et_pieges.md) pour les
approches abandonnées.
