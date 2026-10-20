# Reconstruit les .proto exacts du jeu :
#  pour chaque classe <Xxx>Reflection (protobuf), on desassemble son .cctor,
#  on recupere dans l'ordre les litteraux de chaine references (les morceaux
#  base64 du FileDescriptor), on les concatene, on decode et on parse.
import base64, bisect, json, os, re, sys
sys.path.insert(0, r"E:\Battle Aces (Beta)\work\serveur\analysis")
import il2cpp_disasm as D
from capstone import CS_OP_MEM
from capstone.x86 import X86_REG_RIP
from google.protobuf import descriptor_pb2

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
OUT = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"

TYPES = {1:"double",2:"float",3:"int64",4:"uint64",5:"int32",6:"fixed64",7:"fixed32",8:"bool",
         9:"string",10:"group",11:"message",12:"bytes",13:"uint32",14:"enum",15:"sfixed32",
         16:"sfixed64",17:"sint32",18:"sint64"}

def reflection_cctors():
    d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
    out = {}
    for m in d["methodDefinitions"]:
        g = m.get("group", "")
        parts = g.split("/")
        if len(parts) >= 3 and parts[1].endswith("Pb") and parts[2].endswith("Reflection"):
            out.setdefault(parts[2], []).append((int(m["virtualAddress"], 16), m["dotNetSignature"]))
    return out

def literals_in(va, maxlen=0x20000):
    i = bisect.bisect_right(D.ALL_ADDR, va)
    nxt = D.ALL_ADDR[i] if i < len(D.ALL_ADDR) else va + maxlen
    end = min(nxt, va + maxlen)
    code = D.fit(va, end - va)
    seq = []
    for insn in D.md.disasm(code, va):
        for op in insn.operands:
            if op.type == CS_OP_MEM and op.mem.base == X86_REG_RIP:
                tgt = insn.address + insn.size + op.mem.disp
                if tgt in D.STRINGS:
                    seq.append((tgt, D.STRINGS[tgt]))
    return seq

def field_line(f, ind):
    lbl = {1:"optional",2:"required",3:"repeated"}.get(f.label, "")
    typ = TYPES.get(f.type, "?")
    if f.type in (11, 14):
        typ = f.type_name.lstrip(".")
    return "%s%s %-9s %-48s = %s;" % (ind, lbl, typ, f.name, f.number)

def emit_msg(m, ind, out):
    out.append("%smessage %s {" % (ind, m.name))
    for e in m.enum_type:
        out.append("%s  enum %s {" % (ind, e.name))
        for v in e.value: out.append("%s    %s = %d;" % (ind, v.name, v.number))
        out.append("%s  }" % ind)
    for o in m.oneof_decl: out.append("%s  // oneof %s" % (ind, o.name))
    for n in m.nested_type: emit_msg(n, ind + "  ", out)
    for f in m.field: out.append(field_line(f, ind + "  "))
    out.append("%s}" % ind)

def main():
    os.makedirs(OUT, exist_ok=True)
    index, ok, fail = [], 0, []
    for cls, methods in sorted(reflection_cctors().items()):
        cctor = [a for a, sig in methods if sig.startswith(("FrontPb", "GamePb", "Common", "Account", "Data",
                                                            "Discovery", "External", "GameManager", "Business",
                                                            "Matchmaking", "Party", "Reward", "Sim"))]
        if not cctor:
            fail.append((cls, "pas de cctor"))
            continue
        va = cctor[0]
        seq = literals_in(va)
        # morceaux base64, dans l'ordre, sans doublon
        seen, chunks = set(), []
        for tgt, s in seq:
            if tgt in seen: continue
            seen.add(tgt)
            if not s or len(s) % 4 or not re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s):
                continue
            chunks.append(s)
        raw = b""
        for c in chunks:
            try: raw += base64.b64decode(c)
            except Exception: pass
        if not raw:
            fail.append((cls, "aucun morceau base64 (%d litteraux)" % len(seq)))
            continue
        fdp = descriptor_pb2.FileDescriptorProto()
        try:
            fdp.ParseFromString(raw)
        except Exception as e:
            fail.append((cls, "ParseFromString: %s (raw=%d, %d morceaux)" % (e, len(raw), len(chunks))))
            continue
        if not fdp.name:
            fail.append((cls, "descripteur sans nom"))
            continue
        ok += 1
        svc = [mm.name for s in fdp.service for mm in s.method]
        index.append("%-42s %-40s msgs=%-4d enums=%-3d svc=%s" %
                     (cls, fdp.name, len(fdp.message_type), len(fdp.enum_type), ",".join(svc) or "-"))
        lines = []
        for dep in fdp.dependency: lines.append('import "%s";' % dep)
        lines += ['syntax = "%s";' % (fdp.syntax or "proto2"), 'package %s;' % (fdp.package or ""), ""]
        for e in fdp.enum_type:
            lines.append("enum %s {" % e.name)
            for v in e.value: lines.append("  %s = %d;" % (v.name, v.number))
            lines.append("}")
        for m in fdp.message_type: emit_msg(m, "", lines)
        for s in fdp.service:
            lines.append("service %s {" % s.name)
            for mm in s.method:
                cs = "stream " if mm.client_streaming else ""
                ss = "stream " if mm.server_streaming else ""
                lines.append("  rpc %s(%s%s) returns (%s%s);" % (mm.name, cs, mm.input_type.lstrip("."),
                                                                 ss, mm.output_type.lstrip(".")))
            lines.append("}")
        fn = re.sub(r"[^A-Za-z0-9_.-]", "_", fdp.name).replace(".proto", "") + ".recovered.proto"
        open(os.path.join(OUT, fn), "w", encoding="utf-8").write("\n".join(lines) + "\n")

    open(os.path.join(OUT, "_INDEX.txt"), "w", encoding="utf-8").write("\n".join(index))
    print("OK:", ok, "| echecs:", len(fail))
    print("\n".join(index))
    if fail:
        print("\n--- echecs ---")
        for c, r in fail: print("  ", c, ":", r)

main()
