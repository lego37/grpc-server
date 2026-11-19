# 09 — Échecs, faux diagnostics et pièges

Dernière mise à jour : 30/10/2026.

Cette fiche garde la trace de ce qui **n'a pas fonctionné**, pour éviter de
refaire les mêmes essais. Elle distingue les erreurs réelles des messages
bénins.

## 1. Tableau de diagnostic rapide

| Symptôme | Cause probable | Correctif | Statut |
|---|---|---|---|
| `access violation` en lisant un gros bundle | lecture UnityPy de 95 555 `MonoBehaviour` d'un coup | cibler par container / `PathID` | contourné |
| `FindObjectsOfType` / `GameObject.Find` renvoient `null` | pointeurs IL2CPP invalides sous Frida | ne pas sonder l'UI par Frida | abandonné |
| `access violation` en hookant `SetActive` | hook sur une méthode IL2CPP instable | ne pas hooker l'UI | abandonné |
| `unable to find export 'il2cpp_method_is_static'` | export absent de `GameAssembly.dll` | utiliser les adresses du dump, pas ces helpers | contourné |
| `Show UI Object*.asset` de 404 octets en 2022 | export incomplet | lire l'export 2026 | corrigé |
| `UIPoolManager.asset` de 404 octets | export incomplet | lire le bundle ou 2026 | corrigé |
| aucun `.spriteatlas` dans l'export | AssetRipper n'exporte pas l'objet `SpriteAtlas` | lire le bundle `2fa2…` avec `_extract_spriteatlas.py` | compris |
| crop d'atlas décalé, bande voisine | `atlasRectOffset` pris pour `textureRect` | utiliser `m_RD.textureRect` | corrigé |
| `.meta` d'une page d'atlas ne liste qu'un sprite | comportement normal de l'importeur | lire les `Sprite` `.asset` séparés | compris |
| identité `lego37` au lieu de `ilego37` | registre Steam détourné par SmartSteamEmu | remettre les DLL Valve | corrigé |
| `SteamAPI_Init` échoue | DLL Steam remplacée / App ID non forcé | relancer le relais, vérifier `steam_api64_o.dll` | corrigé |
| le client ignore le port de `gameconfig-client.toml` | `-frontoverride` prioritaire | mettre le port dans `-frontoverride` | connu |
| le client envoie un ticket malgré `bypass_steam_auth=true` | le build continue l'authentification | ne pas compter sur ce flag | connu |
| clavier synthétique sans effet | entrées du retail non injectables ainsi | piloter à la souris | connu |
| écran `World*` invisible | cockpit absent | repli `UIMenuCanvas` | connu |
| `MainMenu` absent du flow graph | nœud sans `ShowUIObject` | affichage par `UIMenuController` | compris |
| `PlayMainScreen` semble être le menu | écran hérité non référencé | utiliser `MainMenu` | compris |
| `UnicodeDecodeError: 0xff in position 0` sur un dump JSON | `>` PowerShell écrit en UTF-16LE | convertir en UTF-8 avant `json.load` | corrigé |
| `-1684978658` pris pour `ItemPreviewerVM` | le nom du GameObject `CosmeticItemPreview` trompe | c'est `CosmeticItemPreviewVM` (`Category`, `CosmeticItemName`, `HasVideo`…) | corrigé |

## 2. Sondes Frida sur l'UI retail

### 2.1 Ce qui a été tenté

| Sonde | Objectif | Résultat |
|---|---|---|
| `ba_ui_find_names.js` | retrouver les `GameObject` par nom (`MainMenu`, `Canvas`, etc.) | tous les `Find` retournent `null`, puis `access violation` |
| `ba_ui_find_test.js` | tester `FindObjectOfType`, `FindObjectsOfType`, `Resources.FindObjectsOfTypeAll` | `access violation` à `0x8`, `0xa`, `0x2a` |
| `ba_ui_methods.js` | lister les méthodes UI disponibles | 88 méthodes, 24 `Find*`, mais les appels échouent |
| `ba_shop_activate.js` | parcourir la hiérarchie pour trouver `Shop` | `access violation` pendant le scan |
| `ba_shop_hook.js` | hooker `SetActive` pour observer les ouvertures | hook installé, aucun événement utile |

