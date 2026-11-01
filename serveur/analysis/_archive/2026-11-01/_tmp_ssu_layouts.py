"""Liste compacte des layouts SSU pixel (usage interne)."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
pb = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))
for sh, rec in pb["shaders"].items():
    print("=====", sh)
    for group in rec["stages"].get("pixel", []):
        for sub in group["subprograms"]:
            kws = [k for k in sub["keywords"] if k not in ("_SHADERSPACE_UV", "_SHADERFADING_NONE")]
            print("pb %-3s idx %-3s %s" % (sub["blob_index"], sub["index"], ",".join(kws)))
            for cb in sub["constant_buffers"]:
                print("  cb%s %s (%s)" % (cb["slot"], cb["name"], cb["size"]))
                for m in cb["members"]:
                    print("    %4d %-40s dim=%d" % (m["offset"], m["name"], m["dim"]))
