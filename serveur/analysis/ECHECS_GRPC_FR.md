# Échecs et fausses pistes — gRPC et FrontEmu

Dernière mise à jour : 29/10/2026.

> Ce fichier garde la trace des hypothèses testées qui **n'expliquent pas** les
> problèmes observés, pour ne pas les rejouer. Le défaut retenu est le pool de
> threads ; il est documenté dans
> [`FRONTEMU_POOL_THREADS_FR.md`](FRONTEMU_POOL_THREADS_FR.md). L'analyse de la
> DLL est dans [`GRPC_CSHARP_EXT_FR.md`](GRPC_CSHARP_EXT_FR.md).

## 1. Tableau des pistes

| Piste | Test | Résultat | Statut |
| --- | --- | --- | --- |
| Écart de version gRPC `17.0.0` client / `1.84.0` serveur | flux bidi réels, journaux, exports | aucun échec de protocole | **écarté** |
| Limite de taille des messages | mesure des messages du run | max ≈ 40,9 ko de texte pour 4 Mio | **écarté** |
| Keepalive trop agressif / `GOAWAY too_many_pings` | recherche dans les journaux | aucun `GOAWAY`, aucun `too_many_pings` | **écarté** (mais risque si on ajoute du keepalive) |
| Compression incompatible | journaux, options des DLL | aucune erreur de compression | **non démontré** |
| TLS / `default_authority` | connexion locale en clair | login et parties OK | **écarté** |
| Options de canal cachées dans `GameAssembly.dll` | extraction des chaînes | 8 chaînes seulement, aucune option `grpc.*` | **écarté** |
| Pool de threads saturé | sonde 8 flux + client réel | `DEADLINE_EXCEEDED` reproduit, corrigé | **confirmé** |
| `RpcError` vide = vraie erreur | comparaison avec le journal client | fermeture normale initiée par le client | **faux positif** |
| Remplacer la DLL retail par la `24.0.0` | analyse des deux DLL | change le build, ne prouve rien | **refusé** |
| Mettre à jour `grpcio` côté serveur | analyse | aucun défaut de protocole à corriger | **non nécessaire** |
| `update_deck` ignoré, cosmétiques sans réponse | journaux | comportement métier, pas transport | **hors gRPC** |

## 2. Détail des pistes écartées

### 2.1 « Le client est trop vieux pour le serveur »

Le client retail embarque gRPC core `17.0.0` (build master de juin 2021,
entre `v1.38` et `v1.39`) ; le serveur utilise `grpcio 1.84.0`. L'écart est
réel, mais :

- les flux bidi `FrontConnection`, `DiscoveryConnection` et `GameConnection`
  fonctionnent ;
- aucun message d'erreur de protocole n'apparaît ;
- les tailles de message sont très inférieures aux limites ;
- HTTP/2 est un standard, pas un protocole propriétaire versionné.

Un client plus ancien peut manquer de fonctionnalités récentes, mais rien dans
les journaux ne montre un désaccord de protocole. **La version n'est pas la
cause du blocage.** La correspondance complète est dans
[`GRPC_CSHARP_EXT_FR.md`](GRPC_CSHARP_EXT_FR.md).

### 2.2 « Les messages sont trop gros »

Les limites sont de 4 Mio côté client (valeur par défaut de Grpc.Core) et
64 Mio côté serveur. La mesure du run du 28/10 donne :

```text
entrant : max 14 836 octets (texte)
sortant : max 40 930 octets (texte)
maximum global : 0,98 % de la limite de 4 Mio (facteur 102)
```

La représentation texte est plus grosse que l'encodage binaire ; le message
réel est donc encore plus petit. Aucun `RESOURCE_EXHAUSTED` n'apparaît.
**Piste écartée.**

### 2.3 « Le keepalive fait tomber la connexion »

Aucun `GOAWAY`, aucun `RST_STREAM`, aucun `too_many_pings`,
`ENHANCE_YOUR_CALM` ou `stream removed` dans les journaux du serveur ou du
client. Les fermetures observées sont des `Cancelled` initiés par le client à
la fin de la partie ou à la fermeture du jeu.

Cette piste est écartée **pour l'état actuel**, mais elle reste un risque si
on modifie le serveur : un client ancien peut avoir
`grpc.http2.max_pings_without_data=2`. Ajouter un keepalive agressif « pour
éviter les coupures » provoquerait précisément `GOAWAY too_many_pings`. Ne pas
le faire sans mesure.

### 2.4 « La compression négociée est incompatible »

Les options `grpc.default_compression_algorithm`,
`grpc.default_compression_level` et
`grpc.compression_enabled_algorithms_bitset` sont présentes dans les deux DLL.
Aucune erreur de compression n'apparaît dans les journaux. On ne peut pas
affirmer que la compression est utilisée ou non : le sujet n'a pas été
instrumenté. **Non démontré, laissé tel quel.** Ce n'est pas une piste de
correction tant qu'aucun symptôme ne l'implique.

