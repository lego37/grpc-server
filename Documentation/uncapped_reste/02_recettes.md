# 02 — Recettes reproductibles

Depuis `serveur/analysis`.

## R1 — Lister les types restants

```powershell
python -u _audit_doc_coverage.py --missing Uncapped --limit 400
```

## R2 — Reconstruire l'inventaire

```powershell
python -u _lot23_inventory.py    # ecrit _lot23_inventory.json + TSV
python -u _lot23_generate.py     # regenere Documentation/uncapped_reste/services/*
```

## R3 — Retrouver le contrat d'un type

```powershell
# stub exact (declaration, champs + offset, signatures)
Get-Content "..\..\DiffableCs\RGame.Util\Uncapped\BitOperations.cs"

# presence dans le build
python -u find_group.py "BitOperations"
```

## R4 — Prouver un comportement

```powershell
python -u il2cpp_disasm.py 0x183AFD540 > _dis.txt
python -u _utils_summarize.py _dis.txt 0x183AFD540
# constantes .rdata
python -u -c "import pefile,struct;pe=pefile.PE(r'...\GameAssembly.dll',fast_load=True);off=pe.get_offset_from_rva(0x1864E4AA0-0x180000000);print(struct.unpack('<f',pe.__data__[off:off+4])[0])"
```

## R5 — Ecrire du code à partir des fiches

Chaque entrée de `services/` fournit la déclaration et les signatures. Exemple
(`AudioUtil`, comportement prouvé) :

```csharp
// gain lineaire depuis un decibel, silence sous -96 dB
public static float GainFromDb(float db) => AudioUtil.ConvertDecibelToGainMultiplier(db);

// demi-tons <-> vitesse de lecture
float speed   = AudioUtil.ConvertSemitoneToPlayspeedMultiplier(+12f); // 2.0
float semitone= AudioUtil.ConvertPlayspeedMultipliterToSemitone(2f);  // 12.0
```

`BitOperations.TrailingZeroCount(uint)` :

```csharp
int tz = BitOperations.TrailingZeroCount(0x0000_1000u); // 12
```

## R6 — Vérifier la couverture après ajout

```powershell
python -u _audit_doc_coverage.py | Select-Object -Last 1
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```