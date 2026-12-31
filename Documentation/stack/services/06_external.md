# 06 — External (services tiers, contrat backend)

## Rôle

Service **backend** d'intégration de services tiers (plateformes, conformité,
partenaires). Le **client ne l'ouvre pas**.

## Cartographie

| Élément | VA |
|---|---|
| `ExternalService.get_Descriptor` | `0x1838535E0` |
| `ExternalService.BindService` | `0x1838536A0` |
| `ExternalService.ExternalService` | `0x1838538F0` |
| `ExternalPb.*` | messages |

## Flux

```text
client --(Front)--> backend --(External)--> services tiers
```

Aucun canal client → External (prouvé : pas de `NewServiceClient`).

## Dépendances

- `ExternalPb` (annexe
  [`../../reseau_et_steam/rgame_generated/annexes/ExternalPb.md`](../../reseau_et_steam/rgame_generated/annexes/ExternalPb.md)).
- Backend.

## Points d'entrée

| Objectif | Où |
|---|---|
| Servir un message tiers | FrontEmu (`process_front`) |
| Ajouter un contrat | `ExternalPb` |

## Contraintes

- Les URL/clés des services tiers ne sont pas dans le client.
- Un échec externe remonte comme `Error` dans la réponse Front.

## Exemples techniques

```text
// la requête utile est dans l'enveloppe Front, pas dans un canal dédié
FrontServerConsumer { message_context {} <champ externe> }
```

## Recette

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\Documentation\reseau_et_steam\services\*.md' `
  -Pattern 'external'
```

## Limites

Contrats seuls ; aucun serveur tiers n'est livré.