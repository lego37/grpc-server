"""Desassemble la chaine d'entree en partie (FSM -> serveur -> simulation -> carte).

    python disasm_flow.py                 # ecrit disasm_flow.txt
    python disasm_flow.py 0x183DEDE00     # adresse supplementaire

Les adresses viennent de find_group.py / il2cpp.json. Les annotations de
labels viennent de names_index.tsv ; les chaines RIP-relatives sont lues dans
le PE. Aucune ecriture dans le build du jeu.
"""
import sys

import capstone
import pefile

from paths import ANALYSIS, GAME_ROOT
import os

PE = os.path.join(GAME_ROOT, "default", "GameAssembly.dll")
OUT = os.path.join(ANALYSIS, "disasm_flow.txt")
LABELS = os.path.join(ANALYSIS, "names_index.tsv")

pe = pefile.PE(PE, fast_load=True)
IB = pe.OPTIONAL_HEADER.ImageBase
secs = []
for s in pe.sections:
    secs.append((s.Name.decode(errors="replace").rstrip("\x00"),
                 IB + s.VirtualAddress, s.Misc_VirtualSize,
                 s.PointerToRawData, s.SizeOfRawData))


def read(addr, n):
    for _name, va, vs, off, rs in secs:
        if va <= addr < va + max(vs, rs):
            fo = off + (addr - va)
            return pe.__data__[fo:fo + n]
    return b""


labels = {}
with open(LABELS, encoding="utf-8", errors="replace") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 3:
            try:
                a = IB + int(p[0], 16)
            except ValueError:
                continue
            labels.setdefault(a, p[1] + "." + p[2])

md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
md.detail = True

METHODS = [
    ("RGameJoiningGameState.TransitionIn", 0x183DEDC10, 250),
    ("RGameJoiningGameState.Update", 0x183DEDC90, 250),
    ("RGameLoadingGameState.TransitionIn", 0x183DEDE00, 300),
    ("RGameLoadingGameState.TransitionOut", 0x183DEE0C0, 120),
    ("RGameLoadingGameState.Simulation_GamePresentationStartedUIFlow", 0x183DEE140, 120),
    ("RGameInGameState.TransitionIn", 0x183DEE860, 300),
    ("RGameInGameState.TransitionOut", 0x183DEEA70, 150),
    ("GameServerIntegration.ProcessJoinedGame", 0x183E506B0, 500),
    ("GameServerIntegration.ProcessGameStarted", 0x183E51370, 120),
    ("GameServerIntegration.JoinGame", 0x183E53940, 250),
    ("Simulation.CreateGame", 0x183E67540, 550),
    ("Simulation.Init", 0x183E63BF0, 500),
    ("Simulation.StartSimThread", 0x183E60DD0, 250),
    ("MapManager.Load", 0x183DBB3E0, 150),
    ("MapManager.LoadCoroutine.MoveNext", 0x183DBCF80, 450),
    ("MapManager.InitMap.MoveNext", 0x183DBBFE0, 550),
]

extra = [(a, int(a, 16), 300) for a in sys.argv[1:]]
METHODS.extend(extra)

lines = []


def emit(s=""):
    lines.append(s)


def dump(name, start, maxins):
    emit("=" * 120)
    emit("%s  0x%X" % (name, start))
    emit("=" * 120)
    data = read(start, min(maxins * 16, 120000))
    insns = list(md.disasm(data, start))
    for i, ins in enumerate(insns[:maxins]):
        ann = ""
        for op in ins.operands:
            if (op.type == capstone.x86.X86_OP_MEM
                    and op.mem.base == capstone.x86.X86_REG_RIP):
                tgt = ins.address + ins.size + op.mem.disp
                if labels.get(tgt):
                    ann += " ; " + labels[tgt]
                else:
                    b = read(tgt, 160)
                    if b:
                        st = b.split(b"\x00")[0]
                        try:
                            s = st.decode("utf-8")
                            if 3 <= len(s) <= 120 and all(
                                    c.isprintable() or c in "\r\n\t" for c in s):
                                ann += " ; STR " + repr(s)
                        except UnicodeDecodeError:
                            pass
            if op.type == capstone.x86.X86_OP_IMM:
                if labels.get(op.imm):
                    ann += " ; " + labels[op.imm]
        emit("%016X  %-32s %-10s %s%s"
             % (ins.address, ins.bytes.hex(), ins.mnemonic, ins.op_str, ann))
        if ins.mnemonic.startswith("ret") and i > 2:
            break
    emit("")


for name, addr, n in METHODS:
    dump(name, addr, n)

with open(OUT, "w", encoding="utf-8") as f:
    f.write("\n".join(lines))
print("ecrit %s (%d lignes)" % (OUT, len(lines)))
