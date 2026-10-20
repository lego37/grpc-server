d=open("CosmeticItems_fr-FR.asset.raw","rb").read()
i=d.find("QG Ultra".encode())
print("offset", hex(i))
print("avant:", d[max(0,i-24):i].hex())
print("texte:", d[i:i+40])
# liste des entrees: cle 8 octets + len 4 + texte
import struct
o=0x30
n=0
while o < len(d)-12:
    key=struct.unpack_from("<Q", d, o)[0]
    ln=struct.unpack_from("<i", d, o+8)[0]
    if 0 <= ln <= 2000 and o+12+ln <= len(d):
        try:
            s=d[o+12:o+12+ln].decode("utf-8")
        except Exception:
            break
        if s.strip() and all(31 < ord(c) for c in s):
            n+=1
            if "QG" in s or "[PH]" in s:
                print("%#x key=%#x %r" % (o, key, s))
            o += 12+ln
            continue
    o += 1
print("entrees lues", n)
