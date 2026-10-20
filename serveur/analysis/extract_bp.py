import UnityPy, re, os
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
targets=[("7bc3e35c6dbffdf705b392e4a51fa7f1.bundle",["Battlepass_fr-FR.asset"]),
         ("22afcd27e427dc74c718d35a50f695e4.bundle",["CBT2FreeBattlePassDefinition.asset","CBT2PaidBattlePassDefinition.asset"])]
for bname, wants in targets:
    env=UnityPy.load(os.path.join(base,bname))
    for path,pptr in env.container.items():
        n=path.split("/")[-1]
        if n in wants:
            for o in env.objects:
                if o.path_id==pptr.path_id:
                    data=o.get_raw_data()
                    open(n+".raw","wb").write(data)
                    print("===",n,len(data))
                    break
