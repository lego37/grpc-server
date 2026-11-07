"""Genere la table Markdown des types LOT-04 a partir de _abilities_types.txt.

Colonnes : Type | Genre | Famille | Champs (offset).
La famille est derivee du suffixe du nom (heuristique de classement).
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_abilities_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\s*(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+(\w+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")


def family(name, kind):
    if kind == "interface":
        return "Interface"
    if kind == "enum":
        return "Enum"
    if name.endswith("AbilityDefinition"):
        return "Definition"
    if name.endswith("AbilityConfig"):
        return "Config"
    if name.endswith("AbilityGroup"):
        return "Group"
    if name.endswith("Caster"):
        return "Caster"
    if name.endswith("AbilityDefinition".replace("Definition", "AbilityUpgrade")) or name.endswith("Upgrade"):
        return "Upgrade"
    if name.startswith("Target") or "Target" in name:
        return "Ciblage"
    if name.startswith("StatusEffect") or "StatusEffect" in name:
        return "Statut"
    if name in ("ResourceCost", "Charges", "Prerequisite", "LabelFilter",
                "GenericLabelFilter", "Modifier", "AttackModifier",
                "UnitPlacementRules"):
        return "Support de donnees"
    if "Table" in name:
        return "Table d'assets"
    if "Button" in name or name in ("AbilityTooltip", "UnitAbilityPanel",
                                    "UnitAbilityCrispOutput", "TooltipUnitCasters"):
        return "UI / entree"
    if "Execute" in name or name in ("CasterInputResult",):
        return "Commande"
    return "Aptitude specifique"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    path = os.path.join(DIFF, rel)
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    fields = []
    for raw in text.splitlines():
        m = RX_FIELD.match(raw)
        if m:
            fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
    rows.append((name, kind, rel, family(name, kind), fields))

print("| Type | Genre | Famille | Champs (offset) |")
print("|---|---|---|---|")
for name, kind, rel, fam, fields in rows:
    ch = " ; ".join(fields) if fields else "—"
    print("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))