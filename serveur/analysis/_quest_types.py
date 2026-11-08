"""Fige la liste LOT-14 (quetes, alertes et social).

Prend les types des familles Quest*/Alert*/Ping*/Party*/Social*/Reward-daily
encore absents de la documentation hors LEDGER.

Sortie : _quest_types.txt
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
DIFFABLE = os.path.join(REPO, "DiffableCs")
DOCS = os.path.join(REPO, "Documentation")

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

PAT = re.compile(
    r"^(Quest|Alert|Ping|Party|Social|Daily|Weekly|PlayerMatch|LocalPlayer|"
    r"TailoredUX|FTUEArmy|ArmyToProto|UIPlayerFunds|UIPlayer|MatchData|"
    r"Leaderboard|Friend|RewardClaim|RewardTrack|RewardItemEntitlement)")

# Types explicitement cites par la roadmap.
EXTRA = {
    "QuestUtil", "AlertEventCreator", "AlertContext", "AlertPrefab", "AlertPriority",
    "AlertType", "AlertPrefabsConfig", "PingType", "PlayerPingSignal",
    "AlertPingSignal", "LocalPlayerInfoCache", "PlayerMatchEntry", "UIPlayerFunds",
    "ArmyToProto", "FTUEArmyToProto",
}


def corpus():
    chunks = []
    for dirpath, dirnames, filenames in os.walk(DOCS):
        dirnames[:] = [d for d in dirnames if d != ".git"]
        for name in filenames:
            if not name.endswith(".md"):
                continue
            rel = os.path.relpath(os.path.join(dirpath, name), DOCS).replace("\\", "/")
            if rel.startswith("LEDGER/"):
                continue
            chunks.append(open(os.path.join(dirpath, name), encoding="utf-8",
                               errors="replace").read())
    return "\n".join(chunks)


doc = corpus()


def in_doc(name):
    return re.search(r"(^|[^A-Za-z0-9_])" + re.escape(name) +
                     r"([^A-Za-z0-9_]|$)", doc) is not None


rows = []
for directory in os.listdir(DIFFABLE):
    if not (directory.startswith("RGame") or directory.startswith("Assembly-CSharp")):
        continue
    for dirpath, _dn, filenames in os.walk(os.path.join(DIFFABLE, directory)):
        for name in filenames:
            if not name.endswith(".cs"):
                continue
            path = os.path.join(dirpath, name)
            text = open(path, encoding="utf-8-sig", errors="replace").read()
            m = RX_NS.search(text)
            ns = m.group(1) if m else "(global)"
            if ns.endswith("Pb"):            # protos generes -> LOT-15
                continue
            rel = os.path.relpath(path, DIFFABLE)
            for tm in RX_TYPE.finditer(text):
                nm = tm.group(2)
                if nm.startswith("<"):
                    continue
                if in_doc(nm) and nm not in EXTRA:
                    continue
                if PAT.match(nm) or nm in EXTRA:
                    rows.append((nm, tm.group(1), rel, ns))

seen = set()
out = []
for r in sorted(rows):
    if r[0] in seen:
        continue
    seen.add(r[0])
    out.append(r)

with open(os.path.join(HERE, "_quest_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel, ns in out:
        fh.write("%s\t%s\t%s\t%s\n" % (name, kind, rel, ns))

print(len(out), "types")
for name, kind, rel, ns in out:
    print("%-38s %-9s %-32s %s" % (name, kind, ns, rel))