Journaux : `retail/preuves/2026-10-28/frida_ui_find_names.log`,
`frida_ui_find_test.log`, `frida_ui_methods.log`, `frida_shop_activate.log`,
`frida_shop_hook*.log`.

### 2.2 Pourquoi cela échoue

Les messages montrent deux problèmes distincts :

1. **Exports IL2CPP manquants** :
   `unable to find export 'il2cpp_method_is_static'` et
   `unable to find export 'il2cpp_method_get_pointer'`. Les helpers Frida
   classiques ne sont pas disponibles dans ce `GameAssembly.dll`.
2. **Pointeurs invalides** : même en récupérant les `MethodInfo`, les appels
   `Find*` déréférencent des adresses invalides (`0x8`, `0xa`, `0x2a`). Le
   runtime IL2CPP ne se laisse pas piloter comme un Mono classique.

Un hook `SetActive` s'installe, mais ne produit aucun événement observable ;
le détachement du script peut laisser le processus dans un état instable.

### 2.3 Décision

**Ne plus sonder l'UI retail par Frida.** Les informations d'UI viennent des
assets (prefabs, scènes, flow graph) et du désassemblage statique. Les sondes
Frida restent utiles pour le réseau et le protocole, pas pour la hiérarchie
Unity.

## 3. UnityPy et les gros bundles

`2fa2b6e70fed51f3d26c422052c7443a.bundle` contient :

- 1 103 702 661 octets ;
- 265 728 objets ;
- 95 555 `MonoBehaviour` ;
- 1 720 entrées `container`.

Une lecture de tous les `MonoBehaviour` avec UnityPy provoque :

```text
access violation
exit=-1073741819
```

Ce n'est pas un bug du bundle : c'est une limite de mémoire/pointeurs de
l'extraction en masse. La bonne méthode :

1. lire le catalogue ou les `container` ;
2. filtrer par nom de `GameObject` ou par type ;
3. charger uniquement les objets utiles ;
4. exporter en JSON/YAML par petits lots.

Les scripts `_dump_*` et `_peek_*` de `serveur/analysis/` suivent cette règle.

## 4. L'export 2022 est incomplet

L'export `ripped_2022_3_40f1` est la référence pour les prefabs et les scènes,
mais plusieurs assets de configuration sont des **stubs de 404 octets** :

| Asset | Taille 2022 | Conséquence |
|---|---:|---|
| `Show UI Object*.asset` | 404 | aucun `NodeName`, `ShowUIObject`, `references` |
| `UIPoolManager.asset` | 404 | aucune information de pool |
| `Play Sound*.asset` | 404 | aucun `_audioKey` |

L'export `ripped_2026_2_0_0` contient les mêmes assets avec les champs
complets. C'est pour cela que la documentation mélange :

- **2022** pour les prefabs, les scènes et les `fileID` de scripts ;
- **2026** pour les `Show UI Object`, `Play Sound`, `UIPoolManager` et les
  champs de contrôleurs.

Ne pas conclure « le champ n'existe pas » à partir d'un fichier de 404 octets :
vérifier la taille et l'export 2026.

## 5. SmartSteamEmu et l'identité Steam

SmartSteamEmu a été utilisé au début pour lancer le build sans vrai Steam.
Il a détourné le registre Steam :

- l'identité affichée est devenue `lego37` / `76561200028960933` au lieu de
  `ilego37` / `76561198090297144` ;
- le menu affichait une fausse identité.

Correctif : remettre les DLL Valve dans
`HKCU\Software\Valve\Steam\ActiveProcess`, puis utiliser le vrai Steam avec
l'App ID `480` forcé et le relais `steam_api64.dll`. SmartSteamEmu n'est plus
utilisé.

Détail dans `demarrage/04_pannes_et_pieges_FR.md`.

## 6. Le clavier synthétique

