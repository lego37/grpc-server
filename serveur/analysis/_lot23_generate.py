"""Genere les fiches du LOT-23 (types `Uncapped` restants).

Lit `_lot23_inventory.json` et ecrit, par groupe d'assembly :
  - la liste des types avec declaration, champs (+offset), membres, usage ;
  - une classification `observé` (nom + membres) ;
  - les preuves (fichier stub, group il2cpp, fichiers de jeu citants).

Usage : python -u _lot23_generate.py
"""
import collections
import json
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
DOC = os.path.join(os.path.dirname(os.path.dirname(HERE)),
                   "Documentation", "uncapped_reste", "services")

RX_ENUM = re.compile(r"^\s*([A-Za-z0-9_]+)\s*=\s*(-?\d+)\s*,?\s*$")

GROUPS = [
    ("01_rgame_util.md", "RGame.Util", "RGame.Util"),
    ("02_const_variableregister.md", "RGame.Const / RGame.VariableRegister",
     "RGame.Const|RGame.VariableRegister"),
    ("03_collections_interfaces.md", "RGame.Collections / RGame.Interfaces",
     "RGame.Collections|RGame.Interfaces"),
    ("04_assembly_csharp.md", "Assembly-CSharp", "Assembly-CSharp"),
    ("05_rgame_a_f.md", "RGame (A\u2013F)", "RGame"),
    ("06_rgame_g_m.md", "RGame (G\u2013M)", "RGame"),
    ("07_rgame_n_s.md", "RGame (N\u2013S)", "RGame"),
    ("08_rgame_t_z.md", "RGame (T\u2013Z)", "RGame"),
]


def enum_cases(path_file, name):
    """Relit le stub pour extraire les valeurs d'un enum."""
    full = os.path.join(r"E:\Battle Aces (Beta)\work\DiffableCs",
                        path_file.replace("/", os.sep))
    if not os.path.exists(full):
        return []
    txt = open(full, encoding="utf-8-sig", errors="replace").read()
    lines = txt.splitlines()
    start = None
    for i, l in enumerate(lines):
        if re.match(r"^\s*(?:public |internal )?enum\s+%s\b" % re.escape(name), l):
            start = i
            break
    if start is None:
        return []
    out = []
    depth = 0
    opened = False
    for l in lines[start:]:
        depth += l.count("{") - l.count("}")
        if "{" in l:
            opened = True
        m = RX_ENUM.match(l)
        if m:
            out.append((m.group(1), int(m.group(2))))
        if opened and depth <= 0:
            break
    return out


def base_of(decl):
    if ":" in decl:
        return decl.split(":", 1)[1].strip()
    return ""


def role_of(r):
    d = r["decl"]
    kind = r["kind"]
    base = base_of(d)
    nf, nm = len(r["fields"]), len(r["methods"])
    if kind == "enum":
        cases = enum_cases(r["path"], r["name"])
        return "énumération (%d valeur(s))" % len(cases)
    if kind == "interface":
        return "contrat d'interface (%d membre(s))" % nm
    if kind == "struct":
        return "structure de données (%d champ(s), %d membre(s))" % (nf, nm)
    if "Attribute" in base or r["name"].endswith("Attribute"):
        return "attribut (`%s`)" % (base or "Attribute")
    if "MonoBehaviour" in base:
        return "composant `MonoBehaviour` (%d champ(s) sérialisé(s))" % nf
    if "ScriptableObject" in base:
        return "asset `ScriptableObject` (%d champ(s))" % nf
    if "static class" in d:
        return "classe statique d'utilitaires (%d membre(s))" % nm
    if "Exception" in base:
        return "exception"
    if base:
        return "classe dérivant de `%s`" % base
    return "classe (%d champ(s), %d membre(s))" % (nf, nm)


