# 06 — Journaux et preuves

Dernière mise à jour : 28/10/2026.

Cette fiche dit **où sont les journaux**, **ce qu'ils prouvent** et **comment
les conserver** sans recopier de secrets.

## 1. Arborescence des preuves

```text
work/demarrage/
├─ README_FR.md
├─ 01_pile_et_versions_FR.md
├─ 02_chronologie_FR.md
├─ 03_contrats_front_FR.md
├─ 04_pannes_et_pieges_FR.md
├─ 05_lancement_et_diagnostic_FR.md
├─ 06_journaux_et_preuves_FR.md
├─ 07_outils_FR.md
├─ 08_etat_et_reste_a_faire_FR.md
├─ outils/
│  ├─ capture_ecran.ps1
│  └─ watch_log.ps1
└─ preuves/
   └─ 2026-10-28/
      ├─ accueil_retail_20261028_1947.png
      ├─ accueil_retail_copie_10151_20261028.png
      ├─ ba_retail_20261028.log
      ├─ ba_retail_copie_10151_20261028.log
      ├─ front_session_270_20261028.log
      ├─ relais_steam_extrait_20261028.log
      └─ statut_frontemu_correction_test_10151.json
```

## 2. Où sont les journaux

| Journal | Chemin | Contenu | Remarque |
| --- | --- | --- | --- |
| `Player.log` | `C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\Player.log` | point de vue Unity : moteur, Steam, assets, front, login | écrasé à chaque lancement |
| journal client nommé | `%TEMP%\ba_retail.log` | même contenu, conservé pour un lancement | passé via `-logFile` |
| journal client copie | `%TEMP%\ba_retail_copie.log` | lancement sur `10151` | même format |
| relais Steam | `E:\Battle Aces (Beta)\relay\state\steam_api64_relay.log` | appels Steam, `SteamAPI_Init`, rich presence | horodaté à la ms |
| FrontEmu original | `E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log` | tout le protocole gRPC | ~49 Mo, plusieurs jours, sans date |
| FrontEmu copie | `E:\Battle Aces (Beta)\work\serveur\frontemu_correction_test\front_emu.log` | protocole + tests + session live | rotation 5 Mo |
| sortie copie | `...\frontemu_correction_test\stdout_copie.log` | démarrage, statut HTTP, arrêt | contient aussi les tests |
| erreurs copie | `...\frontemu_correction_test\stderr_copie.log` | erreurs gRPC éventuelles | vide le 28/10 |
| statut copie | `...\demarrage\preuves\2026-10-28\statut_frontemu_correction_test_10151.json` | sessions, salons, état de partie | capturé avant arrêt |

`Player.log` ne doit pas être confondu avec le journal du client Unity 6
(`E:\BattleAcesPlayer\...`) : ce sont deux builds différents.

## 3. Inventaire des preuves du 28/10

| Fichier | Octets | SHA-256 | Ce qu'il prouve |
| --- | ---: | --- | --- |
| `accueil_retail_20261028_1947.png` | 5 094 654 | `96866CDFF54B6E289DDA5297902090BEAB53D32837BF5EF322E8D6EAE4BA78DE` | menu retail avec `ilego37` |
| `accueil_retail_copie_10151_20261028.png` | 4 646 602 | `37D67BDF6D705F1C8AED35F12645B0F45653E6DC428C87F5C8BA3E699AF9BABF` | menu via la copie sur `10151` |
| `ba_retail_20261028.log` | 19 804 | `85AE9F210B7BAC221F91B1D2F18597250EF7D1A4DD2156F45FDFA3C3F0DCBA6D` | démarrage complet + arrêt du client retail |
| `ba_retail_copie_10151_20261028.log` | 18 620 | `58C55A90955E763DEF97590296B25A4CE36CE414B282F8469139B1C249BFA1C0` | démarrage via la copie |
| `front_session_270_20261028.log` | 2 626 | `64C972A23EDB87CBE2EA536F721E0E900945E9B763CF764094EA59D453A52E01` | échanges front du login, ticket masqué |
| `relais_steam_extrait_20261028.log` | 2 163 | `862B771349543AC1521EA21C3D0AD934DBF63CCAE6E42B36B83C72C4EA88E34C` | Steam réel + `AtMainMenu` |
| `statut_frontemu_correction_test_10151.json` | 846 | `AD57EB21B28B43AEC0669C6AD58EF803E52F5849275E590822B72DAA3CE97D6A` | état HTTP de la copie avant arrêt |

Ces empreintes correspondent aux fichiers présents dans
`preuves/2026-10-28/` au 28/10/2026. Si un fichier est modifié, son empreinte
change : recalculer avec `Get-FileHash`.

Le statut `statut_frontemu_correction_test_10151.json` a été capturé **après** le test
`smoke_lan.py --externe` : `expected_humans: 2` est un reste de ce test, pas
la session retail. Les sessions front sont à `0` parce que le client retail
avait déjà été fermé.

## 4. Lignes clés de `Player.log` (lancement retail)

Les numéros de ligne correspondent à la copie
`ba_retail_20261028.log` (462 lignes). Ils peuvent varier sur un autre
lancement ; se fier au contenu.

