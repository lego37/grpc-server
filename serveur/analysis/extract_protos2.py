# Reassemble les FileDescriptorProto du jeu a partir des morceaux base64 (60 car.)
# stockes dans la table des litteraux de il2cpp.json, puis reconstruit les .proto.
import json, base64, os, re
from google.protobuf import descriptor_pb2
from google.protobuf.internal.decoder import _DecodeVarint

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
OUT = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"

TYPES = {1:"double",2:"float",3:"int64",4:"uint64",5:"int32",6:"fixed64",7:"fixed32",8:"bool",
         9:"string",10:"group",11:"message",12:"bytes",13:"uint32",14:"enum",15:"sfixed32",
         16:"sfixed64",17:"sint32",18:"sint64"}

def b64_chunks(d):
    out = []
    for s in d["stringLiterals"]:
        t = s["string"] or ""
        if 8 < len(t) <= 64 and len(t) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", t):
            try:
                raw = base64.b64decode(t, validate=True)
            except Exception:
                continue
            if len(raw) >= 8:
                out.append((int(s["virtualAddress"], 16), raw))
    out.sort(key=lambda x: x[0])
    return out

def top_level_field_offsets(buf):
    """positions des debuts de champs de niveau 1 (heuristique : tags plausibles)"""
    pos, res = 0, []
    n = len(buf)
    while pos < n:
        try:
            tag, p = _DecodeVarint(buf, pos)
        except Exception:
            break
        wt = tag & 7
        if wt == 0:
            try: _, p = _DecodeVarint(buf, p)
            except Exception: break
        elif wt == 2:
            try: ln, p = _DecodeVarint(buf, p)
            except Exception: break
            p += ln
        elif wt == 5: p += 4
        elif wt == 1: p += 8
        else: break
        if p > n or p <= pos: break
        res.append(pos)
        pos = p
    return res

def split_descriptors(buf):
    cands = [o for o in top_level_field_offsets(buf) if buf[o] == 0x0A]
    msgs, start, ci = [], 0, 0
    while start < len(buf):
        found = None
        for o in cands:
            if o <= start: continue
            try:
                fdp = descriptor_pb2.FileDescriptorProto()
                fdp.ParseFromString(buf[start:o])
                if fdp.name.endswith(".proto") and fdp.SerializeToString() == buf[start:o]:
                    found = (o, fdp)
                    break
            except Exception:
                continue
        if not found:
            break
        end, fdp = found
        msgs.append(fdp)
        start = end
    return msgs

def field_line(f, indent):
    lbl = {1:"optional",2:"required",3:"repeated"}.get(f.label, "")
    typ = TYPES.get(f.type, "?")
    if f.type in (11, 14):
        typ = f.type_name.lstrip(".")
    return "%s%s %-9s %-45s = %s;" % (indent, lbl, typ, f.name, f.number)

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
    d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
    chunks = b64_chunks(d)
    buf = b"".join(raw for _, raw in chunks)
    print("morceaux base64 :", len(chunks), "->", len(buf), "octets")
    msgs = split_descriptors(buf)
    print("fichiers .proto reconstruits :", len(msgs))
    os.makedirs(OUT, exist_ok=True)
    index = []
    for fdp in msgs:
        svc = [m.name for s in fdp.service for m in s.method]
        index.append("%-45s pkg=%-22s proto=%-7s messages=%-4d enums=%-3d services=%s" %
                     (fdp.name, fdp.package, fdp.syntax or "proto2", len(fdp.message_type),
                      len(fdp.enum_type), ",".join(svc) or "-"))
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
            for m in s.method:
                cs = "stream " if m.client_streaming else ""
                ss = "stream " if m.server_streaming else ""
                lines.append("  rpc %s(%s%s) returns (%s%s);" % (m.name, cs, m.input_type.lstrip("."),
                                                                 ss, m.output_type.lstrip(".")))
            lines.append("}")
        fn = re.sub(r"[^A-Za-z0-9_.-]", "_", fdp.name).replace(".proto", "") + ".recovered.proto"
        open(os.path.join(OUT, fn), "w", encoding="utf-8").write("\n".join(lines) + "\n")
    open(os.path.join(OUT, "_INDEX.txt"), "w", encoding="utf-8").write("\n".join(index))
    print("\n".join(index))

main()
