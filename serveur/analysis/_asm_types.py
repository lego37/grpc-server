"""Fige la liste LOT-17 (Assembly-CSharp global).

13 noms uniques couvrant les 77 occurrences de l'audit (les 15 MonoScriptData et
51 __StaticArrayInitTypeSize sont dupliques dans chaque assembly).

Sortie : _asm_types.txt
"""
import os

HERE = os.path.dirname(os.path.abspath(__file__))

TYPES = [
    ("Colorblindness", "class", "Assembly-CSharp/Colorblindness.cs"),
    ("colorblindness_Types", "enum", "Assembly-CSharp/Colorblindness.cs"),
    ("colorblindness_Types_Parameter", "class", "Assembly-CSharp/Colorblindness.cs"),
    ("CustomizeHighlightColor", "class", "Assembly-CSharp/CustomizeHighlightColor.cs"),
    ("FullscreenEffectsEnum", "enum", "Assembly-CSharp/FullscreenSamplesEffectSelection.cs"),
    ("FullscreenSamplesEffectSelection", "class", "Assembly-CSharp/FullscreenSamplesEffectSelection.cs"),
    ("TimeOfDayEnum", "enum", "Assembly-CSharp/FullscreenSamplesEffectSelection.cs"),
    ("InteractiveSquishSSU", "class", "Assembly-CSharp/InteractiveSquishSSU.cs"),
    ("LinkDirectionalToCustomNightSky", "class", "Assembly-CSharp/LinkDirectionalToCustomNightSky.cs"),
    ("SamplesShowcase", "class", "Assembly-CSharp/SamplesShowcase.cs"),
    ("MonoScriptData", "struct", "Assembly-CSharp/UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs"),
    ("__StaticArrayInitTypeSize", "struct", "Assembly-CSharp/_PrivateImplementationDetails_.cs"),
    ("__JobReflectionRegistrationOutput__13868738786055675395", "class", "RGame/__JobReflectionRegistrationOutput__13868738786055675395.cs"),
]

with open(os.path.join(HERE, "_asm_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel in TYPES:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(TYPES), "types ->", os.path.join(HERE, "_asm_types.txt"))