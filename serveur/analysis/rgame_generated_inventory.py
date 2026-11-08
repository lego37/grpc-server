#!/usr/bin/env python3
"""Inventaire exhaustif de RGame.Generated (build retail 37822).

Sources :
  - DiffableCs/RGame.Generated/*.cs  : surface C# exacte (classes, tags, types,
    oneofs, enums, services). Les corps sont des stubs, mais les signatures et
    les constantes `XxxFieldNumber` sont celles du build.
  - serveur/analysis/proto/*.recovered.proto : FileDescriptorProto recuperes
    dans GameAssembly.dll (noms snake_case, labels, packages, services).

Sorties (par defaut dans Documentation/reseau_et_steam/preuves/2026-10-31/
rgame_generated/) :
  - inventory.json       : structure complete
  - champs.tsv           : un champ par ligne
  - messages.tsv         : un message par ligne
  - enums.tsv            : une valeur d'enum par ligne
  - services.tsv         : un RPC par ligne
  - rapport.txt          : rapprochement C# <-> proto, ecarts

Usage :
  py -3.11 rgame_generated_inventory.py [--out DOSSIER]
"""

from __future__ import annotations

import argparse
import json
import os
import re
import sys
from collections import Counter, OrderedDict, defaultdict

ROOT = r"E:\Battle Aces (Beta)\work"
GEN = os.path.join(ROOT, "DiffableCs", "RGame.Generated")
PROTO = os.path.join(ROOT, "serveur", "analysis", "proto")
DOC_DIR = os.path.join(ROOT, "Documentation", "reseau_et_steam")
DEFAULT_OUT = os.path.join(DOC_DIR, "preuves", "2026-10-31", "rgame_generated")
DEFAULT_MD = os.path.join(DOC_DIR, "rgame_generated", "annexes")

# Namespace C# -> packages proto candidats.
NS_PACKAGES = {
    "AccountPb": ["account_pb"],
    "BusinessIntelligencePb": [
        "business_intelligence_pb", "bi_server_account_pb", "bi_server_front_pb",
        "bi_server_game_pb", "bi_server_matchmaking_pb", "bi_server_reward_pb",
    ],
    "CommonPb": [
        "common_pb", "common_data_pb", "common_debug_server_pb",
        "common_errors_pb", "common_game_pb", "common_matchmaking_pb",
        "common_party_pb", "common_reward_pb", "common_server_pb",
        "common_social_link_server_pb", "common_service_data_pb",
    ],
    "DataPb": ["data_pb"],
    "DiscoveryPb": ["discovery_pb"],
    "ExternalPb": ["external_pb", "external_debug_server_pb"],
    "FrontPb": ["front_pb", "front_party_pb", "front_matchmaking_pb", "front_debug_pb"],
    "GameManagerPb": ["game_manager_pb"],
    "GamePb": [
        "game_pb", "game_messages_pb", "game_config_pb", "game_abilities_pb",
        "game_debug_pb", "game_structures_pb", "game_types_pb",
    ],
    "MatchmakingPb": ["matchmaking_pb"],
    "PartyPb": ["party_pb"],
    "RewardPb": ["reward_pb"],
}

SCALARS = {
    "double": "double", "float": "float", "int64": "int64", "uint64": "uint64",
    "int32": "int32", "fixed64": "fixed64", "fixed32": "fixed32", "bool": "bool",
    "string": "string", "bytes": "bytes", "uint32": "uint32", "sfixed32": "sfixed32",
    "sfixed64": "sfixed64", "sint32": "sint32", "sint64": "sint64",
}

CS_SCALARS = {
    "Double": "double", "Single": "float", "Int64": "int64", "UInt64": "uint64",
    "Int32": "int32", "UInt32": "uint32", "Boolean": "bool", "String": "string",
    "ByteString": "bytes", "bool": "bool", "int": "int32", "uint": "uint32",
    "long": "int64", "ulong": "uint64", "float": "float", "double": "double",
    "string": "string", "byte[]": "bytes",
}


def snake(name: str) -> str:
    """PascalCase -> snake_case (approximation pour les messages non recuperes)."""
    s = re.sub(r"(.)([A-Z][a-z]+)", r"\1_\2", name)
    s = re.sub(r"([a-z0-9])([A-Z])", r"\1_\2", s)
    return s.lower()


def read_text(path: str) -> str:
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        return f.read()


# ---------------------------------------------------------------------------
# Parsing .proto recuperes
# ---------------------------------------------------------------------------

class ProtoMessage:
    def __init__(self, package: str, name: str, file: str, parent: str = ""):
        self.package = package
        self.name = name
        self.full = ".".join(x for x in (package, parent, name) if x)
        self.file = file
        self.parent = parent
        self.fields: list[dict] = []
        self.oneofs: list[str] = []
        self.enums: list[dict] = []


