# `grpc_csharp_ext.dll` — analyse du client retail

Dernière mise à jour : 29/10/2026.

> But : identifier la version de gRPC embarquée dans le client retail
> `Battle Aces (Beta) - free`, vérifier les options de canal réellement
> présentes et décider si un écart avec le serveur Python peut expliquer les
> problèmes observés avec FrontEmu. **Conclusion courte : non.** L'écart de
> version est réel (`17.0.0` côté client, gRPC Python `1.84.0` côté serveur)
> mais aucun défaut de protocole n'a été mesuré ; le défaut concret est le
> dimensionnement du pool de threads de FrontEmu, traité dans
> [`FRONTEMU_POOL_THREADS_FR.md`](FRONTEMU_POOL_THREADS_FR.md).

## 1. Échantillons analysés

| Build | Fichier | Taille | SHA-256 | Timestamp PE |
| --- | --- | ---: | --- | --- |
| retail `- free` | `Battle Aces_Data/Plugins/x86_64/grpc_csharp_ext.dll` | `10 248 192` | `ddc0e268e9ab7288197fe7841d8abc5d4b9831e737d9cf4628270312300b1a41` | `1623136871` (2021-06-08 07:21 UTC) |
| reconstruit (`MainProjectBuild2`) | `BattleAces_Data/Plugins/x86_64/grpc_csharp_ext.dll` | `12 684 056` | `4151229b6e31dae91d459be70655417dd18e6b0869c9a72fef08a5bb28d980b8` | `1673297022` (2023-01-09 20:43 UTC) |

Les deux DLL sont des DLL natives x64 (`subsystem 2`, image base
`0x180000000`, linker `14.0`). Aucun fichier du jeu n'a été modifié : la sonde
lit les en-têtes PE et les chaînes, rien de plus.

## 2. Version embarquée

L'export `grpcsharp_version_string` est une chaîne de thunks `jmp rel32` qui
aboutit à `lea rax,[rip+x] ; ret`. La fonction a été confirmée dans Ghidra
12.1.4 : son pseudo-code se réduit à `return "17.0.0";` (respectivement
`24.0.0`). En suivant les thunks :

| DLL | RVA de l'export | Chaîne renvoyée |
| --- | ---: | --- |
| retail | `0x2e28f` | `17.0.0` |
| reconstruit | `0x2aecd` | `24.0.0` |

Correspondance avec les versions amont (fichiers `src/core/lib/surface/version.cc`
et `src/csharp/build/dependencies.props`) :

| Version native | Version gRPC | Grpc.Core | Remarque |
| --- | --- | --- | --- |
| `16.0.0` | `v1.38.0` / `v1.38.1` | `2.38.0` / `2.38.1` | version stable |
| **`17.0.0`** | **master entre `v1.38` et `v1.39`** | **non publiée** | build CI du 08/06/2021 |
| `18.0.0` | `v1.39.0` / `v1.39.1` | `2.39.0` / `2.39.1` | version stable |
| `24.0.0` | `v1.46.0` / `v1.46.1` | `2.46.0` / `2.46.1` | build reconstruit |

`17.0.0` n'est donc **pas** une version stable publiée : c'est un build master
intermédiaire, ce qui explique qu'on ne la trouve pas dans les releases. La
phrase de version (`guadalupe_river_park_conservancy`) est identique dans
`v1.38.0`, `v1.39.0` et ce build ; elle ne permet pas de trancher plus finement.

## 3. Exports et options de canal

Les deux DLL exposent **104 exports**, dont **98 `grpcsharp_*`**, avec les mêmes
noms. Les chemins de compilation sont proches mais **distincts** :

```text
retail     : T:\src\github\grpc\workspace_csharp_ext_windows_x64
reconstruit: T:\altsrc\github\grpc\workspace_csharp_ext_windows_x64
```

Ce ne sont donc pas deux copies du même build : le retail vient d'un arbre
`src`, le reconstruit d'un arbre `altsrc`. Cela confirme deux compilations
séparées, pas une simple différence de version d'en-tête.

Les options de canal suivantes sont présentes dans les deux binaires (mêmes
noms, offsets différents) :

```text
grpc.max_receive_message_length          grpc.keepalive_time_ms
grpc.max_send_message_length             grpc.keepalive_timeout_ms
grpc.initial_reconnect_backoff_ms        grpc.keepalive_permit_without_calls
grpc.max_reconnect_backoff_ms            grpc.http2.max_pings_without_data
grpc.enable_retries                      grpc.http2.min_ping_interval_without_data_ms
grpc.service_config_disable_resolution   grpc.default_compression_algorithm
grpc.use_local_subchannel_pool           grpc.default_compression_level
grpc.ssl_target_name_override            grpc.compression_enabled_algorithms_bitset
grpc.default_authority
```

