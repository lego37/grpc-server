"""Fige la liste LOT-07 (audio) : types ``Uncapped`` de l'assembly ``RGame``.

Exclut les types couverts par un autre lot (LOT-06 : playables/clips Animancer),
les attributs d'editeur et les types UI dedies (LOT-12).

Sortie : ``_audio_types.txt``.
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
ROOT = os.path.join(DIFF, "RGame", "Uncapped")
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "_audio_types.txt")

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)
RX_NAME = re.compile(r"Audio|Sound|Announcer|Mixer|Music")

EXTRA = {
    "LoopContainer", "LoopContainerState", "ParallelContainer",
    "ParallelContainerState", "RandomContainer", "RandomContainerState",
    "SequenceContainer", "SequenceContainerState", "NullContainerState",
    "PlaybackContext", "PlaybackContextHandle",
    "UnitSFXConfiguration", "LostOwnerProperty", "LostOwnerReleaseBehaviour",
    "LimitMode",
}

EXCLUDE = {
    # LOT-06 (animation/Animancer)
    "AudioContainerPlayable", "AudioContainerPlayableAsset", "SoundClip",
    "MixerClipConfig", "MixerClip2DConfig", "IMixerConfig",
    "ClipSelectionSingleMixer",
    # attributs d'editeur
    "Mixer2DPropertyAttribute", "MixerPropertyAttribute",
    # UI dediee (LOT-12)
    "UIAnimatorAudioTable", "UIAnimatorAudioType", "UIAudioTemplate",
    "UIButtonAudioTable", "UIButtonAudioType", "UIContainerAudioTable",
    "UIContainerAudioType", "UIDragAndDropAudioTable", "UIDragAndDropAudioType",
    "PlaySoundNodeAudioTable", "PlaySoundNodeAudioType",
}

rows = []
for dirpath, dirnames, files in os.walk(ROOT):
    dirnames[:] = [d for d in dirnames if d not in ("UI", "Systems", "Signals", "ObjectiveFramework")]
    for name in files:
        if not name.endswith(".cs"):
            continue
        path = os.path.join(dirpath, name)
        text = open(path, encoding="utf-8-sig", errors="replace").read()
        m = RX_NS.search(text)
        ns = m.group(1) if m else "(global)"
        if ns != "Uncapped":
            continue
        for tm in RX_TYPE.finditer(text):
            t = tm.group(2)
            if (RX_NAME.search(t) or t in EXTRA) and t not in EXCLUDE:
                rows.append((t, tm.group(1), os.path.relpath(path, DIFF)))

rows.sort()
with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
    for t, k, p in rows:
        fh.write("%s\t%s\t%s\n" % (t, k, p))
print(len(rows), "types ->", OUT)
for t, k, p in rows:
    print("%-46s %-9s %s" % (t, k, p))