### 2.5 « Il faut TLS ou une autorité par défaut »

La connexion locale fonctionne en clair, sans TLS, avec l'adresse
`127.0.0.1`. `grpc.default_authority` et `grpc.ssl_target_name_override` sont
présents dans la DLL mais rien n'indique qu'ils soient nécessaires. Le login,
la création de partie et le jeu fonctionnent sans y toucher. **Piste
écartée.**

### 2.6 « Le client passe des options cachées »

`GameAssembly.dll` ne contient que huit chaînes liées à gRPC :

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

Aucune option `grpc.*`, aucun `max_receive_message_length` personnalisé,
aucune version `Grpc.Core, Version=…`. Le client utilise les valeurs par
défaut. **Piste écartée.**

### 2.7 « `RpcError` vide = erreur inconnue »

Le journal de la copie affiche parfois :

```text
--- GameConnection : flux entrant ferme (RpcError: )
```

C'est une **fermeture normale initiée par le client**. Le journal client dit
explicitement :

```text
[game] ProcessResponseStreamAsync: Caught RpcException - Cancelled.
       Probably client initiated.
```

Le code de FrontEmu traite déjà ce cas sans le confondre avec une erreur : il
teste `e.code()` quand il existe, sinon il affiche le type et le message. Un
`RpcError` vide n'est pas un code d'erreur gRPC ; c'est l'absence de statut
détaillé sur une annulation locale. **Faux positif.**

### 2.8 « Remplacer la DLL retail par la `24.0.0` »

La DLL du build reconstruit est plus récente (`24.0.0`, gRPC `v1.46`,
Grpc.Core `2.46.x`) et nettement plus grosse (`12,7 Mo` contre `10,2 Mo`).
La copier dans le build retail :

- modifie un build du jeu, ce qui est hors consigne ;
- ne prouve rien sur le client réel, qui continuerait à charger sa DLL ;
- masquerait un éventuel défaut de compatibilité au lieu de le comprendre.

**Refusé.** Les deux DLL ont les mêmes 104 exports et les mêmes options ; la
différence de version n'explique pas le blocage observé.

### 2.9 « Mettre à jour `grpcio` »

Le serveur utilise déjà `grpcio 1.84.0`, une version récente. Aucun défaut de
protocole n'a été identifié. Une montée de version ajouterait un risque de
régression sans cible précise. **Non nécessaire.**

## 3. Ce qui n'est pas un problème gRPC

Ces avertissements existent dans les journaux mais relèvent du comportement
métier ou de clients de test, pas du transport :

| Message | Interprétation |
| --- | --- |
| `update_deck recu (ignore)` | le serveur ne réimplémente pas la mise à jour de deck ; le client continue |
| `save_cosmetic_loadout_request` sans réponse | cosmétiques non implémentés (pas d'`EntitlementCache`) |
| `tutorial part complete : partie inconnue ()` | message d'un client de test sans partie associée |
| `!! aucun deck annonce au login` | surtout des clients de test ; le retail annonce son deck |
| `Failed Allocations` dans `Player.log` | statistiques Unity à l'arrêt, pas un crash |

Ne pas les mélanger avec le pool de threads : ils ne provoquent ni
`DEADLINE_EXCEEDED` ni blocage de connexion. Les échecs retail non gRPC
(clavier, Frida, boutique) sont dans
[`retail/08_echecs_et_pieges_FR.md`](../../Documentation/reseau_et_steam/09_echecs_et_pieges.md).

## 4. Limites (registre : ../../Documentation/LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../../Documentation/LEDGER/04_points_ouverts.md).



- **2v2 réel à quatre clients** : impossible sur une seule machine. La
  saturation est prouvée avec huit flux synthétiques et un client réel plus
  cinq flux de test ; le calcul 4 × 3 = 12 justifie `--workers 32`.
- **Arrêt `Ctrl+C` de la copie** : le code existe, mais le test live a utilisé
  `Stop-Process` (fenêtre cachée). À valider dans une console interactive.
- **Compression** : usage réel non instrumenté.
- **QG qui ne se pose jamais à la première partie** : point ouvert du
  `README_FR.md` de FrontEmu, non reproduit lors du retail du 28/10. Ce n'est
  pas un problème gRPC ; ne pas l'attribuer au pool.

## 5. Leçon retenue

Pour un serveur gRPC Python **synchrone**, il faut compter les **flux**, pas
les requêtes : chaque flux bidi immobilise un thread tant qu'il vit. Un pool
dimensionné pour le mono-client peut être plein dès le premier salon LAN.
Surveiller `streams.active` / `streams.peak` dans `/status` et lire
l'avertissement `!! pool gRPC plein` avant de chercher une cause protocolaire.
