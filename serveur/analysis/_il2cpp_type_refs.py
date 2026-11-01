#!/usr/bin/env python
"""Quels methodes IL2CPP referencent un type donne ?

Scanne les corps de methodes de ``GameAssembly.dll`` (bornes issues de
``Il2CppInspector_output/il2cpp.json``) et signale celles qui chargent le
``TypeInfo`` d'un type cible. Sert a retrouver un declencheur code-only
(ex. ``_pool.Take<UIBattlepassSeasonEndVM>()``) qui n'a aucun lien serialise.

Usage :
    python -u _il2cpp_type_refs.py UIBattlepassSeasonEndVM
    python -u _il2cpp_type_refs.py --filter "Shop|Battlepass|PostGame" UIShopRewardUnlockVM
    python -u _il2cpp_type_refs.py --all UIPostGameLevelUpNoticeVM
"""
from __future__ import annotations

import bisect
import json
import os
import re
import struct
import sys

from paths import GAME, ROOT

from capstone import Cs, CS_ARCH_X86, CS_MODE_64, CS_OP_MEM
from capstone.x86 import X86_REG_RIP

JSON = os.path.join(ROOT, "Il2CppInspector_output", "il2cpp.json")
DLL = os.path.join(GAME, "GameAssembly.dll")

with open(DLL, "rb") as f:
    DATA = f.read()

e_lfanew = struct.unpack_from("<I", DATA, 0x3C)[0]
_nsec = struct.unpack_from("<H", DATA, e_lfanew + 6)[0]
_size_opt = struct.unpack_from("<H", DATA, e_lfanew + 20)[0]
_opt = e_lfanew + 24
_magic = struct.unpack_from("<H", DATA, _opt)[0]
IMAGE_BASE = struct.unpack_from("<Q", DATA, _opt + 24)[0] if _magic == 0x20B else \
    struct.unpack_from("<I", DATA, _opt + 28)[0]
_base = _opt + _size_opt
SECS = []
for i in range(_nsec):
    b = DATA[_base + i * 40: _base + (i + 1) * 40]
    SECS.append((b[:8].rstrip(b"\0").decode("ascii", "replace"),
                 struct.unpack_from("<I", b, 12)[0],
                 struct.unpack_from("<I", b, 8)[0],
                 struct.unpack_from("<I", b, 20)[0],
                 struct.unpack_from("<I", b, 16)[0]))


def va_to_off(va):
    rva = va - IMAGE_BASE
    for _n, vaddr, vsize, paddr, psize in SECS:
        if vaddr <= rva < vaddr + max(vsize, psize):
            return paddr + (rva - vaddr)
    return None


with open(JSON, encoding="utf-8") as f:
    ADDR = json.load(f)["addressMap"]

TYPEINFO = {}          # va -> nom court
for t in ADDR["typeInfoPointers"]:
    va = int(t["virtualAddress"], 16)
    full = t.get("dotNetType") or t.get("name") or ""
    TYPEINFO[va] = full

METHODS = []           # (va, nom)
for m in ADDR["methodDefinitions"]:
    va = int(m["virtualAddress"], 16)
    sig = m.get("dotNetSignature") or ""
    group = m.get("group") or ""
    METHODS.append((va, f"{group}::{sig}"))
METHODS.sort()
MVAS = [v for v, _ in METHODS]

md = Cs(CS_ARCH_X86, CS_MODE_64)
md.detail = True


def scan_methods(target_va, name_filter=None, max_hits=25):
    hits = []
    for i, (va, name) in enumerate(METHODS):
        if name_filter and not re.search(name_filter, name):
            continue
        end = METHODS[i + 1][0] if i + 1 < len(METHODS) else va + 0x400
        if end - va > 0x4000 or end <= va:
            end = va + 0x1200
        off = va_to_off(va)
        if off is None:
            continue
        code = DATA[off:off + (end - va)]
        found = False
        for insn in md.disasm(code, va):
            if insn.address >= end:
                break
            for op in insn.operands:
                if op.type == CS_OP_MEM and op.mem.base == X86_REG_RIP:
                    tgt = insn.address + insn.size + op.mem.disp
                    if tgt == target_va:
                        found = True
                        break
            if found:
                break
        if found:
            hits.append((va, name))
            if len(hits) >= max_hits:
                break
    return hits


def main():
    args = sys.argv[1:]
    name_filter = None
    only_all = False
    targets = []
    while args:
        a = args.pop(0)
        if a == "--filter":
            name_filter = args.pop(0)
        elif a == "--all":
            only_all = True
        else:
            targets.append(a)

    if not targets:
        print("usage: _il2cpp_type_refs.py [--filter RE] [--all] TypeCourt [...]")
        return

    for target in targets:
        tis = [(va, n) for va, n in TYPEINFO.items() if n == target or n.endswith(target)]
        if not tis:
            print(f"### {target} : aucun TypeInfo trouve")
            continue
        print(f"### {target} — {len(tis)} TypeInfo")
        for tva, tn in tis:
            hits = scan_methods(tva, name_filter)
            print(f"   TypeInfo {tva:#x} {tn} : {len(hits)} methode(s)")
            for va, name in hits:
                print(f"      0x{va:X}  {name}")


if __name__ == "__main__":
    main()
