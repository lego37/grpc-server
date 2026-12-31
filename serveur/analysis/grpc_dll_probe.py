"""Sonde statique de grpc_csharp_ext.dll (retail et build reconstruit).

Usage :
    python grpc_dll_probe.py <dll> [<dll> ...]

But : identifier la version gRPC embarquee, la date de compilation, les
exports reellement presents et les chaines de configuration utiles pour
comparer le client retail au serveur Python. Aucune modification du binaire.
"""
import hashlib
import re
import struct
import sys

import pefile

BUILD_ROOT_RE = re.compile(
    rb"[A-Za-z]:\\[^\x00\r\n]{0,140}workspace_csharp_ext[^\x00\r\n]{0,80}")

INTERESTING = [
    b"grpc version",
    b"grpc_version",
    b"GRPC_VERSION",
    b"grpc_csharp_ext",
    b"workspace_csharp_ext",
    b"grpc.max_receive_message_length",
    b"grpc.max_send_message_length",
    b"grpc.keepalive_time_ms",
    b"grpc.keepalive_timeout_ms",
    b"grpc.keepalive_permit_without_calls",
    b"grpc.http2.max_pings_without_data",
    b"grpc.http2.min_time_between_pings_ms",
    b"grpc.http2.min_ping_interval_without_data_ms",
    b"grpc.initial_reconnect_backoff_ms",
    b"grpc.max_reconnect_backoff_ms",
    b"grpc.enable_retries",
    b"grpc.service_config_disable_resolution",
    b"grpc.use_local_subchannel_pool",
    b"grpc.default_compression_algorithm",
    b"grpc.default_compression_level",
    b"grpc.compression_enabled_algorithms_bitset",
    b"grpc.ssl_target_name_override",
    b"grpc.default_authority",
]


def build_roots(data):
    """Racines de compilation contenant workspace_csharp_ext."""
    roots = {}
    for m in BUILD_ROOT_RE.finditer(data):
        s = m.group().decode("latin1")
        i = s.find("workspace_csharp_ext")
        j = s.find("\\", i)
        root = s[:j] if j >= 0 else s
        roots.setdefault(root.lower(), root)
    return sorted(roots.values())


def version_strings(data):
    """Cherche les chaines qui ressemblent a une version gRPC."""
    out = []
    for marker in (b"grpc version", b"grpc_version"):
        start = 0
        while True:
            i = data.find(marker, start)
            if i < 0:
                break
            j = i
            while j < len(data) and 32 <= data[j] < 127:
                j += 1
            out.append((i, data[i:j].decode("latin1")))
            start = i + 1
    return out


def main(paths):
    for path in paths:
        data = open(path, "rb").read()
        pe = pefile.PE(path, fast_load=True)
        print("=" * 78)
        print(path)
        print("sha256      ", hashlib.sha256(data).hexdigest())
        print("bytes       ", len(data))
        print("PE timestamp", pe.FILE_HEADER.TimeDateStamp,
              "(0x%08x)" % pe.FILE_HEADER.TimeDateStamp)
        print("linker      ", "%d.%d" % (pe.OPTIONAL_HEADER.MajorLinkerVersion,
                                        pe.OPTIONAL_HEADER.MinorLinkerVersion))
        print("imagebase   ", hex(pe.OPTIONAL_HEADER.ImageBase))
        print("subsystem   ", pe.OPTIONAL_HEADER.Subsystem,
              "dll", bool(pe.FILE_HEADER.Characteristics & 0x2000))
        for sec in pe.sections:
            print("  section   ", sec.Name.decode(errors="replace").rstrip("\x00"),
                  hex(sec.VirtualAddress), hex(sec.Misc_VirtualSize),
                  hex(sec.PointerToRawData), hex(sec.SizeOfRawData))

        pe.parse_data_directories(directories=[
            pefile.DIRECTORY_ENTRY["IMAGE_DIRECTORY_ENTRY_EXPORT"],
            pefile.DIRECTORY_ENTRY["IMAGE_DIRECTORY_ENTRY_IMPORT"],
        ])
        exports = []
        if hasattr(pe, "DIRECTORY_ENTRY_EXPORT"):
            for exp in pe.DIRECTORY_ENTRY_EXPORT.symbols:
                name = exp.name.decode() if exp.name else "ord_%d" % exp.ordinal
                exports.append((name, exp.address))
        print("exports     ", len(exports))
        grpcsharp = sorted(n for n, _ in exports if n.startswith("grpcsharp_"))
        print("grpcsharp   ", len(grpcsharp))
        for root in build_roots(data):
            print("build root  ", root)
        for name in grpcsharp:
            print("   ", name)

        # Version renvoyee par grpcsharp_version_string. L'export est une chaine
        # de thunks `jmp rel32` (sections .text separees par /Gy) qui aboutit a
        # `lea rax,[rip+x] ; ret`. On suit les thunks puis on lit la chaine.
        by_name = dict(exports)
        if "grpcsharp_version_string" in by_name:
            rva = by_name["grpcsharp_version_string"]
            base = pe.OPTIONAL_HEADER.ImageBase
            for _ in range(12):
                off = pe.get_offset_from_rva(rva)
                opcode = data[off]
                if opcode == 0xE9:  # jmp rel32
                    rel = struct.unpack_from("<i", data, off + 1)[0]
                    rva = rva + 5 + rel
                    continue
                if opcode == 0x48 and data[off + 1] == 0x8D:  # lea rax,[rip+x]
                    rel = struct.unpack_from("<i", data, off + 3)[0]
                    str_rva = rva + 7 + rel
                    s_off = pe.get_offset_from_rva(str_rva)
                    end = data.index(b"\x00", s_off)
                    print("version_fn  RVA", hex(by_name["grpcsharp_version_string"]),
                          "->", repr(data[s_off:end].decode("latin1")))
                    break
                code = data[off:off + 24]
                print("version_fn  RVA", hex(rva), "file", hex(off),
                      code[:16].hex())
                break

        print("version-like strings:")
        seen = set()
        for off, text in version_strings(data):
            if text in seen:
                continue
            seen.add(text)
            print("   ", hex(off), text)

        print("channel options presentes:")
        for needle in INTERESTING:
            i = data.find(needle)
            print("   %-48s %s" % (needle.decode(),
                                   "absent" if i < 0 else hex(i)))
        print()


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    main(sys.argv[1:])
