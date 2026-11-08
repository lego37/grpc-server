# Outils d'analyse et de test — mode d'emploi

Dernière mise à jour : 30/10/2026.

Ce dossier contient les outils qui ont servi à reconstruire le protocole, à
comprendre le client et à tester FrontEmu. Le `README_FR.md` de `frontemu/`
raconte **les correctifs et les preuves** ; ce fichier dit **comment se servir
des outils** et **ce qu'on peut archiver sans rien perdre**.

## 0. Règles communes

- **Aucun chemin absolu vers le dépôt** dans les scripts récents : ils passent
  par `analysis/paths.py` (Python) ou `analysis/frida_common.mjs` (Node). Seuls
  les chemins *extérieurs* (installation du jeu, LocalLow, Frida) restent
  absolus et sont surchargeables par variable d'environnement :
  `BA_GAME`, `BA_LOCALLOW`, `BA_FRIDA_HOME`.
- **Ne pas supprimer un outil ou une note.** S'il ne sert plus, le déplacer
  dans `analysis/_archive/AAAA-MM-JJ/` (voir § 10).
- **PowerShell** : pas de heredoc, et `python -c "…"` avec des guillemets
  imbriqués est mal parsé. Écrire un `.py` puis l'exécuter. Pour les fichiers
  accentués (README, ce document), utiliser l'éditeur, pas `Set-Content`.
- **Un outil = un usage.** Les scripts `find_*.py`, `scan_*.py`, `tmp_*.py`,
  `d_*.txt`, `ba_*.js` sont des **sondes d'enquête** : elles ont produit une
  preuve à un moment donné. Ils restent utiles comme référence, mais ce ne sont
  pas des outils à relancer à chaque test.

## 1. Lancer et piloter le jeu

### `lancer_battle_aces.ps1` — lanceur retail actuel

```powershell
cd serveur\frontemu
.\lancer_battle_aces.bat
# ou
powershell -ExecutionPolicy Bypass -File .\lancer_battle_aces.ps1
```

- vérifie / répare le registre Steam (DLL Valve) ;
- vérifie le relais `steam_api64.dll` + `steam_api64_o.dll` ;
- réutilise FrontEmu s'il écoute déjà, sinon le démarre ;
- lance `Battle Aces.exe` en direct avec `-frontoverride` et `-logFile` ;
- `-Stop` ferme le client ; `-ServeurSeul` ne lance que le serveur ;
- `-Replay`, `-Port`, `-FeatureFlags`, `-LogFile` pour les tests.

Le serveur doit écouter **avant** le lancement :

```powershell
cd serveur\frontemu
python front_emu.py --port 10148 --bind 0.0.0.0 `
  --game-address 127.0.0.1 --game-port 10148 --feature-flags 15