def parse_proto(path: str) -> dict:
    text = read_text(path)
    fname = os.path.basename(path).replace(".recovered.proto", ".proto")
    pkg = ""
    m = re.search(r"^package\s+([\w.]+)\s*;", text, re.M)
    if m:
        pkg = m.group(1)
    result = {
        "file": fname, "package": pkg, "messages": [], "enums": [], "services": [],
        "imports": re.findall(r'^import\s+"([^"]+)"', text, re.M),
    }
    stack: list[ProtoMessage] = []
    current_oneof = None
    for raw in text.splitlines():
        line = raw.strip()
        if not line:
            continue
        if line.startswith("// oneof "):
            current_oneof = line.split("// oneof ", 1)[1].strip()
            if stack:
                stack[-1].oneofs.append(current_oneof)
            continue
        if line.startswith("message "):
            name = line.split()[1].strip("{ ")
            parent = ".".join(m.name for m in stack)
            msg = ProtoMessage(pkg, name, fname, parent)
            result["messages"].append(msg)
            stack.append(msg)
            current_oneof = None
            continue
        if line.startswith("enum "):
            name = line.split()[1].strip("{ ")
            # enum imbrique ou top-level
            result["enums"].append({
                "name": name, "parent": ".".join(m.name for m in stack),
                "full": ".".join([pkg] + [m.name for m in stack] + [name]),
                "file": fname, "values": [],
            })
            continue
        if line == "}":
            if stack:
                stack.pop()
            current_oneof = None
            continue
        if line.startswith("service "):
            name = line.split()[1].strip("{ ")
            result["services"].append({"name": name, "file": fname, "package": pkg, "rpcs": []})
            continue
        if line.startswith("rpc "):
            mm = re.match(
                r"rpc\s+(\w+)\s*\(\s*(stream\s+)?([\w.]+)\s*\)\s*returns\s*\(\s*(stream\s+)?([\w.]+)\s*\)",
                line,
            )
            if mm and result["services"]:
                result["services"][-1]["rpcs"].append({
                    "name": mm.group(1),
                    "client_streaming": bool(mm.group(2)),
                    "input": mm.group(3),
                    "server_streaming": bool(mm.group(4)),
                    "output": mm.group(5),
                })
            continue
        # valeur d'enum : NAME = 0;
        if result["enums"] and re.match(r"^\w+\s*=\s*-?\d+\s*;$", line):
            em = re.match(r"^(\w+)\s*=\s*(-?\d+)\s*;$", line)
            if em:
                result["enums"][-1]["values"].append({"name": em.group(1), "number": int(em.group(2))})
            continue
        # champ
        fm = re.match(
            r"^(optional|repeated|required)?\s*(map<[^>]+>|[\w.]+)\s+(\w+)\s*=\s*(\d+)\s*;$",
            line,
        )
        if fm and stack:
            label = fm.group(1) or "optional"
            typ = fm.group(2)
            stack[-1].fields.append({
                "name": fm.group(3),
                "number": int(fm.group(4)),
                "type": typ,
                "label": label,
                "oneof": current_oneof,
            })
            continue
    return result


# ---------------------------------------------------------------------------
# Parsing C# genere
# ---------------------------------------------------------------------------

class CsMessage:
    def __init__(self, ns: str, name: str, file: str):
        self.ns = ns
        self.name = name
        self.file = file
        self.fields: list[dict] = []
        self.oneofs: list[dict] = []
        self.properties: dict[str, str] = {}


def parse_cs(path: str) -> dict:
    text = read_text(path)
    ns_m = re.search(r"^namespace\s+([\w.]+);", text, re.M)
    ns = ns_m.group(1) if ns_m else ""
    base = os.path.basename(path)[:-3]
    out = {"namespace": ns, "messages": [], "enums": [], "services": [], "reflection": None}

    if re.match(rf"^{re.escape(base)}Reflection$", path and os.path.basename(path)[:-3]):
        out["reflection"] = os.path.basename(path)[:-3]

    # message
    for m in re.finditer(r"public sealed class (\w+) : IMessage<\1>", text):
        name = m.group(1)
        # bloc jusqu'a la fin de la classe : on prend tout le fichier, les
        # constantes et proprietes sont propres a cette classe.
        msg = CsMessage(ns, name, os.path.basename(path))
        for cm in re.finditer(r"public const int (\w+)FieldNumber = (\d+);", text):
            msg.fields.append({"cs_name": cm.group(1), "number": int(cm.group(2))})
        # oneof case enum
        om = re.search(
            r"internal enum (\w+OneofCase)\s*\{(.*?)\}", text, re.S)
        if om:
            cases = []
            for vm in re.finditer(r"^\s*(\w+)\s*=\s*(\d+),?\s*$", om.group(2), re.M):
                if vm.group(1) != "None":
                    cases.append({"name": vm.group(1), "number": int(vm.group(2))})
            msg.oneofs.append({"name": om.group(1), "cases": cases})
        # proprietes : ligne "public Type Name" suivie d'une ligne "{"
        lines = text.splitlines()
        for i, line in enumerate(lines):
            pm = re.match(
                r"^\tpublic\s+(?!static\b|override\b|virtual\b|const\b|readonly\b|event\b|delegate\b)"
                r"([A-Za-z0-9_.<>,\[\]\? ]+?)\s+(\w+)\s*$",
                line,
            )
            if not pm:
                continue
            # la ligne suivante non vide doit etre "{"
            j = i + 1
            while j < len(lines) and not lines[j].strip():
                j += 1
            if j >= len(lines) or lines[j].strip() != "{":
                continue
            msg.properties[pm.group(2)] = pm.group(1).strip()
        out["messages"].append(msg)

    # enum
    for em in re.finditer(r"public enum (\w+)\s*\{(.*?)\}", text, re.S):
        vals = []
        for vm in re.finditer(r"^\s*(\w+)\s*=\s*(-?\d+),?\s*$", em.group(2), re.M):
            vals.append({"name": vm.group(1), "number": int(vm.group(2))})
        out["enums"].append({"name": em.group(1), "values": vals, "file": os.path.basename(path)})

    # service
    sm = re.search(r"public static class (\w+Service)\s*\{", text)
    if sm:
        svc = {"name": sm.group(1), "file": os.path.basename(path), "rpcs": []}
        seen = set()
        for rm in re.finditer(
            r"public override (Async[A-Za-z]+Call)<([^,<>]+),\s*([^<>]+)>\s+(\w+)\(",
            text,
        ):
            # grpc_csharp_plugin genere deux surcharges par RPC (headers puis
            # CallOptions) ; on ne garde que la premiere.
            if rm.group(4) in seen:
                continue
            seen.add(rm.group(4))
            svc["rpcs"].append({
                "name": rm.group(4), "kind": rm.group(1),
                "input": rm.group(2).strip(), "output": rm.group(3).strip(),
            })
        out["services"].append(svc)

    # classes d'infrastructure generees par grpc (base/client, reflection,
    # cache de messages) : elles existent dans le build mais ne sont pas des
    # messages protobuf.
    sb = re.search(r"(?:internal\s+abstract|internal\s+sealed|public\s+abstract)\s+class\s+(\w+ServiceBase)\b", text)
    sc = re.search(r"(?:internal|public)\s+class\s+(\w+ServiceClient)\b", text)
    refl = re.search(r"public static class (\w+PbReflection)\b", text)
    helper = "__Helper_MessageCache" if "class __Helper_MessageCache" in text else None
    if sb or sc or refl or helper:
        out["infra"] = {
            "service_base": sb.group(1) if sb else None,
            "service_client": sc.group(1) if sc else None,
            "reflection": refl.group(1) if refl else None,
            "helper": helper,
        }

    return out


