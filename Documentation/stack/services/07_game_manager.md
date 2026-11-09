# 07 — GameManager (allocation de partie, contrat backend)

## Rôle

Service **backend** qui alloue les serveurs de partie (machines, ports,
instances) et renvoie au client de quoi se connecter.

## Cartographie

| Élément | VA |
|---|---|
| `GameManagerService.get_Descriptor` | `0x183835DB0` |
| `GameManagerService.BindService` | `0x183835E70` |
| `GameManagerService.GameManagerService` | `0x1838360C0` |
| `GameManagerPb.*` | messages |

## Flux

```text
client --(Front)--> backend --(GameManager)--> allocation
client <--(Front)-- backend <--(GameManager)-- adresse/port de partie
client --(Game)--> serveur de partie alloué
```

Le client reçoit l'adresse via `GameConnectionInfo` (dans `create_game_response`
ou `joined_game`).

## Dépendances

- `GameManagerPb` (annexe
  [`../../reseau_et_steam/rgame_generated/annexes/GameManagerPb.md`](../../reseau_et_steam/rgame_generated/annexes/GameManagerPb.md)).
- Backend.

## Points d'entrée

| Objectif | Où |
|---|---|
| Servir une adresse de partie | FrontEmu (`game_connection_info`) |
| Changer le port | `front_emu.py --game-port` |
| Intercepter | `tap.py` |

## Contraintes

- `GameConnectionInfo` doit être **complet** (sinon `NullReferenceException`) ;
  `ProtocolUtil.CreateInvalidGameConnectionInfo()` donne la forme attendue.
- L'adresse annoncée doit être joignable (LAN : `--game-address`).

## Exemples techniques

```csharp
// client : lit l'adresse allouée
var info = GameServerIntegration.CurrentConnectionInfo;  // 0x18092CEE0
```

## Recette

```powershell
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' |
  Select-String 'create_game_response|joined_game|GameConnection'
```

## Limites

Aucune allocation réelle : FrontEmu réutilise le même port pour front et partie.