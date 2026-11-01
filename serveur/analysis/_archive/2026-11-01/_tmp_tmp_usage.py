"""Inventaire des composants TMP des 131 prefabs UI : materiaux, polices, exemples."""
import glob
import json
import os
import re
import collections

ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
ROOT = os.path.dirname(os.path.abspath(__file__))
ANIM = json.load(open(os.path.join(ROOT, "_ui_animation_inventory.json"), encoding="utf-8"))
UI_PREFABS = list(ANIM["prefabs"].keys())
TMP_SCRIPT = "67dfb1fdfb2b407222eda8e23ac8b724"


def guid_of(meta_path):
    text = open(meta_path, encoding="utf-8-sig").read()
    m = re.search(r"^guid: (\w+)", text, re.M)
    return m.group(1) if m else None


guid_names = {}
for meta in glob.glob(os.path.join(ASSETS, "**", "*.meta"), recursive=True):
    base = meta[:-5]
    if base.endswith(".mat") or base.endswith(".asset"):
        g = guid_of(meta)
        if g:
            guid_names[g] = os.path.basename(base)

mat_guids = {}
for g, name in guid_names.items():
    if name.startswith("Tomorrow") and name.endswith(".mat"):
        mat_guids[g] = name[:-4]


def field(block, name):
    m = re.search(r"^\s*%s:\s*(.*)$" % re.escape(name), block, re.M)
    return m.group(1).strip() if m else None


def guid_in(value):
    if not value:
        return None
    m = re.search(r"guid:\s*(\w+)", value)
    return m.group(1) if m else None


blocks_re = re.compile(r"^--- !u!(\d+) &(\d+)[^\n]*\n", re.M)
counts = collections.Counter()
fonts = collections.Counter()
others = collections.Counter()
examples = collections.defaultdict(list)
glow_rows = []
used_by_prefab = collections.Counter()
per_prefab_total = {}

for prefab in UI_PREFABS:
    path = os.path.join(ASSETS, prefab + ".prefab")
    if not os.path.exists(path):
        continue
    text = open(path, encoding="utf-8-sig", errors="ignore").read()
    matches = list(blocks_re.finditer(text))
    n_total = 0
    for i, m in enumerate(matches):
        if int(m.group(1)) != 114:
            continue
        start = m.end()
        end = matches[i + 1].start() if i + 1 < len(matches) else len(text)
        block = text[start:end]
        if TMP_SCRIPT not in (field(block, "m_Script") or ""):
            continue
        n_total += 1
        mat = guid_in(field(block, "m_sharedMaterial"))
        font = guid_in(field(block, "m_fontAsset"))
        mat_name = mat_guids.get(mat, guid_names.get(mat, mat or "(null)"))
        font_name = guid_names.get(font, font or "(null)")
        counts[mat_name] += 1
        fonts[font_name] += 1
        used_by_prefab[mat_name] += 1
        if mat_name not in mat_guids.values() and not mat_name.startswith("Tomorrow"):
            others[(mat_name, font_name)] += 1
        raw_text = field(block, "m_text") or ""
        if len(examples[mat_name]) < 6:
            examples[mat_name].append("%s: %s" % (prefab, raw_text[:60]))
        if mat_name.startswith("Tomorrow") and ("Glow" in mat_name):
            glow_rows.append({
                "prefab": prefab,
                "text": raw_text[:80],
                "material": mat_name,
                "font": font_name,
                "fontSize": field(block, "m_fontSize"),
                "color": field(block, "m_fontColor"),
                "style": field(block, "m_fontStyle"),
            })
    per_prefab_total[prefab] = n_total

print("== COMPOSANTS TMP ==", sum(counts.values()))
print("\n== PAR MATERIAU ==")
for name, n in counts.most_common():
    print("%5d  %s" % (n, name))
print("\n== PAR POLICE ==")
for name, n in fonts.most_common():
    print("%5d  %s" % (n, name))
print("\n== AUTRES MATERIAUX ==")
for (mat, font), n in others.most_common(20):
    print("%5d  %-45s font=%s" % (n, mat, font))
print("\n== EXEMPLES ==")
for name in sorted(examples, key=lambda x: -counts[x]):
    print("--", name)
    for row in examples[name]:
        print("   ", row)
print("\n== TEXTES GLOW ==")
for row in glow_rows:
    print(json.dumps(row, ensure_ascii=False))
print("\n== PREFABS SANS TMP ==")
print([p for p in UI_PREFABS if per_prefab_total.get(p, 0) == 0])
