import sys
from pathlib import Path

HERE = Path(r"E:\Battle Aces (Beta)\work\serveur\frontemu")
sys.path.insert(0, str(HERE))
sys.path.insert(0, str(HERE / "gen"))
import replay_dec as rd  # noqa: E402

path = sys.argv[1] if len(sys.argv) > 1 else str(HERE / "replays" / "ilego37-vs-Boosh-build-37822_2025.04.25-01.09.57.rep")
rep = rd.load_replay(path)
gc = rep.game_data.game_config
print("== map:", gc.map.display_name, gc.map.asset_runtime_key)
print("== entities:", len(gc.entities))
if len(gc.entities):
    print(gc.entities[0])
print("== armies:", len(gc.armies))
if len(gc.armies):
    print(gc.armies[0])
print("== initial_actions:", len(rep.game_data.initial_actions))
for a in rep.game_data.initial_actions[:12]:
    print("  ", a)

kinds = {}
ground = 0
units = 0
instant = 0
samples = []
for f in rep.input_actions:
    for pia in f.player_input_actions:
        for a in pia.actions:
            which = a.WhichOneof("action") if hasattr(a, "WhichOneof") else "?"
            kinds[which] = kinds.get(which, 0) + 1
            if a.HasField("execute_command"):
                ec = a.execute_command
                if ec.HasField("command_data"):
                    cd = ec.command_data
                    if cd.HasField("target_ground_command_data"):
                        ground += 1
                        if len(samples) < 6:
                            samples.append((f.game_frame, "ground", cd.target_ground_command_data.position, [d.entity_type for d in ec.entity_type_data]))
                    elif cd.HasField("target_unit_command_data"):
                        units += 1
                    elif cd.HasField("instant_command_data"):
                        instant += 1
print("== action kinds:", kinds)
print("== commands ground:", ground, "unit:", units, "instant:", instant)
for s in samples:
    print("  sample", s)
