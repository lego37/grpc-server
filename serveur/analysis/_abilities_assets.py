"""Inventaire des assets de capacites dans l'export Unity.

Scanne ``unity/ripped_2026_2_0_0/ExportedProject/Assets/**/*.asset`` :
- compte les assets par ``m_Script`` fileID ;
- pour les fileID dominants, cherche des champs signature ;
- liste les noms ``AbilityGroup*``, ``Ability*``, ``StatusEffect*``.

Usage :
    python -u _abilities_assets.py
"""
import collections
import os

from paths import GAME_ROOT

EXPORT = os.path.join(GAME_ROOT, "unity", "ripped_2026_2_0_0",
                      "ExportedProject", "Assets")

SIGS = {
    "_castType": "AbilityGroup",
    "_abilityVisualAsset": "AbilityGroup",
    "_statusEffects": "ApplyStatusEffectAbilityDefinition",
    "_targetAbilityConstraint": "AbilityDefinition (ciblage)",
    "_deckSlot": "BuildUnitFromDeckAbilityDefinition",
    "_loadCapacity": "LoadTargetAbilityDefinition",
    "_unloadRange": "UnloadAbilityDefinition",
    "_setupTime": "SetupAbilityDefinition",
    "PerformActions": "PerformActionAbilityDefinition",
    "_researchTime": "UpgradeTechBuildingAbilityDefinition",
    "_immunityTargetFilter": "GrantImmunityArmyAbilityDefinition",
    "_modifierTargetFilter": "GrantModifierArmyAbilityDefinition",
    "TargetFilters": "TargetPriorityFilterConfig",
    "_lifetime": "StatusEffectDefinition",
}

by_id = collections.Counter()
names = collections.defaultdict(set)
fields = collections.defaultdict(set)

count = 0
for dirpath, _dn, files in os.walk(EXPORT):
    for name in files:
        if not name.endswith(".asset"):
            continue
        path = os.path.join(dirpath, name)
        try:
            text = open(path, encoding="utf-8", errors="replace").read()
        except OSError:
            continue
        count += 1
        marker = "m_Script: {fileID: "
        pos = text.find(marker)
        if pos < 0:
            continue
        fid = text[pos + len(marker):].split(",")[0].strip()
        by_id[fid] += 1
        names[fid].add(name)
        low = text
        for sig, cls in SIGS.items():
            if sig + ":" in low:
                fields[fid].add(cls)

print("assets scannes :", count)
print("\n-- fileID -> count, classes signature, exemples --")
for fid, n in by_id.most_common(40):
    sigs = ",".join(sorted(fields[fid])) or "?"
    ex = ", ".join(sorted(names[fid])[:3])
    print("%-12s %5d  %-55s %s" % (fid, n, sigs, ex))