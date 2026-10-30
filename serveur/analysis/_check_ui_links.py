import os, re
analysis = os.path.dirname(os.path.abspath(__file__))
root = os.path.normpath(os.path.join(analysis, "..", "..", "Documentation", "ui_menus"))
bad = []
for name in sorted(os.listdir(root)):
    if not name.endswith(".md"):
        continue
    path = os.path.join(root, name)
    text = open(path, encoding="utf-8").read()
    for m in re.finditer(r"\]\(([^)]+)\)", text):
        target = m.group(1).strip()
        if target.startswith(("http://", "https://", "mailto:", "#")):
            continue
        target = target.split("#", 1)[0]
        if not target:
            continue
        full = os.path.normpath(os.path.join(root, target))
        if not os.path.exists(full):
            bad.append((name, target, full))
print("broken", len(bad))
for b in bad:
    print(b[0], "->", b[1], "|", b[2])