`grpc.http2.min_time_between_pings_ms` est absente des deux : c'est l'ancien
nom, remplacé par `min_ping_interval_without_data_ms`. Cela ne prouve pas que
le client utilise l'une ou l'autre.

Point important : **la présence d'une option dans la DLL ne signifie pas que le
client la passe**. `GameAssembly.dll` (il2cpp retail, `121 248 256` octets) ne
contient que huit chaînes liées à gRPC :

```text
grpc_csharp_ext
grpc_csharp_ext.x86
grpc_csharp_ext.x64
grpc_csharp_ext.x64.dll
.grpc_csharp_ext.arm64
grpc_csharp_ext.x86.dll
Grpc.Core.Api.dll
Grpc.Core.dll
```

Aucune option `grpc.*`, aucun `max_receive_message_length` personnalisé, aucune
version `Grpc.Core, Version=…` exploitable. Le client utilise donc les valeurs
par défaut de Grpc.Core, pas un réglage caché.

## 4. Limites de messages

Côté client, la limite de réception par défaut de Grpc.Core est de **4 Mio** ;
côté serveur, FrontEmu configure **64 Mio** en réception et en émission.

Mesure sur le run retail du 28/10 (`front_emu.log`, à partir de la ligne
`262447`) avec [`log_message_sizes.py`](log_message_sizes.py) :

```text
messages : entrant=4101 sortant=177
entrant (client -> serveur) : max=14836 octets
sortant (serveur -> client) : max=40930 octets
maximum global : 40930 octets, soit 0.98 % de la limite 4194304
marge : facteur 102
```

Il s'agit de la **représentation texte** du message, qui est plus grosse que
l'encodage binaire (noms de champs, espaces, ponctuation). Le message réel sur
le fil est donc plus petit encore. Les plus gros messages sont `joined_game`
(≈ 40,9 ko de texte) et `login_response` (≈ 32 ko) ; les messages de partie
`player_input` restent autour de 15 ko au maximum.

Conclusion : les limites de taille ne sont pas en cause, avec une marge de
deux ordres de grandeur.

## 5. Ce que cela implique pour FrontEmu

1. **Le protocole est compatible.** Un client gRPC core de 2021 parle HTTP/2 à
   un serveur Python `1.84.0` sans erreur de protocole : les flux bidi
   fonctionnent, les messages passent, les fermetures sont propres.
2. **Ne pas ajouter de keepalive agressif.** Le client ancien peut avoir
   `grpc.http2.max_pings_without_data=2` ; un serveur qui pingue trop souvent
   provoquerait `GOAWAY too_many_pings`. Aucun `GOAWAY` ni `RST_STREAM` n'a été
   observé dans les journaux ; il n'y a donc aucune raison de toucher à ces
   réglages.
3. **Ne pas remplacer la DLL retail par celle du build reconstruit.** La DLL
   `24.0.0` est plus récente, mais le client retail charge la sienne et les
   builds du jeu ne doivent pas être modifiés. Une DLL différente ne prouverait
   rien sur le client réel.
4. **Le défaut réel est ailleurs.** Le pool gRPC de FrontEmu utilisait huit
   threads pour des flux qui en occupent un chacun pendant toute leur durée.
   C'est reproduit et corrigé dans la copie ; voir
   [`FRONTEMU_POOL_THREADS_FR.md`](FRONTEMU_POOL_THREADS_FR.md).

## 6. Reproduire

```powershell
$py = 'C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe'
$retail = 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\grpc_csharp_ext.dll'
$rebuild = 'E:\Battle Aces (Beta)\unity\MainProjectBuild2\BattleAces_Data\Plugins\x86_64\grpc_csharp_ext.dll'

& $py 'E:\Battle Aces (Beta)\work\serveur\analysis\grpc_dll_probe.py' $retail $rebuild

& $py 'E:\Battle Aces (Beta)\work\serveur\analysis\gameassembly_grpc_strings.py'

& $py 'E:\Battle Aces (Beta)\work\serveur\analysis\log_message_sizes.py' `
    'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' --start-line 262447
```

`grpc_dll_probe.py` nécessite `pefile` dans le Python 3.11 utilisé.

## 7. Limites de cette analyse

- La version est déduite de la chaîne `grpcsharp_version_string` et de la
  correspondance amont, pas d'un identifiant de build ni des symboles PDB
  (absents).
- Aucune capture réseau n'a été faite : on ne voit pas les réglages effectifs
  du canal, seulement les options disponibles dans la DLL et l'absence de
  réglage personnalisé dans `GameAssembly.dll`.
- Les options de compression sont présentes dans la DLL mais leur usage réel
  n'a pas été mesuré. Aucun échec de compression n'apparaît dans les journaux.
- Le run mesuré est mono-client. La charge 2v2 à quatre clients n'a pas été
  exécutée sur une seule machine ; le dimensionnement du pool est vérifié
  synthétiquement (voir la fiche dédiée).
