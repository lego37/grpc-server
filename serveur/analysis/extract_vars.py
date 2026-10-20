import json, re, os
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
out = r"E:\Battle Aces (Beta)\work\serveur\analysis"
d = json.load(open(p, encoding="utf-8"))["addressMap"]

# variables du VariableRegister
vars_ = [f'{m["virtualAddress"]} | {m["group"]} | {m["dotNetSignature"]}'
         for m in d["methodDefinitions"]
         if "VariableRegister" in m.get("group","") and m["dotNetSignature"].startswith(("Variable get_","Bool","Int","Float","String"))]
seen, uniq = set(), []
for v in vars_:
    n = v.split("|")[-1].strip()
    if n not in seen:
        seen.add(n); uniq.append(v)
open(os.path.join(out,"variable_register_vars.txt"),"w",encoding="utf-8").write("\n".join(uniq))
print("variables:", len(uniq))

# fichiers de config mentionnes
pats = [r"[\x20-\x7E]{0,60}\.toml", r"[\x20-\x7E]{0,60}variables[\x20-\x7E]{0,40}",
        r"[\x20-\x7E]{0,80}frontoverride[\x20-\x7E]{0,60}", r"[\x20-\x7E]{0,60}ConfigFile[\x20-\x7E]{0,60}"]
lines = []
for s in d["stringLiterals"]:
    t = s["string"]
    if len(t) > 300: continue
    for pat in pats:
        for m in re.finditer(pat, t):
            lines.append(f'{s["virtualAddress"]} | {m.group(0)}')
open(os.path.join(out,"strings_config_files.txt"),"w",encoding="utf-8").write("\n".join(dict.fromkeys(lines)))
print("strings config:", len(set(lines)))
