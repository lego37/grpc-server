import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
want = ["Void FromProto(FreeUnitRotationConfig","Void FromProto(DailyLoginRewardTrackRuntimeState","Void FromProto(JudgeLoginData","Void LoadProfileData(ProfileData","Void FromProto(SeasonRuntimeState","Void FromProto(QuestRuntimeState","Void FromProto(CosmeticLoadout","Void AddQuestFromProto"]
for m in d["methodDefinitions"]:
    sig = (m.get("dotNetSignature") or "")
    for w in want:
        if sig.startswith(w):
            print(hex(int(m["virtualAddress"],16)), "|", sig[:130])
