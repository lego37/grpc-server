"""Decoupe un fichier .cs en blocs par type (declaration -> declaration suivante).

Evite d'attribuer les champs d'un type a un autre type du meme fichier.
"""
import re

RX_DECL = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

RX_FIELD = re.compile(
    r"^\s*(?:public|private|protected|internal)\s+"
    r"(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")


def iter_types(text):
    """Rend (name, kind, block) pour chaque declaration de type du fichier."""
    matches = list(RX_DECL.finditer(text))
    for i, m in enumerate(matches):
        name = m.group(2)
        if name.startswith("<"):
            continue
        end = matches[i + 1].start() if i + 1 < len(matches) else len(text)
        yield name, m.group(1), text[m.end():end]


def fields_of(block):
    """Liste de champs (nom, type, offset) du bloc, hors types imbriques."""
    # couper aux declarations imbriquees pour ne garder que le niveau courant
    sub = list(RX_DECL.finditer(block))
    if sub:
        block = block[:sub[0].start()]
    out = []
    for line in block.splitlines():
        if "//Field offset:" not in line:
            continue
        m = RX_FIELD.match(line)
        if m and not m.group(2).startswith("<"):
            out.append((m.group(2), m.group(1).strip(), m.group(3)))
    return out
