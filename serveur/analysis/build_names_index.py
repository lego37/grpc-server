# Construit un index VA -> nom de methode a partir d'il2cpp.json (298 Mo).
#
#   python analysis/build_names_index.py
#   -> analysis/names_index.tsv   (~25 Mo, 4 colonnes, TAB)
#
# Format : <rva>  <Type.Methode>  <groupe>  <signature .NET>
#   rva = virtualAddress - 0x180000000 (la base d'analyse de tout le projet).
#
# Sert a deux choses :
#   1. ba_trace_asm.mjs decore les lignes ASM ("caller":"GameAssembly.dll+0x1a2b3c"
#      devient "caller":"Unit.HandleStateTransition"), sans requete pendant la
#      partie.
#   2. analysis/make_asm_hooks.py genere une liste de hooks (mode "ratissage"
#      sans Stalker) a partir des groupes/types.
#
# Le JSON est prettifie (un champ par ligne) : on lit en flux, sans json.load
# (qui demanderait plusieurs Go de RAM).
import os
import re
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
JSON = os.path.join(os.path.dirname(ICI), "Il2CppInspector_output", "il2cpp.json")
SORTIE = os.path.join(ICI, "names_index.tsv")
BASE = 0x180000000

CHAMPS = ("virtualAddress", "name", "signature", "dotNetSignature", "group")


def unescape(s):
    s = s.replace("\\u002B", "+").replace("\\u003C", "<").replace("\\u003E", ">")
    s = s.replace("\\u0026", "&").replace("\\u0027", "'").replace("\\\"", '"')
    s = s.replace("\\\\", "\\")
    return s


def methode(sig):
    """'Void OnLoad()' -> 'OnLoad' ; 'Int32 <F>b__0(A)' -> '<F>b__0'."""
    i = sig.find("(")
    tete = (sig[:i] if i > 0 else sig).strip()
    return tete.rsplit(" ", 1)[-1] if " " in tete else tete


def type_du_groupe(g):
    # "Unity.RenderPipelines...dll/CameraStackingCompositing" -> dernier segment
    return g.split("/")[-1]


def main():
    if not os.path.exists(JSON):
        sys.exit("introuvable : %s" % JSON)
    buf = []
    n = 0
    with open(JSON, encoding="utf-8") as f, \
            open(SORTIE, "w", encoding="utf-8", newline="\n") as out:
        for ligne in f:
            s = ligne.strip()
            buf.append(s)
            if len(buf) > 12:
                buf.pop(0)
            if not s.startswith('"group"'):
                continue
            d = {}
            for b in buf:
                if b.startswith('"') and ":" in b:
                    k, v = b.split(":", 1)
                    d[k.strip().strip('"')] = v.strip().rstrip(",").strip()
            va = d.get("virtualAddress", "")
            if not va:
                continue
            try:
                adresse = int(va.strip('"'), 16)
            except ValueError:
                continue
            if adresse < BASE or adresse > 0x200000000:
                continue
            sig = unescape(d.get("dotNetSignature", "").strip('"'))
            grp = unescape(d.get("group", "").strip('"'))
            t = type_du_groupe(grp)
            m = methode(sig)
            nom = "%s.%s" % (t, m) if t and m else (m or t or "?")
            out.write("%x\t%s\t%s\n" % (adresse - BASE, nom, sig))
            n += 1
            if n % 50000 == 0:
                sys.stderr.write("%d methodes...\n" % n)
    sys.stderr.write("%d methodes -> %s (%.1f Mo)\n"
                     % (n, SORTIE, os.path.getsize(SORTIE) / 1e6))


if __name__ == "__main__":
    main()
