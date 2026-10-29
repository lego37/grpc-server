"""Extrait les chaines 'grpc.*' et quelques marqueurs utiles de GameAssembly.dll.

But : retrouver les ChannelOption reellement passees par le client (elles sont
dans le binaire il2cpp sous forme de litteraux UTF-8/UTF-16) et verifier la
version de Grpc.Core embarquee.

Usage :
    python gameassembly_grpc_strings.py [GameAssembly.dll]

Sans argument, utilise le GameAssembly.dll du build retail designe par
paths.GAME (surchargeable par BA_GAME).
"""
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

from paths import GAME  # noqa: E402

PATH = os.path.join(GAME, "GameAssembly.dll")

ASCII_RE = re.compile(rb"[\x20-\x7e]{4,}")
UTF16_RE = re.compile((r"(?:[\x20-\x7e]\x00){4,}").encode())

NEEDLES = (
    "grpc.", "grpc-csharp", "grpc_csharp_ext", "Grpc.Core",
    "max_receive_message_length", "max_send_message_length",
    "keepalive", "http2.", "primary_user_agent", "secondary_user_agent",
)


def main(path=PATH):
    data = open(path, "rb").read()
    seen = set()
    rows = []
    for m in ASCII_RE.finditer(data):
        s = m.group().decode("latin1")
        if any(n in s for n in NEEDLES):
            if s not in seen:
                seen.add(s)
                rows.append((m.start(), s))
    for m in UTF16_RE.finditer(data):
        s = m.group().decode("utf-16-le", errors="replace")
        if any(n in s for n in NEEDLES):
            if s not in seen:
                seen.add(s)
                rows.append((m.start(), s))
    for off, s in sorted(rows):
        print("%08x  %s" % (off, s))


if __name__ == "__main__":
    main(*sys.argv[1:])
