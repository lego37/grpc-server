"""Compte les assets d'une famille (ScriptableObject) dans l'export 2026.

Deux methodes, dans cet ordre :

1. **`fileID` de `m_Script`** (exact). Les assets exportes partagent le GUID de
   script factice ``dd44eea2348736c5433002f2f1066f5a``, mais le ``fileID`` est
   propre a chaque ``MonoScript`` d'assembly. Deux assets de la meme classe
   partagent le meme ``fileID``.
2. **champs signature** (approximatif), pour les classes sans ``fileID`` connu.

Usage :
    python -u _audit_asset_signatures.py
    python -u _audit_asset_signatures.py --class ObjectiveDefinition
    python -u _audit_asset_signatures.py --fileid 868490889
    python -u _audit_asset_signatures.py --signature MaFamille=ChampA,ChampB

Sortie : nombre d'assets par famille ; avec ``--class``/``--fileid``, liste des
chemins.
"""
import argparse
import collections
import os
import re

from paths import GAME_ROOT

EXPORT = os.path.join(GAME_ROOT, "unity", "ripped_2026_2_0_0",
                      "ExportedProject", "Assets")

# fileID de m_Script -> classe (verifie sur un asset de nom explicite)
FILEIDS = collections.OrderedDict([
    ("ObjectiveController", "1646351328"),
    ("MissionDefinition", "1070452320"),
    ("ObjectiveDefinition", "868490889"),
    ("OpponentObjectiveDefinition", "-1104367014"),
    ("OpponentObjectiveDefinition (FTUE)", "-1457404357"),
    ("MenuObjectiveStepDefinition", "-444890791"),
    ("DynamicTutorialTipDefinition", "501694324"),
    ("DynamicTutorialTipGroupDefinition", "579520227"),
    ("ProvingGroundsDefinition", "-569478085"),
    ("EventCollectionTable", "848339417"),
    ("EventConfigAsset", "385062202"),
])

# champs signature (fallback) : tous doivent etre presents
SIGNATURES = collections.OrderedDict([
    ("ObjectiveDefinition", ["MetaDataArray:", "ShouldShowPointer:"]),
    ("MenuObjectiveStepDefinition", ["Highlighter:", "m_TableReference:"]),
    ("EventCollection", ["EventConfigAsset:"]),
    ("EventConfigAsset", ["OnceInALifeTime:"]),
])

RX_SCRIPT = re.compile(
    r"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]{32})")


def scan():
    by_fileid = collections.defaultdict(list)
    texts = {}
    for dirpath, _dn, filenames in os.walk(EXPORT):
        for name in filenames:
            if not name.endswith(".asset"):
                continue
            path = os.path.join(dirpath, name)
            try:
                text = open(path, encoding="utf-8", errors="replace").read()
            except OSError:
                continue
            rel = os.path.relpath(path, EXPORT)
            texts[rel] = text
            match = RX_SCRIPT.search(text)
            if match:
                by_fileid[match.group(1)].append(rel)
    return by_fileid, texts


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--class", dest="klass", default=None)
    parser.add_argument("--fileid", default=None)
    parser.add_argument("--signature", nargs="*", default=[])
    args = parser.parse_args()

    by_fileid, texts = scan()
    print("assets .asset scannes : %d" % len(texts))

    print("\n-- par fileID de m_Script (exact) --")
    for label, fid in FILEIDS.items():
        print("%5d  %-40s fileID=%s" % (len(by_fileid.get(fid, [])), label, fid))

    signatures = collections.OrderedDict(SIGNATURES)
    for raw in args.signature:
        if "=" not in raw:
            raise SystemExit("format attendu: Famille=ChampA,ChampB")
        family, keys = raw.split("=", 1)
        signatures[family] = [k for k in keys.split(",") if k]

    print("\n-- par champs signature (approximatif) --")
    sig_hits = {}
    for family, keys in signatures.items():
        hits = [rel for rel, text in texts.items() if all(k in text for k in keys)]
        sig_hits[family] = hits
        print("%5d  %s" % (len(hits), family))

    if args.klass:
        fid = FILEIDS.get(args.klass)
        if fid is None:
            raise SystemExit("classe inconnue: %s" % args.klass)
        print("\n--- %s (fileID %s) ---" % (args.klass, fid))
        for rel in sorted(by_fileid.get(fid, [])):
            print("  " + rel)
    if args.fileid:
        print("\n--- fileID %s ---" % args.fileid)
        for rel in sorted(by_fileid.get(args.fileid, [])):
            print("  " + rel)


if __name__ == "__main__":
    main()