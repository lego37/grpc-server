"""Fige la liste LOT-19 (fixed-point et maths).

17 types : FixMath (9), FixPointCS (3), FTS (5).

Sortie : _fixed_types.txt
"""
import os

HERE = os.path.dirname(os.path.abspath(__file__))

TYPES = [
    ("F32", "struct", "RGame.FMath/FixMath/F32.cs"),
    ("F32Vec2", "struct", "RGame.FMath/FixMath/F32Vec2.cs"),
    ("F32Vec3", "struct", "RGame.FMath/FixMath/F32Vec3.cs"),
    ("F32Vec4", "struct", "RGame.FMath/FixMath/F32Vec4.cs"),
    ("F64", "struct", "RGame.FMath/FixMath/F64.cs"),
    ("F64Quat", "struct", "RGame.FMath/FixMath/F64Quat.cs"),
    ("F64Vec2", "struct", "RGame.FMath/FixMath/F64Vec2.cs"),
    ("F64Vec3", "struct", "RGame.FMath/FixMath/F64Vec3.cs"),
    ("F64Vec4", "struct", "RGame.FMath/FixMath/F64Vec4.cs"),
    ("Fixed32", "class", "RGame.FMath/FixPointCS/Fixed32.cs"),
    ("Fixed64", "class", "RGame.FMath/FixPointCS/Fixed64.cs"),
    ("FixedUtil", "class", "RGame.FMath/FixPointCS/FixedUtil.cs"),
    ("NativePluginLoadException", "class", "RGame/FTS/NativePluginLoadException.cs"),
    ("NativePluginLoader", "class", "RGame/FTS/NativePluginLoader.cs"),
    ("PluginAttr", "class", "RGame/FTS/PluginAttr.cs"),
    ("PluginFunctionAttr", "class", "RGame/FTS/PluginFunctionAttr.cs"),
    ("SystemLibrary", "class", "RGame/FTS/SystemLibrary.cs"),
]

with open(os.path.join(HERE, "_fixed_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel in TYPES:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(TYPES), "types ->", os.path.join(HERE, "_fixed_types.txt"))