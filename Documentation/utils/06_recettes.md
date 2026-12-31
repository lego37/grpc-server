# 06 — Recettes reproductibles

Toutes les commandes se lancent depuis `serveur/analysis`. **VA = 0x180000000 +
RVA.**

## R1 — Désassembler une ou plusieurs méthodes

```powershell
python -u il2cpp_disasm.py 0x183B08170 0x183B08150 > _utils_dis1.txt 2>&1
python -u -c "raw=open('_utils_dis1.txt','rb').read(); enc='utf-16' if raw[:2] in (b'\xff\xfe',b'\xfe\xff') else 'utf-8-sig'; open('_utils_dis1.u8.txt','w',encoding='utf-8',newline='\n').write(raw.decode(enc).replace('\r',''))"
```

Lis ensuite le fichier `*.u8.txt` (l'annoteur ajoute `;= TypeInfo:…`,
`;= "chaine"`, `;= Methode(...)`).

## R2 — Obtenir l'adresse d'une méthode (y compris générique)

```powershell
python -u find_group.py "Extensions/GameObjectExtensions"
python -u find_group.py "FuzzyLogicAI/Debug/FuzzyDebug"
python -u find_group.py "Extensions/JsonArrayHelper"
```

`find_group.py` lit `serveur/Il2CppInspector_output/il2cpp.json` et filtre sur
le `group` (`Assembly/Namespace/Classe`). C'est la **seule** façon fiable
d'obtenir les instanciations génériques.

## R3 — Retrouver le nom d'une cible d'appel

```powershell
Select-String -Path names_index.tsv -Pattern "^5119630`t" | ForEach-Object { $_.Line }
# 5119630  JsonUtility.ToJson  String ToJson(Object, Boolean)
```

`names_index.tsv` est indexé par RVA (sans `0x`, sans zéros de tête).

## R4 — Résumer un désassemblage en preuves compactes

```powershell
python -u _utils_summarize.py _utils_dis13.u8.txt 0x183AEA1C0 0x183AEA4B0
```

Affiche, par fonction : les annotations (`TypeInfo`, chaînes, méthodes), les
appels avec leur nom résolu, et les comparaisons/contrôles.

## R5 — Décoder un `ScriptableObject` mal typé (fuzzy)

```powershell
python -u _utils_decode_fuzzy.py > _utils_fuzzy_decoded.txt 2>&1
python -u -c "raw=open('_utils_fuzzy_decoded.txt','rb').read(); enc='utf-16' if raw[:2] in (b'\xff\xfe',b'\xfe\xff') else 'utf-8-sig'; print(raw.decode(enc).replace('\r',''))"
```

Lit le corps `MonoBehaviour` brut et décode les listes
(`int32 count` + éléments `string` ou `PPtr`).

## R6 — Chercher les appelants d'une méthode (sites `E8`)

```powershell
python -u _utils_callers.py
```

Produit les couples (RVA appelant, VA appelée, nom). Ne pas utiliser
`scan_callers_fast.py` (il attend des VA et nomme mal les appelants).

## R7 — Vérifier qu'un utilitaire est bien dans le périmètre

Un type peut avoir un **homonyme** dans un autre assembly. Toujours vérifier le
`group` :

```powershell
python -u find_group.py "ListExtensions"      # Uncapped vs MagicaCloth2
python -u find_group.py "GameObjectExtensions" # Uncapped vs Doozy
python -u find_group.py "ArrayExtensions"      # Uncapped vs HDRP
```

## R8 — Lire le descripteur managé (signatures + offsets)

```powershell
Get-Content -LiteralPath 'DiffableCs\RGame.Util\Uncapped\Extensions\JsonArrayHelper.cs' -Encoding UTF8
```

Les `//Field offset: 0x…` donnent les décalages ABI exacts.

## R9 — Contrôler la couverture documentaire du lot

```powershell
python -u _audit_roadmap_types.py Uncapped.Extensions Uncapped.Utils Uncapped.Instrumentation Uncapped.FuzzyLogicAI.Debug --full
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
```

## R10 — Reproduire un test de comportement à l'exécution (si nécessaire)

```
1. lancer le jeu (Steam) ;
2. exécuter un agent Frida (modèle : serveur/analysis/ba_vtable.js) qui
   résout l'objet installé et instrumente la méthode ciblée ;
3. comparer au désassemblage (les branches/constantes doivent correspondre).
```

Exemple : pour `ProfilerTimings.ProcessUpdate`, l'agent LOT-01
(`ba_vtable.js`) prouve que la méthode est bien celle référencée à
`klass+0x228`.
