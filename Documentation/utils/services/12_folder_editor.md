# Éditeur `Folder` (service)

**Identité** : `Folder.FolderAttribute`, `Folder.FolderInfo`,
`Folder.StringExtensions`, `Folder.ArrayExtensions`, `FolderInternal.Utils` —
`Assembly-CSharp-firstpass.dll` — **prouvé**.
**Sources** : `DiffableCs/Assembly-CSharp-firstpass/Folder/*` et
`…/FolderInternal/Utils.cs` ; désassemblage `_utils_dis5.u8.txt` (0x180732D80,
0x180732920, 0x180733550) et `_utils_dis12.u8.txt` (0x180732670…0x180733860,
0x18136CEA0, 0x18136CF70, 0x181222060).

## 1. Rôle et frontière

Persister et résoudre des **dossiers d'assets** par paire `guid ↔ path` dans
`folder_changes.txt`. **Ne possède pas** l'`AssetDatabase` (Unity) : les GUID
sont fournis par les appelants.

## 2. Cartographie

Voir [`../10_dossier_folder_editor.md`](../10_dossier_folder_editor.md) §1–§5
pour le détail complet. Résumé :

| Type | Membre | Offset |
|---|---|---|
| `FolderInfo` | `guid` | 0x10 |
| | `path` | 0x18 |
| `FolderInternal.Utils` | `dataFilename` (const) | `"folder_changes.txt"` |
| | `_folders` (static) | `List<FolderInfo>` |

## 3. Flux d'exécution

```
get_folders → (_folders ??= GetFolders())
GetFolders:
    CreateFoldersFileIfNotExists()
    lines = File.ReadAllLines(Path.Combine(Application.dataPath,"folder_changes.txt"), UTF8)
    foreach line : parts = line.Split(' ') ; add FolderInfo{guid=parts[0], path=parts[1]}
SaveFolders:
    File.WriteAllText(dataFilepath, Concat(f.ToString() + Environment.NewLine))
FolderInfo.ToString(): guid + " " + path
RegisterNewFolder(path,guid): Create… ; if (GetFolderWithGUID(guid)==null) add ; Save
UpdateFolderPath(guid,path): f = GetFolderWithGUID(guid) ; if null LogError ; else f.path = path ; Save
RemoveFolderWithPath(path): retire l'entrée ; Save
GetGUIDFromPath(path,showError): f = GetFolderWithPath(path) ; null → LogError + "" ; sinon f.guid
```

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `GetFolders`/`SaveFolders` | `System.IO.File` | chemin | liste / fichier |
| `GetFolderWithGUID/Path` | `folders` | guid/path | `FolderInfo` ou `null` |
| `LoadFolder<T>` | `Resources.LoadAll` | chemin `Resources/…` | `T[]` trié |
| `ToFolderInfo` | `JsonUtility.FromJson` | JSON | `FolderInfo` |

## 5. Points d'entrée

`FolderAttribute` (drawer d'inspecteur) → `RegisterNewFolder` /
`GetGUIDFromPath` / `UpdateFolderPath`. `LoadFolder<T>` est le point d'entrée
de chargement des assets d'un dossier.

## 6. Contraintes

- Séparateur de ligne = **espace** : un `path` contenant un espace casse la
  relecture (voir [`../07_pieges_et_limites.md`](../07_pieges_et_limites.md)).
- `LoadFolder<T>` exige un chemin sous `Resources/` (sinon `Debug.LogError`).
- `_folders` est un cache statique **non invalidé** si le fichier change
  pendant la session (sauf redémarrage de l'éditeur).
- `WithoutFileName` et `WithoutLastFolder` partagent le **même corps** (0x1807337B0).

## 7. Exemples techniques

```csharp
string guid = FolderInternal.Utils.GetGUIDFromPath("Assets/Art/Units");
FolderInternal.Utils.RegisterNewFolder("Assets/Art/Units", guid);
FolderInternal.Utils.UpdateFolderPath(guid, "Assets/Art/Units2");
FolderInfo info = FolderInternal.Utils.GetFolderWithPath("Assets/Art/Units2");

[Folder] public string unitFolder;          // champ décoré
var prefabs = "Assets/Art/Units".LoadFolder<GameObject>();
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _utils_dis12.u8.txt 0x180732670 0x180733130 0x180733550 0x180733860
python -u find_group.py "FolderInternal/Utils"
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| Fichier = `Path.Combine(Application.dataPath,"folder_changes.txt")` | prouvé | 0x180732670 |
| `GetFolders` découpe sur `' '` (0x20) et lit `Encoding.UTF8` | prouvé | 0x180733130 (`mov eax,0x20` + `ReadAllLines`) |
| `FolderInfo.ToString()` = `guid + " " + path` | prouvé | 0x180733860 |
| `GetGUIDFromPath` renvoie `""` + LogError si absent | prouvé | 0x180732D80 |
| `RegisterNewFolder` crée le fichier puis `SaveFolders` | prouvé | 0x180732920 |
| `LoadFolder` valide `Resources/` et trie naturellement | prouvé | 0x181222060 |

**État** : complet.