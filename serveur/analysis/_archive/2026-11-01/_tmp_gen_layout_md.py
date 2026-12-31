"""Genere les tableaux Markdown des layouts SSU (usage interne)."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
pb = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))
out = []
for sh, rec in pb["shaders"].items():
    out.append("### %s" % sh)
    seen = set()
    for group in rec["stages"].get("pixel", []):
        for sub in group["subprograms"]:
            blob = sub["blob_index"]
            if blob in seen:
                continue
            seen.add(blob)
            kws = [
                k
                for k in sub["keywords"]
                if k not in ("_SHADERSPACE_UV", "_SHADERFADING_NONE")
            ]
            out.append("")
            out.append("#### Parameter blob %s — `%s`" % (blob, ", ".join(kws) or "base"))
            if not sub["constant_buffers"]:
                out.append("")
                out.append("Aucun constant buffer : le pixel shader ne lit que `_MainTex` et la couleur de vertex.")
                continue
            for cb in sub["constant_buffers"]:
                out.append("")
                out.append("`cb%s = %s` (%s octets)" % (cb["slot"], cb["name"], cb["size"]))
                out.append("")
                out.append("| offset | propriete | dim |")
                out.append("|---:|---|---:|")
                for m in cb["members"]:
                    out.append("| %d | `%s` | %d |" % (m["offset"], m["name"], m["dim"]))
with open(os.path.join(ROOT, "_tmp_ssu_layout_tables.md"), "w", encoding="utf-8") as f:
    f.write("\n".join(out) + "\n")
print("lignes", len(out))
