# Construit un arbre .proto compilable a partir des .recovered.proto, calcule les
# imports reellement necessaires (type -> fichier), genere des stubs pour les
# types manquants, puis invoque protoc/grpc_tools pour produire le code Python.
import os, re, shutil, subprocess, sys, glob

SRC = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"
TREE = r"E:\Battle Aces (Beta)\work\serveur\frontemu\proto"
GEN = r"E:\Battle Aces (Beta)\work\serveur\frontemu\gen"

def parse(path):
    """retourne (package, {fqname: kind}, [types references])"""
    txt = open(path, encoding="utf-8").read()
    lines = txt.splitlines()
    pkg = ""
    for ln in lines:
        m = re.match(r"^package\s+([\w.]+)\s*;", ln)
        if m: pkg = m.group(1)
    defined, stack = {}, []
    refs = set()
    for ln in lines:
        s = ln.strip()
        if s.startswith("import "): continue
        m = re.match(r"^(message|enum)\s+(\w+)", s)
        if m:
            fq = ".".join([pkg] + stack + [m.group(2)]) if pkg else ".".join(stack + [m.group(2)])
            defined[fq] = m.group(1)
        if s.startswith("//") or s.startswith("syntax") or s.startswith("package") or s.startswith("import"):
            pass
        else:
            # champ : [repeated|optional] <type> <nom> = <n>;
            fm = re.match(r"^(?:optional|required|repeated)?\s*([\w.]+)\s+\w+\s*=", s)
            if fm:
                t = fm.group(1)
                if "." in t:
                    refs.add(t)
        # comptage des accolades pour la pile des messages
        if re.match(r"^(message)\s+\w+", s):
            stack.append(re.match(r"^(?:message)\s+(\w+)", s).group(1))
        for ch in ln:
            if ch == "}" and stack:
                stack.pop()
    return pkg, defined, refs

def main():
    files = {}
    for p in sorted(glob.glob(os.path.join(SRC, "*.recovered.proto"))):
        base = os.path.basename(p)
        m = re.match(r"^(.+)\.recovered\.proto$", base)
        if not m: continue
        name = m.group(1) + ".proto"
        if "(aucun)" in name: continue
        if os.path.getsize(p) < 120:
            continue  # stubs d'une passe precedente
        files[name] = p
    print("fichiers retenus:", len(files))

    info = {n: parse(p) for n, p in files.items()}
    typemap = {}
    for n, (pkg, defined, refs) in info.items():
        for fq in defined:
            typemap.setdefault(fq, n)

    def resolve(t):
        while t:
            if t in typemap: return typemap[t]
            t = t.rsplit(".", 1)[0] if "." in t else ""
        return None

    missing = {}
    os.makedirs(TREE, exist_ok=True)
    for n, (pkg, defined, refs) in info.items():
        need = set()
        for r in sorted(refs):
            f = resolve(r)
            if f is None:
                p, _, rest = r.partition(".")
                missing.setdefault(p or "unknown", set()).add(rest)
                need.add("_stub_%s.proto" % (p or "unknown").replace(".", "_"))
            elif f != n:
                need.add(f)
        deps = "".join('import "%s";\n' % d for d in sorted(need))
        body = open(files[n], encoding="utf-8").read()
        body = "\n".join(l for l in body.splitlines() if not l.strip().startswith("import "))
        open(os.path.join(TREE, n), "w", encoding="utf-8").write(
            'syntax = "proto3";\n' + deps + "\n" + body.replace('syntax = "proto3";', "", 1).replace('syntax = "proto2";', "", 1))

    for pkg, names in missing.items():
        fn = "_stub_%s.proto" % pkg.replace(".", "_")
        out = ['syntax = "proto3";', "package %s;" % pkg, ""]
        for nm in sorted(names):
            out.append("message %s {}" % nm)
        open(os.path.join(TREE, fn), "w", encoding="utf-8").write("\n".join(out) + "\n")
    print("stubs generes:", {k: len(v) for k, v in missing.items()})

    if os.path.isdir(GEN): shutil.rmtree(GEN)
    os.makedirs(GEN, exist_ok=True)
    protos = sorted(os.path.basename(p) for p in glob.glob(os.path.join(TREE, "*.proto")))
    cmd = [sys.executable, "-m", "grpc_tools.protoc", "-I", TREE,
           "--python_out", GEN, "--grpc_python_out", GEN] + protos
    r = subprocess.run(cmd, capture_output=True, text=True)
    print("protoc rc =", r.returncode)
    if r.stdout.strip(): print(r.stdout[-3000:])
    if r.stderr.strip(): print(r.stderr[-6000:])
    if r.returncode == 0:
        py = glob.glob(os.path.join(GEN, "*_pb2.py"))
        print("modules generes:", len(py))
        for f in sorted(glob.glob(os.path.join(GEN, "*_pb2_grpc.py"))):
            print("   service:", os.path.basename(f))

main()
