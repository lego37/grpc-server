# Reconstruit les .proto exacts : pour chaque <Xxx>Reflection, on desassemble
# le .cctor et on lit l'ordre reel des morceaux base64 dans le tableau
# (pattern : mov r8, [rip+lit] ; mov edx, <index> ; call Array.Set).
import base64, bisect, json, os, re, sys
sys.path.insert(0, r"E:\Battle Aces (Beta)\work\serveur\analysis")
import il2cpp_disasm as D
from capstone import CS_OP_MEM, CS_OP_IMM, CS_OP_REG
from capstone.x86 import X86_REG_RIP, X86_REG_R8, X86_REG_EDX
from google.protobuf import descriptor_pb2

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
OUT = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"
TYPES = {1:"double",2:"float",3:"int64",4:"uint64",5:"int32",6:"fixed64",7:"fixed32",8:"bool",
         9:"string",10:"group",11:"message",12:"bytes",13:"uint32",14:"enum",15:"sfixed32",
         16:"sfixed64",17:"sint32",18:"sint64"}

def classes():
    d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
    res = {}
    for m in d["methodDefinitions"]:
        g = m.get("group", "").split("/")
        if len(g) >= 3 and g[1].endswith("Pb") and g[2].endswith("Reflection"):
            res.setdefault(g[1] + "/" + g[2], []).append(m)
    return res

def ordered_chunks(va, maxlen=0x30000):
    i = bisect.bisect_right(D.ALL_ADDR, va)
    nxt = D.ALL_ADDR[i] if i < len(D.ALL_ADDR) else va + maxlen
    code = D.fit(va, min(nxt, va + maxlen) - va)
    pairs, pending = [], None
    for insn in D.md.disasm(code, va):
        # xor edx, edx  -> index 0
        if insn.mnemonic == "xor" and len(insn.operands) == 2 \
           and insn.operands[0].type == CS_OP_REG and insn.operands[0].reg == X86_REG_EDX \
           and insn.operands[1].type == CS_OP_REG and insn.operands[1].reg == X86_REG_EDX:
            if pending is not None:
                pairs.append((0, pending))
            pending = None
            continue
        if insn.mnemonic == "mov" and insn.operands:
            o0 = insn.operands[0]
            if o0.type == CS_OP_REG and o0.reg == X86_REG_R8 and len(insn.operands) > 1 and insn.operands[1].type == CS_OP_MEM \
               and insn.operands[1].mem.base == X86_REG_RIP:
                t = insn.address + insn.size + insn.operands[1].mem.disp
                pending = D.STRINGS.get(t)
            elif o0.type == CS_OP_REG and o0.reg == X86_REG_EDX and len(insn.operands) > 1 and insn.operands[1].type == CS_OP_IMM:
                if pending is not None:
                    pairs.append((insn.operands[1].imm, pending))
                pending = None
    return pairs

def field_line(f, ind):
    lbl = {1:"optional",2:"required",3:"repeated"}.get(f.label, "")
    typ = TYPES.get(f.type, "?")
    if f.type in (11, 14): typ = f.type_name.lstrip(".")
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
    index, fail, ok = [], [], 0
    for cls, methods in sorted(classes().items()):
        ctors = [m for m in methods if m["dotNetSignature"].endswith("()") and "get_Descriptor" not in m["dotNetSignature"]]
        if not ctors:
            fail.append((cls, "pas de cctor")); continue
        va = int(ctors[0]["virtualAddress"], 16)
        pairs = ordered_chunks(va)
        if not pairs:
            fail.append((cls, "ordre non extrait")); continue
        chunks = {}
        for idx, s in pairs:
            if s and len(s) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s):
                chunks.setdefault(idx, s)
        raw = b"".join(base64.b64decode(chunks[i]) for i in sorted(chunks))
        fdp = descriptor_pb2.FileDescriptorProto()
        try:
            fdp.ParseFromString(raw)
        except Exception as e:
            fail.append((cls, "%s (idx=%d..%d, %d octets)" % (e, min(chunks), max(chunks), len(raw)))); continue
        if not fdp.name:
            fail.append((cls, "sans nom")); continue
        ok += 1
        svc = [mm.name for s in fdp.service for mm in s.method]
        index.append("%-46s %-34s msgs=%-4d enums=%-3d svc=%s" %
                     (cls, fdp.name, len(fdp.message_type), len(fdp.enum_type), ",".join(svc) or "-"))
        lines = ['syntax = "%s";' % (fdp.syntax or "proto2"), 'package %s;' % (fdp.package or ""), ""]
        for dep in fdp.dependency: lines.insert(0, 'import "%s";' % dep)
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
        for c, r in fail: print("  %-46s %s" % (c, r))

main()
