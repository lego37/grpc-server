# Scan d'un bundle UnityPy

## 1. Contrat

Entrée : un chemin de fichier (`.bundle` Addressables ou `.assets` de data).
Sortie : la liste des `MonoScript` (classe + assembly) et des `MonoBehaviour`
(résolus) contenus.

## 2. Structure réelle (UnityPy 1.25)

```text
UnityPy.load(bundle)
  env.files = { "<chemin>": BundleFile }
                 BundleFile.files  -> liste de CHEMINS (str), PAS d'objets
                 BundleFile.signature, .name
  env.objects -> ObjectReader (tous fichiers confondus)
                 ObjectReader.assets_file -> SerializedFile reel
                    SerializedFile.name       "CAB-xxx" / "CAB-xxx.sharedAssets"
                    SerializedFile.externals  [FileIdentifier(.path, .guid, .type)]
                    SerializedFile.objects    {path_id: ObjectReader}
```

**Piège** : itérer `f.objects` sur `env.files.values()` ne donne rien pour un
bundle (ce sont des `BundleFile`). Il faut passer par `env.objects` et
`o.assets_file`.

## 3. Algorithme

```text
fonction scanner(chemin):
    env ← UnityPy.load(chemin)

    # 1) tables MonoScript par SerializedFile
    tables ← {} ; par_nom ← {}
    pour f dans serialized_files(env):         # uniques .assets_file
        tables[f] ← {} ; par_nom[basename(f.name)] ← f

    mbs ← []
    pour o dans env.objects:
        si o.type == "MonoScript":
            d ← o.read()
            si d.m_ClassName:
                tables[o.assets_file][o.path_id] ← (d.m_ClassName, d.m_AssemblyName)
                registre_global[o.assets_file.name][o.path_id] ← (classe, asm)
        sinon si o.type == "MonoBehaviour":
            mbs.append(o)

    # 2) resolution
    pour o dans mbs:
        cle ← resoudre(o, tables, par_nom)      # cf. 01_resolution_pptr
        si cle: compteur["asm|classe"] += 1
        sinon:  compteur["<unresolved>"] += 1
```

## 4. `serialized_files(env)`

```python
def serialized_files(env):
    out, seen = [], set()
    for o in env.objects:
        f = o.assets_file
        if id(f) not in seen:
            seen.add(id(f)); out.append(f)
    return out
```

C'est la **seule** façon fiable d'énumérer les `SerializedFile` d'un bundle
(le `BundleFile` ne les expose pas).

## 5. Reconnaître une scène

Un bundle de scène contient `PreloadData`, `RenderSettings`, `LightmapSettings`,
`NavMeshSettings`, `Camera`, `Light` et **une racine** (`GameObject` sans
parent). Exemple :

```text
8e675ab2… : PreloadData, Camera(2), Light(4), RenderSettings -> scene "RGame"
2d34450d… : 3 assets, GameObject 2 278 -> scènes RGamePlane/RGamePlaneLarge/RGameTemplate
```

## 6. Coût et mémoire

- 133 bundles / 6,7 Go : ~5–8 min, mémoire stable (un bundle à la fois).
- `UnityPy.load` est **lazy** : `env.objects` lit l'arbre, `o.read()` ne
  décode que l'objet demandé.
- Libérer `env` entre bundles (variable écrasée) suffit ; pas d'accumulation.

## 7. Réutilisation

```python
import UnityPy, collections

def scanner(chemin):
    env = UnityPy.load(chemin)
    res = collections.Counter()
    for o in env.objects:
        if o.type.name == "MonoScript":
            d = o.read()
            res[("script", getattr(d, "m_ClassName", None))] += 1
    return res
```