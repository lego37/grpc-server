p=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\il2cpp_data\Metadata\global-metadata.dat"
d=open(p,"rb").read()
print(d[0xcc800:0xcca80].decode("latin-1"))
