"""Verifie que les blobs CLIP_RECT ne different que par _ClipRect."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
d = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))
subs = d["shaders"]["Sprite Shaders Ultimate/GUI SSU"]["stages"]["pixel"][0]["subprograms"]
by = {s["blob_index"]: s for s in subs}


def layout(blob):
    return {
        (cb["slot"], cb["name"], cb["size"]): [
            (m["name"], m["offset"], m["dim"]) for m in cb["members"]
        ]
        for cb in by[blob]["constant_buffers"]
    }


for base in range(70, 84):
    clip = base + 14
    left = layout(base)
    right = layout(clip)
    extra = []
    for key, members in right.items():
        base_members = left.get(key, [])
        extra.extend([m for m in members if m not in base_members])
    missing = []
    for key, members in left.items():
        clip_members = right.get(key, [])
        missing.extend([m for m in members if m not in clip_members])
    print(
        "%d -> %d  ajouts=%s  manquants=%s"
        % (base, clip, [m[0] for m in extra], [m[0] for m in missing])
    )