Les tentatives d'injection clavier (SendInput, keybd_event, outils de
macro) n'ont pas d'effet sur le retail : le jeu ne reçoit pas les touches
comme prévu. La navigation a donc été testée **à la souris uniquement**.

Conséquence pour la recette : ne pas documenter un raccourci clavier comme
« testé » s'il n'a pas été validé à la souris. Les raccourcis du jeu
(`Cancel`, hotkeys) restent documentés par les assets, pas par un test
d'entrée synthétique.

## 7. Le cockpit absent

`CockpitScene.asset` référence la scène
`b0e7222a4cba37e4db5597f48c5ec133`. Ce GUID n'est :

- ni dans le catalogue (`_catalog_guid_addr.tsv`) ;
- ni dans l'export 2026 ;
- ni dans les containers de bundles.

Sans entrée de catalogue, `Addressables` ne peut pas le charger : c'est la
preuve décisive. **Ne pas** chercher ce GUID dans les bundles : ils ne
stockent ni GUID ni nom d'asset (seulement des `path_id`), un scan n'y prouve
rien — l'erreur a déjà été payée sur `_Hologram_Noise`
([`../LEDGER/02`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)).

Le cockpit n'est donc pas chargé. `MenuSceneManager.GetWorldUIRoot` retombe
sur `GetCanvasRoot(CanvasType.Menu)`, c'est-à-dire `UIMenuCanvas`.

Ne pas passer du temps à chercher cette scène : elle n'est pas nécessaire
pour reconstruire les menus de ce build. Les écrans `World*` atterrissent
tous dans `UIMenuCanvas`.

## 8. `MainMenu` n'est pas dans le flow graph

Le nœud `MainMenu` du `GlobalMenuFlowGraph` a :

```yaml
ShowUIObject: []
```

Il ne contient aucune instruction d'affichage. Le menu principal est instancié
par `UIMenuController.UpdateVisibility(true)` → `_showMainMenu.Show(_pool)`.

Conséquence : une reconstruction qui ne branche que le flow graph n'affichera
**jamais** le menu principal. Il faut d'abord afficher `MainMenu`, puis
activer la navigation.

## 9. `PlayMainScreen` n'est pas le menu principal

`PlayMainScreen.prefab` (id `15`) contient `UIPlayMainScreen` (classe vide) et
un `PlayScreenVM` dont `_playButton` est nul. Il n'est référencé :

- par aucun `ShowUIObject` du flow graph ;
- par aucun autre prefab ;
- que par `UIPrefabTable` et lui-même.

C'est un écran hérité ou alternatif. Ne pas l'utiliser comme menu principal
pour ce build. Le menu réel est `MainMenu` (id `1`).

## 10. Le pool modal n'a qu'un objet

`UIObjectModalPool` garde un seul `_modalObject`. Si une deuxième modale est
demandée alors qu'une première est active :

- la première est remplacée ou masquée ;
- `Release` doit être appelé pour libérer la référence.

C'est un comportement **normal**, pas un bug. Une reconstruction qui empile
plusieurs modales simultanément ne sera pas fidèle.

## 11. Pièges de GUID et de chemins

