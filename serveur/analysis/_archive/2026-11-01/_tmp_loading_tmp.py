"""Textes TMP et Images glow de LoadingScreen, avec chemins et materiaux."""
import os
import re

PATH = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\LoadingScreen.prefab"
TMP_TEXT = "1453722849"
GLOW_IMG_MAT = "f3cdfbdd13a1f5943961d1fcfe57fc62"

text = open(PATH, encoding="utf-8-sig").read()
matches = list(re.finditer(r"^--- !u!(\d+) &(\d+)[^\n]*\n", text, flags=re.M))
blocks = {}
for i, m in enumerate(matches):
    start = m.end()
    end = matches[i + 1].start() if i + 1 < len(matches) else len(text)
    blocks[int(m.group(2))] = (int(m.group(1)), text[start:end])


def field(block, name):
    m = re.search(r"^\s*%s:\s*(.+)$" % re.escape(name), block, flags=re.M)
    return m.group(1).strip() if m else None


def fid(value):
    if not value:
        return None
    m = re.search(r"fileID:\s*(-?\d+)", value)
    return int(m.group(1)) if m else None


def tr_of_go(go):
    for anchor, (cls, block) in blocks.items():
        if cls == 224 and fid(field(block, "m_GameObject")) == go:
            return anchor
    return None


def go_of_tr(tr):
    if tr in blocks and blocks[tr][0] == 224:
        return fid(field(blocks[tr][1], "m_GameObject"))
    return None


def name_of_go(go):
    if go in blocks and blocks[go][0] == 1:
        return field(blocks[go][1], "m_Name")
    return "?"


def path_of_go(go):
    names = []
    while go:
        names.append(name_of_go(go))
        tr = tr_of_go(go)
        if tr is None:
            break
        parent_tr = fid(field(blocks[tr][1], "m_Father"))
        go = go_of_tr(parent_tr) if parent_tr else None
    return "/".join(reversed(names))


print("== TextMeshProUGUI ==")
for anchor, (cls, block) in blocks.items():
    if cls != 114:
        continue
    if TMP_TEXT not in (field(block, "m_Script") or ""):
        continue
    go = fid(field(block, "m_GameObject"))
    print("---", path_of_go(go))
    print("  text    :", field(block, "m_text"))
    print("  material:", field(block, "m_sharedMaterial"))
    print("  font    :", field(block, "m_fontAsset"))
    print("  size    :", field(block, "m_fontSize"), "| color:", field(block, "m_fontColor"), "| style:", field(block, "m_fontStyle"))
    print("  active  :", field(block, "m_Enabled"))

print()
print("== Images UI_Glow_Menus ==")
for anchor, (cls, block) in blocks.items():
    if cls != 114:
        continue
    if GLOW_IMG_MAT not in (field(block, "m_Material") or ""):
        continue
    go = fid(field(block, "m_GameObject"))
    print("---", path_of_go(go), "| color", field(block, "m_Color"), "| sprite", field(block, "m_Sprite"))
