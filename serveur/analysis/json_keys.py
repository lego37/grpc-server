import json, re, sys

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"

if sys.argv[1] == "keys":
    ks = []
    with open(JSON, encoding="utf-8") as f:
        for line in f:
            m = re.match(r'^  "([A-Za-z]+)":', line)
            if m:
                ks.append(m.group(1))
    print("\n".join(ks[:40]))
    sys.exit()

# recherche de chaines
pat = sys.argv[1].lower()
with open(JSON, encoding="utf-8") as f:
    for line in f:
        if pat in line.lower() and "string" in line.lower():
            s = line.strip()
            if len(s) > 300:
                s = s[:300] + " ..."
            print(s)
