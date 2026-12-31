# 12 — Données statiques (GameData, GameConfig, tables)

## Rôle

Décrire les données qui définissent une partie et le contenu : `GameData`
(envoyé au client), `GameConfig` (protobuf), flatbuffers de simulation, tables
`StaticTables` et assets `ScriptableObject`.

## Cartographie

| Élément | Forme | Source |
|---|---|---|
| `joined_game.game_data_encoded` | gzip(`GamePb.GameData`) | serveur (front_emu) |
| `GamePb.GameConfig` | protobuf | `RGame.Generated/GamePb/` |
| `MapFrame` / `SimMap` | flatbuffer | `Simulation.dll` + `RGame` |
| `StaticTables` | 49 `ScriptableObject` | Addressables |
| `GlobalConfigDefinition` / `ClientGlobalConfigDefinition` | assets | bundles |

Champs de `GameConfig` (getters, `0x1837F8FF0`+) : `Entities`, `Armies`,
`Global`, `Map`, `Modifiers`, `LabelTable`, `AttackModifiers`, `StatusEffects`,
`TargetPriorityFilters`, `Abilities`, …

## Flux

```text
front -> joined_game { game_data_encoded = gzip(GameData) }
client : GameData -> Simulation.CreateGame(...)  (0x183E67540)
client : GameConfig -> EntityConfig.FromProto, AbilityConfig.FromProto, ...
```

## Dépendances

- `Google.Protobuf` (parsing), `Simulation.dll` (flatbuffers).
- `StaticTables` (tables de jeu).
- `EntityConfig`/`AbilityConfig`/`GlobalConfig` (conversion proto → runtime).

## Points d'entrée

| Objectif | Où |
|---|---|
| Changer la carte/données | `prepare_game_data` (`front_emu.py`) |
| Ajouter un type de config | `GamePb` (proto) |
| Lire une table | `StaticTables` (`services/00_loader.md`) |

## Contraintes

- Ne **pas** gzipper `input_actions_encoded` (seul `game_data_encoded` l'est).
- Les flatbuffers sont **little-endian**, offsets en octets.
- Un `GameConfig` vide plante la conversion : fournir au moins les armées et
  les entités utilisées.

## Exemples techniques

```python
# front_emu.py
wrap.joined_game.game_data_encoded = gzip.compress(
    gamedata.SerializeToString())
```

```csharp
// client
Simulation.CreateGame(gamedata, recordFrames: 1);   // 0x183E67540
```

## Recette

```powershell
python -u serveur\analysis\_catalog_parse.py <guid>       # asset -> bundle
python -u serveur\analysis\_bundle_prefabs.py <bundle>    # contenu
```

Voir [`../../reseau_et_steam/rgame_generated/`](../../reseau_et_steam/rgame_generated/README.md)
et [`../../HDRP/04_unites_et_donnees.md`](../../HDRP/04_unites_et_donnees.md).

## Limites

Le contenu retail des `GameData` n'est pas livré ; FrontEmu reconstruit le
minimum nécessaire à une partie.