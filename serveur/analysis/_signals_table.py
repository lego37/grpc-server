import csv
import io
import re

RAW = open("_signals_report.u8.tsv", "rb").read()
f = io.StringIO(RAW.decode("utf-8-sig"))
rows = csv.DictReader(f, delimiter="\t")


def short(s):
    if not s:
        return "—"
    out = []
    for part in s.split(" ; "):
        m = re.match(r"0x[0-9A-F]+ (.*)", part)
        if not m:
            continue
        q = m.group(1)
        member = q.rpartition("/")[2]
        cls, _, meth = member.partition(".")
        out.append(cls + ("." + meth if meth else ""))
    return " ; ".join(out) if out else "—"


print("| Signal | Post (producteurs) | Add (abonnés) | Rmv |")
print("|---|---|---|---|")
for row in rows:
    print("| `%s` | %s | %s | %s |" % (
        row["type"], short(row["post"]), short(row["add"]), row["nb_remove"]))