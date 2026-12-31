"""Arbre partiel de LoadingScreen.prefab avec composants et textes."""
import os
import re

PATH = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\LoadingScreen.prefab"
GLOW = "f3cdfbdd13a1f5943961d1fcfe57fc62"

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


def comps_of_go(go):
    out = []
    for anchor, (cls, block) in blocks.items():
        if cls in (1, 4, 224) or field(block, "m_GameObject") is None:
            continue
        if fid(field(block, "m_GameObject")) != go:
            continue
        label = {114: "MB", 222: "CanvasRenderer?", 223: "Canvas", 225: "CanvasGroup"}.get(cls, str(cls))
        extra = ""
        if cls == 114:
            script = (field(block, "m_Script") or "")
            extra = " script=%s" % (re.search(r"guid: (\w+)", script).group(1) if re.search(r"guid: (\w+)", script) else "?")
            txt = field(block, "m_text")
            if txt:
                extra += " text=%r" % txt
            mat = field(block, "m_Material")
            if mat and GLOW in mat:
                extra += " GLOW"
            color = field(block, "m_Color")
            if color:
                extra += " color=%s" % color
        out.append("%s%s" % (label, extra))
    return out


def children(tr):
    result = []
    for anchor, (cls, block) in blocks.items():
        if cls == 224 and fid(field(block, "m_Father")) == tr:
            result.append(anchor)
    return result


def walk_tr(tr, depth=0):
    go = go_of_tr(tr)
    if go is None:
        return
    print("%s- %s %s" % ("  " * depth, name_of_go(go), comps_of_go(go)))
    for child in children(tr):
        walk_tr(child, depth + 1)


roots = []
for anchor, (cls, block) in blocks.items():
    if cls == 224 and fid(field(block, "m_Father")) == 0:
        roots.append(anchor)
for root in roots:
    walk_tr(root)
    print()
