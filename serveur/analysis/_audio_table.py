"""Table Markdown des 75 types LOT-07.

Usage :
    python -u _audio_table.py > _audio_table.md
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_audio_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\s*(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")


def family(name, kind):
    if kind == "interface":
        return "Interface"
    if kind == "enum":
        return "Enum"
    if name.startswith("AudioLocTable") or "Localized" in name or "Localization" in name:
        return "Localisation"
    if "Announcer" in name or name.startswith("FTUEAnnouncer") or name in (
            "AlertEventAnnouncerAudioPair", "MenuUIStateAudioPair"):
        return "Announcer"
    if name.startswith("Mixer") or name == "QueuedMixerEvent":
        return "Mixage"
    if name in ("AudioManager", "AudioSourceManager", "MusicManager",
                "MenuUIAudioManager", "AnnouncerManager"):
        return "Manager"
    if "Container" in name or name.startswith("SoundCollection"):
        return "Conteneur / collection"
    if name in ("PlaybackContext", "PlaybackContextHandle", "ActiveAudioSource",
                "AudioSourceState", "AudioSourcePool", "IAudioSourcePool",
                "AudioLoopHandle", "AudioOwner", "ActiveSoundEventSorter"):
        return "Playback / sources"
    if "Configuration" in name or name in ("AudioEventConfig", "AudioMenuOptions",
                                            "AudioContainerSourceComponent",
                                            "AudioContainerTrack"):
        return "Config / integration"
    if "Listener" in name:
        return "Listener"
    if name in ("AudioCollision", "AudioOnSpawn", "LargeGroupAudioElement",
                "LargeGroupAudioTable", "IngameMusicTrackElement",
                "IngameMusicTrackTable", "CosmeticAnnouncerAssetReference"):
        return "Composant / asset"
    return "Divers"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig",
                errors="replace").read()
    fields = []
    for raw in text.splitlines():
        m = RX_FIELD.match(raw)
        if m:
            fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
    rows.append((name, kind, rel, family(name, kind), fields))

lines = ["| Type | Genre | Famille | Champs (offset) |", "|---|---|---|---|"]
for name, kind, rel, fam, fields in rows:
    ch = " ; ".join(fields) if fields else "\u2014"
    lines.append("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))
out = os.path.join(HERE, "_audio_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)