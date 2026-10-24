import pefile, capstone, struct
p=r'E:\Battle Aces (Beta)\default\GameAssembly.dll'
pe=pefile.PE(p, fast_load=True)
print('imagebase',hex(pe.OPTIONAL_HEADER.ImageBase))
for s in pe.sections:
    print(s.Name.decode(errors='replace').rstrip('\x00'), hex(s.VirtualAddress), hex(s.Misc_VirtualSize), hex(s.PointerToRawData), hex(s.SizeOfRawData), hex(s.Characteristics))
