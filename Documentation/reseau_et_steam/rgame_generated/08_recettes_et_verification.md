# 08 — Recettes et vérification

**Rôle** : donner les procédures reproductibles pour régénérer l'inventaire,
vérifier un message, décoder une trame, reconstruire un `.proto` et contrôler
la documentation avant de la livrer. Toutes les commandes sont prévues pour
Windows + PowerShell, depuis `E:\Battle Aces (Beta)\work`.

**Prérequis** : Python 3.11 (`py -3.11`), le dossier
`DiffableCs/RGame.Generated`, et `serveur/analysis/proto` pour les
descripteurs récupérés.

---

## 1. Régénérer l'inventaire

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
py -3.11 rgame_generated_inventory.py
```

Options :

| Option | Défaut | Rôle |
|---|---|---|
| `--out` | `Documentation/reseau_et_steam/preuves/2026-10-31/rgame_generated` | dossier des preuves |
| `--markdown` | `Documentation/reseau_et_steam/rgame_generated/annexes` | dossier des annexes |
| `--date` | `2026-10-31` | date affichée dans les annexes |

Sorties attendues :

| Fichier | Contenu |
|---|---|
| `inventory.json` | messages, champs, enums, services |
| `champs.tsv` | un champ par ligne |
| `messages.tsv` | un message par ligne, avec appariement |
| `enums.tsv` | une valeur d'énumération par ligne |
| `services.tsv` | un RPC par ligne |
| `rapport.txt` | compteurs, messages sans descripteur, anomalies |

Contrôle rapide :

```powershell
py -3.11 -c "import json; i=json.load(open(r'Documentation/reseau_et_steam/preuves/2026-10-31/rgame_generated/inventory.json',encoding='utf-8')); print(len(i['messages']), len(i['enums']), len(i['services']))"
```

Attendu : `596 81 11`.

Le script ne devine **jamais** un descripteur manquant : il marque le message
`matched: false`, le liste dans `rapport.txt` et l'annote `†` dans les annexes.
Ne pas « corriger » ce rapport à la main.

## 2. Vérifier un message

### 2.1 Lire le C#

Prenons `GamePb.JoinGame` :

```powershell
Get-Content 'DiffableCs\RGame.Generated\GamePb\JoinGame.cs' -TotalCount 80
```

Chercher les constantes :

```csharp
public const int GameHandleFieldNumber = 1;
public const int SpectatorFieldNumber = 2;
public const int CurrentGameFrameFieldNumber = 3;
public const int ReconnectingFieldNumber = 4;
public const int SpectatePlayerHandleFieldNumber = 5;
public const int SpectatePlayerIsFriendFieldNumber = 6;
```

Puis les propriétés et leurs types. Le C# prouve le numéro et le type ; il ne
prouve pas le nom snake_case.

### 2.2 Comparer au descripteur

```powershell
Select-String -Path 'serveur\analysis\proto\game_messages_pb.recovered.proto' -Pattern 'message JoinGame' -Context 0,12
```

Vérifier :

- le numéro de chaque champ ;
- le type proto (`sint32`, `uint64`, `bytes`, message) ;
- le label (`optional`, `repeated`, `map`) ;
- l'appartenance à un `oneof` ;
- le nom snake_case.

Si le descripteur manque, le message est dans la liste des 56 : voir
[`07_messages_sans_descripteur.md`](07_messages_sans_descripteur.md).

### 2.3 Vérifier l'inventaire

```powershell
py -3.11 -c "import json; i=json.load(open(r'Documentation/reseau_et_steam/preuves/2026-10-31/rgame_generated/inventory.json',encoding='utf-8')); m=[x for x in i['messages'] if x['namespace']=='GamePb' and x['name']=='JoinGame'][0]; [print(f['number'], f['cs_name'], f['cs_type'], f['proto_type'], f['label'], f['oneof']) for f in m['fields']]"
```

Attendu : six champs, tags 1–6, `proto_type` non vide, `oneof` vide.

### 2.4 Vérifier un `oneof`

Un `oneof` C# se reconnaît à :

- un champ `OneofCase` ;
- un enum imbriqué `XxxOneofCase` ;
- un champ privé `_oneofCase`.

Les champs d'un `oneof` ne peuvent jamais coexister sur le fil. Un décodeur
qui lit deux cas dans le même message doit garder le dernier (protobuf
`oneof` = last one wins).

### 2.5 Vérifier un enum

```powershell
py -3.11 -c "import json; i=json.load(open(r'Documentation/reseau_et_steam/preuves/2026-10-31/rgame_generated/inventory.json',encoding='utf-8')); e=[x for x in i['enums'] if x['name']=='GameMode'][0]; [print(v['number'], v['name']) for v in e['values']]"
```

Comparer **par numéro**. Les libellés C# peuvent avoir perdu le préfixe proto
(`Mode1V1` au lieu de `GAME_MODE_1V1`).

## 3. Décoder une trame de jeu

### 3.1 Rappel du format

```text
GameClientConsumer.input_actions_encoded (10)
  └─ InputActionsEncoded.input_actions (bytes)
       └─ GamePb.InputActions (protobuf brut)