def usage_of(r):
    bits = []
    if r["refs"]:
        bits.append("cité par %d fichier(s) de jeu" % len(r["refs"]))
    if r["groups"]:
        bits.append("compilé (`%s`)" % r["groups"][0])
    if not bits:
        return "aucune trace dans `il2cpp.json` (inliné/supprimé)"
    return " ; ".join(bits)


def render_type(r):
    out = []
    out.append("### `%s`" % r["name"])
    out.append("")
    out.append("**Déclaration** : `%s`" % r["decl"])
    out.append("**Source** : `DiffableCs/%s`" % r["path"])
    out.append("**Nature** : %s — *observé* (nom + membres)" % role_of(r))
    out.append("**Usage** : %s" % usage_of(r))
    out.append("")
    if r["kind"] == "enum":
        cases = enum_cases(r["path"], r["name"])
        if cases:
            out.append("| Valeur | Int |")
            out.append("|---|---:|")
            for n, v in cases:
                out.append("| `%s` | %d |" % (n, v))
            out.append("")
    if r["fields"]:
        out.append("| Champ | Type | Offset |")
        out.append("|---|---|---|")
        for f in r["fields"]:
            out.append("| `%s` | `%s` | `%s` |" % (f["name"], f["type"], f["offset"]))
        out.append("")
    if r["methods"]:
        out.append("```csharp")
        for m in r["methods"][:80]:
            out.append(m.rstrip("{ ").rstrip())
        if len(r["methods"]) > 80:
            out.append("// ... %d membre(s) au total" % len(r["methods"]))
        out.append("```")
        out.append("")
    if r["refs"]:
        out.append("Cité par : " + ", ".join("`%s`" % x for x in r["refs"][:6]))
        out.append("")
    out.append("---")
    out.append("")
    return "\n".join(out)


def main():
    data = json.load(open(os.path.join(HERE, "_lot23_inventory.json"),
                          encoding="utf-8"))
    by_asm = collections.defaultdict(list)
    for r in data:
        asm = r["path"].split("/", 1)[0]
        by_asm[asm].append(r)

    os.makedirs(DOC, exist_ok=True)
    for fname, title, asm_re in GROUPS:
        rx = re.compile("^(%s)$" % asm_re)
        items = []
        for asm, lst in by_asm.items():
            if rx.match(asm):
                items.extend(lst)
        if fname.startswith(("05_", "06_", "07_", "08_")):
            letter = fname.split("_")[2][0]
            if fname.startswith("05"):
                items = [r for r in items if r["name"][:1].upper() <= "F"]
            elif fname.startswith("06"):
                items = [r for r in items if "G" <= r["name"][:1].upper() <= "M"]
            elif fname.startswith("07"):
                items = [r for r in items if "N" <= r["name"][:1].upper() <= "S"]
            else:
                items = [r for r in items if r["name"][:1].upper() >= "T"]
        items.sort(key=lambda r: r["name"].lower())
        lines = ["# %s \u2014 types `Uncapped` restants" % title, ""]
        lines.append("**Identité** : %d type(s) — **observé** (stubs `DiffableCs`, "
                     "`il2cpp.json`)." % len(items))
        lines.append("**Sources** : `DiffableCs/<assembly>/Uncapped/*.cs` ; "
                     "`serveur/analysis/_lot23_inventory.json`.")
        lines.append("")
        lines.append("Chaque entrée donne la **déclaration exacte**, les champs "
                     "(offset) et les membres : c'est le contrat pour écrire du "
                     "code. La « nature » est *observée* (nom + membres) ; "
                     "aucun comportement n'est affirmé sans désassemblage.")
        lines.append("")
        lines.append("| Type | Nature | Usage |")
        lines.append("|---|---|---|")
        for r in items:
            lines.append("| `%s` | %s | %s |" % (r["name"], role_of(r), usage_of(r)))
        lines.append("")
        lines.append("---")
        lines.append("")
        for r in items:
            lines.append(render_type(r))
        path = os.path.join(DOC, fname)
        open(path, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
        print("%-36s %3d types" % (fname, len(items)))


if __name__ == "__main__":
    main()