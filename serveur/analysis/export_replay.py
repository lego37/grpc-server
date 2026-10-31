#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Exporte un replay .rep de Battle Aces vers un JSON compact pour Unity.

Le client Unity ne peut pas rejouer la simulation (RGame.dll est un stub) :
on reconstruit donc un replay *visuel* a partir des evenements du fichier :

  - masque de la carte (RLE, 0 = vide, 2 = sol praticable) ;
  - unites initiales (QG et expansions) ;
  - apparitions d'unites (createEntity) ;
  - commandes de deplacement / attaque / tenue / ralliement ;
  - stats des types d'unites (vie, vitesse, degats, portee) ;
  - noms des unites via Assets/UnitTable.asset.

Utilisation :
    py -3.11 serveur/analysis/export_replay.py <replay.rep> [-o sortie.json]

Par defaut, le replay d'exemple du projet Unity est ecrit dans
    Assets/App/Resources/Replays/sample_replay.json
"""
import argparse
import base64
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
FRONTEMU = os.path.normpath(os.path.join(HERE, "..", "frontemu"))
sys.path.insert(0, FRONTEMU)

import replay_dec  # noqa: E402

DEFAULT_REPLAY = os.path.join(
    os.environ.get("USERPROFILE", r"C:\Users\lego37"),
    "AppData", "LocalLow", "Uncapped Games", "Battle Aces",
    "AutoSaveReplays",
    "ilego37-vs-Practice Bot-build-37822_2026.10.26-20.21.24.rep")

DEFAULT_UNIT_TABLE = os.path.normpath(os.path.join(
    HERE, "..", "..", "..", "unity", "ripped_2026_2_0_0_level2_u6",
    "Assets", "UnitTable.asset"))

DEFAULT_OUTPUT = os.path.normpath(os.path.join(
    HERE, "..", "..", "..", "unity", "ripped_2026_2_0_0_level2_u6",
    "Assets", "App", "Resources", "Replays", "sample_replay.json"))

FIXED = float(1 << 32)

# abilityId -> type de commande visuelle
ABILITY_KIND = {
    12: "move",
    88: "attack",
    14: "hold",
    9: "rally",
    16: "build",
    34: "train",
    36: "train",
    40: "train",
    3: "upgrade",
    5: "upgrade",
}

# enum AttributeType (game_config.proto)
ATTR_SPEED = 0
ATTR_DAMAGE = 1
ATTR_CYCLE_LENGTH = 2
ATTR_HEALTH = 4


def fixed(value, default=0.0):
    """Convertit une valeur fixed-point 2^32 en float, avec tolerance."""
    if value is None:
        return default
    try:
        return float(int(value)) / FIXED
    except (TypeError, ValueError):
        try:
            return float(value)
        except (TypeError, ValueError):
            return default


def unit_names(path):
    """Lit Assets/UnitTable.asset (_id -> _name)."""
    if not os.path.exists(path):
        return {}
    text = open(path, encoding="utf-8", errors="replace").read()
    names = {}
    for block in re.split(r"^\s*- _id:", text, flags=re.M)[1:]:
        ident = re.match(r"\s*(\d+)", block)
        name = re.search(r"^\s*_name:\s*(.+?)\s*$", block, flags=re.M)
        if ident and name:
            names[int(ident.group(1))] = name.group(1).strip()
    return names


def unit_stats(entity):
    health = damage = speed = cycle = 0.0
    for attribute in entity.attributes:
        value = fixed(attribute.value)
        if attribute.type == ATTR_HEALTH:
            health = value
        elif attribute.type == ATTR_DAMAGE:
            damage = value
        elif attribute.type == ATTR_SPEED:
            speed = value
        elif attribute.type == ATTR_CYCLE_LENGTH:
            cycle = value
    attack = entity.attack_config
    constraint = attack.target_ability_constraint
    return {
        "health": round(health, 2),
        "damage": round(damage, 2),
        "speed": round(speed, 3),
        "cycle": round(cycle, 3),
        "range": round(fixed(constraint.range), 3),
        "radius": round(fixed(entity.unit_radius), 3),
    }


def rle(cells):
    """Encode les cellules (0/2) en paires [valeur, longueur]."""
    out = []
    if not cells:
        return out
    current = cells[0]
    count = 0
    for value in cells:
        if value == current:
            count += 1
        else:
            out.extend((current, count))
            current = value
            count = 1
    out.extend((current, count))
    return out


def player_name(player):
    """Le champ differe selon le message (GameConfig.Army vs InputActions)."""
    try:
        handle = player.player_handle_with_name
    except AttributeError:
        handle = player.player_handle.player_handle_with_name
    return handle.player_name


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("replay", nargs="?", default=DEFAULT_REPLAY)
    parser.add_argument("-o", "--output", default=DEFAULT_OUTPUT)
    parser.add_argument("--unit-table", default=DEFAULT_UNIT_TABLE)
    args = parser.parse_args()

    if not os.path.exists(args.replay):
        print("replay introuvable: " + args.replay, file=sys.stderr)
        return 2

    replay = replay_dec.load_replay(args.replay)
    game = replay.game_data
    config = game.game_config
    names = unit_names(args.unit_table)

    # ---------------------------------------------------------------- armees
    armies = []
    name_to_team = {}
    for index, army in enumerate(config.armies):
        players = list(army.players)
        name = player_name(players[0]) if players else "Army " + str(index)
        name_to_team[name] = index
        armies.append({
            "name": name,
            "team": index,
            "deck": [int(v) for v in army.deck.units],
        })

    # L'equipe locale est celle qui envoie des commandes dans le flux.
    local_team = 0
    for player in replay.input_actions[0].player_input_actions:
        name = player_name(player)
        if any(action.HasField("execute_command") or
               action.HasField("create_entity") for action in player.actions):
            local_team = name_to_team.get(name, 0)
            break

    # ------------------------------------------------------------ types
    referenced = set()
    for action in game.initial_actions:
        if action.HasField("create_entity"):
            referenced.add(int(action.create_entity.entity_type))
    for frame in replay.input_actions:
        for player in frame.player_input_actions:
            for action in player.actions:
                if action.HasField("create_entity"):
                    referenced.add(int(action.create_entity.entity_type))
                if action.HasField("execute_command"):
                    for data in action.execute_command.entity_type_data:
                        if data.entity_type:
                            referenced.add(int(data.entity_type))

    # JsonUtility (Unity) ne sait pas deserialiser un dictionnaire : on
    # expose les types sous forme de tableau avec leur identifiant.
    types = []
    for entity in config.entities:
        entity_type = int(entity.entity_type)
        if entity_type not in referenced:
            continue
        stats = unit_stats(entity)
        stats["id"] = entity_type
        stats["name"] = names.get(entity_type, "Type " + str(entity_type))
        types.append(stats)

    # ------------------------------------------------------------ carte
    map_config = config.map
    raw = bytes(map_config.cell_data)
    width = int.from_bytes(raw[0:4], "little")
    height = int.from_bytes(raw[4:8], "little")
    cells = raw[16:16 + width * height]
    if len(cells) != width * height:
        raise ValueError("taille de carte incoherente: %d != %d" % (
            len(cells), width * height))
    # La grille du replay est en cellules de 0.5 unite monde (verifie sur la
    # capture QA ba_replay_01.png : 542 cellules = 271 unites monde). Les
    # anciennes versions prenaient `width` comme etendue monde, d'ou des
    # unites deux fois trop petites et regroupees au centre.
    cell_size = 0.5
    map_json = {
        "width": width,
        "height": height,
        "cellSize": cell_size,
        "rle": rle(cells),
        "world": {"minX": -width * cell_size / 2.0,
                  "minZ": -height * cell_size / 2.0,
                  "maxX": width * cell_size / 2.0,
                  "maxZ": height * cell_size / 2.0},
        "name": map_config.display_name or "",
        "asset": map_config.asset_runtime_key or "",
    }

    # --------------------------------------------------------- unites
    # Les actions initiales sont groupees par armee : 5 entites (QG + 4
    # expansions) par joueur, puis d'eventuels bloqueurs neutres (types 88/89).
    # Le regroupement par 5 est verifie sur les replays 1v1 et 2v2.
    initial = []
    player_initial_count = 5 * len(config.armies)
    for action in game.initial_actions:
        if not action.HasField("create_entity"):
            continue
        create = action.create_entity
        x = fixed(create.initial_position.x)
        z = fixed(create.initial_position.z)
        index = len(initial)
        team = index // 5 if index < player_initial_count else -1
        initial.append({
            "type": int(create.entity_type),
            "x": round(x, 3),
            "z": round(z, 3),
            "team": team,
        })

    # Types controles par l'equipe locale : ils servent a colorer les
    # unites apparues en jeu (le createEntity ne porte pas d'identifiant
    # d'equipe fiable : l'army_id vaut toujours 1 dans les replays 37822).
    local_types = set()
    for frame in replay.input_actions:
        for player in frame.player_input_actions:
            if name_to_team.get(player_name(player)) != local_team:
                continue
            for action in player.actions:
                if not action.HasField("execute_command"):
                    continue
                for data in action.execute_command.entity_type_data:
                    if data.entity_type:
                        local_types.add(int(data.entity_type))

    spawns = []
    for frame_index, frame in enumerate(replay.input_actions):
        for player in frame.player_input_actions:
            for action in player.actions:
                if not action.HasField("create_entity"):
                    continue
                create = action.create_entity
                x = fixed(create.initial_position.x)
                z = fixed(create.initial_position.z)
                entity_type = int(create.entity_type)
                spawns.append({
                    "f": frame_index,
                    "type": entity_type,
                    "x": round(x, 3),
                    "z": round(z, 3),
                    "team": local_team if entity_type in local_types
                            else 1 - local_team,
                })

    # ------------------------------------------------------- commandes
    commands = []
    for frame_index, frame in enumerate(replay.input_actions):
        for player in frame.player_input_actions:
            team = name_to_team.get(player_name(player), 1)
            for action in player.actions:
                if not action.HasField("execute_command"):
                    continue
                command = action.execute_command
                data = command.command_data
                target_x = target_z = None
                target_id = None
                if data.HasField("target_ground_command_data"):
                    ground = data.target_ground_command_data
                    target_x = fixed(ground.position.x)
                    target_z = fixed(ground.position.z)
                elif data.HasField("target_unit_command_data"):
                    target_id = int(data.target_unit_command_data.target_entity_id)
                for entity_data in command.entity_type_data:
                    ability = int(entity_data.ability_id)
                    command_kind = ABILITY_KIND.get(ability)
                    if command_kind is None:
                        continue
                    entry = {
                        "f": frame_index,
                        "kind": command_kind,
                        "type": int(entity_data.entity_type),
                        "team": team,
                    }
                    if target_x is not None:
                        entry["x"] = round(target_x, 3)
                        entry["z"] = round(target_z, 3)
                        entry["pos"] = True
                    if target_id is not None:
                        entry["target"] = target_id
                    commands.append(entry)

    # ------------------------------------------------------------ sortie
    fps = 20
    if replay.input_actions:
        fps = int(replay.input_actions[0].debug_frames_per_second or 20)
    payload = {
        "version": 1,
        "source": os.path.basename(args.replay),
        "fps": fps,
        "frameCount": len(replay.input_actions),
        "duration": round(len(replay.input_actions) / float(fps), 3),
        "map": map_json,
        "armies": armies,
        "localTeam": local_team,
        "types": types,
        "initial": initial,
        "spawns": spawns,
        "commands": commands,
    }

    directory = os.path.dirname(os.path.abspath(args.output))
    if directory:
        os.makedirs(directory, exist_ok=True)
    text = json.dumps(payload, ensure_ascii=False, separators=(",", ":"))
    with open(args.output, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(text)

    print("REPLAY exporte: %s" % args.output)
    print("  frames=%d fps=%d duree=%.1fs" % (
        payload["frameCount"], fps, payload["duration"]))
    print("  carte=%dx%d rle=%d valeurs" % (width, height, len(map_json["rle"]) // 2))
    print("  types=%d initial=%d apparitions=%d commandes=%d" % (
        len(types), len(initial), len(spawns), len(commands)))
    print("  taille=%.1f Ko" % (len(text.encode("utf-8")) / 1024.0))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
