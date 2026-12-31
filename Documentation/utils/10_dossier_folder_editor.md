# 10 — Dossier éditeur `Folder` / `FolderInternal`

`Folder` et `FolderInternal.Utils` vivent dans
`Assembly-CSharp-firstpass.dll` : ce n'est **pas** un système runtime mais un
**outil d'éditeur Unity** qui mémorise, dans un fichier texte, la correspondance
`guid ↔ path` des dossiers marqués par `[Folder]`.

## 1. Types

| Type | Rôle |
|---|---|
| `FolderAttribute : PropertyAttribute` | marqueur `[Folder]` posé sur un champ ; `AttributeUsage(Field, AllowMultiple=false, Inherited=false)` |
| `FolderInfo` | paire `guid` (@0x10) + `path` (@0x18) ; `ToString()` |
| `Folder.StringExtensions` | helpers de chemin + `LoadFolder<T>` |
| `Folder.ArrayExtensions` | `GetRandomElement<T>` / `GetRandomIndex<T>` |
| `FolderInternal.Utils` | persistance + résolution |

## 2. Persistance : `folder_changes.txt`

- Nom du fichier : `const string dataFilename = "folder_changes.txt"`.
- Emplacement : `Path.Combine(Application.dataPath, "folder_changes.txt")`
  (`get_dataFilepath`, 0x180732670 — chaîne `"folder_changes.txt"` +
  `TypeInfo:Application` + `TypeInfo:Path` + `Path.Combine`).
- Format d'une ligne : `FolderInfo.ToString()` = **`guid + " " + path`**
  (0x180733860 : `string.Concat(guid, " ", path)`), suivi de
  `Environment.NewLine` (`SaveFolders`, 0x180733550).
- Relecture : `GetFolders` (0x180733130) appelle
  `CreateFoldersFileIfNotExists()` puis
  `File.ReadAllLines(dataFilepath, Encoding.UTF8)`, et pour chaque ligne
  découpe sur le caractère **espace** (`mov eax, 0x20 ; mov word ptr [rsi], ax`
  + `String.SplitInternal(span, 1, None)`) pour reconstruire un `FolderInfo`.

> **Attention** : un `path` contenant un espace ne peut pas être relu
> correctement par `GetFolders` (découpage naïf sur l'espace). Voir
> [`05_contraintes.md`](05_contraintes.md) §3 et
> [`07_pieges_et_limites.md`](07_pieges_et_limites.md).

## 3. API `FolderInternal.Utils` (prouvée)

| Méthode | VA | Comportement |
|---|---|---|
| `get_dataFilepath` | 0x180732670 | `Path.Combine(Application.dataPath, "folder_changes.txt")` |
| `get_folders` | 0x180732750 | `_folders ??= GetFolders()` |
| `GetFolders` | 0x180733130 | `CreateFoldersFileIfNotExists()` ; lit toutes les lignes (`Encoding.UTF8`) ; coupe sur `' '` ; construit `List<FolderInfo>` |
| `CreateFoldersFileIfNotExists` | 0x1807330C0 | `if (!File.Exists(dataFilepath)) File.WriteAllText(dataFilepath, string.Empty)` |
| `SaveFolders` | 0x180733550 | `File.WriteAllText(dataFilepath, concat(folder.ToString()+NewLine))` |
| `GetFolderWithGUID(guid)` | 0x180732F90 | `CreateFoldersFileIfNotExists()`; `folders.FirstOrDefault(f => f.guid == guid)` |
| `GetFolderWithPath(path)` | 0x180732E60 | `CreateFoldersFileIfNotExists()`; `folders.FirstOrDefault(f => f.path == path)` |
| `FolderWithGUIDExists(guid)` | 0x180732D60 | `GetFolderWithGUID(guid) != null` |
| `FolderWithPathExists(path)` | 0x180732D40 | `GetFolderWithPath(path) != null` |
| `GetGUIDFromPath(path, showError=true)` | 0x180732D80 | `f = GetFolderWithPath(path)` ; si `f == null` → `Debug.LogError("Folder with path " + path + " could not be found.")`, retourne `""` ; sinon `f.guid` |
| `RegisterNewFolder(filepath, guid)` | 0x180732920 | `CreateFoldersFileIfNotExists()` ; si `GetFolderWithGUID(guid) == null` → ajoute `FolderInfo{guid, path=filepath}` ; `SaveFolders()` |
| `RemoveFolderWithPath(filepath)` | 0x180732AE0 | retire de `folders` l'entrée de `path == filepath` ; `SaveFolders()` |
| `UpdateFolderPath(guid, filepath)` | 0x180732810 | `f = GetFolderWithGUID(guid)` ; si `null` → `Debug.LogError("Folder with guid " + guid + " could not be found.")` ; sinon `f.path = filepath` ; `SaveFolders()` |

## 4. `Folder.StringExtensions`

| Méthode | VA | Comportement |
|---|---|---|
| `WithoutFileName(string)` / `WithoutLastFolder(string)` | 0x1807337B0 | `s.Substring(0, s.LastIndexOf("/") + 1)` (chaîne `"/"`) — **même corps pour les deux** |
| `ToFolderInfo(string)` | 0x180733820 | `JsonUtility.FromJson<FolderInfo>(str)` |
| `LoadFolder<T>(string)` | 0x181222060 | `Resources.LoadAll<T>` avec validation de chemin (voir ci-dessous) |

**`LoadFolder<T>`** (prouvé par les annotations) :

1. récupère l'entrée `FolderInfo` correspondante (`GetFolderWithGUID`) ;
2. vérifie que le chemin commence par `"Resources/"` (`String.IndexOf`,
   `LastIndexOf`, `Substring`) ;
3. en cas d'échec : `Debug.LogError("The folder at path " + … + " must be located
   in Resources if you want to load it.")` ;
4. charge les assets ;
5. **trie** le résultat en ordre « naturel » : `StringBuilder`,
   `ToLower()`, `char.IsDigit`, `int.Parse`, `String.Format("{0}{1}", …)`,
   `SequenceEqual` — c'est-à-dire une comparaison insensible à la casse qui
   compare les segments numériques comme des nombres.

## 5. `Folder.ArrayExtensions`

| Méthode | VA |
|---|---|
| `GetRandomElement<T>(T[])` | 0x18136CEA0 |
| `GetRandomIndex<T>(T[])` | 0x18136CF70 |

Ces deux méthodes utilisent `Random.Range` (via `0x1801C00C0`/`0x1801C03C0`
résolus sur `UnityEngine.Random`) ; `GetRandomIndex` renvoie l'index et
`GetRandomElement` l'élément à cet index.

## 6. Flux complet d'utilisation (éditeur)

```
[champ] [Folder] public string dossier;
        │  (drawer Odin de FolderAttribute)
        ▼
  sélection d'un dossier dans l'AssetDatabase
        │
        ├─ path = AssetDatabase.GetAssetPath(dossier)
        ├─ guid = AssetDatabase.AssetPathToGUID(path)
        └─ FolderInternal.Utils.RegisterNewFolder(path, guid)
                      │
                      ▼
             folder_changes.txt   ← "guid path\n" par entrée
                      │
  runtime/éditeur :  GetGUIDFromPath(path) renvoie le guid persisté
```
