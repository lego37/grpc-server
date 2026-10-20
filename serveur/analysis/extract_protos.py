# Extrait les FileDescriptorProto embarqués (base64) dans les littéraux de chaîne
# d'il2cpp.json et reconstruit les fichiers .proto exacts du jeu.
import json, base64, os, re, binascii

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
OUT = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"
from google.protobuf import descriptor_pb2

T = descriptor_pb2.FieldDescriptorProto
TYPES = {1:"double",2:"float",3:"int64",4:"uint64",5:"int32",6:"fixed64",7:"fixed32",8:"bool",
         9:"string",10:"group",11:"message",12:"bytes",13:"uint32",14:"enum",15:"sfixed32",
         16:"sfixed64",17:"sint32",18:"sint64"}

def is_b64(s):
    return len(s) >= 40 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s) is not None

def field_line(f, indent):
    lbl = {1:"optional",2:"required",3:"repeated"}.get(f.label, "")
    typ = TYPES.get(f.type, "?")
    if f.type in (T.TYPE_MESSAGE, T.TYPE_ENUM):
        typ = f.type_name.lstrip(".")
    num = str(f.number).rjust(4)
    return "%s%s %-8s %-45s = %s;" % (indent, lbl, typ, f.name, num)

def emit_message(m, indent, out):
    out.append("%smessage %s {" % (indent, m.name))
    for e in m.enum_type:
        out.append("%s  enum %s {" % (indent, e.name))
        for v in e.value:
            out.append("%s    %s = %d;" % (indent, v.name, v.number))
        out.append("%s  }" % indent)
    for n in m.nested_type:
        emit_message(n, indent + "  ", out)
    for f in m.field:
        out.append(field_line(f, indent + "  "))
    for o in m.oneof_decl:
        out.append("%s  // oneof %s" % (indent, o.name))
    out.append("%s}" % indent)

def emit_service(s, indent, out):
    out.append("%sservice %s {" % (indent, s.name))
    for m in s.method:
        cs = "stream " if m.client_streaming else ""
        ss = "stream " if m.server_streaming else ""
        out.append("%s  rpc %s(%s%s) returns (%s%s);" % (indent, m.name, cs, m.input_type.lstrip("."),
                                                         ss, m.output_type.lstrip(".")))
    out.append("%s}" % indent)

def main():
    d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
    os.makedirs(OUT, exist_ok=True)
    found, index = [], []
    for s in d["stringLiterals"]:
        txt = s["string"]
        if not is_b64(txt):
            continue
        try:
            raw = base64.b64decode(txt)
        except (binascii.Error, ValueError):
            continue
        if len(raw) < 40 or raw[0] != 0x0A:
            continue
        fdp = descriptor_pb2.FileDescriptorProto()
        try:
            fdp.ParseFromString(raw)
        except Exception:
            continue
        if not fdp.name:
            continue
        found.append((s["virtualAddress"], len(raw), fdp))

    seen = set()
    for addr, size, fdp in found:
        key = fdp.name
        fname = re.sub(r"[^A-Za-z0-9_.-]", "_", key)
        svc = [m.name for s in fdp.service for m in s.method]
        msgs = [m.name for m in fdp.message_type]
        index.append("%s | %d octets | protobuf=%s | services=%s | messages=%d" %
                     (key, size, fdp.syntax or "proto2", ",".join(svc) or "-", len(msgs)))
        if key in seen:
            continue
        seen.add(key)
        lines = ['syntax = "%s";' % (fdp.syntax or "proto2"), 'package %s;' % (fdp.package or "(aucun)"), ""]
        for dep in fdp.dependency:
            lines.insert(0, 'import "%s";' % dep)
        for e in fdp.enum_type:
            lines.append("enum %s {" % e.name)
            for v in e.value:
                lines.append("  %s = %d;" % (v.name, v.number))
            lines.append("}")
        for m in fdp.message_type:
            emit_message(m, "", lines)
        for s2 in fdp.service:
            emit_service(s2, "", lines)
        with open(os.path.join(OUT, fname + ".recovered.proto"), "w", encoding="utf-8") as f:
            f.write("\n".join(lines) + "\n")

    with open(os.path.join(OUT, "_INDEX.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(sorted(index)))
    print("descripteurs trouves :", len(found), "| fichiers distincts :", len(seen))
    print("\n".join(sorted(index)))

main()
