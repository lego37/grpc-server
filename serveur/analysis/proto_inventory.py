"""proto_inventory.py - inventaire COMPLET du protocole (protos + FrontEmu).

    python analysis/proto_inventory.py

Produit deux fichiers a cote de ce script :

    proto_inventory.md    lisible (tableaux, a coller dans le README)
    proto_inventory.tsv   machine (une ligne par champ d'enveloppe)

Pour chaque champ des enveloppes (FrontServerConsumer, FrontClientConsumer,
GameServerConsumer, GameClientConsumer) le rapport indique :

    - le numero de champ et le type du message
    - si FrontEmu le traite (presence d'un HasField("<champ>") dans le code)
    - la ou les reponses emises (appels emit("<reponse>", ...) du bloc)

But : ne plus jamais se demander "qu'est-ce que le client envoie / qu'est-ce
que je dois repondre". Le script se relance apres chaque modification de
front_emu.py ou des .proto.

Les services des autres protos (account, party, matchmaking, reward, data,
discovery, game_manager, external, debug) sont listes pour memoire : ils sont
server<->server et ne sont PAS ouverts au client de jeu.
"""
import os
import re
import sys
from datetime import datetime

from paths import ANALYSIS, FRONTEMU

PROTO_DIR = os.path.join(FRONTEMU, "proto")
FRONT_EMU = os.path.join(FRONTEMU, "front_emu.py")
OUT_MD = os.path.join(ANALYSIS, "proto_inventory.md")
OUT_TSV = os.path.join(ANALYSIS, "proto_inventory.tsv")

# enveloppes du protocole client, dans l'ordre de lecture
ENVELOPES = [
    ("front_pb", "FrontServerConsumer", "client -> serveur", "FrontService"),
    ("front_pb", "FrontClientConsumer", "serveur -> client", "FrontService"),
    ("game_pb", "GameServerConsumer", "client -> serveur", "GameService"),
    ("game_pb", "GameClientConsumer", "serveur -> client", "GameService"),
]

SCALARS = {
    "double", "float", "int32", "int64", "uint32", "uint64", "sint32",
    "sint64", "fixed32", "fixed64", "sfixed32", "sfixed64", "bool", "string",
    "bytes",
}

RE_MSG = re.compile(r"^\s*message\s+(\w+)\s*\{")
RE_ENUM = re.compile(r"^\s*enum\s+(\w+)\s*\{")
RE_FIELD = re.compile(
    r"^\s*(optional|repeated|required)?\s*([\w.]+)\s+(\w+)\s*=\s*(\d+)\s*;")
RE_RPC = re.compile(r"^\s*rpc\s+(\w+)\s*\((.*?)\)\s*returns\s*\((.*?)\)\s*;")
RE_SERVICE = re.compile(r"^\s*service\s+(\w+)\s*\{")


def parse_protos():
    """{fichier: {'package': str, 'messages': {nom: [champs]},
                  'services': [(nom, [(rpc, in, out)])]}}"""
    out = {}
    for name in sorted(os.listdir(PROTO_DIR)):
        if not name.endswith(".proto"):
            continue
        with open(os.path.join(PROTO_DIR, name), "r", encoding="utf-8",
                  errors="replace") as f:
            lines = f.readlines()
        pkg = ""
        msgs = {}
        svcs = []
        cur = None          # message courant
        depth = 0
        svc = None
        for line in lines:
            s = line.strip()
            if s.startswith("package "):
                pkg = s.split()[1].rstrip(";")
                continue
            m = RE_SERVICE.match(line)
            if m:
                svc = (m.group(1), [])
                svcs.append(svc)
                continue
            if svc:
                r = RE_RPC.match(line)
                if r:
                    svc[1].append((r.group(1), r.group(2), r.group(3)))
                    continue
                if s == "}":
                    svc = None
                continue
            m = RE_MSG.match(line)
            if m:
                cur = m.group(1)
                msgs.setdefault(cur, [])
                depth = 1
                continue
            if cur:
                depth += line.count("{") - line.count("}")
                if depth <= 0:
                    cur = None
                    continue
                fm = RE_FIELD.match(line)
                if fm:
                    msgs[cur].append({
                        "label": fm.group(1) or "",
                        "type": fm.group(2),
                        "name": fm.group(3),
                        "num": int(fm.group(4)),
                    })
        out[name] = {"package": pkg, "messages": msgs, "services": svcs}
    return out


