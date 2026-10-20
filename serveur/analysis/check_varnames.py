import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
names = ["FrontOverride","TargetEnvironment","EnvConfigLoadIndex","Enable1vAI","UnlockAllUnits",
         "ForceUnlockFeatures","EnableReplaySimLockStep","FTUEForceStart","SpawnCount","SpawnUnitName",
         "SimulationSpeed","ArmyControlAll","EnableFoW","DatabaseDeleteProfileBeforeLogin"]
lits = {s["string"]: s["virtualAddress"] for s in d["stringLiterals"]}
print("=== noms exacts presents comme chaines ? ===")
for n in names:
    print(f"  {n:34} -> {lits.get(n, 'ABSENT')}")
print("=== chaines en -nom (alias CLI plausibles) ===")
for s in d["stringLiterals"]:
    t = s["string"]
    if t.startswith("-") and 3 <= len(t) <= 30 and t[1:].isalpha():
        print(f'  {s["virtualAddress"]} | {t}')
