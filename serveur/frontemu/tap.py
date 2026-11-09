"""Interception des messages FrontEmu (mode « Burp » applicatif).

Tout message qui entre ou sort de FrontEmu passe par ce module :

  - journalisation JSONL (une ligne par message) : horodatage, sens,
    pair, type protobuf, texte ;
  - regles de reecriture a chaud (`tap_rules.json`, recharge si mtime change) :
      [ {"dir":"in",  "type":"front_pb.FrontClientConsumer",
         "match":"login_request", "action":"drop"},
        {"dir":"out", "type":"front_pb.FrontServerConsumer",
         "match":"login_response",
         "merge":"login_response { profile_data { name: \"Burp\" } }"} ]

Activation : variable d'environnement `BA_TAP=1`.
Chemins     : `BA_TAP_LOG` (defaut frontemu/tap_messages.jsonl),
              `BA_TAP_RULES` (defaut frontemu/tap_rules.json).

Le module est volontairement sans dependance a front_emu : il recoit `desc` en
parametre.
"""
import json
import os
import threading
import time

_LOCK = threading.Lock()
_DESC = None
_LOG_PATH = None
_RULES_PATH = None
_RULES = []
_RULES_MTIME = None
_ENABLED = False

HERE = os.path.dirname(os.path.abspath(__file__))


def init(desc, log_path=None, rules_path=None):
    """Active le tap. `desc(msg)` doit renvoyer le texte lisible du message."""
    global _DESC, _LOG_PATH, _RULES_PATH, _ENABLED
    _DESC = desc
    _LOG_PATH = log_path or os.environ.get(
        "BA_TAP_LOG", os.path.join(HERE, "tap_messages.jsonl"))
    _RULES_PATH = rules_path or os.environ.get(
        "BA_TAP_RULES", os.path.join(HERE, "tap_rules.json"))
    _ENABLED = os.environ.get("BA_TAP", "0") == "1"
    if _ENABLED:
        _load_rules(force=True)
        with open(_LOG_PATH, "a", encoding="utf-8") as f:
            f.write(json.dumps({"t": time.time(), "ev": "tap-start"},
                               ensure_ascii=False) + "\n")
    return _ENABLED


def enabled():
    return _ENABLED


def _load_rules(force=False):
    global _RULES, _RULES_MTIME
    try:
        mtime = os.path.getmtime(_RULES_PATH)
    except OSError:
        _RULES = []
        _RULES_MTIME = None
        return
    if not force and mtime == _RULES_MTIME:
        return
    try:
        with open(_RULES_PATH, encoding="utf-8") as f:
            data = json.load(f)
        _RULES = data if isinstance(data, list) else []
    except Exception:
        _RULES = []
    _RULES_MTIME = mtime


def _type_name(msg):
    return getattr(msg, "DESCRIPTOR", None).full_name if hasattr(msg, "DESCRIPTOR") else "?"


def record(direction, msg, peer, extra=None):
    if not _ENABLED or msg is None:
        return
    try:
        text = _DESC(msg) if _DESC else str(msg)
    except Exception:
        text = "<desc-error>"
    line = {
        "t": time.time(),
        "dir": direction,
        "peer": str(peer),
        "type": _type_name(msg),
        "text": text,
    }
    if extra:
        line.update(extra)
    with _LOCK:
        with open(_LOG_PATH, "a", encoding="utf-8") as f:
            f.write(json.dumps(line, ensure_ascii=False) + "\n")


def _rule_matches(rule, direction, msg, text):
    if rule.get("dir") and rule["dir"] != direction:
        return False
    t = rule.get("type")
    if t and t != _type_name(msg):
        return False
    m = rule.get("match")
    if m and m not in text:
        return False
    return True


def apply(direction, msg, peer):
    """Applique les regles. Retourne le message (eventuellement modifie) ou None
    si la regle demande de le supprimer."""
    if not _ENABLED or msg is None:
        return msg
    _load_rules()
    text = None
    for rule in _RULES:
        if text is None:
            try:
                text = _DESC(msg) if _DESC else str(msg)
            except Exception:
                text = ""
        if not _rule_matches(rule, direction, msg, text):
            continue
        action = rule.get("action", "merge")
        if action == "drop":
            record("dropped", msg, peer, {"rule": rule})
            return None
        merge = rule.get("merge")
        if merge:
            try:
                from google.protobuf import text_format
                text_format.Merge(merge, msg)
                record("rewritten", msg, peer, {"rule": rule})
            except Exception as e:
                record("rewrite-error", msg, peer,
                       {"rule": rule, "error": str(e)})
    return msg


def statistics():
    """Compte les messages par sens et par type (lecture du journal)."""
    counts = {}
    try:
        with open(_LOG_PATH, encoding="utf-8") as f:
            for line in f:
                try:
                    d = json.loads(line)
                except Exception:
                    continue
                if d.get("ev"):
                    continue
                key = (d.get("dir"), d.get("type"))
                counts[key] = counts.get(key, 0) + 1
    except OSError:
        pass
    return counts