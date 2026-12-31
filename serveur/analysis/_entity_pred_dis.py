import contextlib
import io
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _dis_fixed  # noqa: E402

PAIRS = [
    (0x1806D5BA0, 0x40),
    (0x183B8C500, 0x120),
    (0x183B8C620, 0xB0),
    (0x183B8C6D0, 0x70),
    (0x183B8C740, 0x150),
    (0x183B8C930, 0x1D0),
    (0x183B8D100, 0x30),
    (0x183B8D130, 0x70),
    (0x183B8D1A0, 0x80),
    (0x183B8D220, 0x180),
    (0x183B8D3B0, 0x5F0),
    (0x183B8D9A0, 0x100),
]

out = []
with contextlib.redirect_stdout(io.StringIO()) as buf:
    for va, size in PAIRS:
        _dis_fixed.disasm_range(va, size)
    text = buf.getvalue()

path = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                    "_dis_entity_pred.txt")
open(path, "w", encoding="utf-8", newline="\n").write(text)
for line in text.splitlines():
    if line.startswith("###") or "call 0x" in line or ";=" in line:
        print(line)