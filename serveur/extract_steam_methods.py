#!/usr/bin/env python3
"""Extrait de il2cpp.json (Il2CppInspectorRedux) les éléments utiles pour
localiser l'authentification Steam et un éventuel mode local.

Usage :
    python extract_steam_methods.py [il2cpp.json] [sortie.txt]

Les chemins par défaut sont ceux de ton installation. Le fichier JSON fait
environ 285 Mo : prévois quelques Go de RAM libres, il est chargé en entier.
Le script ne modifie aucun fichier du jeu, il écrit seulement le fichier de sortie.
"""
import json
import re
import sys
from pathlib import Path

DEFAULT_SRC = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
DEFAULT_DST = r"E:\Battle Aces (Beta)\work\serveur\steam_extract.txt"

MAX_STRINGS = 3000

# Méthodes : tout ce qui parle de ticket ou d'entitlement, plus tout ce qui
# parle de Steam en dehors de la bibliothèque Steamworks elle-même (code du jeu).
RE_TICKET = re.compile(r"ticket|entitle", re.IGNORECASE)
RE_STEAM = re.compile(r"steam", re.IGNORECASE)
RE_STEAMWORKS = re.compile(r"steamworks", re.IGNORECASE)

# Chaînes littérales : Steam, tickets, mode local, adresses locales.
RE_STRING = re.compile(
    r"steam|ticket|entitle|offline|localhost|127\.0\.0\.1|-local|local[_ -]?mode",
    re.IGNORECASE,
)


def haystack(entry: dict) -> str:
    return " ".join(
        str(entry.get(key, "")) for key in ("name", "dotNetSignature", "group")
    )


def keep_method(entry: dict) -> bool:
    text = haystack(entry)
    if RE_TICKET.search(text):
        return True
    return bool(RE_STEAM.search(text)) and not RE_STEAMWORKS.search(text)


def main() -> int:
    src = Path(sys.argv[1] if len(sys.argv) > 1 else DEFAULT_SRC)
    dst = Path(sys.argv[2] if len(sys.argv) > 2 else DEFAULT_DST)

    if not src.is_file():
        print(f"Fichier introuvable : {src}", file=sys.stderr)
        return 1

    print(f"Chargement de {src} (peut prendre une minute)...")
    with src.open("r", encoding="utf-8") as handle:
        address_map = json.load(handle)["addressMap"]

    methods = [m for m in address_map.get("methodDefinitions", []) if keep_method(m)]
    generic = [
        m for m in address_map.get("constructedGenericMethods", []) if keep_method(m)
    ]
    strings = [
        s
        for s in address_map.get("stringLiterals", [])
        if RE_STRING.search(str(s.get("string", "")))
    ]

    dst.parent.mkdir(parents=True, exist_ok=True)
    with dst.open("w", encoding="utf-8") as out:
        out.write(f"# Méthodes : {len(methods)} | génériques : {len(generic)} | "
                  f"chaînes : {len(strings)} (écrites : {min(len(strings), MAX_STRINGS)})\n\n")

        out.write("## METHODES (virtualAddress | groupe | signature .NET)\n")
        for m in sorted(methods, key=lambda e: (str(e.get("group", "")), str(e.get("dotNetSignature", "")))):
            out.write(f"{m.get('virtualAddress', '?')} | {m.get('group', '')} | {m.get('dotNetSignature', '')}\n")

        out.write("\n## METHODES GENERIQUES CONSTRUITES\n")
        for m in sorted(generic, key=lambda e: str(e.get("dotNetSignature", ""))):
            out.write(f"{m.get('virtualAddress', '?')} | {m.get('dotNetSignature', '')}\n")

        out.write("\n## CHAINES LITTERALES (virtualAddress | texte)\n")
        for s in strings[:MAX_STRINGS]:
            text = str(s.get("string", "")).replace("\r", "\\r").replace("\n", "\\n")
            out.write(f"{s.get('virtualAddress', '?')} | {text[:300]}\n")

    print(f"Terminé : {len(methods)} méthodes, {len(generic)} génériques, "
          f"{len(strings)} chaînes -> {dst}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
