# -*- coding: utf-8 -*-
"""Corrige l'echappement de `\\0` dans le script de patch (evite un NUL)."""
p = r"E:\Battle Aces (Beta)\work\serveur\analysis\_shim_inventory_patch.py"
s = open(p, encoding="utf-8").read()
old = "= '\\0';"
new = "= '\\\\0';"
n = s.count(old)
s = s.replace(old, new)
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("replaced", n, "old=", repr(old), "new=", repr(new))