```

`input_actions` n'est **pas** gzippé. `JoinedGame.game_data_encoded`, lui, est
du **gzip de `GamePb.GameData`**.

### 3.2 Décodeur protobuf minimal

Sans dépendance, pour inspecter une trame :

```python
import struct

def read_varint(b, i):
    v = 0
    shift = 0
    while True:
        x = b[i]
        i += 1
        v |= (x & 0x7f) << shift
        if not (x & 0x80):
            return v, i
        shift += 7

def fields(b):
    i = 0
    while i < len(b):
        key, i = read_varint(b, i)
        tag, wt = key >> 3, key & 7
        if wt == 0:
            v, i = read_varint(b, i)
        elif wt == 1:
            v = struct.unpack_from('<Q', b, i)[0]; i += 8
        elif wt == 2:
            n, i = read_varint(b, i)
            v = b[i:i+n]; i += n
        elif wt == 5:
            v = struct.unpack_from('<I', b, i)[0]; i += 4
        else:
            raise ValueError(f'wire type {wt} non supporté')
        yield tag, wt, v

# input_actions = bytes bruts d'un InputActionsEncoded
for tag, wt, v in fields(input_actions):
    print(tag, wt, v if wt != 2 else v.hex())
```

Attendu pour `InputActions` :

| Tag | Contenu |
|---:|---|
| 1 | `game_frame` (varint) |
| 2 | `debug_frames_per_second` (varint) |
| 3 | `debug_game_time_step_ms` (varint) |
| 4 | `debug_game_speed` (32 bits, float) |
| 5 | `debug_system_checksum_mismatches` (répété) |
| 6 | `player_input_actions` (message) |
| 7 | `spectator_count` (varint) |

Le champ 4 doit être décodé comme un `float` (`struct.unpack('<f', ...)`), pas
comme un entier.

### 3.3 Décoder `game_data_encoded`

```python
import gzip
from google.protobuf import json_format
# GameData doit être compilé depuis un .proto reconstruit
gd = GamePb.GameData()
gd.ParseFromString(gzip.decompress(joined_game.game_data_encoded))
print(json_format.MessageToDict(gd, preserving_proto_field_name=True))
```

Sans `.proto` compilé, utiliser le décodeur minimal : `GameData` a deux champs,
`game_config` (1, message) et `initial_actions` (2, message répété).

### 3.4 Vérifier une trame

| Contrôle | Attendu |
|---|---|
| `game_frame` | croissant, sans trou |
| `debug_frames_per_second` | 20 |
| `debug_game_time_step_ms` | 50 |
| `debug_game_speed` | `1.0` |
| `player_input_actions` | un élément par joueur actif |
| `spectator_count` | 0 ou plus |

Une trame sans `debug_game_speed` est invalide pour la présentation.

## 4. Reconstruire un `.proto`

### 4.1 Depuis le C#

1. Créer un message par classe `IMessage<T>`.
2. Pour chaque constante `XxxFieldNumber`, écrire
   `type nom = numéro;`.
3. Traduire les types C# (`uint` → `uint32`, `ByteString` → `bytes`,
   `RepeatedField<T>` → `repeated T`, `MapField<K,V>` → `map<K,V>`).
4. Regrouper les champs qui partagent le même `OneofCase` dans un `oneof`.
5. Conserver les trous de numérotation.
6. Ne pas mettre `optional` si le champ est singulier proto3.

### 4.2 Depuis un descripteur

Si le `.recovered.proto` existe, il est prioritaire pour les **noms** et les
packages. Vérifier quand même les numéros contre le C# : un descripteur
récupéré peut être partiel.

### 4.3 Règles

- Ne jamais réutiliser un numéro retiré.
- Ne jamais changer le type d'un champ existant.
- Un `oneof` ne peut pas contenir `repeated` ni `map`.
- Les noms de messages doivent rester identiques au C#.
- Les noms de champs peuvent être dérivés ; les marquer `†`.

Les `.recovered.proto` affichent `optional` sur des scalaires singuliers
(`JoinGame.spectator`, tag 2) alors que le C# correspondant n'expose ni
`HasSpectator` ni `ClearSpectator`. Traiter ce mot comme un label de lecture,
pas comme la preuve d'une présence explicite (`proto3 optional`). Pour le
transport, seuls le numéro et le type engagent le fil.

### 4.4 Vérification de compatibilité

```powershell
protoc --descriptor_set_out=test.pb --include_imports reconstructed.proto
py -3.11 -c "from google.protobuf import descriptor_pb2; d=descriptor_pb2.FileDescriptorSet(); d.ParseFromString(open('test.pb','rb').read()); print(len(d.file))"
```

Puis comparer les numéros avec `inventory.json`. Un champ manquant ou un
numéro différent est une erreur de reconstruction.

## 5. Vérifier la documentation

### 5.1 Encodage

Les fichiers doivent être en UTF-8 sans BOM. PowerShell affiche souvent
l'UTF-8 comme du mojibake : vérifier avec Python, pas avec `Get-Content`.

```powershell
py -3.11 -c "import pathlib; [print(p, p.read_bytes()[:3]) for p in pathlib.Path(r'Documentation/reseau_et_steam/rgame_generated').glob('*.md')]"
```

Attendu : pas de `b'\xef\xbb\xbf'`.

### 5.2 Liens internes

```powershell
py -3.11 -c "import pathlib,re; root=pathlib.Path(r'Documentation/reseau_et_steam'); bad=[]; [bad.append((str(p),m)) for p in root.rglob('*.md') for m in re.findall(r'\]\(([^)#]+)',p.read_text(encoding='utf-8')) if not m.startswith(('http','#')) and not (p.parent/m).exists()]; print('\n'.join(f'{a} -> {b}' for a,b in bad) or 'OK')"
```

Attendu : `OK`. Les liens vers `annexes/` doivent exister.

### 5.3 Chiffres

| Fiche | Chiffre attendu |
|---|---|
| `README.md` | 816 fichiers, 596 messages, 81 enums, 11 services, 540 appariés, 56 sans descripteur |
| `01_modele_des_echanges.md` | 32 + 32 cas front, 8 + 10 cas jeu |
| `02_front.md` | 32 cas entrant, 32 cas sortant |
| `03_game.md` | 8 cas entrant, 10 cas sortant |
| `annexes/index_messages.md` | 596 lignes de message |
| `annexes/index_enums.md` | 81 énumérations |
| `annexes/index_services.md` | 11 services |

Vérifier avec :

```powershell
py -3.11 -c "import json; i=json.load(open(r'Documentation/reseau_et_steam/preuves/2026-10-31/rgame_generated/inventory.json',encoding='utf-8')); print('messages',len(i['messages']),'enums',len(i['enums']),'services',len(i['services']),'matched',sum(1 for m in i['messages'] if m['matched']))"
```

### 5.4 Absence de placeholders

Chercher les marqueurs réels, en excluant cette fiche (qui cite les motifs) et
les `Xxx` de convention :

```powershell
Get-ChildItem 'Documentation\reseau_et_steam\rgame_generated\*.md' |
  Where-Object Name -ne '08_recettes_et_verification.md' |
  Select-String -Pattern 'TODO|TBD|placeholder|compléter'
