"""Table Markdown des 89 types LOT-08.

Usage :
    python -u _entityconfig_table.py
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_entityconfig_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\t(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")


def family(name, kind, ns):
    if ns == "GamePb":
        return "Protobuf généré"
    if kind == "interface":
        return "Interface"
    if kind == "enum":
        return "Enum"
    if name == "EntityConfig":
        return "Cœur EntityConfig"
    if name.startswith("IEntityConfig") or name.startswith("EntityConfig") and (
            "Predicate" in name or "Value" in name or name.startswith("EntityConfigAttribute")
            or name.startswith("EntityConfigAttack") or name.startswith("EntityConfigCan")
            or name.startswith("EntityConfigDoes") or name.startswith("EntityConfigHas")
            or name.startswith("EntityConfigOverride") or name.startswith("EntityConfigPer")
            or name.startswith("EntityConfigConditional") or name.startswith("EntityConfigAlways")):
        if name in ("EntityConfigPredicateElement", "EntityConfigPredicateTable"):
            return "Table de prédicats"
        return "Valeurs et prédicats"
    if name in ("EntityConfigPredicateElement", "EntityConfigPredicateTable"):
        return "Table de prédicats"
    if name in ("IntegerElement", "IntTable", "IntKey", "IIntegerElement", "IIntKey",
                "IIntTable", "IntKeyConsts", "IntKeyTypeSelectorAttribute",
                "IntKeyValueDropdownSourceAttribute"):
        return "Tables et clés"
    if "LabelFilter" in name or name in ("IGenericLabelFilter", "GenericLabelFilter"):
        return "Filtres de labels"
    if name in ("GlobalConfig", "GlobalConfigDefinition", "ClientGlobalConfigDefinition"):
        return "Configuration globale"
    if "ToProto" in name or name in ("GameDataConverter", "IToProtoConverter",
                                     "BaseToProto", "OverrideToProto"):
        return "Conversion protobuf"
    return "Définitions transverses"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig", errors="replace").read()
    ns_match = re.search(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", text, re.M)
    ns = ns_match.group(1) if ns_match else "(global)"
    fields = []
    for raw in text.splitlines():
        m = RX_FIELD.match(raw)
        if m:
            fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
    rows.append((name, kind, rel, ns, family(name, kind, ns), fields))

rows.sort(key=lambda r: (r[4], r[0]))
lines = ["| Type | Namespace | Genre | Famille | Champs (offset) |", "|---|---|---|---|---|"]
for name, kind, rel, ns, fam, fields in rows:
    ch = " ; ".join(fields) if fields else "\u2014"
    lines.append("| `%s` | `%s` | %s | %s | %s |" % (name, ns, kind, fam, ch))
out = os.path.join(HERE, "_entityconfig_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)