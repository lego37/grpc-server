# 02 — Méthode de preuve

Deux preuves **indépendantes** sont croisées pour chaque package. Une seule
suffit à **confirmer** l'usage ; les deux sont nécessaires pour **exclure**.

---

## 1. Preuve « asset » — `_audit_prefab_scripts.py`

### 1.1 Principe

Un composant posé sur un prefab/scène/asset est un objet `MonoBehaviour` dont
le champ `m_Script` est un `PPtr` vers un objet `MonoScript` (porteur de
`m_ClassName`). Compter, pour chaque classe, les `MonoBehaviour` dont le
`m_Script` pointe vers elle donne l'**usage réel sur les assets**.

### 1.2 Sources balayées

```
Battle Aces_Data/{globalgamemanagers, globalgamemanagers.assets,
                  resources.assets, sharedassets0.assets, level0}   # 1 014 objets
Battle Aces_Data/StreamingAssets/aa/StandaloneWindows64/*.bundle    # 133 bundles
```

`BuildSettings` ne contient qu'`RGameInit.unity` : **tout le contenu de jeu est
dans les bundles**, le scan des bundles est donc exhaustif.

### 1.3 Structure UnityPy utile

| Objet | Détail |
|---|---|
| `env.files` | pour un bundle : **un seul** `BundleFile` (attribut `.files` = liste de *chemins*, pas d'objets) |
| `ObjectReader.assets_file` | **le** `SerializedFile` réel (donnée `CAB-…` ou `CAB-….sharedAssets`) |
| `SerializedFile.externals` | liste de `FileIdentifier` ; `PPtr.m_FileID = N` ⇒ `externals[N-1]` (identifié par `.path`, ex. `archive:/CAB-x/CAB-x.sharedAssets`) |
| `SerializedFile.objects` | table `path_id → ObjectReader` |

### 1.4 Algorithme de résolution d'un `MonoBehaviour`

```text
raw = mb.get_raw_data()
m_GameObject = PPtr( fileID = i32 @0 , pathID = i64 @4 )     # 12 octets
m_Enabled    = u8  @12                                       # (alignement)
m_Script     = PPtr( fileID = i32 @16, pathID = i64 @20 )    # 12 octets

si m_Script.fileID == 0 :
    cible = fichier courant
sinon :
    nom   = basename(externals[m_Script.fileID - 1].path)     # repli : fichier courant
    cible = table_du_fichier[nom]  (ou table globale si déjà scanné)

classe = table_MonoScript[cible][m_Script.pathID]
```

> **Pourquoi lire les octets bruts** : UnityPy ne reconstruit pas le type tree
> d'un `MonoBehaviour` dont le `MonoScript` est **externe** ; `o.read()` échoue
> alors (~99 % des cas dans la data principale). `get_raw_data()` + ce parsing
> fonctionne toujours.

### 1.5 Résolution inter-bundle (différée)

Un `MonoBehaviour` d'un bundle peut référencer un `MonoScript` situé dans un
**autre** bundle (name `CAB-…`). Le script accumule donc
`ALL_FILE_TABLES[nom_SerializedFile]` pendant le balayage, puis rejoue les
références non résolues à la fin : **853** références résolues ainsi.

### 1.6 Couverture obtenue

| | |
|---|---:|
| `MonoBehaviour` rencontrés | 114 880 |
| résolus | **114 857 (99,98 %)** |
| non résolus | 23 (0,02 %) |

Détail des 23 (prouvé, cf. [`08`](08_pieges_et_limites.md) §3) :

- **21** portent `m_Script = {fileID: 0, pathID: 0}` ⇒ **script manquant**
  (objet de substitution Unity) dans les bundles `332d21f9…` (19) et
  `c072a1a9…` (2) ;
- **2** pointent vers `library/unity default resources` (ressource *builtin*
  non livrée) — `pathID` 11 995 et 11 998.

---

## 2. Preuve « code » — `_lot22_asm_refs.py`

### 2.1 Principe

La décompilation perd les `using` mais **pas les types**. Pour un assembly
cible :

1. collecter tous les **noms de types** dont le `group` d'`il2cpp.json`
   appartient à cet assembly ;
2. chercher ces noms (mot entier) dans `DiffableCs/RGame*`,
   `Assembly-CSharp*`, `Assembly-GraphicMaterialOverride`, `UnityEngineExtensions`,
   `__Generated` (fichier `UnitySourceGeneratedAssemblyMonoScriptTypes…` exclu) ;
3. un nom repris dans une signature/champ/corps = **référence compilée**.

### 2.2 Règle de prudence

Un nom de type n'est retenu **que si l'assembly cible est le seul à le
définir** — vérifié par `_lot22_whois_type.py`. Exemples écartés :

| Nom | Candidats | Verdict |
|---|---|---|
| `Plane` | `UnityEngine.CoreModule`, `Unity.Mathematics`, `System.Numerics`, `Silk.NET.Maths` | écarte (ambigu) |
| `TimeSpan` | `mscorlib`, `MagicaClothV2` | écarte |
| `RenderData` | `RGame` (struct imbriquée), `MagicaClothV2` | écarte |
| `Directions` | `Flexalon`, champ de jeu homonyme | écarte |
| `Image` | `UnityEngine.UI`, `Facepunch.Steamworks` | écarte |
| `Draw` | `ALINE`, méthode de jeu homonyme | écarte |
| `CommandBuilder` | **`ALINE` uniquement** | retenu |
| `PersistentArgument` | **`UltEvents` uniquement** | retenu |
| `CoroutineHandle` | **`MEC` uniquement** | retenu |
| `TomlTable`/`TomlNode`/`TomlArray`/`TomlString` | **`Tommy` uniquement** | retenu |

---

## 3. Croisement des deux preuves

| Assets | Code | Verdict |
|---|---|---|
| ≥ 1 composant | — | **utilisé** (package de composants) |
| 0 composant | type référencé | **utilisé par code** (lib statique ou pilotage) |
| 0 composant | 0 type référencé | **non utilisé** (livré mais inerte) |
| composant *settings/config* seulement | — | **présent** (asset de configuration, pas de gameplay) |

Les cas « composant *settings* » (`DOTweenSettings`, `GlobalSerializationConfig`,
`BugsnagSettingsObject`) apparaissent avec **1** instance : ce sont les assets
de configuration globale du package, pas des composants de scène.

---

## 4. Reproductibilité

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\analysis"

# 1) scan complet (~5-8 min, 6,7 Go)
python -u _audit_prefab_scripts.py

# 2) agrégat par assembly
python -u _lot22_report.py

# 3) emplacements par package
python -u _lot22_locations.py MagicaClothV2 Flexalon ALINE VolumetricWarFogRuntime

# 4) contenu des bundles concernés
python -u _lot22_bundle_info.py

# 5) preuve code
python -u _lot22_asm_refs.py

# 6) inventaire final
python -u _lot22_inventory.py
```