def parse_handlers():
    """{champ: [reponses emises]} d'apres front_emu.py."""
    with open(FRONT_EMU, "r", encoding="utf-8", errors="replace") as f:
        lines = f.readlines()

    handlers = {}
    for i, line in enumerate(lines):
        m = re.search(r'HasField\("([\w]+)"\)', line)
        if not m:
            continue
        field = m.group(1)
        if field in ("message_context",):
            continue
        base = len(line) - len(line.lstrip())
        replies = []
        for nxt in lines[i + 1:]:
            if not nxt.strip():
                continue
            ind = len(nxt) - len(nxt.lstrip())
            if ind <= base:
                break
            em = re.search(r'emit\("([\w]+)"', nxt)
            if em and em.group(1) not in replies:
                replies.append(em.group(1))
            # envois differes : la partie demarre via broadcast_started()
            if "broadcast_started()" in nxt and "game_started" not in replies:
                replies.append("game_started (differe)")
        handlers.setdefault(field, [])
        handlers[field].extend(r for r in replies
                               if r not in handlers[field])
    return handlers


def parse_emitters():
    """{champ: {fonctions}} : ou un champ de reponse est rempli, hors HasField.

    Couvre les envois qui ne passent pas par emit() dans le bloc de dispatch :
    broadcast_started(), la boucle lockstep, les notifications differees...
    """
    with open(FRONT_EMU, "r", encoding="utf-8", errors="replace") as f:
        lines = f.readlines()

    out = {}
    func = "(module)"
    for line in lines:
        m = re.match(r"\s*def\s+(\w+)", line)
        if m:
            func = m.group(1)
            continue
        s = line.strip()
        if not s or s.startswith("#") or "HasField(" in line:
            continue
        for fm in re.finditer(r'emit\("([\w]+)"', line):
            if func != "emit":
                out.setdefault(fm.group(1), set()).add(func)
        for fm in re.finditer(
                r"\.(\w+)\.(?:CopyFrom|add)\(|\.(\w+)\s*=\s*[^=]|\.(\w+)\.\w", line):
            name = fm.group(1) or fm.group(2) or fm.group(3)
            if name and name not in ("message_context",):
                out.setdefault(name, set()).add(func)
    return out


def short_type(t, pkg, all_msgs):
    """common_pb.ProfileData -> common_pb.ProfileData ; Inconnu -> ?"""
    if t in SCALARS:
        return t
    if "." in t:
        return t
    if t in all_msgs:
        return "%s.%s" % (pkg, t)
    return t


