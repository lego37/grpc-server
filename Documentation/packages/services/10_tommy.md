# Tommy (parseur TOML)

**Identité** : **Tommy** – TOML parser/serializer (`Tommy.dll`, 2 classes
`MonoScript`, aucune `MonoBehaviour`) — **prouvé** (code).
**Sources** : `Assets/Plugins/Tommy.dll` ; `DiffableCs/Tommy/**` ;
`RGame.ConfigLoader`, `RGame.VariableRegister`.

## 1. Rôle et frontière

Lire/écrire du **TOML**. Tommy **possède** le parseur et l'arbre de nœuds
(`TomlNode` → `TomlTable`/`TomlArray`/`TomlString`…) ; le jeu **possède** le
mapping variables ↔ nœuds et le format des fichiers.

## 2. Cartographie

| Type | Rôle |
|---|---|
| `Tommy.TomlTable` | table TOML (dictionnaire de nœuds) |
| `Tommy.TomlNode` | nœud générique |
| `Tommy.TomlArray` | tableau |
| `Tommy.TomlString` | chaîne |

### 2.1 Utilisation dans le jeu (prouvée)

| Fichier | Usage |
|---|---|
| `RGame.ConfigLoader/Uncapped/RGameConfigTomlLoaderBase.cs` | `TomlTable LoadTable(string)`, `bool Save(string, TomlTable)`, `TomlNode` (parcours `Assign`/`BuildNodeForVariables`) |
| `RGame.VariableRegister/Uncapped/VarSerializationExtensions.cs` | `TomlString`/`TomlArray` : `Serialize`/`Deserialize` de `AssetReference`, `string[]`, `int[]`, `Tuple<int,int>`, `RefreshRate`, `List<Vector2>`, `RGameEnvironment` |

### 2.2 Fichiers TOML concernés

`frontconfig-client.toml`, `gameconfig-client.toml`,
`gameconfig-server.toml` (racine du jeu) — le loader lit ces fichiers pour
remplir les `Variable`.

## 3. Flux d'exécution

```
RGameConfigTomlLoaderBase.Load()
  -> LoadTable(filePath)         : Tommy parse le .toml -> TomlTable
  -> Assign(dst, src, persistent): parcourt les TomlNode
  -> Read(Variable, TomlNode)    : SetValue(dst, valueString, persistent)
Save(true)
  -> SaveVarToLookup / SaveNodeToLookup
  -> Save(filePath, rootNode)    : Tommy écrit le .toml
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `LoadTable` | `Tommy` | chemin `.toml` | `TomlTable` |
| `Save` | `Tommy` | `TomlTable` | fichier `.toml` |
| `VarSerializationExtensions.Serialize/Deserialize` | `Tommy` + `UnityEngine` | `TomlString`/`TomlArray` | valeur typée |
| `Read`/`SetValue` | `RGame.VariableRegister` | `TomlNode` | `Variable` |

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| ajouter un type sérialisable | surcharge `Serialize<T>` / `Deserialize<T>` dans `VarSerializationExtensions` |
| changer le format | `RGameConfigTomlLoaderBase` (`Assign`, `Read`, `BuildNodeForVariables`) |
| lire un `.toml` brut | `TomlTable.Load(string)` (API Tommy) |

## 6. Contraintes

- `TomlNode` ne porte pas de type C# : la conversion est **manuelle**
  (`SetValue(Variable, string, bool)`).
- Les clés du fichier sont **aplaties** avec le préfixe `_root_`
  (`RGameConfigTomlLoaderBase.Root`).
- Les valeurs persistantes (`persistent`) sont distinguées : `Save` ne
  réécrit que celles-là (`<Save>b__0`).
- Tommy n'est **pas** thread-safe : le loader s'exécute sur le thread principal.

## 7. Exemples techniques

```csharp
using Tommy;

// Lecture
var table = TomlTable.Load("gameconfig-client.toml");
foreach (var kv in table)
{
    string key = kv.Key;
    TomlNode node = kv.Value;
    if (node.HasValue) Console.WriteLine($"{key} = {node}");
}

// Ecriture
var root = new TomlTable();
root["_root_"]["ServerAddress"] = "127.0.0.1";
root["_root_"]["Port"] = 10148;
root.Save("gameconfig-client.toml");
```

Surcharges du jeu (extrait) :

```csharp
public static TomlArray Serialize(string[] src);
public static string[] Deserialize(string[] dst, TomlArray src);
public static TomlString Serialize(AssetReference src);
public static AssetReference Deserialize(AssetReference dst, TomlString src);
public static RGameEnvironment Deserialize(RGameEnvironment env, TomlTable table);
```

## 8. Recettes

```powershell
python -u _lot22_asm_refs.py Tommy
python -u _lot22_whois_type.py TomlTable TomlNode TomlArray TomlString
python -u find_group.py "Tommy" | Select-Object -Last 1
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `TomlTable`/`TomlNode` dans `RGameConfigTomlLoaderBase` | **prouvé** | `_lot22_asm_refs.txt` |
| `TomlArray`/`TomlString` dans `VarSerializationExtensions` | **prouvé** | idem |
| noms uniques à `Tommy.dll` | **prouvé** | `_lot22_whois_type.py` |
| 0 composant | **prouvé** | `_audit_prefab_scripts.json` |

**État** : complet.