| Ligne | Contenu |
| ---: | --- |
| L2 | `Initialize engine version: 2022.3.40f1 (cbdda657d2f0)` |
| L11 | `Build Version: 37822` |
| L12–14 | `Steam Initialized!` + `ilego37` + `76561198090297144` |
| L17 | `RGameInit:SubsystemRegistration time: 0,252s` |
| L46 | locale `English (United States)(en-US)` |
| L49 | synchronisation Tailored UX à `19:46:22` |
| L65 | `RGameInit:Start time: 13,119s` |
| L66–67 | `loaded x86_64/simulation`, `loaded x86_64/aiprogram` |
| L72 | front `127.0.0.1:10148` chargé |
| L82 | `Connecting to: 127.0.0.1:10148 Service: front` |
| L86 | `FinalizeLoginResponse delayed` (bénin) |
| L88 | `FinalizeLoginResponse Login successful!` |
| L92 | API front `1`, client `40` |
| L93 | build `37822` accepté |
| L94 | API de jeu `32` |
| L100+ | arrêt / statistiques mémoire, pas le démarrage |

## 5. Lignes clés du relais

```text
2026-10-28 19:46:21.538 [info] battle-aces relay Steam proxy starting
2026-10-28 19:46:21.543 [info] original DLL loaded: ...\steam_api64_o.dll (1064/1064 exports resolved)
2026-10-28 19:46:21.546 [info] SteamAPI app id forced to 480
2026-10-28 19:46:21.686 [info] SteamAPI_Init -> true
2026-10-28 19:46:41.559 [info] SetRichPresence("game_status", "AtMainMenu")
```

L'extrait conservé ne contient que les lignes `[info]` de démarrage et de
passage au menu. Le journal complet contient aussi des appels `GetFriendPersonaName`
et des identifiants d'amis : ne pas le publier tel quel.

## 6. Lignes clés du front

```text
[19:46:39] === FrontConnection ouverte  (peer=ipv4:127.0.0.1:35116#7)
[19:46:40] <<< steam_login_request { ... steam_auth_ticket: "<masqué>" ... }
[19:46:40]     login STEAM : name='ilego37' steam_id=76561198090297144 ticket=234 octets
[19:46:40]     game_api_version annoncee par le client : major=32
[19:46:40]     build du client : 37822
[19:46:40] >>> message_context { } login_response { ... }
[19:46:40] >>> message_context { } version_response { ... }
[19:46:41] <<< get_game_versions { }
[19:46:41] >>> message_context { } get_game_versions_response { game_versions { major: 32 } }
```

L'extrait `front_session_270_20261028.log` a été filtré :

- seulement les lignes `19:46:39` à `19:46:41` de la session 270 ;
- ticket remplacé par `<masqué>` ;
- corps tronqués à 260 caractères.

Le journal original, lui, contient le ticket complet et les decks : il ne doit
pas être copié dans un document public.

## 7. Recalculer les empreintes

```powershell
$ev = 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28'
Get-ChildItem $ev -File | Sort-Object Name | ForEach-Object {
    $h = (Get-FileHash $_.FullName -Algorithm SHA256).Hash
    [pscustomobject]@{ Name = $_.Name; Bytes = $_.Length; SHA256 = $h }
}
```

## 8. Extraire une chronologie

### Front

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python front_timeline.py --sessions
python front_timeline.py --startup --session 270
python front_timeline.py --types --session 270
```

### Journal front compact

```powershell
python log_timeline.py ..\frontemu\front_emu.log 19:46 19:47
```

`log_timeline.py` affiche une ligne par message, sans le corps protobuf.

### Journal client

`Player.log` n'a pas d'heures. Pour une chronologie, utiliser
`watch_log.ps1` (voir [`07_outils_FR.md`](07_outils_FR.md)) ou corréler avec
le relais.

## 9. Ce qu'il ne faut pas prendre pour une preuve

| Fichier | Pourquoi |
| --- | --- |
| `Battle Aces_Data\Plugins\x86_64\cream_api.log` | date du 03/11/2025, ancien chemin `D:/...` |
| `config.xml` | reste SmartSteamEmu, `ManualSteamId 76561198000000000` |
| `SmartSteamEmu\SmartSteamEmu.ini` | configuration d'un émulateur abandonné |
| lignes `front_emu.log` sans date | deux jours peuvent avoir les mêmes heures |
| `Player.log` courant | écrasé par le dernier lancement (parfois Unity 6) |
| capture d'un autre client | le build Unity 6 n'est pas le retail |

## 10. Règles de conservation

- Une preuve = un fichier nommé avec la date et, si utile, le port.
- Copier les journaux **avant** de relancer le client.
- Ne pas modifier un fichier de preuve : en créer un nouveau.
- Ne pas copier le ticket Steam, les jetons ou la liste d'amis.
- Indiquer dans le nom du fichier s'il s'agit d'un extrait
  (`extrait`) ou d'un journal complet.
- Pour un extrait, mettre un en-tête avec la source, la sélection et les
  transformations (masquage, troncature).

## 11. Vérification rapide d'une preuve

```powershell
$ev = 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28'

# Le menu est-il prouvé côté client ?
Select-String -Path "$ev\relais_steam_extrait_20261028.log" -Pattern 'AtMainMenu'

# Le login est-il prouvé côté serveur ?
Select-String -Path "$ev\front_session_270_20261028.log" -Pattern 'Login successful|login_response|get_game_versions_response'

# Le build et l'identité sont-ils ceux attendus ?
Select-String -Path "$ev\ba_retail_20261028.log" -Pattern 'Build Version|Steam Client Name|Steam Client Id|Game server of major'
```
