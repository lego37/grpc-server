"""Inventaire des materiaux TMP Tomorrow-* : variantes, atlas, usages reels."""
import glob
import json
import os
import re

ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
ROOT = os.path.dirname(os.path.abspath(__file__))
ANIM = json.load(open(os.path.join(ROOT, "_ui_animation_inventory.json"), encoding="utf-8"))
UI_PREFABS = set(ANIM["prefabs"].keys())


def guid_of(meta_path):
    text = open(meta_path, encoding="utf-8-sig").read()
    m = re.search(r"^guid: (\w+)", text, re.M)
    return m.group(1) if m else None


def yaml_field(text, name):
    m = re.search(r"^\s*%s:\s*(.+)$" % re.escape(name), text, re.M)
    return m.group(1).strip() if m else None


meta_by_guid = {}
for meta in glob.glob(os.path.join(ASSETS, "**", "*.meta"), recursive=True):
    g = guid_of(meta)
    if g:
        meta_by_guid.setdefault(g, []).append(meta[:-5])

materials = []
for path in glob.glob(os.path.join(ASSETS, "Material", "Tomorrow*.mat")):
    text = open(path, encoding="utf-8-sig").read()
    name = yaml_field(text, "m_Name")
    guid = guid_of(path + ".meta")
    tex_guid = None
    m = re.search(r"_MainTex:\s*\n\s*m_Texture:\s*\{fileID:\s*\d+,\s*guid:\s*(\w+)", text)
    if m:
        tex_guid = m.group(1)
    keywords = re.findall(r"^\s*-\s*(\w+)$", text.split("m_ValidKeywords:")[1].split("m_InvalidKeywords:")[0], re.M) if "m_ValidKeywords:" in text else []
    materials.append({
        "file": os.path.basename(path),
        "name": name,
        "guid": guid,
        "texture_guid": tex_guid,
        "textures": meta_by_guid.get(tex_guid, []),
        "keywords": keywords,
    })

print("== MATERIAUX (dossier Material) ==")
for item in materials:
    print(json.dumps(item, ensure_ascii=False))

print("\n== USAGES DANS LES 131 PREFABS UI ==")
by_guid = {m["guid"]: m for m in materials}
counts = {}
for name in UI_PREFABS:
    path = os.path.join(ASSETS, name + ".prefab")
    if not os.path.exists(path):
        continue
    text = open(path, encoding="utf-8-sig", errors="ignore").read()
    for g, mat in by_guid.items():
        n = text.count("guid: " + g)
        if n:
            counts.setdefault(mat["file"], []).append((name, n))

for file, rows in sorted(counts.items()):
    total = sum(n for _, n in rows)
    print("%-45s prefabs=%3d refs=%4d  %s" % (file, len(rows), total, ", ".join(r[0] for r in rows[:6]) + (" ..." if len(rows) > 6 else "")))

print("\n== TOTAL PREFABS UI ==", len(UI_PREFABS))