# ---------------------------------------------------------------------------
# Rapprochement
# ---------------------------------------------------------------------------

def cs_type_to_proto(cs_type: str) -> tuple[str, str]:
    """Retourne (label, type) depuis un type C# de propriete."""
    t = cs_type.strip()
    if t.startswith("RepeatedField<"):
        inner = t[len("RepeatedField<"):-1].strip()
        return "repeated", CS_SCALARS.get(inner, inner)
    if t.startswith("MapField<"):
        inner = t[len("MapField<"):-1].strip()
        parts = [p.strip() for p in inner.split(",")]
        if len(parts) == 2:
            key, val = (CS_SCALARS.get(p, p) for p in parts)
            return "map", f"map<{key}, {val}>"
        return "map", inner
    return "optional", CS_SCALARS.get(t, t)


def build_inventory() -> tuple[dict, list[str]]:
    protos = []
    for fn in sorted(os.listdir(PROTO)):
        if fn.endswith(".recovered.proto"):
            protos.append(parse_proto(os.path.join(PROTO, fn)))
    proto_msgs = {}   # simple name -> list[(proto_file, ProtoMessage)]
    proto_enums = {}
    for p in protos:
        for m in p["messages"]:
            proto_msgs.setdefault(m.name, []).append((p["file"], m))
        for e in p["enums"]:
            proto_enums.setdefault(e["name"], []).append((p["file"], e))

    cs_files = []
    for dirpath, _, files in os.walk(GEN):
        for fn in sorted(files):
            if fn.endswith(".cs"):
                cs_files.append(os.path.join(dirpath, fn))

    inv = {
        "generated_files": len(cs_files),
        "namespaces": {},
        "proto_files": [
            {"file": p["file"], "package": p["package"],
             "messages": len(p["messages"]), "enums": len(p["enums"]),
             "services": [s["name"] for s in p["services"]]}
            for p in protos
            # Les fichiers vides (`syntax`/`package` seulement) sont des
            # reliquats d'extraction : ils ne decrivent rien.
            if p["messages"] or p["enums"] or p["services"]
        ],
        "messages": [],
        "enums": [],
        "services": [],
        "oneof_enums": [],
        "infra": [],
    }
    report = []

    # index des messages proto par (package, nom)
    by_pkg_name = defaultdict(list)
    for p in protos:
        for m in p["messages"]:
            by_pkg_name[(p["package"], m.name)].append((p["file"], m))

    for path in cs_files:
        rel = os.path.relpath(path, GEN).replace("\\", "/")
        parsed = parse_cs(path)
        ns = parsed["namespace"]
        is_proto_ns = ns in NS_PACKAGES
        if ns:
            inv["namespaces"].setdefault(ns, {"files": 0, "messages": 0, "enums": 0, "services": 0})
            inv["namespaces"][ns]["files"] += 1
        for msg in parsed["messages"]:
            if ns:
                inv["namespaces"][ns]["messages"] += 1
            # prototypes candidats
            candidates = []
            for pkg in NS_PACKAGES.get(ns, []):
                candidates.extend(by_pkg_name.get((pkg, msg.name), []))
            if not candidates and is_proto_ns:
                candidates = proto_msgs.get(msg.name, [])
            # choisir le candidat qui partage le plus de tags
            cs_tags = {f["number"] for f in msg.fields}
            best = None
            best_score = -1
            for pf, pm in candidates:
                score = len(cs_tags & {f["number"] for f in pm.fields})
                if score > best_score:
                    best_score, best = score, (pf, pm)
            proto_file, proto_msg = best if best else (None, None)
            oneof_fields = {}
            for oneof in msg.oneofs:
                for case in oneof["cases"]:
                    oneof_fields[case["number"]] = (oneof["name"], case["name"])

            fields = []
            proto_by_num = {f["number"]: f for f in proto_msg.fields} if proto_msg else {}
            for cf in sorted(msg.fields, key=lambda x: x["number"]):
                num = cf["number"]
                pf = proto_by_num.get(num)
                label, typ = cs_type_to_proto(msg.properties.get(cf["cs_name"], ""))
                if pf:
                    pname = pf["name"]
                    ptype = pf["type"]
                    plabel = pf["label"]
                    if plabel == "optional" and pf["type"].startswith("map<"):
                        plabel = "map"
                    # Le descripteur recupere rend les map() comme un champ
                    # repeated vers l'entree synthetique `XxxEntry`. Le C#
                    # (MapField<...>) est la source fiable pour le label.
                    if label == "map":
                        plabel, ptype = "map", typ
                    oneof = pf.get("oneof") or (oneof_fields.get(num, (None,))[0])
                else:
                    pname = snake(cf["cs_name"])
                    ptype = typ
                    plabel = label
                    oneof = oneof_fields.get(num, (None,))[0]
                fields.append({
                    "number": num,
                    "cs_name": cf["cs_name"],
                    "proto_name": pname,
                    "cs_type": msg.properties.get(cf["cs_name"], ""),
                    "proto_type": ptype,
                    "label": plabel,
                    "oneof": oneof,
                })
            msg_out = {
                "namespace": ns, "name": msg.name, "file": rel,
                "proto_file": proto_file,
                "proto_package": proto_msg.package if proto_msg else None,
                "matched": proto_msg is not None,
                "cs_field_count": len(msg.fields),
                "proto_field_count": len(proto_msg.fields) if proto_msg else 0,
                "fields": fields,
            }
            inv["messages"].append(msg_out)
            if not is_proto_ns:
                # Sim / FlatBuffers : pas du protobuf, documente a part.
                pass
            elif proto_msg is None:
                report.append(f"MESSAGE SANS PROTO : {ns}.{msg.name} ({rel})")
            else:
                cs_set = {f["number"] for f in msg.fields}
                pr_set = {f["number"] for f in proto_msg.fields}
                if cs_set != pr_set:
                    report.append(
                        f"TAGS DIFFERENTS : {ns}.{msg.name} C#={sorted(cs_set)} "
                        f"proto={sorted(pr_set)} ({proto_file})"
                    )
                if len(cs_set) != len(pr_set):
                    report.append(
                        f"COMPTE DIFFERENT : {ns}.{msg.name} C#={len(cs_set)} "
                        f"proto={len(pr_set)} ({proto_file})"
                    )

        for en in parsed["enums"]:
            if ns:
                inv["namespaces"][ns]["enums"] += 1
            cands = []
            if is_proto_ns:
                for pkg in NS_PACKAGES.get(ns, []):
                    for pf, pe in proto_enums.get(en["name"], []):
                        if pe.get("full", "").startswith(pkg + ".") or pe.get("file", "").startswith(pkg.replace("_pb", "")):
                            cands.append((pf, pe))
                if not cands:
                    cands = proto_enums.get(en["name"], [])
            pe = cands[0][1] if cands else None
            enum_out = {
                "namespace": ns, "name": en["name"], "file": en["file"],
                "proto_file": cands[0][0] if cands else None,
                "matched": pe is not None, "values": en["values"],
                "proto_values": pe["values"] if pe else [],
            }
            inv["enums"].append(enum_out)
            if not is_proto_ns:
                pass
            elif pe is None:
                report.append(f"ENUM SANS PROTO : {ns}.{en['name']} ({en['file']})")
            else:
                # Les noms C# perdent le prefixe proto (BUILD_RELEASE_CBT3 ->
                # Cbt3) : on compare les couples (nombre, effectif), pas les
                # libelles.
                cs_nums = sorted(v["number"] for v in en["values"])
                pr_nums = sorted(v["number"] for v in pe["values"])
                if cs_nums != pr_nums:
                    report.append(
                        f"ENUM VALEURS DIFFERENTES : {ns}.{en['name']} "
                        f"C#={cs_nums} proto={pr_nums} ({cands[0][0]})"
                    )

        for svc in parsed["services"]:
            if ns:
                inv["namespaces"][ns]["services"] += 1
            # retrouver le proto service par nom
            psvc = None
            pfile = None
            for p in protos:
                for s in p["services"]:
                    if s["name"] == svc["name"]:
                        psvc, pfile = s, p["file"]
            inv["services"].append({
                "namespace": ns, "name": svc["name"], "file": svc["file"],
                "proto_file": pfile, "matched": psvc is not None,
                "csharp_rpcs": svc["rpcs"],
                "proto_rpcs": psvc["rpcs"] if psvc else [],
            })
            if psvc is None:
                report.append(f"SERVICE SANS PROTO : {ns}.{svc['name']}")
            else:
                cs_rpcs = [(r["name"], r["input"], r["output"]) for r in svc["rpcs"]]
                pr_rpcs = [
                    (r["name"], r["input"].split(".")[-1], r["output"].split(".")[-1])
                    for r in psvc["rpcs"]
                ]
                if cs_rpcs != pr_rpcs:
                    report.append(
                        f"SERVICE RPC DIFFERENT : {ns}.{svc['name']} "
                        f"C#={cs_rpcs} proto={pr_rpcs}"
                    )

        # oneof cases (enum imbriquee dans un message)
        for msg in parsed["messages"]:
            for oneof in msg.oneofs:
                inv["oneof_enums"].append({
                    "namespace": ns, "message": msg.name,
                    "name": oneof["name"], "cases": oneof["cases"],
                    "file": os.path.basename(path),
                })

        # infrastructure grpc (base/client, reflection, cache de messages)
        infra = parsed.get("infra")
        if infra:
            inv["infra"].append({
                "namespace": ns, "file": os.path.basename(path), **infra,
            })

    # proto messages sans classe C#
    cs_msg_names = {(m["namespace"], m["name"]) for m in inv["messages"]}
    for p in protos:
        for m in p["messages"]:
            if (m.package_to_ns if hasattr(m, "package_to_ns") else None):
                pass
    # mapping package -> namespace
    pkg_to_ns = {}
    for ns, pkgs in NS_PACKAGES.items():
        for pkg in pkgs:
            pkg_to_ns[pkg] = ns
    for p in protos:
        ns = pkg_to_ns.get(p["package"])
        for m in p["messages"]:
            if m.parent:
                # entree de map imbriquee (ex. MetadataEntry), pas une classe
                continue
            if ns and (ns, m.name) not in cs_msg_names:
                report.append(f"PROTO SANS CLASSE C# : {p['package']}.{m.name} ({p['file']})")

    return inv, report


