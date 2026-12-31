"""Prepare les listes de VA a desassembler pour LOT-21.

Lit `_integ_index.u8.txt` et `_integ_tf.u8.txt` et ecrit quatre fichiers de VA :
  _integ_va_tween.txt   UI tween / DOTween / material tween
  _integ_va_bindy.txt   Bindy base + convertisseurs
  _integ_va_tf.txt      transformeurs (Transform/CanFormat/helpers)
  _integ_va_misc.txt    WebView, TextAnimator, Doozy runtime, Odin
"""
import os

HERE = os.path.dirname(os.path.abspath(__file__))


def rows():
    for f in ("_integ_index.u8.txt", "_integ_tf.u8.txt"):
        p = os.path.join(HERE, f)
        if not os.path.exists(p):
            continue
        for line in open(p, encoding="utf-8"):
            parts = line.rstrip("\n").split("\t")
            if len(parts) < 3:
                continue
            va, sig, grp = parts[0], parts[1], parts[2]
            if not va.lower().startswith("0x"):
                continue
            yield va.lower(), sig, grp


TWEEN = ("/Uncapped/UITween", "/Uncapped/IUITween", "/Uncapped/TweenTransformScale",
         "/Uncapped/MaterialPropertyTween")
BINDY = ("/Uncapped/UI/Doozy/Runtime/Bindy/",)
MISC = ("/Uncapped/UI/KoreanComplianceDialogVM", "/Uncapped/UI/EmoteDisplayVM",
        "/Uncapped/UI/KRComplianceInjectedMessage", "/Uncapped/UI/Doozy/Runtime/",
        "/Uncapped/OdinInspector/")


def main():
    cats = {"tween": [], "bindy": [], "tf": [], "misc": [], "conv": []}
    for va, sig, grp in rows():
        if "/Bindy/Transformers/" in grp:
            if "DoozyRuntime.dll" in grp:
                continue  # bibliotheque, hors LOT-21
            if sig.startswith(("Object Transform", "Object TransformForBinding",
                               "Object TransformHelper", "Boolean CanFormat",
                               "Boolean get_HasValidDefaultValueSet",
                               "UInt64 ExtractDigits", "String GetExampleExtractionText",
                               "Boolean CheckRange", "String get_description",
                               "Type[] get_fromTypes", "Type[] get_toTypes")):
                cats["tf"].append(va)
        elif grp.split("/")[-1].endswith("Converter"):
            cats["conv"].append(va)
        elif any(k in grp for k in TWEEN):
            cats["tween"].append(va)
        elif any(k in grp for k in BINDY):
            cats["bindy"].append(va)
        elif any(k in grp for k in MISC):
            cats["misc"].append(va)
    for name, vas in cats.items():
        # dedupe en gardant l'ordre
        seen = set()
        out = []
        for v in vas:
            if v not in seen:
                seen.add(v)
                out.append(v)
        path = os.path.join(HERE, "_integ_va_%s.txt" % name)
        open(path, "w", encoding="utf-8", newline="\n").write("\n".join(out))
        print(name, len(out))


if __name__ == "__main__":
    main()