"""Liste de reference LOT-04 (capacites/combat) : types Uncapped selectionnes.

Regle : namespace exact ``Uncapped``, nom contenant un mot-cle capacite/cast/
cible/statut, **moins** les types deja couverts par un autre lot
(signaux, conditions generiques, attribut d'editeur de deck).

Sortie : ``_abilities_types.txt`` (nom<TAB>genre<TAB>fichier) et la liste des
noms seuls.
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "_abilities_types.txt")

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)
RX_NAME = re.compile(r"Ability|StatusEffect|Caster|TargetPriority|TargetState|"
                     r"TargetGround|TargetUnit|AlwaysCastable|BestPosition|"
                     r"TargetAbility|TargetConstraint|UnitTargetInput")

EXCLUDE = {
    "CasterActivatedSignal",          # LOT-03 (signaux)
    "CasterDeactivatedSignal",        # LOT-03
    "TargetUnitTypeCondition",        # LOT-11 (conditions)
    "AbilitySlotEditorAttribute",     # editeur de deck (LOT-12/deck)
}

# Types de soutien du modele de donnees des capacites (noms sans mot-cle).
EXTRA = {
    "ResourceCost", "Charges", "Prerequisite", "LabelFilter",
    "GenericLabelFilter", "Modifier", "AttackModifier", "UnitPlacementRules",
}

rows = []
for directory in os.listdir(DIFF):
    if not directory.startswith("RGame"):
        continue
    root = os.path.join(DIFF, directory)
    for dirpath, _dn, files in os.walk(root):
        for name in files:
            if not name.endswith(".cs"):
                continue
            path = os.path.join(dirpath, name)
            text = open(path, encoding="utf-8-sig", errors="replace").read()
            m = RX_NS.search(text)
            ns = m.group(1) if m else "(global)"
            if ns != "Uncapped":
                continue
            for tm in RX_TYPE.finditer(text):
                kind, tname = tm.group(1), tm.group(2)
                if (RX_NAME.search(tname) or tname in EXTRA) and tname not in EXCLUDE:
                    rows.append((tname, kind, os.path.relpath(path, DIFF)))

rows.sort()
with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
    for t, k, p in rows:
        fh.write("%s\t%s\t%s\n" % (t, k, p))
print(len(rows), "types ->", OUT)
for t, k, p in rows:
    print("%-46s %-9s %s" % (t, k, p))