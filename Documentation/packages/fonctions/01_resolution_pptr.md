# Résolution d'un `MonoBehaviour` → classe

## 1. Contrat

Entrée : un `ObjectReader` de type `MonoBehaviour` dans un `SerializedFile`
(donnée principale ou bundle).
Sortie : le nom de classe porté par le `MonoScript` référencé, ou une des
sentinelles `<unresolved>`, `<unreadable>`.

## 2. Disposition binaire (prouvée)

```text
offset 0   : i32  m_GameObject.fileID
offset 4   : i64  m_GameObject.pathID
offset 12  : u8   m_Enabled
offset 16  : i32  m_Script.fileID     (aligné sur 4)
offset 20  : i64  m_Script.pathID
offset 28  : ...  champs du script
```

Vérifié : `_prefab_probe.py` sur `b4db037e…bundle` (21 `MonoBehaviour`, dont
11 avec `fileID = 1`) et `resources.assets` (821/827 avec `fileID = 1`).

## 3. Algorithme

```text
fonction resoudre(mb, fichier_courant, tables_par_fichier, tables_par_nom):
    raw ← mb.get_raw_data()
    si len(raw) < 28 : retourner "<unreadable>"
    fid ← i32(raw, 16) ; pid ← i64(raw, 20)

    si fid == 0 :
        cible ← fichier_courant
        nom_cible ← null
    sinon :
        exts ← fichier_courant.externals           # FileIdentifier[]
        si 1 <= fid <= len(exts) :
            nom_cible ← basename(exts[fid-1].path)  # "CAB-x.sharedAssets"
        sinon :
            nom_cible ← null
        cible ← tables_par_nom.get(nom_cible) ?: fichier_courant

    si pid == 0 :                                   # script manquant
        retourner "<unresolved>"

    info ← tables_par_fichier[cible][pid]
    si info : retourner info.classe

    # passe differee : le MonoScript peut etre dans un autre bundle
    si nom_cible dans REGISTRE_GLOBAL :
        retourner REGISTRE_GLOBAL[nom_cible].get(pid) ?: "<unresolved>"

    retourner "<unresolved>"
```

`REGISTRE_GLOBAL[nom_SerializedFile][path_id] = classe` est alimenté pendant le
balayage de **tous** les fichiers ; il résout les références inter-bundle.

## 4. Complexité

- par `MonoBehaviour` : O(1) (deux tables + une recherche de nom) ;
- par source : O(#objets) pour construire les tables ;
- global : O(#bundles) × O(#objets par bundle).

Mesure : 114 880 `MonoBehaviour` en ~5–8 min (6,7 Go).

## 5. Cas limites

| Cas | Traitement |
|---|---|
| `m_Script.pathID == 0` | `<unresolved>` (script manquant) — 21 cas |
| `externals` vide + `fid = 1` | repli fichier courant (convention bundle) |
| `MonoScript` externe (`library/unity default resources`) | non résoluble → `<unresolved>` — 2 cas |
| `get_raw_data()` échoue | `<unreadable>` |
| corps d'objet tronqué | `<unreadable>` |

## 6. Réutilisation

```python
import struct, os

def resoudre(mb, tables, par_nom):
    raw = mb.get_raw_data()
    fid = struct.unpack_from("<i", raw, 16)[0]
    pid = struct.unpack_from("<q", raw, 20)[0]
    if pid == 0:
        return None
    f = mb.assets_file
    cible = f
    if fid:
        exts = getattr(f, "externals", None) or []
        nom = os.path.basename(exts[fid - 1].path) if 1 <= fid <= len(exts) else None
        if nom in par_nom:
            cible = par_nom[nom]
    return tables.get(cible, {}).get(pid)
```