```

Attendu : aucun résultat. Les `Xxx` de `XxxFieldNumber`, `XxxServerConsumer` et
`DebugXxxCommand` sont des conventions de nommage, pas des placeholders.

### 5.5 Cohérence des renvois

Vérifier que chaque fiche référencée depuis `README.md` existe, et que
`Documentation/RGame/04_reseau_front_et_game.md` renvoie bien vers
`rgame_generated/README.md`.

## 6. Vérifier une capture

### 6.1 Capture gRPC

Les captures `h2_dumps` contiennent des trames HTTP/2 en clair. Pour une
trame de jeu :

1. repérer le chemin `/game_pb.GameService/GameConnection` ;
2. lire les messages `GameClientConsumer` ;
3. pour chaque `input_actions_encoded` (10), décoder `InputActionsEncoded` ;
4. vérifier `debug_game_speed = 1.0`.

Ne pas confondre les captures de login debug (`76561198000000000`, sans
ticket) avec un login Steam réel (`76561198090297144`, ticket de 234 octets).

### 6.2 Journal FrontEmu

Chercher les lignes de trame et de join :

```powershell
Select-String -Path 'serveur\frontemu_correction_test\*.log' -Pattern 'input_actions|joined_game|game_started|debug_game_speed'
```

Un `joined_game` sans `game_data_encoded` explique un chargement infini. Un
`debug_game_speed` à `0` explique des animations figées.

### 6.3 Reproductibilité

Pour rejouer une partie :

1. partir d'un `GameData` valide (replay `.rep` ou configuration locale) ;
2. démarrer le serveur sur le port attendu ;
3. laisser le client ouvrir `FrontConnection` puis `GameConnection` ;
4. envoyer `connect_response`, `joined_game`, `game_started` ;
5. envoyer les trames à 20 Hz avec `debug_game_speed = 1.0` ;
6. vérifier les checksums et la fin de partie.

## 7. Ajouter un message ou un champ

1. Modifier le `.proto` de référence ou le code C#.
2. Régénérer l'inventaire.
3. Vérifier que `rapport.txt` ne signale pas de message non apparié.
4. Mettre à jour l'annexe du namespace.
5. Mettre à jour la fiche thématique (`01`–`07`).
6. Vérifier les liens et les chiffres.
7. Ne pas commiter : le dépôt peut contenir des modifications préexistantes.

## 8. Dépannage

| Symptôme | Cause probable | Action |
|---|---|---|
| `MESSAGE SANS PROTO` dans `rapport.txt` | message sans descripteur | vérifier `07_messages_sans_descripteur.md` |
| `0` champ | message vide | normal pour un marqueur |
| `proto_file` à `null` (`matched: false`) | descripteur manquant | marquer `†` |
| numéro différent du C# | descripteur partiel | le C# fait foi |
| `invalid wire type` | gzip sur `input_actions` | envoyer le protobuf brut |
| `NullReferenceException` dans `GlobalConfig` | `GameData` vide | fournir un `GameData` complet |
| chargement infini | `game_data_encoded` absent | l'envoyer, gzippé |
| animations figées | `debug_game_speed` absent | envoyer `1.0` |
| lien mort | fichier renommé | corriger le renvoi |
| mojibake | affichage PowerShell | vérifier en Python |

## 9. Checklist finale

- [ ] `inventory.json` contient 596 messages, 81 enums, 11 services.
- [ ] 540 messages appariés, 56 sans descripteur.
- [ ] Les 18 annexes sont générées.
- [ ] Les fiches `01`–`08` existent et se renvoient entre elles.
- [ ] Les chiffres de `README.md` sont à jour (8 + 10 pour le jeu,
      32 + 32 pour le front).
- [ ] Aucun `TODO`, `TBD` ou placeholder.
- [ ] Tous les fichiers sont en UTF-8 sans BOM.
- [ ] Aucun lien interne mort.
- [ ] Rien n'a été commité.
- [ ] Le FrontEmu de travail `serveur/frontemu/` n'a pas été modifié ; les
      améliorations restent dans la copie `serveur/frontemu_correction_test/`.

## 10. Limites

- Le décodeur minimal ne gère pas les groupes obsolètes (wire types 3 et 4) ;
  aucun descripteur récupéré n'en déclare et aucun des 56 messages sans
  descripteur n'est transporté par une enveloppe.
- Les captures `h2_dumps` sont des logins debug, pas des sessions Steam
  réelles.
- La reconstruction d'un `.proto` ne prouve pas les noms proto exacts des 56
  messages sans descripteur.
- Les tests multi-clients existants utilisent des identités imposées par le
  serveur ; ils ne valident pas deux comptes Steam réels.