| Piège | Exemple | Conséquence |
|---|---|---|
| GUID racine ≠ GUID catalogue | `UIPrefabTable` `3d2f…` vs `bbb7…` | asset « introuvable » |
| chemin catalogue ≠ chemin d'export | `CockpitScene` `Configs/` absent | faux « asset manquant » |
| adresse logique ≠ chemin fichier 2026 | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_HCPurchaseDialog.prefab` | prefab « introuvable » alors qu'il est aplati à la racine `Assets` |
| GUID de collection ≠ GUID de fichier | `Menu` `2a07…` vs `35e6…` | confusion table/référence |
| GUID de police ≠ GUID de prefab | `Tomorrow-Bold` `33ec…` vs `4b6e…` | police remplacée par erreur |

Règle : utiliser l'adresse ou la table pour le retail ; le GUID racine ne
vaut qu'à l'intérieur de l'export.

## 12. Pièges de localization

- Les prefabs exportés contiennent des libellés `[PH] ...` (placeholder). Ce
  ne sont **pas** les textes finaux : le retail les remplace par les tables de
  localisation.
- Certaines locales sont vides (`m_TableData: []`) : le jeu retombe sur
  l'anglais. Ce n'est pas un bug d'export.
- Ne pas coder `[PH] QUIT` comme texte final : utiliser la clé de la table
  (`GlobalUI/Quit`, etc.).
- Les arguments sont numérotés (`Arg1`, `Arg2`) et injectés par Bindy.

## 13. Faux diagnostics bénins

| Message | Réalité |
|---|---|
| `The referenced script (Unknown) ... missing` | placeholders UI du build, sans effet sur le menu |
| `FinalizeLoginResponse delayed due to not meeting criteria` | attente interne avant le profil ; attendre `Login successful!` |
| `Find(...) = null` pour tous les noms | normal : les objets sont dans la scène additive, pas dans `level0` |
| `SetActive` hook installé sans événement | le hook ne prouve pas que l'UI n'est pas active |
| `m_IsActive: 0` dans un prefab | état sérialisé, pas état runtime |
| `CockpitScene` introuvable | normal, scène absente du build |
| `_bindings: []` sur la racine d'un dialogue | les liaisons sont souvent sur les enfants (`31`, `88`) ; lire tout le prefab |
| `PostGame_LootBoxEarnedDialog.prefab` sans VM de loot box | le nom est trompeur ; la racine est `PostGameLevelUpNoticeVM` (`75`) |

Les pièges propres aux 22 dialogues secondaires — auto-référence de `71`,
clé de suite `36` portée par `109`, coquilles sans bindings — sont détaillés
dans [15_dialogues_secondaires.md](15_dialogues_secondaires.md) § 11.

## 14. La reconstruction Unity 6 n'est pas une preuve

Le projet Unity 6 du dépôt (`MenuController`, `ScreenCatalog`) est une
**reconstruction** :

- il ne contient pas le code retail ;
- il ne prouve pas l'architecture d'origine ;
- il peut diverger sur les canvas, les pools et les liaisons.

Il sert à tester des idées et à visualiser. Toute affirmation sur le retail
doit venir d'un asset 2022/2026, d'un dump ou d'un désassemblage.

## 15. Règles pour la suite

1. Vérifier la **taille** d'un asset avant de conclure qu'un champ manque.
2. Utiliser l'export 2026 pour les `Show UI Object`, `Play Sound` et les
   champs de contrôleurs.
3. Ne pas sonder l'UI retail par Frida.
4. Ne pas lire un gros bundle en entier.
5. Ne pas confondre GUID racine et GUID catalogue.
6. Ne pas prendre `m_IsActive` pour l'état runtime.
7. Ne pas utiliser `PlayMainScreen` comme menu principal.
8. Ne pas oublier que le cockpit est absent.
9. Ne pas modifier les builds du jeu ni `prompt_en_cours.txt`.
10. Documenter chaque échec au lieu de le repousser.

## 16. Redirection PowerShell et encodage des dumps JSON

`unity_bindy_dump.py --json > dump.json` fonctionne, mais PowerShell 5.1
écrit la redirection en **UTF-16LE** avec BOM. Un `json.load(open(...,
encoding='utf-8'))` échoue alors sur `0xff in position 0`, et le dump paraît
illisible alors qu'il est complet.

Correctif appliqué aux trois dumps de la fiche 14 : détecter le BOM, décoder
en UTF-16, réécrire en UTF-8 sans BOM.

```python
raw = open(path, 'rb').read()
text = raw.decode('utf-16') if raw[:2] in (b'\xff\xfe', b'\xfe\xff') else raw.decode('utf-8-sig')
open(path, 'w', encoding='utf-8', newline='\n').write(text)
```

Les tailles publiées sont celles des fichiers **après** conversion. Ne pas
les comparer aux tailles UTF-16 affichées par `Get-Item` avant conversion.

Voir [10_outils.md](10_outils.md) pour les outils qui ont remplacé les
sondes abandonnées.