def main():
    protos = parse_protos()
    handlers = parse_handlers()
    emitters = parse_emitters()

    # index global des messages : nom court -> (package, fichier)
    index = {}
    for fname, p in protos.items():
        for name in p["messages"]:
            index.setdefault(name, (p["package"], fname, p["messages"][name]))
            index.setdefault("%s.%s" % (p["package"], name),
                             (p["package"], fname, p["messages"][name]))

    rows = []
    for pkg, env, direction, svc in ENVELOPES:
        msgs = None
        for fname, p in protos.items():
            if p["package"] == pkg and env in p["messages"]:
                msgs = p["messages"][env]
                break
        if msgs is None:
            print("!! enveloppe introuvable :", pkg, env)
            continue
        for fl in sorted(msgs, key=lambda x: x["num"]):
            t = short_type(fl["type"], pkg, index)
            if fl["name"] == "message_context":
                rows.append((svc, env, direction, fl["num"], fl["name"], t,
                             fl["label"], "en-tete", "-"))
                continue
            if direction.startswith("client"):
                reps = handlers.get(fl["name"], [])
                if reps:
                    status, reply = "traite", ", ".join(reps)
                elif fl["name"] in handlers:
                    who = emitters.get(fl["name"])
                    status = "traite"
                    reply = ("(reponse differee : %s)" % ", ".join(sorted(who))
                             if who else "(aucune reponse)")
                else:
                    status, reply = "non reference", "-"
            else:
                # message descendant : qui l'emet ?
                direct = [k for k, v in handlers.items() if fl["name"] in v]
                indirect = emitters.get(fl["name"], set())
                if direct or indirect:
                    status = "emis"
                    parts = []
                    if direct:
                        parts.append("reponse a " + ", ".join(sorted(direct)))
                    if indirect:
                        parts.append("dans " + ", ".join(sorted(indirect)))
                    reply = " ; ".join(parts)
                else:
                    status, reply = "jamais emis", "-"
            rows.append((svc, env, direction, fl["num"], fl["name"], t,
                         fl["label"], status, reply))

    # ---------------- markdown
    now = datetime.now().strftime("%Y-%m-%d %H:%M")
    md = []
    md.append("# Inventaire protobuf (genere)\n")
    md.append("Genere le %s par `analysis/proto_inventory.py`.\n" % now)
    md.append("Source : `frontemu/proto/*.proto` + `frontemu/front_emu.py`.\n")
    md.append("**Ne pas editer a la main** : relancer le script apres toute "
              "modification du serveur ou des protos.\n")

    md.append("\n## 1. Services declares\n")
    md.append("| proto | service | rpc | utilise par le client |")
    md.append("|---|---|---|---|")
    for fname, p in protos.items():
        for svcname, rpcs in p["services"]:
            for rpc, i, o in rpcs:
                used = "**oui**" if svcname in ("FrontService", "GameService") \
                    else "non (server<->server)"
                md.append("| %s | %s | `%s(%s) -> %s` | %s |"
                          % (fname, svcname, rpc, i.replace("stream ", ""),
                             o.replace("stream ", ""), used))

    md.append("\n## 2. Enveloppes du protocole client\n")
    md.append("Lecture : `statut` = ce que fait FrontEmu aujourd'hui ; "
              "`reponse` = le ou les champs emis en retour.\n")
    for pkg, env, direction, svc in ENVELOPES:
        md.append("\n### %s.%s  (%s)\n" % (pkg, env, direction))
        md.append("| # | champ | message | statut | reponse / emetteur |")
        md.append("|---|---|---|---|---|")
        for s, e, d, num, name, t, label, status, reply in rows:
            if e == env:
                md.append("| %d | `%s` | `%s` | %s | %s |"
                          % (num, name, t, status, reply))

    # ---------------- detail des messages de reponse
    md.append("\n## 3. Detail des messages de reponse\n")
    md.append("Champs a remplir pour chaque reponse listee ci-dessus "
              "(numeros = tags protobuf).\n")
    seen = set()
    for s, e, d, num, name, t, label, status, reply in rows:
        if d != "serveur -> client" or status != "emis":
            continue
        if t in seen or t not in index:
            continue
        seen.add(t)
        pkg_t, fname_t, fields = index[t]
        md.append("\n#### `%s`  (%s)\n" % (t, fname_t))
        md.append("| # | champ | type | label |")
        md.append("|---|---|---|---|")
        for fl in sorted(fields, key=lambda x: x["num"]):
            md.append("| %d | `%s` | `%s` | %s |"
                      % (fl["num"], fl["name"], fl["type"], fl["label"] or ""))

    md.append("\n## 4. Champs jamais utilises\n")
    md.append("| sens | champ | remarque |")
    md.append("|---|---|---|")
    for s, e, d, num, name, t, label, status, reply in rows:
        if status in ("non reference", "jamais emis"):
            note = ("debug / jamais envoye par ce build"
                    if name == "force_matchmaking_batch"
                    else "aucune trace dans FrontEmu")
            md.append("| %s | `%s` (#%d) | %s |" % (d, name, num, note))

    # ---------------- tsv
    with open(OUT_TSV, "w", encoding="utf-8", newline="\n") as f:
        f.write("service\tdirection\tnum\tchamp\ttype\tlabel\tstatut\treponse\n")
        for s, e, d, num, name, t, label, status, reply in rows:
            f.write("\t".join(str(x) for x in
                              (s, d, num, name, t, label, status, reply)) + "\n")

    with open(OUT_MD, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(md) + "\n")

    n_todo = sum(1 for r in rows
                 if r[2].startswith("client") and r[7] == "non reference")
    print("ecrit :", OUT_MD)
    print("ecrit :", OUT_TSV)
    print("%d champ(s) client non reference(s) dans front_emu.py" % n_todo)
    return 0


def _in_env(env, field, protos):
    for fname, p in protos.items():
        if env in p["messages"]:
            return any(fl["name"] == field for fl in p["messages"][env])
    return False


if __name__ == "__main__":
    sys.exit(main())
