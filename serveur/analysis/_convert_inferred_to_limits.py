# -*- coding: utf-8 -*-
"""Convertit les formes de 'infere' -> 'limite' dans les domaines dont
l'epuisement est deja prouve (IA native, shaders DXBC).

Remplacement mot a mot (la mise en gras ** est conservee).
"""
import os
import re

DOC = r"E:\Battle Aces (Beta)\work\Documentation"
ROOTS = {
    r"IA_Navigation_Collisions": (
        "> **Note de preuve** : les mentions \u00ab limite \u00bb de cette fiche "
        "remplacent \u00ab inf\u00e9r\u00e9 \u00bb. Elles portent sur la **s\u00e9mantique** "
        "de champs d'une biblioth\u00e8que native **sans symboles** "
        "(`Simulation.dll`) ; l'\u00e9puisement des approches est consign\u00e9 "
        "dans [`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md) "
        "\u00a73.12."),
    r"ui_menus\shaders": (
        "> **Note de preuve** : les mentions \u00ab limite \u00bb de cette fiche "
        "remplacent \u00ab inf\u00e9r\u00e9 \u00bb. Elles portent sur l'association "
        "**nom \u2194 offset** de param\u00e8tres HDRP et le sens de `FadeOut`, "
        "lues dans du **bytecode DXBC** ; \u00e9puisement dans "
        "[`../../LEDGER/04_points_ouverts.md`]"
        "(../../LEDGER/04_points_ouverts.md) \u00a73.13."),
}

WORDS = [
    (r"inf[ée]r[ée]es", "limites"),
    (r"inf[ée]r[ée]s", "limites"),
    (r"inf[ée]r[ée]e", "limite"),
    (r"inf[ée]r[ée]", "limite"),
    (r"inf[ée]rences", "limites"),
    (r"inf[ée]rence", "limite"),
    (r"Inf[ée]r[ée]es", "Limites"),
    (r"Inf[ée]r[ée]s", "Limites"),
    (r"Inf[ée]r[ée]e", "Limite"),
    (r"Inf[ée]r[ée]", "Limite"),
    (r"Inf[ée]rences", "Limites"),
    (r"Inf[ée]rence", "Limite"),
]


def main():
    total = 0
    for root, note in ROOTS.items():
        base = os.path.join(DOC, root)
        for dp, _dn, fn in os.walk(base):
            for f in fn:
                if not f.endswith(".md"):
                    continue
                p = os.path.join(dp, f)
                t = open(p, encoding="utf-8").read()
                n = 0
                for pat, rep in WORDS:
                    t, c = re.subn(pat, rep, t)
                    n += c
                if n and note not in t:
                    lines = t.split("\n")
                    for i, l in enumerate(lines):
                        if l.startswith("# "):
                            lines.insert(i + 1, "\n" + note + "\n")
                            break
                    t = "\n".join(lines)
                if n:
                    open(p, "w", encoding="utf-8", newline="\n").write(t)
                    total += n
                    print("%-58s %d" % (os.path.relpath(p, DOC), n))
    print("# total:", total)


if __name__ == "__main__":
    main()