"""Test hors-ligne des regles du tap (drop + merge)."""
import json
import os
import sys

HERE = r"E:\Battle Aces (Beta)\work\serveur\frontemu"
sys.path.insert(0, os.path.join(HERE, "gen"))
sys.path.insert(0, HERE)

for name in sorted(os.listdir(os.path.join(HERE, "gen"))):
    if name.endswith("_pb2.py"):
        __import__(name[:-3])

from google.protobuf import descriptor_pool, message_factory, text_format

import tap

os.environ["BA_TAP"] = "1"
os.environ["BA_TAP_LOG"] = os.path.join(HERE, "tap_test.jsonl")
os.environ["BA_TAP_RULES"] = os.path.join(HERE, "tap_test_rules.json")

with open(os.environ["BA_TAP_RULES"], "w", encoding="utf-8") as f:
    json.dump([
        {"dir": "out", "type": "front_pb.FrontClientConsumer",
         "match": "connected_client_count: 1",
         "merge": "debug_info_update { connected_client_count: 42 }"},
        {"dir": "in", "type": "front_pb.FrontServerConsumer",
         "match": "get_game_versions { }", "action": "drop"},
    ], f)

tap.init(lambda m: text_format.MessageToString(m, as_one_line=True))

pool = descriptor_pool.Default()
client = message_factory.GetMessageClass(
    pool.FindMessageTypeByName("front_pb.FrontClientConsumer"))
server = message_factory.GetMessageClass(
    pool.FindMessageTypeByName("front_pb.FrontServerConsumer"))

m = client()
m.debug_info_update.connected_client_count = 1
r = tap.apply("out", m, "peer-test")
print("merge   ->", r.debug_info_update.connected_client_count)

m2 = server()
m2.get_game_versions.SetInParent()
print("drop    ->", tap.apply("in", m2, "peer-test"))

m3 = client()
m3.version_response.front_version_response.api_version_ok = True
print("passthrough ->", tap.apply("out", m3, "peer-test") is m3)

with open(os.environ["BA_TAP_LOG"], encoding="utf-8") as f:
    print("journal :", sum(1 for _ in f), "ligne(s)")