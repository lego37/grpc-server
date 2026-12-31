#!/usr/bin/env python
"""Cartographie producteurs / consommateurs des signaux.

Chaque instantiation concrete de ``SignalRouter.PostSignal[S]``,
``AddSignalReceiver[S]`` et ``RemoveSignalReceiver[S]`` possede un
``MethodInfo*`` dans ``il2cpp.json`` (``addressMap.methodInfoPointers``)
portant sa ``dotNetSignature``. Un appelant charge ce ``MethodInfo*`` par une
instruction RIP-relative avant l'appel.

Ce script scanne les corps de methodes des assemblies de jeu et signale les
references RIP-relative a ces ``MethodInfo*`` :

- ``post``   : la methode poste le signal ;
- ``add``    : la methode s'abonne au signal ;
- ``remove`` : la methode se desabonne.

Sortie TSV : ``caller_va  caller_group  caller_sig  kind  signal``.

Usage :
    python -u _signals_map.py > _signals_map.tsv
    python -u _signals_map.py --all
"""
from __future__ import annotations

import bisect
import json
import os
import re
import struct
import sys
import time

from capstone import Cs, CS_ARCH_X86, CS_MODE_64, CS_OP_MEM
from capstone.x86 import X86_REG_RIP

from paths import GAME, ROOT

JSON = os.path.join(ROOT, "Il2CppInspector_output", "il2cpp.json")
DLL = os.path.join(GAME, "GameAssembly.dll")

ALLOWED = ("RGame", "Assembly-CSharp", "DoozyRuntime", "UI.Compass",
           "AutoTranslateUI")

RE_POST = re.compile(r"PostSignal\[([^\]]+)\]")
RE_ADD = re.compile(r"AddSignalReceiver\[([^\]]+)\]")
RE_REMOVE = re.compile(r"RemoveSignalReceiver\[([^\]]+)\]")


def load_pe(path):
    data = open(path, "rb").read()
    e = struct.unpack_from("<I", data, 0x3C)[0]
    n = struct.unpack_from("<H", data, e + 6)[0]
    size_opt = struct.unpack_from("<H", data, e + 20)[0]
    opt = e + 24
    magic = struct.unpack_from("<H", data, opt)[0]
    base = struct.unpack_from("<Q", data, opt + 24)[0] if magic == 0x20B else \
        struct.unpack_from("<I", data, opt + 28)[0]
    b = opt + size_opt
    secs = []
    for i in range(n):
        s = data[b + i * 40: b + (i + 1) * 40]
        secs.append((s[:8].rstrip(b"\0").decode("ascii", "replace"),
                     struct.unpack_from("<I", s, 12)[0],
                     struct.unpack_from("<I", s, 8)[0],
                     struct.unpack_from("<I", s, 20)[0],
                     struct.unpack_from("<I", s, 16)[0]))
    return data, base, secs


DATA, IMAGE_BASE, SECS = load_pe(DLL)


def va_to_off(va):
    rva = va - IMAGE_BASE
    for _n, vaddr, vsize, paddr, psize in SECS:
        if vaddr <= rva < vaddr + max(vsize, psize):
            return paddr + (rva - vaddr)
    return None


def main():
    scan_all = "--all" in sys.argv
    t0 = time.time()
    am = json.load(open(JSON, encoding="utf-8"))["addressMap"]

    targets = {}
    for m in am["methodInfoPointers"]:
        ds = m.get("dotNetSignature") or ""
        op = signal = None
        for kind, rx in (("post", RE_POST), ("add", RE_ADD),
                         ("remove", RE_REMOVE)):
            mm = rx.search(ds)
            if mm:
                op, signal = kind, mm.group(1).split(",")[0].strip()
                break
        if op and signal and "FullyShared" not in signal:
            targets[int(m["virtualAddress"], 16)] = (op, signal)

    print("MethodInfo cibles :", len(targets), file=sys.stderr)
    tset = set(targets)

    methods = []
    for key in ("methodDefinitions", "constructedGenericMethods"):
        for m in am[key]:
            grp = m.get("group") or ""
            if not scan_all and not grp.startswith(ALLOWED):
                continue
            methods.append((int(m["virtualAddress"], 16), grp,
                            m.get("dotNetSignature") or ""))
    methods.sort()
    bounds = sorted({va for va, *_ in methods})
    print("methodes a scanner :", len(methods), file=sys.stderr)

    md = Cs(CS_ARCH_X86, CS_MODE_64)
    md.detail = True

    hits = []
    seen = set()
    for va, grp, sig in methods:
        if va in seen:
            continue
        seen.add(va)
        i = bisect.bisect_right(bounds, va)
        end = bounds[i] if i < len(bounds) else va + 0x400
        if end - va > 0x2000 or end <= va:
            end = va + 0x1200
        off = va_to_off(va)
        if off is None:
            continue
        code = DATA[off:off + (end - va)]
        try:
            insns = list(md.disasm(code, va))
        except Exception:
            continue
        for insn in insns:
            if insn.address >= end:
                break
            for o in insn.operands:
                if o.type == CS_OP_MEM and o.mem.base == X86_REG_RIP:
                    t = insn.address + insn.size + o.mem.disp
                    if t in tset:
                        op, signal = targets[t]
                        hits.append((va, grp, sig, op, signal))
                        break

    print(f"scan termine en {time.time()-t0:.1f}s", file=sys.stderr)
    print("caller_va\tcaller_group\tcaller_sig\tkind\tsignal")
    for h in sorted(set(hits)):
        print("%X\t%s\t%s\t%s\t%s" % h)


if __name__ == "__main__":
    main()