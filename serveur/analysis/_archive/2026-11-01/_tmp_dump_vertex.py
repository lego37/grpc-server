"""Dump des layouts vertex Additive SSU."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
d = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))
for sub in d["shaders"]["Sprite Shaders Ultimate/Additive SSU"]["stages"]["vertex"][0]["subprograms"]:
    print("idx", sub["index"], "blob", sub["blob_index"], sub["keywords"])
    for cb in sub["constant_buffers"]:
        print("  cb%s %s (%s)" % (cb["slot"], cb["name"], cb["size"]))
        for m in cb["members"]:
            print("    %4d %-32s dim=%d" % (m["offset"], m["name"], m["dim"]))
