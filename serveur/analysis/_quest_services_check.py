"""Verifie que chaque type de _quest_types.txt apparait dans une fiche de service.

Usage :
    python -u _quest_services_check.py
"""
import glob
import os

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_quest_types.txt")
SERV = os.path.join(HERE, "..", "..", "Documentation", "quests_social", "services")
ALL = os.path.join(HERE, "..", "..", "Documentation", "quests_social")

serv_blob = ""
for path in glob.glob(os.path.join(SERV, "*.md")):
    serv_blob += open(path, encoding="utf-8").read()

all_blob = ""
for path in glob.glob(os.path.join(ALL, "**", "*.md"), recursive=True):
    all_blob += open(path, encoding="utf-8").read()

names = [l.split("\t")[0].strip() for l in open(TYPES, encoding="utf-8") if l.strip()]
missing_serv = [n for n in names if n not in serv_blob]
missing_all = [n for n in names if n not in all_blob]
print("types:", len(names))
print("manquants dans services:", missing_serv)
print("manquants dans quests_social/:", missing_all)