```

### `launch_test.ps1` — ancien lanceur (déprécié)

Ne plus l'utiliser pour le retail : il passe par SmartSteamLoader, détourne le
registre Steam et tue les processus sans distinction. Il est conservé pour
l'historique. Voir `demarrage/04_pannes_et_pieges_FR.md`.

### `autotest.py` — souris, clavier, captures

Coordonnées **écran** (pixels physiques) pour les commandes sans préfixe ;
fractions 0..1 du client pour les commandes `w*`.

**Toujours définir `AUTOTEST_PID` quand plusieurs clients peuvent tourner.**
Le retail et le client Unity 6 reconstruit portent tous les deux le titre
« Battle Aces ». Sans cette variable, `autotest.py` peut viser le mauvais
processus.

```powershell
$env:AUTOTEST_PID = '32508'
python autotest.py info
```

`info` doit afficher la bonne taille de client (par exemple `1600×900`, origine
`(1, 34)` pour le retail du 28/10).

| Commande | Effet |
| --- | --- |
| `shot out.png [echelle]` | capture l'écran (0,5 par défaut → 2020×1080) |
| `info` | fenêtre, rectangle client, premier plan, DPI |
| `click X Y` / `rclick X Y` | clic gauche / droit |
| `dclick X Y` | double-clic (deux clics rapides) |
| `drag X1 Y1 X2 Y2 [s]` | glisser-déposer bouton gauche |
| `move X Y` | déplace la souris |
| `key F1 [post]` / `keys F1,F3 [post]` | touche / séquence, avec relâchement |
| `focus` | met la fenêtre du jeu au premier plan |
| `wait S` | pause |
| `wclick fx fy` | clic à `fx`/`fy` du client |
| `wmove fx fy` / `wdrag …` / `wdclick fx fy` | variantes relatives |
| `wcrop out.png fx1 fy1 fx2 fy2 [zoom]` | recadre et agrandit une zone |

**Clavier inopérant sur le retail du 28/10.** `SendInput`, les scan codes et
`WM_KEYDOWN`/`WM_KEYUP` sont ignorés par le nouvel Input System, même avec
`post` et la fenêtre au premier plan. Les touches `F1` (`ShowOptions`), `F2`
(`ShowOptionsMenu`), `F3` (`Concede`) et `Échap` (`CancelButton`) sont bien
déclarées dans `keybindings.txt`, mais ne produisent aucun effet en partie.

Le 24/10, `key SPACE post` avait fait apparaître la barre de renseignements du
didacticiel 2 ; c'est un cas isolé, pas une règle générale. **Piloter le retail
à la souris** : icône de menu en jeu, `CONCEDE`, `CONTINUE`, boutons de replay.
Détail : [`retail/08_echecs_et_pieges_FR.md`](../../Documentation/reseau_et_steam/09_echecs_et_pieges.md).

### Mesurer un bouton : `wcrop` puis `wclick`

`shot` réduit l'image de moitié : **1 pixel de capture = 2 pixels écran**.
`wclick` attend des fractions, ce qui évite la conversion. Procédure :

1. `python autotest.py shot ecran.png` (2020×1080 pour un client 3840×2160) ;
2. lire la zone du bouton sur la capture, par exemple `x=60..180`, `y=930..990` ;
3. `python autotest.py wcrop zoom.png 0.031 0.861 0.094 0.917 4` ;
4. lire le centre dans l'image zoomée, le convertir en fractions
   (`x/2020`, `y/1080`) et appeler `wclick` avec ces fractions.

**Correctif du 28/10.** `wcrop` convertit désormais les quatre fractions en
`float` et refuse toute valeur hors de `0..1` (message
`fractions attendues entre 0 et 1`). Si ce message apparaît, c'est que des
pixels ont été passés au lieu de fractions. La commande affiche le rectangle
écran et le centre en fractions : relire ce centre avant de cliquer.

**Repères mesurés (24/10/2026, client 3840×2160, DPI 120).**

| Élément | Position capture | Fraction `wclick` |
| --- | --- | --- |
| carte « W » du didacticiel 1 | `(105, 990)` | `0.0547 0.9167` |
| bouton « COMMENCER L'ENTRAÎNEMENT », intro tuto 1 | `y ≈ 962` | — |
| même bouton, intro tuto 2 | `y ≈ 889` | — |
| icône de menu en partie | au-dessus de la minimap | — |

Le clic erroné `0.039 0.930` tombait **à gauche** de la carte « W ». Et le même
bouton d'intro est à **70 px d'écart** entre les deux tutoriels : toujours
mesurer sur la capture courante, jamais réutiliser les coordonnées d'un autre
écran.

## 2. Tester le serveur sans lancer le jeu

| Outil | Ce qu'il vérifie | Exemple |
| --- | --- | --- |
| `frontemu/selftest.py` | chaque type de message reçoit une réponse valide, sans exception | `python selftest.py` |
| `frontemu/test_patches.py` | flags FTUE par mode + « l'IA prête en première ne lance pas le sim » | `python test_patches.py` |
| `frontemu/test_gamedata.py` | `prepare_game_data()` sans le jeu | `python test_gamedata.py` |
| `frontemu/livetest.py` | vrai handshake gRPC bidi sur un port local | `python livetest.py` |
| `frontemu/smoke_lobby.py` | création de salon, réponse non vide | `python smoke_lobby.py` |
| `frontemu/smoke_lobby_actions.py` | `update_member`, `promote_host`, `kick_member` | `python smoke_lobby_actions.py` |
| `frontemu/smoke_lobby_capacity.py` | limites 1v1, départ de l'hôte, dissolution | `python smoke_lobby_capacity.py` |
| `frontemu/smoke_party.py` | invitations, groupe de 2/3, disband | `python smoke_party.py` |
| `frontemu/smoke_lan.py` | deux clients LAN, identités distinctes, partie | `python smoke_lan.py` |
| `frontemu/smoke_custom_guest.py` | invités simulés dans une partie personnalisée | `python smoke_custom_guest.py` |
| `qa_lobby_edges.py` | cas limite : créer un salon en étant déjà dans un salon | `python qa_lobby_edges.py` |

Les `smoke_*` parlent au **vrai** serveur : le lancer d'abord sur `10148`.
`qa_lobby_edges.py` écrit `qa_lobby_edges.log` et pilote le client réel.

Le mode `smoke_lan.py --externe` de la copie ignore l'inspection locale du
GameData : le `CFG` du serveur n'est pas dans le processus de test. Voir
`demarrage/04_pannes_et_pieges_FR.md`.

## 3. Lire les journaux

| Outil | Usage |
| --- | --- |
| `front_timeline.py` | chronologie du canal front depuis `front_emu.log` (`--sessions`, `--session N`, `--types`) |
| `log_timeline.py` | une ligne par message, sans le corps protobuf : `python log_timeline.py front_emu.log 06:50 07:10` |
| `trace_summary.py` | résume un journal Frida en sessions (menu, partie 1, partie 2…) : `python trace_summary.py frontemu\frida_load.log` |
| `ports_probe.py` | relève les ports réellement ouverts par le jeu : `python ports_probe.py --watch 300` |
| `log_streams.py` | flux gRPC simultanés dans `front_emu.log` : `python log_streams.py front_emu.log --start-line N` |
| `log_message_sizes.py` | tailles des messages échangés et marge par rapport aux limites |
| `diff_gamedata.py` | compare deux GameData (`gamedata_dumps/*.json` ou `.pb`) |
| `check_paths.py` | détecte les chemins absolus fragiles après un déplacement |

`front_emu.log` contient **tout** le protocole ; `Player.log` contient le point
de vue du client (objectifs, exceptions, crashs) ; `frida_trace.log` et
`frida_asm.log` contiennent les appels et l'assembleur. Pour un plantage,
corréler les quatre au même horodatage.

## 4. Reverse IL2CPP (sans Ghidra)

| Outil | Usage |
| --- | --- |
| `il2cpp_disasm.py` | désassemble une ou plusieurs VA : `python il2cpp_disasm.py 0x183795520 0x1837957A0` |
| `find_addr.py` | VA → nom / signature / groupe |
| `find_group.py` | méthodes d'un type : `python find_group.py SimPlayerHandle` |
| `find_str_ref.py` | méthode qui référence une chaîne littérale |
| `json_keys.py` | clés de premier niveau de `il2cpp.json` |
| `resolve.py` | RVA → symbole le plus proche dans `names_index.tsv` |
| `build_names_index.py` | reconstruit `names_index.tsv` (~1 min, 414 k méthodes) |
| `make_asm_hooks.py` | génère `asm_hooks*.json` pour le traceur ASM |
| `_il2cpp_type_refs.py` | quelles méthodes référencent un `TypeInfo` : `python _il2cpp_type_refs.py LootBoxInfoModel` (option `--filter REGEX`) |
| `_signals_map.py` | producteurs/abonnés des signaux : scanne les `MethodInfo*` de `PostSignal<S>` / `AddSignalReceiver<S>` / `RemoveSignalReceiver<S>` (TSV) |
| `_signals_report.py` | synthèse par signal (champs + producteurs/abonnés) à partir de `_signals_map.tsv` |
| `_signals_table.py` | table Markdown des 86 signaux à partir de `_signals_report.u8.tsv` |
| `_abilities_types.py` | fige la liste LOT-04 (118 types) dans `_abilities_types.txt` |
| `_abilities_extract.py` | API (champs/offsets, méthodes) des types d'un lot |
| `_abilities_table.py` | table Markdown de la cartographie capacités |
| `_abilities_protos.py` | messages `GamePb` (champs + `FieldNumber`) |
| `_abilities_assets2.py` | inventaire des assets de capacités par signature de champ |
| `_objectives_types.py` | fige la liste LOT-05 (119 types) |
| `_objectives_extract.py` | API des types d'objectifs |
| `_objectives_table.py` / `_objectives_units.py` | tables Markdown (types, unités de graphe) |
| `_objectives_graph.py` | résumé des graphes Visual Scripting (états, transitions, unités) |
| `_objectives_assets.py` | inventaire des assets par **(fileID, GUID)** |
| `_anim_types.py` | fige la liste LOT-06 (51 types d'animation) |
| `_anim_extract.py` / `_anim_table.py` | API + table Markdown des types d'animation |
| `_audio_types.py` | fige la liste LOT-07 (79 types audio) |
| `_audio_extract.py` / `_audio_table.py` | API + table Markdown des types audio |
| `_audio_discover.py` | découverte initiale des types audio |
| `_audio_u8.py` | convertit les preuves audio UTF-16 en UTF-8 |
| `_entityconfig_types.py` | fige la liste LOT-08 (89 types) |
| `_entityconfig_extract.py` / `_entityconfig_table.py` | API + table Markdown |
| `_dis_fixed.py` | désassemblage à plage fixe (génériques) |
| `_entityconfig_u8.py` | conversions UTF-8 des preuves |
| `_fog_types.py` | fige la liste LOT-09 (33 types) |
| `_fog_extract.py` / `_fog_table.py` | API + table Markdown |
| `_fog_u8.py` | conversions UTF-8 des preuves |
| `_fog_shaders.py` | extrait l'interface des compute shaders des bundles |
| `_fog_shader_cbuffers.py` | extrait les constant buffers des compute shaders |
| `_ai_types.py` | fige la liste LOT-10 (57 types) |
| `_ai_extract.py` / `_ai_table.py` | API + table Markdown |
| `_ai_u8.py` | conversions UTF-8 des preuves |
| `_cond_types.py` | fige la liste LOT-11 (135 types) |
| `_cond_extract.py` / `_cond_table.py` | API + table Markdown |
| `_cond_u8.py` / `_cond_services_check.py` | conversions + couverture services |
| `_uivm_types.py` / `_uivm_common.py` | fige la liste LOT-12 (202 types) + découpage par type |
| `_uivm_extract.py` / `_uivm_table.py` | API + table Markdown par type |
| `_uivm_u8.py` / `_uivm_services_check.py` | conversions + couverture services |
| `_world_types.py` | fige la liste LOT-13 (13 types) |
| `_world_services_check.py` | couverture services LOT-13 |
| `_quest_types.py` | fige la liste LOT-14 (20 types) |
| `_quest_extract.py` / `_quest_services_check.py` | API + couverture services |
| `rgame_generated_inventory.py` (étendu) | annexes protos : messages + oneofs + services + infra + usage client |
| `_replay_types.py` | fige la liste LOT-16 (3 types) |
| `_replay_services_check.py` | couverture services LOT-16 |
| `_asm_types.py` | fige la liste LOT-17 (13 types uniques) |
| `_asm_services_check.py` | couverture services LOT-17 |
| `_richfx_types.py` | fige la liste LOT-18 (60 types uniques) |
| `_richfx_extract.py` / `_richfx_table.py` | API (indentation) + table |
| `_richfx_services_check.py` | couverture services LOT-18 |
| `_fixed_types.py` | fige la liste LOT-19 (17 types) |
| `_fixed_extract.py` / `_fixed_services_check.py` | API + couverture services |
| `_utils_index.txt` | index des 334 méthodes LOT-20 (RVA, nom, signature) |
| `_utils_dis1…16.u8.txt` | désassemblages de preuve LOT-20 (annotés) |
| `_utils_summarize.py` | résumé compact d'un désassemblage (annotations + appels + contrôle) |
| `_utils_callers.py` | appelants `E8` (RVA appelant → VA appelée → nom) |
| `_utils_dump_fuzzy.py` / `_utils_dump_fuzzy_raw.py` / `_utils_dump_fuzzy_refs.py` | dump typetree/brut/références des `ScriptableObject` fuzzy |
| `_utils_decode_fuzzy.py` | décodage binaire des listes sérialisées fuzzy |
| `_integ_inventory.py` | scan des usages tiers dans les assemblies de jeu |
| `_integ_methods.py` | index propre des méthodes par groupe exact (`il2cpp.json`) |
| `_integ_vadump.py` | listes de VA par catégorie (tween/bindy/tf/misc/conv) |
| `_integ_tf_sem.py` | rapport sémantique des transformeurs Bindy |
| `_integ_conv_report.py` | résumé `CanConvert`/`Convert` des convertisseurs |
| `_integ_coverage_check.py` | couverture des 38 types hors namespaces auditables |
| `_audit_prefab_scripts.py` | scan des composants posés (data + 133 bundles) → `MonoScript` → classe/assembly |
| `_lot22_report.py` | agrégat classe → assembly des composants posés |
| `_lot22_locations.py` | emplacements (bundle, GameObject) des packages surveillés |
| `_lot22_bundle_info.py` | contenu `AssetBundle.m_Container` des bundles concernés |
| `_lot22_asm_refs.py` | preuve code : types d'un assembly tiers cités par les sources de jeu |
| `_lot22_inventory.py` | inventaire final (version, #scripts, #classes posées, verdict) |
| `_lot22_whois_type.py` | homonymes : quels assemblies définissent un nom de type |
| `_lot22_magica_dump.py` | dump de la configuration sérialisée MagicaCloth2 |
| `_prefab_probe.py` | introspection d'un bundle (`BundleFile` / `SerializedFile`) |
| `_replay_cli_strings.py` | extrait les littéraux CLI de `global-metadata.dat` (preuve `-replaystartframe`/`-replayendframe`) |

`il2cpp.json` fait ~298 Mo et `names_index.tsv` ~48 Mo : ne pas les charger
entièrement dans un éditeur. `il2cpp_disasm.py` lit la base d'image dans
l'en-tête PE (ne pas coder `0x180000000` en dur) et accepte les VA du JSON.

### `asm_tool` - inspecter et réparer les DLL récupérées (Cecil)

`serveur/analysis/asm_tool` est un petit outil .NET (Mono.Cecil) pour les DLL
managées du build récupéré. Il ne remplace pas Cpp2IL : il sert à **prouver**
et **corriger** une méthode précise après une `InvalidProgramException`.

```powershell
dotnet build serveur\analysis\asm_tool\asm_tool.csproj -c Release
$tool = 'serveur\analysis\asm_tool\bin\Release\net10.0\asm_tool.dll'
dotnet $tool inventory <dossier-ou-dll> [out.tsv]
dotnet $tool dump <dll> <type-complet> <méthode>
dotnet $tool refs <dll>
dotnet $tool fix-access <entrée> <sortie>
```

Commandes de réparation (toujours sur une **copie** ou après sauvegarde) :

| Commande | Effet |
| --- | --- |
| `fix-fields` | rend publics des champs (attention : un balayage large corrompt `globalgamemanagers.assets`) |
| `fix-access` | champs/méthodes ciblés, y compris `mscorlib`/`System.*`/`Unity.*` via allowlists |
| `fix-null` | corrige les comparaisons `0`/`null` sur une référence (`ldnull`, `cgt.un`) |
| `fix-current` | remplace les appels `get_CurrentNoFlow` par `get_Current` |
| `set-local <dll> <type> <méthode> <index[,index]> <type>` | change le type d'un local (accepte les types du module et les génériques déjà référencés) |
| `stub <dll> <type> <méthode>` | remplace le corps par `ret` (pour isoler un blocage) |
| `retarget-ctor` | redirige un `newobj` de base abstraite vers le constructeur concret |
| `fix-singleton` | réécrit `get_Instance` en singleton simple |
| `nop-range <dll> <type> <méthode> <début> <fin>` | met à `nop` une plage d'offsets IL (hex) |
| `fix-await-resets` | corrige `ldc.i4.0; stfld` sur un champ struct et `ldc.i8 -1; stfld int32` |
| `fix-await-blocks` | remplace les faux blocs `NoteDecompilerIssue` autour d'un `await` par `awaiter.GetResult()` |

Les offsets changent après chaque `nop`/insertion : reprendre le `dump` après
chaque passe. Conserver les DLL d'origine dans `MainProjectBuild2_Managed_backup`
et les sauvegardes ponctuelles dans `uint32_test/`.

### `ilcheck` - vérifier la validité IL d'une DLL reconstruite

`serveur/analysis/ilcheck` force la compilation JIT de **chaque** méthode avec
le `mono.exe` de Unity 2022.3.40f1, donc avec le runtime exact du jeu. Il
rapporte les `InvalidProgramException`, `FieldAccessException` et autres
`TypeLoadException` sans lancer le jeu.

```powershell
$mono = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\MonoBleedingEdge\bin\mono.exe'
$mcs  = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\MonoBleedingEdge\lib\mono\4.5\mcs.exe'
& $mono $mcs -out:serveur\analysis\ilcheck\ilcheck.exe serveur\analysis\ilcheck\ilcheck.cs

# un type précis
& $mono serveur\analysis\ilcheck\ilcheck.exe `
  'E:\Battle Aces (Beta)\unity\MainProjectBuild2\BattleAces_Data\Managed' `
  RGame.dll RGameInit

# balayage complet, relancé automatiquement après un plantage du JIT
powershell -ExecutionPolicy Bypass -File serveur\analysis\ilcheck\scan.ps1 `
  -Assembly RGame.dll
```

Arguments : `<dossier-managed> <dll> [filtre-de-type| -] [skip] [count]`.
`scan.ps1` écrit `%TEMP%\ba_ilcheck_<dll>.txt` et saute les types qui font
planter Mono. Mesure du 26/10 et conclusion :
[`IL_MONO_LIMITES_FR.md`](IL_MONO_LIMITES_FR.md).

## 5. Frida

Les **agents** JS sont dans le dépôt :

- `frontemu/frida_hooks.js` : trace protocole / VIS / IA (`frida_trace.log`) ;
- `frontemu/frida_asm.js` : trace assembleur (`frida_asm.log`) ;
- `frontemu/asm_hooks.json` : liste des hooks ;
- `analysis/ba_exc.js` : exceptions (type, message, pile managed + native) ;
- `analysis/ba_probe.js`, `ba_result*.js`, `ba_uiscan.js`… : sondes ciblées.

Les **pilotes** Node ne sont **pas** dans le dépôt (installation lourde) :

```
C:\Users\lego37\AppData\Local\Temp\opencode\frida-install
  ba_trace.mjs, ba_trace_asm.mjs, node_modules
```

`analysis/frida_run.mjs` attache un agent à un jeu déjà lancé :

```powershell
node analysis\frida_run.mjs analysis\ba_exc.js frontemu\frida_exc.log
set BA_WAIT_MS=60000 & node analysis\frida_run.mjs analysis\ba_probe.js
```

Variables : `BA_WAIT_MS`, `BA_RUN_MS`, `BA_UNLOCK=1`, `BA_DUMP_DIR`.
Frida 17 : `script.message.connect(cb)`, `script.exports.<nom>()`,
`Stalker.follow` exige `events.call`. **Le Stalker fait planter le jeu**
(exception single-step) : préférer les hooks `Interceptor` générés par
`make_asm_hooks.py`.

**Sondes d'UI : ne pas répéter sur le retail.** Les appels IL2CPP
`FindObjectsOfType` / `FindObjectsByType` / `FindObjectsOfTypeAll` échouent en
`access violation` (`0x2a`, `0xa`, `0x8`), `GameObject.Find` retourne `null`
pour les noms testés, et les appels IL2CPP dans un hook `GameObject.SetActive`
donnent `system error`. Le détachement de ce hook a fait crasher le client :
`frida-agent.dll`, exception `0xc0000409`, offset `0xfa389d`, PID `46528`.
Les cinq sondes concernées sont archivées dans
[`_archive/2026-10-28/`](_archive/2026-10-28/README_FR.md) :
`ba_shop_hook.js`, `ba_shop_activate.js`, `ba_ui_methods.js`,
`ba_ui_find_test.js`, `ba_ui_find_names.js`. Ne pas les relancer ; les journaux
sont dans `retail/preuves/2026-10-28/frida_*.log`.

Deux exports IL2CPP sont absents du binaire retail :
`il2cpp_method_is_static` et `il2cpp_method_get_pointer`. Les helpers Frida
qui les appellent échouent avant même d'exécuter la sonde ; ce n'est pas un
problème de script.

### 5.1 Pièges des outils externes

Notes détaillées, avec les chemins des outils :

- [`Other Tools/UnityPy/README_BATTLE_ACES_FR.md`](../../../Other%20Tools/UnityPy/README_BATTLE_ACES_FR.md)
  — ne pas parcourir les 95 555 `MonoBehaviour` du bundle `2fa2…` (access
  violation), `read_typetree()` inutilisable sans type tree, crop par
  `m_RD.textureRect` ;
- [`Other Tools/AssetRipper_win_x64/README_BATTLE_ACES_FR.md`](../../../Other%20Tools/AssetRipper_win_x64/README_BATTLE_ACES_FR.md)
  — level 2 vs level 3, prefabs aplatis, absence de `.spriteatlas`, doublons
  de pages/sprites ;
- [`Other Tools/Cpp2IL-dev/README_BATTLE_ACES_FR.md`](../../../Other%20Tools/Cpp2IL-dev/README_BATTLE_ACES_FR.md)
  — corps de méthodes absents, types génériques mangles, stubs AOT ;
- [`Other Tools/README_BATTLE_ACES_FR.md`](../../../Other%20Tools/README_BATTLE_ACES_FR.md)
  — index de ces notes.

Piège PowerShell 5.1 : `python script.py > dump.json` écrit en **UTF-16LE**
avec BOM. Un `json.load(... encoding='utf-8')` échoue sur `0xff in position 0`.
Convertir après coup (détecter le BOM, décoder en UTF-16, réécrire en UTF-8)
ou utiliser `Out-File -Encoding utf8`.

## 6. Assets Unity

| Outil | Usage |
| --- | --- |
| `index_assets.py` | reconstruit `assets_map.json` (18 159 assets → bundle, ~28 s) |
| `dump_assets.py` | extrait les octets bruts d'un asset du gros bundle et liste ses chaînes |
| `dump_ftue_assets.py` | décode les ScriptableObjects FTUE dans `ftue_assets/*.json` |
| `parse_aipt.py` | `AIProfileTable` → `ai_profiles.json` |
| `hexdump_unit.py` | `UnitTable` → 64 entités nommées |
| `unity_rect_dump.py` | hiérarchie et géométrie d'un prefab/scène (UI) |
| `unity_bindy_dump.py` | liaisons Bindy d'un prefab (UI) |
| `_parse_flow_2026.py` | nœuds, arêtes et `ButtonId` du flow graph 2026 |
| `_dump_dialog_bindings.py` | liaisons Bindy des 22 dialogues secondaires |
| `_map_dialog_scripts.py` | candidats de classes C# par recouvrement de champs |
| `_count_loc_exact.py` | totaux exacts des collections de localisation |
| `loc_export.py` | exporte une, plusieurs ou les 29 collections en JSON (`--list-tables`, `--table`, `--out`) |
| `_loc_audit.py` | audite IDs, clés, orphelines et valeurs vides par table et par locale |
| `_loc_orphans.py` | classe les orphelines `en-US` en doublons d'une valeur courante et en obsolètes |
| `_check_ui_links.py` | vérifie les liens relatifs de `work/Documentation/ui_menus/` et `work/Documentation/deck_unite/` (récursif, `--root`) |
| `_check_fences.py` | vérifie la parité des fences Markdown de `Documentation/` (récursif, `--root`, défaut = treize dossiers) |
| `_ui_shader_inventory.py` | shaders UI : propriétés, mots-clés, passes, valeurs de matériaux |
| `_ui_shader_disasm.py` | passe → blob → DXBC → `.asm` annoté (`_ui_shader_asm_annotated/`, 392 fichiers) |
| `_ui_ssu_param_blobs.py` | layouts de constant buffers SSU par variante de mots-clés |
| `_ui_material_values.py` | valeurs de matériaux UI par famille (`--family`, `--index`) |
| `_ui_visual_inventory.py` | sprites, matériaux, textures et RenderTextures référencés |
| `_ui_animation_inventory.py` | `UIAnimator` (Doozy), canaux Move/Rotate/Scale/Fade, réglages |
| `_ui_showuiobject_refs.py` | qui ouvre quel `UIPrefabType` : scan des `_prefabKey: _id:` dans prefabs/scènes/assets |
| `_ui_rendertextures.py` | RenderTexture des bundles (taille, format, AA, mips, sRGB) + GUID/adresse catalogue |

`_map_dialog_scripts.py` ne donne que des **candidats** de classes, par
recouvrement de champs. Les noms racines fiables viennent de `type` dans
`_uiprefab_table.json`. Un ancien dump `_dialog_script_map_hc.json` a été
archivé le 30/10/2026 : voir
[`_archive/2026-10-30/README_FR.md`](_archive/2026-10-30/README_FR.md).

Les `m_Id` de localisation sont produits par `DistributedUIDGenerator`
(12 bits de séquence, 10 bits de machine) : ce ne sont **pas** des hashes de
clé et ils ne sont pas inversibles. Pour retrouver un ancien libellé, partir
de la valeur localisée (`_loc_orphans.py`), pas de l'ID. L'export complet est
`_loc_all.json` (29 collections, 1 503 clés) ; le rapport d'orphelines est
`_loc_orphans.json` (83 : 80 obsolètes, 3 doublons).

Pour la pile UI (canvas, prefabs, Bindy, flow graph), le mode d'emploi
détaillé est dans
[`ui_menus/10_outils.md`](../../Documentation/ui_menus/10_outils.md).

Les ScriptableObjects sont **sans type tree** (build IL2CPP) :
`read_typetree()` ne marche pas, on lit les octets bruts et on décode à la main.
Les tables suivent le format `int32 count`, puis par élément `int32 key` + champs.

### Rendu HDRP (29/10/2026)

| Outil | Usage |
| --- | --- |
| `render_remap.py` | remappe les references de scripts HDRP/Core/VFX retail vers les paquets 17.6 (applique : 1 874 refs / 302 fichiers) |
| `shader_remap.py` | remappe les materiaux des copies exportees `HDRP/Lit`, `HDRP/Unlit`, `HDRP/Decal` vers les shaders du paquet (applique : 225 materiaux) |
| `hdrp_material_fix.py` | duplique `_MainTex` en `_BaseColorMap` et remappe les familles `SG_ArmyColor*` vers `HDRP/Lit` (applique : 229 materiaux) |
| `material_inventory.py` | inventaire materiaux / shaders / textures |
| `material_props_by_shader.py` | proprietes texture/couleur/float par famille de shader d'origine |
| `fix_volume_params.py` | ajoute les initialiseurs de champs `VolumeParameter` manquants des scripts retail decompiles (applique : 137 champs / 42 fichiers) |

Sondes editeur associees : `Assets/App/Editor/VolumeAudit.cs` (liste les
`VolumeComponent` dont un champ est nul) et `SceneProbe3D.cs` (rend un prefab
3D dans un PNG). Sauvegardes : `E:\BattleAces_shader_remap_backup`,
`E:\BattleAces_hdrp_mat_backup`, `E:\BattleAces_richfx_backup`.

## 7. Replays et GameData

| Outil | Usage |
| --- | --- |
| `dec_replay.py` | `.rep` (deflate brut) → `game_pb.Replay` |
| `insp_replay.py` | GlobalConfig, MapConfig, `initial_actions`, frames |
| `dump_armies.py` | armées / decks / entitlements du GameData servi |
| `list_replays.py` | liste les replays avec build, carte, date |
| `replay_launch.py` | lance un `.rep` en jeu (patch Frida, voir README « Replays ») |
| `insp_own_replay.py` | compare un replay maison au GameData témoin |
| `frontemu/replay_dec.py` | `build_game_data()` : construit le GameData servi |

Les dumps de `frontemu/gamedata_dumps/` sont la mémoire des parties testées
(nom = `NN_AAAAMMJJ-HHMMSS_modeX.json`). `diff_gamedata.py` les compare.

## 8. Protocole

- `proto_inventory.py` régénère `proto_inventory.md` + `.tsv` : chaque champ des
  enveloppes, traité ou non par FrontEmu, et la réponse émise.
- `extract_protos*.py` : extraction des `.proto` depuis le binaire (versions
  successives ; garder la dernière qui a produit `frontemu/proto/`).
- `frontemu/proto/` = schémas de référence ; `frontemu/gen/` = code Python
  généré. Ne pas éditer `gen/` à la main : régénérer avec `grpc_tools.protoc`.

### gRPC, DLL natives et flux

| Outil | Usage | Exemple |
| --- | --- | --- |
| `grpc_dll_probe.py` | version `grpcsharp_version_string`, exports, options de canal, racines de compilation, SHA-256 et timestamp PE d'une ou plusieurs DLL | `python grpc_dll_probe.py <dll> [<dll> ...]` |
| `gameassembly_grpc_strings.py` | chaînes gRPC de `GameAssembly.dll` (options réellement présentes, DLL managées) | `python gameassembly_grpc_strings.py` |
| `log_streams.py` | compte les flux bidi simultanés dans `front_emu.log` et signale les périodes ≥ seuil | `python log_streams.py front_emu.log --start-line 262447 --limit 8` |
| `log_message_sizes.py` | taille texte des messages entrants/sortants, avec marge par rapport à une limite | `python log_message_sizes.py front_emu.log --start-line 262447` |
| `grpc_pool_probe.py` | reproduit la saturation du pool (serveur isolé) ou vérifie un serveur déjà lancé (`--attach`) | `python grpc_pool_probe.py --workers 8 --expect blocked` |

`grpc_dll_probe.py` nécessite `pefile`. `log_message_sizes.py` mesure la
**représentation texte** du message, un majorant de la taille binaire : c'est
suffisant pour vérifier qu'on reste loin des limites.

`grpc_pool_probe.py` lance son propre serveur sur des ports libres à partir de
`10161`/`10162` et nettoie les processus à la fin. En mode `--attach`, il vise
un serveur existant et **ajoute** des `FrontConnection` : ne pas l'utiliser sur
un serveur de production.

Résultats et interprétation :

- [`GRPC_CSHARP_EXT_FR.md`](GRPC_CSHARP_EXT_FR.md) — DLL retail et reconstruite ;
- [`FRONTEMU_POOL_THREADS_FR.md`](FRONTEMU_POOL_THREADS_FR.md) — défaut du pool
  et validation ;
- [`ECHECS_GRPC_FR.md`](ECHECS_GRPC_FR.md) — pistes écartées.

## 9. Captures et preuves visuelles

### Outils de démarrage

Les chemins de cette section sont relatifs à la racine `work/`.

- `demarrage/outils/capture_ecran.ps1` : capture PNG de tout l'écran virtuel ;
- `demarrage/outils/watch_log.ps1` : copie horodatée d'un journal Unity sans
  timestamps ;
- `demarrage/README_FR.md` : dossier de référence du démarrage retail ;
- `demarrage/preuves/AAAA-MM-JJ/` : journaux, captures et statuts datés.

Les preuves de démarrage ne vont pas dans `analysis/` : elles sont regroupées
par date dans `demarrage/preuves/`.

Les captures de référence doivent vivre dans `analysis/` (pas seulement dans
`%TEMP%`), avec un nom explicite :

| Fichier | Contenu |
| --- | --- |
| `cold_flags15.png` | menu complet après `--feature-flags 15` (3 tuiles + panneau droit + SAISON 0) |
| `ftue1_retail.png` | didacticiel 1 avec les valeurs retail (0/0, chrono 3600 s) |
| `ftue1_placed.png` | carte « W » posée, objectif de construction |
| `ftue2_ingame.png` | didacticiel 2 avec 400/400 et chrono 3600 s |
| `ftue2_space.png` | barre de renseignements après `key SPACE post` |

Règle : une capture qui sert de preuve dans le README est copiée dans
`analysis/` et référencée par son nom. Les captures intermédiaires
(`ftue1_after_click.png`, `ftue2_now.png`…) peuvent rester dans `%TEMP%` ou
être archivées.

## 10. Archivage (ne rien détruire)

**Critères.** Un fichier peut être archivé s'il est :

- une sonde `find_*` / `scan_*` / `tmp_*` dont la question est résolue ;
- un dump `d_*.txt` ou `il_*.txt` remplacé par une version plus récente ;
- un journal ancien (`main_project_*.log`, `asm*_fix*.log`) sans valeur de
  comparaison ;
- une capture intermédiaire ou un doublon.

**Procédure.**

```powershell
$d = "serveur\analysis\_archive\2026-10-24"
New-Item -ItemType Directory -Force $d | Out-Null
Move-Item serveur\analysis\tmp_exemple.py $d\
```

1. créer `analysis/_archive/AAAA-MM-JJ/` (date de l'archivage) ;
2. déplacer, **garder le nom d'origine** ;
3. ajouter une ligne dans `analysis/_archive/README_FR.md` : fichier, raison,
   date, et ce qu'il faudrait pour le réutiliser ;
4. si le README ou un autre outil le référençait, mettre le lien à jour.

Exemple récent : `_archive/2026-10-28/` contient les cinq sondes Frida d'UI
abandonnées (voir [`_archive/2026-10-28/README_FR.md`](_archive/2026-10-28/README_FR.md)).
Elles ne sont plus dans `analysis/` et ne doivent pas être relancées.

**À ne jamais archiver sans vérifier :** `paths.py`, `autotest.py`,
`launch_test.ps1`, `il2cpp_disasm.py`, `frida_common.mjs`, `frida_run.mjs`,
`names_index.tsv`, `assets_map.json`, `ai_profiles.json`, `ftue_assets/`,
`proto_inventory.*`, les captures de référence ci-dessus.

## 11. Dette connue / candidats à l'archive

Ces ensembles sont volumineux et largement historiques. Ils ne gênent pas le
fonctionnement, mais ils peuvent être déplacés par lots lors d'un rangement :

- `d_*.txt` (~90 dumps de désassemblage) : preuves de l'enquête IL2CPP ;
- `il_cpp2il_patched2*.txt` : neuf variantes du même dump, garder la dernière ;
- `find_*.py`, `scan_*.py`, `tmp_*.py` : sondes ponctuelles ;
- `ba_*.js` (sauf `ba_exc.js`, encore utilisé par `frida_run.mjs`) : sondes ;
- `main_project_*.log`, `asm*_fix*.log`, `stage_fields_noengine.log` :
  journaux d'itérations anciennes ;
- `qa_*.png` : captures de la campagne QA du 20-21/10, à garder si le README
  les cite.

Avant tout déplacement massif : `git status` doit être propre pour distinguer
les fichiers suivis des fichiers non suivis, et `check_paths.py --strict` doit
rester silencieux après l'opération.
