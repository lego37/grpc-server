"""Valide la couverture des acces pixel par les layouts de parameter blobs."""
import json
import os
import re

ROOT = os.path.dirname(os.path.abspath(__file__))
idx = json.load(open(os.path.join(ROOT, "_ui_shader_asm_index.json"), encoding="utf-8"))
pb = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))

for sh in pb["shaders"]:
    maps = {}
    for group in pb["shaders"][sh]["stages"].get("pixel", []):
        for sub in group["subprograms"]:
            maps[sub["index"]] = sub
    total = 0
    uncovered = 0
    for pass_rec in idx["shaders"][sh]["passes"]:
        for sub_idx, stage_rec in enumerate(pass_rec["stages"].get("pixel") or []):
            sub = maps.get(sub_idx)
            if not sub or not sub["constant_buffers"]:
                continue
            layout = {cb["slot"]: cb for cb in sub["constant_buffers"]}
            path = os.path.join(ROOT, stage_rec["file"].replace("/", os.sep))
            for line in open(path, encoding="utf-8", errors="replace"):
                if line.lstrip().startswith("//"):
                    continue
                for m in re.finditer(r"cb(\d+)\[(\d+)\]", line):
                    slot = int(m.group(1))
                    reg = int(m.group(2))
                    total += 1
                    cb = layout.get(slot)
                    ok = cb and any(
                        member["offset"] // 16
                        <= reg
                        < (member["offset"] + max(4, member["size"]) + 15) // 16
                        for member in cb["members"]
                    )
                    if not ok:
                        uncovered += 1
                        if uncovered < 15:
                            print("NON COUVERT", sh, sub_idx, sub["blob_index"], line.strip())
    print(sh, "acces pixel", total, "non couverts", uncovered)