def write_outputs(inv: dict, report: list[str], outdir: str) -> None:
    os.makedirs(outdir, exist_ok=True)
    with open(os.path.join(outdir, "inventory.json"), "w", encoding="utf-8") as f:
        json.dump(inv, f, ensure_ascii=False, indent=1)

    with open(os.path.join(outdir, "champs.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("namespace\tmessage\tproto_file\tnumber\tchamp_cs\tchamp_proto\ttype_cs\ttype_proto\tlabel\toneof\n")
        for m in inv["messages"]:
            for fl in m["fields"]:
                f.write("\t".join(str(x) if x is not None else "" for x in [
                    m["namespace"], m["name"], m["proto_file"], fl["number"],
                    fl["cs_name"], fl["proto_name"], fl["cs_type"], fl["proto_type"],
                    fl["label"], fl["oneof"],
                ]) + "\n")

    with open(os.path.join(outdir, "messages.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("namespace\tmessage\tproto_file\tproto_package\tchamps_cs\tchamps_proto\tapparie\n")
        for m in inv["messages"]:
            f.write("\t".join(str(x) if x is not None else "" for x in [
                m["namespace"], m["name"], m["proto_file"], m["proto_package"],
                m["cs_field_count"], m["proto_field_count"], m["matched"],
            ]) + "\n")

    with open(os.path.join(outdir, "enums.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("namespace\tenum\tproto_file\tvaleur\tnombre\n")
        for e in inv["enums"]:
            for v in e["values"]:
                f.write("\t".join(str(x) if x is not None else "" for x in [
                    e["namespace"], e["name"], e["proto_file"], v["name"], v["number"],
                ]) + "\n")

    with open(os.path.join(outdir, "services.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("namespace\tservice\tproto_file\trpc\tentree\tsortie\tclient_stream\tserver_stream\n")
        for s in inv["services"]:
            for r in s["csharp_rpcs"]:
                f.write("\t".join([
                    s["namespace"], s["name"], s["proto_file"] or "",
                    r["name"], r["input"], r["output"], "oui", "oui",
                ]) + "\n")

    with open(os.path.join(outdir, "rapport.txt"), "w", encoding="utf-8", newline="\n") as f:
        f.write("# Rapprochement RGame.Generated / protos recuperes\n\n")
        f.write(f"Fichiers C# : {inv['generated_files']}\n")
        f.write(f"Messages C# : {len(inv['messages'])}\n")
        f.write(f"Enums C# : {len(inv['enums'])}\n")
        f.write(f"Services C# : {len(inv['services'])}\n\n")
        if report:
            f.write("\n".join(report) + "\n")
        else:
            f.write("Aucun ecart.\n")


# ---------------------------------------------------------------------------
# Rendu Markdown (annexes de documentation)
# ---------------------------------------------------------------------------

ANNEX_NS_ORDER = [
    "FrontPb", "GamePb", "CommonPb", "AccountPb", "DataPb", "DiscoveryPb",
    "ExternalPb", "GameManagerPb", "MatchmakingPb", "PartyPb", "RewardPb",
    "BusinessIntelligencePb",
]

LABEL_FR = {"optional": "singulier", "repeated": "répété", "map": "map"}


def _md(value) -> str:
    """Neutralise les separateurs de tableau Markdown."""
    if value is None or value == "":
        return "—"
    return str(value).replace("|", "\\|")


def _code(value) -> str:
    if value is None or value == "":
        return "—"
    return "`" + str(value).replace("|", "\\|") + "`"


def _message_block(m: dict, usage=None) -> list[str]:
    out = [f"### `{m['name']}`", ""]
    out.append(f"- **Fichier C#** : `{m['file']}`")
    if m["matched"]:
        out.append(
            f"- **Descripteur** : `{m['proto_file']}` "
            f"(package `{m['proto_package']}`) — apparié par tags"
        )
    else:
        out.append(
            "- **Descripteur** : aucun descripteur récupéré — noms proto "
            "dérivés du C# et marqués `†`"
        )
    if usage is not None:
        roles = usage.get((m["namespace"], m["name"]), set())
        if {"client", "server"} <= roles:
            utxt = "échange (client ↔ serveur)"
        elif "client" in roles:
            utxt = "reçu par le client (`*ClientConsumer`)"
        elif "server" in roles:
            utxt = "envoyé par le client (`*ServerConsumer`)"
        else:
            utxt = "interne / hors enveloppe consumer"
        out.append(f"- **Usage client** : {utxt}")
    out.append(f"- **Champs** : {len(m['fields'])}")
    out.append("")
    if not m["fields"]:
        out += ["Message sans champ : marqueur de notification ou de réponse.", ""]
        return out
    out.append("| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |")
    out.append("|---:|---|---|---|---|---|---|")
    for f in m["fields"]:
        pname = f["proto_name"] + (" †" if not m["matched"] else "")
        out.append("| " + " | ".join([
            str(f["number"]),
            _code(f["cs_name"]),
            _code(pname),
            _code(f["proto_type"]),
            _code(f["cs_type"]),
            LABEL_FR.get(f["label"], _md(f["label"])),
            _md(f["oneof"]),
        ]) + " |")
    out.append("")
    return out


def _enum_block(e: dict) -> list[str]:
    out = [f"### `{e['name']}`", ""]
    out.append(f"- **Fichier C#** : `{e['file']}`")
    if e["matched"]:
        out.append(f"- **Descripteur** : `{e['proto_file']}`")
    else:
        out.append("- **Descripteur** : aucun — énumération hors protobuf (Sim / FlatBuffers)")
    out.append(f"- **Valeurs** : {len(e['values'])}")
    out.append("")
    if not e["values"]:
        out += ["Énumération vide.", ""]
        return out
    proto_by_num = {v["number"]: v["name"] for v in e.get("proto_values", [])}
    show_proto = any(
        proto_by_num.get(v["number"]) not in (None, v["name"]) for v in e["values"]
    )
    if show_proto:
        out.append("| Nombre | Valeur C# | Libellé proto |")
        out.append("|---:|---|---|")
    else:
        out.append("| Nombre | Valeur C# |")
        out.append("|---:|---|")
    for v in e["values"]:
        row = [str(v["number"]), _code(v["name"])]
        if show_proto:
            row.append(_code(proto_by_num.get(v["number"])))
        out.append("| " + " | ".join(row) + " |")
    out.append("")
    return out


def _oneof_block(o: dict) -> list[str]:
    out = [f"### `{o['name']}`", "",
           f"- **Fichier C#** : `{o['file']}`",
           f"- **Message** : `{o['message']}`",
           f"- **Cas** : {len(o['cases'])}", ""]
    if not o["cases"]:
        out += ["Oneof vide.", ""]
        return out
    out += ["| Nombre | Cas |", "|---:|---|"]
    for c in o["cases"]:
        out.append(f"| {c['number']} | `{c['name']}` |")
    out.append("")
    return out


def _service_block(s: dict) -> list[str]:
    out = [f"### `{s['name']}`", "",
           f"- **Fichier C#** : `{s['file']}`",
           f"- **Descripteur** : `{s['proto_file'] or 'aucun'}`", ""]
    if not s["csharp_rpcs"]:
        out += ["Aucun RPC extrait.", ""]
        return out
    out += ["| RPC | Entrée | Sortie |", "|---|---|---|"]
    for r in s["csharp_rpcs"]:
        out.append(f"| `{r['name']}` | `{r['input']}` | `{r['output']}` |")
    out.append("")
    return out


def _infra_block(infra: list[dict]) -> list[str]:
    out = ["| Type | Genre | Fichier C# |", "|---|---|---|"]
    for i in infra:
        for key, kind in (("service_base", "service base"),
                          ("service_client", "service client"),
                          ("reflection", "reflection"),
                          ("helper", "cache de messages")):
            if i.get(key):
                out.append(f"| `{i[key]}` | {kind} | `{i['file']}` |")
    out.append("")
    return out


def _write_text(path: str, lines: list[str]) -> None:
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines).rstrip() + "\n")


def compute_usage() -> dict:
    """(namespace, type) -> roles consumer ('client'/'server') qui le portent."""
    usage = defaultdict(set)
    for dirpath, _dn, files in os.walk(GEN):
        for fn in files:
            if not fn.endswith(".cs") or "Consumer" not in fn:
                continue
            text = read_text(os.path.join(dirpath, fn))
            m = re.search(r"namespace\s+([\w.]+);", text)
            ns = m.group(1) if m else ""
            if "ClientConsumer" in fn:
                role = "client"
            elif "ServerConsumer" in fn:
                role = "server"
            else:
                role = "other"
            for tm in re.finditer(r"public\s+([A-Z]\w+)\s+\w+\s*\n\s*\{", text):
                usage[(ns, tm.group(1))].add(role)
    return usage


def write_markdown(inv: dict, outdir: str, date: str) -> list[str]:
    """Ecrit les annexes Markdown exhaustives. Retourne les fichiers crees."""
    os.makedirs(outdir, exist_ok=True)
    created = []
    usage = compute_usage()

    msgs_by_ns = defaultdict(list)
    enums_by_ns = defaultdict(list)
    for m in inv["messages"]:
        msgs_by_ns[m["namespace"]].append(m)
    for e in inv["enums"]:
        enums_by_ns[e["namespace"]].append(e)

    total_fields = sum(len(m["fields"]) for m in inv["messages"])
    total_values = sum(len(e["values"]) for e in inv["enums"])

    # --- index general des annexes -----------------------------------------
    idx = [
        "# Annexes — inventaire exhaustif de `RGame.Generated`",
        "",
        f"Généré le {date} par `serveur/analysis/rgame_generated_inventory.py`.",
        "**Ne pas éditer à la main** : relancer le script après toute mise à jour",
        "de l'inventaire.",
        "",
        "Source primaire : `DiffableCs/RGame.Generated` (surface C# du build",
        "`37822`). Source secondaire : `serveur/analysis/proto/*.recovered.proto`",
        "(noms snake_case, labels, packages). Les champs sans descripteur portent",
        "un `†` : leur nom proto est dérivé du nom C#.",
        "",
        f"- Fichiers C# : **{inv['generated_files']}**",
        f"- Messages : **{len(inv['messages'])}** ({total_fields} champs)",
        f"- Énumérations : **{len(inv['enums'])}** ({total_values} valeurs)",
        f"- Services : **{len(inv['services'])}**",
        "",
        "| Annexe | Contenu | Messages | Enums |",
        "|---|---|---:|---:|",
    ]
    for ns in ANNEX_NS_ORDER:
        if ns not in msgs_by_ns and ns not in enums_by_ns:
            continue
        idx.append(
            f"| [`{ns}.md`]({ns}.md) | namespace `{ns}` | "
            f"{len(msgs_by_ns.get(ns, []))} | {len(enums_by_ns.get(ns, []))} |"
        )
    idx.append(
        f"| [`sans_descripteur.md`](sans_descripteur.md) | 56 messages sans "
        f"`.recovered.proto` | 56 | 0 |"
    )
    idx.append(
        "| [`Sim_et_Flatbuffers.md`](Sim_et_Flatbuffers.md) | types non "
        "protobuf (`Sim`, `Uncapped.Flatbuffers`) | — | 24 |"
    )
    idx.append("| [`index_messages.md`](index_messages.md) | index des 596 messages | 596 | — |")
    idx.append("| [`index_enums.md`](index_enums.md) | index des 81 énumérations | — | 81 |")
    idx.append("| [`index_services.md`](index_services.md) | index des 11 services et RPC | — | — |")
    idx += [
        "",
        "## Conventions",
        "",
        "- `singulier` = champ proto3 sans `repeated` ; la présence d'un message",
        "  est portée par l'objet (`null` côté C#), pas par un `has_*`.",
        "- `répété` = `RepeatedField<T>` / `repeated`.",
        "- `map` = `MapField<K,V>` ; le descripteur récupéré le rend comme une",
        "  entrée synthétique `XxxEntry`, le C# fait foi.",
        "- Les libellés d'enums C# perdent le préfixe proto",
        "  (`BUILD_RELEASE_CBT3` → `Cbt3`) : comparer par **numéro**.",
        "- Les fichiers `*.proto.recovered.proto` vides sont ignorés.",
        "",
        "## Sections d'une annexe de namespace",
        "",
        "- **Messages** : champs (numéro, nom proto, type, label, `oneof`) et",
        "  **usage client** (reçu / envoyé / échange / interne).",
        "- **Énumérations** : valeurs et libellés proto.",
        "- **Énumérations `oneof`** : cas d'un `oneof` de message (`*OneofCase`).",
        "- **Services** : classes `*Service` et RPC (flux duplex).",
        "- **Infrastructure gRPC** : `*ServiceBase`, `*ServiceClient`,",
        "  `*PbReflection`, `__Helper_MessageCache`.",
        "- **Inventaire des types** : tous les types du namespace (messages,",
        "  enums, oneofs, services, infrastructure).",
        "",
    ]
    _write_text(os.path.join(outdir, "README.md"), idx)
    created.append("README.md")

    # --- annexes par namespace ---------------------------------------------
    svcs_by_ns = defaultdict(list)
    for s in inv["services"]:
        svcs_by_ns[s["namespace"]].append(s)
    oneofs_by_ns = defaultdict(list)
    for o in inv.get("oneof_enums", []):
        oneofs_by_ns[o["namespace"]].append(o)
    infra_by_ns = defaultdict(list)
    for i in inv.get("infra", []):
        infra_by_ns[i["namespace"]].append(i)

    for ns in ANNEX_NS_ORDER:
        msgs = sorted(msgs_by_ns.get(ns, []), key=lambda m: m["name"].lower())
        enums = sorted(enums_by_ns.get(ns, []), key=lambda e: e["name"].lower())
        svcs = sorted(svcs_by_ns.get(ns, []), key=lambda s: s["name"].lower())
        oneofs = sorted(oneofs_by_ns.get(ns, []),
                        key=lambda o: o["name"].lower())
        infra = infra_by_ns.get(ns, [])
        if not msgs and not enums and not svcs and not infra:
            continue
        lines = [
            f"# Annexe — namespace `{ns}`",
            "",
            f"Généré le {date} depuis l'inventaire C#. **Ne pas éditer.**",
            "",
            f"- Messages : **{len(msgs)}**",
            f"- Énumérations : **{len(enums)}**",
            f"- Énumérations oneof : **{len(oneofs)}**",
            f"- Services : **{len(svcs)}**",
            f"- Types d'infrastructure (gRPC) : **{len(infra)}**",
            "",
        ]
        if msgs:
            lines += ["## Messages", ""]
            for m in msgs:
                lines += _message_block(m, usage)
        if enums:
            lines += ["## Énumérations", ""]
            for e in enums:
                lines += _enum_block(e)
        if oneofs:
            lines += ["## Énumérations `oneof`", ""]
            for o in oneofs:
                lines += _oneof_block(o)
        if svcs:
            lines += ["## Services", "", "Chaque RPC est en flux duplex "
                      "(`stream` en entrée et en sortie) : le client ouvre un "
                      "seul flux par service.", ""]
            for s in svcs:
                lines += _service_block(s)
        if infra:
            lines += ["## Infrastructure gRPC", "",
                      "Classes générées par `grpc_csharp_plugin` : elles ne "
                      "transportent pas de données mais portent le contrat "
                      "(descripteur, base de service, cache de messages).", ""]
            lines += _infra_block(infra)

        # inventaire exhaustif des types du namespace (garantit la couverture)
        all_types = []
        all_types += [(m["name"], "message", len(m["fields"])) for m in msgs]
        all_types += [(e["name"], "enum", len(e["values"])) for e in enums]
        all_types += [(o["name"], "enum oneof", len(o["cases"])) for o in oneofs]
        for s in svcs:
            all_types.append((s["name"], "service", len(s["csharp_rpcs"])))
        for i in infra:
            for key, kind in (("service_base", "service base"),
                              ("service_client", "service client"),
                              ("reflection", "reflection"),
                              ("helper", "cache de messages")):
                if i.get(key):
                    all_types.append((i[key], kind, 0))
        all_types = sorted(set(all_types), key=lambda t: (t[1], t[0].lower()))
        lines += ["## Inventaire des types", "",
                  "| Type | Genre | Éléments |", "|---|---|---:|"]
        for name, kind, n in all_types:
            lines.append(f"| `{name}` | {kind} | {n} |")
        lines.append("")

        fname = f"{ns}.md"
        _write_text(os.path.join(outdir, fname), lines)
        created.append(fname)

    # --- annexe des messages sans descripteur ------------------------------
    missing = sorted(
        [m for m in inv["messages"] if not m["matched"]],
        key=lambda m: (m["namespace"], m["name"].lower()),
    )
    lines = [
        "# Annexe — messages sans descripteur récupéré",
        "",
        f"Généré le {date}. **Ne pas éditer.**",
        "",
        f"Ces **{len(missing)}** messages existent dans `RGame.Generated` mais",
        "n'ont pas de `.recovered.proto`. Leur contrat binaire (numéros de",
        "champ, types C#, présence) est **prouvé** par le code généré ; les noms",
        "proto sont **dérivés** et marqués `†`.",
        "",
        "Deux fichiers de descripteurs n'ont jamais été récupérés :",
        "`common_service_data_pb.proto` (55 messages `CommonPb`) et",
        "`bi_server_common_pb.proto` (`BusinessIntelligencePb.DispatchBase`).",
        "",
    ]
    for m in missing:
        lines += _message_block(m, usage)
    _write_text(os.path.join(outdir, "sans_descripteur.md"), lines)
    created.append("sans_descripteur.md")

    # --- index des messages ------------------------------------------------
    lines = [
        "# Index des messages",
        "",
        f"Généré le {date}. {len(inv['messages'])} messages, "
        f"{total_fields} champs.",
        "",
        "| Namespace | Message | Champs | Descripteur | Fichier C# |",
        "|---|---|---:|---|---|",
    ]
    for m in sorted(inv["messages"], key=lambda m: (m["namespace"], m["name"].lower())):
        lines.append("| " + " | ".join([
            _code(m["namespace"]), _code(m["name"]), str(len(m["fields"])),
            _code(m["proto_file"] or "aucun †"), _code(m["file"]),
        ]) + " |")
    lines.append("")
    _write_text(os.path.join(outdir, "index_messages.md"), lines)
    created.append("index_messages.md")

    # --- index des enums ---------------------------------------------------
    lines = [
        "# Index des énumérations",
        "",
        f"Généré le {date}. {len(inv['enums'])} énumérations, "
        f"{total_values} valeurs.",
        "",
        "| Namespace | Énumération | Valeurs | Descripteur | Fichier C# |",
        "|---|---|---:|---|---|",
    ]
    for e in sorted(inv["enums"], key=lambda e: (e["namespace"], e["name"].lower())):
        lines.append("| " + " | ".join([
            _code(e["namespace"]), _code(e["name"]), str(len(e["values"])),
            _code(e["proto_file"] or "aucun"), _code(e["file"]),
        ]) + " |")
    lines.append("")
    _write_text(os.path.join(outdir, "index_enums.md"), lines)
    created.append("index_enums.md")

    # --- index des services ------------------------------------------------
    lines = [
        "# Index des services",
        "",
        f"Généré le {date}. {len(inv['services'])} services, tous en flux",
        "duplex (`AsyncDuplexStreamingCall<A,B>`).",
        "",
        "| Namespace | Service | RPC | Entrée | Sortie | Descripteur |",
        "|---|---|---|---|---|---|",
    ]
    for s in sorted(inv["services"], key=lambda s: (s["namespace"], s["name"])):
        for r in s["csharp_rpcs"]:
            lines.append("| " + " | ".join([
                _code(s["namespace"]), _code(s["name"]), _code(r["name"]),
                _code(r["input"]), _code(r["output"]), _code(s["proto_file"]),
            ]) + " |")
    lines += [
        "",
        "Chaque RPC est déclaré `stream` en entrée **et** en sortie. Le client",
        "ouvre un seul flux par service ; les messages sont des champs d'un",
        "`oneof` dans les enveloppes `*ServerConsumer` / `*ClientConsumer`.",
        "",
    ]
    _write_text(os.path.join(outdir, "index_services.md"), lines)
    created.append("index_services.md")

    return created


def write_nonproto_markdown(gen_dir: str, outdir: str, date: str) -> str:
    """Annexe des types Sim / FlatBuffers (non protobuf)."""
    groups = [
        (os.path.join(gen_dir, "Sim"), "Sim"),
        (os.path.join(gen_dir, "Uncapped", "Flatbuffers"), "Uncapped.Flatbuffers"),
        (os.path.join(gen_dir, "Uncapped", "Flatbuffers", "Debug"),
         "Uncapped.Flatbuffers.Debug"),
    ]
    lines = [
        "# Annexe — `Sim` et `Uncapped.Flatbuffers`",
        "",
        f"Généré le {date}. **Ne pas éditer.**",
        "",
        "Ces types ne sont pas du protobuf : ce sont des enums, structures et",
        "tables FlatBuffers du runtime de simulation. Ils ne transitent pas par",
        "les enveloppes gRPC ; ils servent à lire/écrire les tampons de",
        "simulation et de debug.",
        "",
    ]
    for directory, ns in groups:
        if not os.path.isdir(directory):
            continue
        entries = []
        for fn in sorted(os.listdir(directory)):
            if not fn.endswith(".cs"):
                continue
            text = read_text(os.path.join(directory, fn))
            kind = "type"
            if "IFlatbufferObject" in text:
                kind = "table FlatBuffers"
            elif re.search(r"public enum\s+", text):
                kind = "enum"
            elif re.search(r"public struct\s+", text):
                kind = "struct"
            elif re.search(r"public (sealed )?class\s+", text):
                kind = "classe"
            entries.append((fn, kind, text))
        lines += [f"## Namespace `{ns}` — {len(entries)} fichiers", ""]
        for fn, kind, text in entries:
            name = fn[:-3]
            lines += [f"### `{name}` ({kind})", "", f"- Fichier : `{os.path.relpath(os.path.join(directory, fn), gen_dir).replace(os.sep, '/')}`"]
            em = re.search(r"public enum\s+\w+\s*\{(.*?)\}", text, re.S)
            if em:
                vals = re.findall(r"^\s*(\w+)\s*=\s*(-?\d+),?\s*$", em.group(1), re.M)
                lines += ["", "| Nombre | Valeur |", "|---:|---|"]
                for vname, vnum in vals:
                    lines.append(f"| {vnum} | `{vname}` |")
                lines.append("")
                continue
            props = []
            plines = text.splitlines()
            for i, line in enumerate(plines):
                pm = re.match(
                    r"^\tpublic\s+(?!static\b|override\b|virtual\b|const\b)"
                    r"([A-Za-z0-9_.<>,\[\]\? ]+?)\s+(\w+)\s*$", line)
                if not pm:
                    continue
                j = i + 1
                while j < len(plines) and not plines[j].strip():
                    j += 1
                if j < len(plines) and plines[j].strip() == "{":
                    props.append((pm.group(2), pm.group(1).strip()))
            fld = re.findall(r"^\tpublic\s+([A-Za-z0-9_.<>\[\]]+)\s+(\w+);", text, re.M)
            fields = [(n, t) for t, n in fld if (n, t) not in props]
            if props or fields:
                lines += ["", "| Membre | Type |", "|---|---|"]
                for n, t in props + fields:
                    lines.append(f"| `{n}` | `{t}` |")
            lines.append("")
    path = os.path.join(outdir, "Sim_et_Flatbuffers.md")
    _write_text(path, lines)
    return "Sim_et_Flatbuffers.md"


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", default=DEFAULT_OUT)
    ap.add_argument("--markdown", default=DEFAULT_MD,
                    help="dossier des annexes Markdown")
    ap.add_argument("--date", default="2026-10-31")
    args = ap.parse_args()
    inv, report = build_inventory()
    write_outputs(inv, report, args.out)
    md_dir = args.markdown
    created = write_markdown(inv, md_dir, args.date)
    created.append(write_nonproto_markdown(GEN, md_dir, args.date))
    print(f"fichiers C#      : {inv['generated_files']}")
    print(f"messages C#      : {len(inv['messages'])}")
    print(f"enums C#         : {len(inv['enums'])}")
    print(f"services C#      : {len(inv['services'])}")
    print(f"messages apparies: {sum(1 for m in inv['messages'] if m['matched'])}")
    print(f"rapport          : {len(report)} ligne(s)")
    print(f"annexes          : {len(created)} fichier(s) dans {md_dir}")
    for line in report[:40]:
        print("  " + line)
    return 0


if __name__ == "__main__":
    sys.exit(main())
