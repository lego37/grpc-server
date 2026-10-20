import UnityPy, re, os
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\7bc3e35c6dbffdf705b392e4a51fa7f1.bundle"
env=UnityPy.load(p)
want=("Units_fr-FR.asset","CosmeticItems_fr-FR.asset","Cosmetics_fr-FR.asset")
for path,pptr in env.container.items():
    if path.split("/")[-1] in want:
        for o in env.objects:
            if o.path_id==pptr.path_id:
                data=o.get_raw_data()
                fn=path.split("/")[-1]+".raw"
                open(fn,"wb").write(data)
                print("===",fn,len(data))
                break
