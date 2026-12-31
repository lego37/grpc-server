# Sérialisation JSON et clone

**Identité** : `Uncapped.Extensions.JsonArrayHelper` (+ `Wrapper<T>`) +
`Uncapped.Extensions.DeepCloneHelper` — `RGame.Util.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/{JsonArrayHelper,
DeepCloneHelper}.cs` ; désassemblage `_utils_dis12.u8.txt` (0x1814BB640/
0x1814BB6B0/0x1814BB780) et `_utils_dis5.u8.txt` (0x1813D3460).

## 1. Rôle et frontière

Sérialiser un **tableau racine** en JSON (ce que `JsonUtility` ne sait pas
faire seul) et cloner en profondeur par `BinaryFormatter`. **Ne possède pas** :
les types sérialisés (contrat `[Serializable]` / champs `[SerializeField]`
laissé à l'appelant) ; ne gère pas les références cycliques autrement que le
fait `BinaryFormatter`.

## 2. Cartographie

| Type | Membre | Offset |
|---|---|---|
| `JsonArrayHelper` | `static T[] FromJson<T>(string)` | 0x1814BB640 |
| | `static string ToJson<T>(T[])` | 0x1814BB6B0 |
| | `static string ToJson<T>(T[],bool)` | 0x1814BB780 |
| `JsonArrayHelper.Wrapper<T>` | `public T[] Items` | 0x10 |
| `DeepCloneHelper` | `static T DeepClone<T>(T)` | 0x1813D3460 |

Format JSON produit : `{ "Items": [ … ] }`.

## 3. Flux d'exécution

`ToJson<T>(array)` (0x1814BB6B0) :
`new Wrapper<T>{ Items = array }` (allocation 0x180601AA0), puis
`jmp 0x185119630` = **`UnityEngine.JsonUtility.ToJson(Object, Boolean)`** avec
`prettyPrint = false`. La surcharge `(array, bool)` (0x1814BB780) transmet
`prettyPrint`.

`FromJson<T>(json)` (0x1814BB640) : appelle le **`JsonUtility.FromJson<T>`
générique partagé** (0x1814C4310/0x1814C41F0) pour produire un `Wrapper<T>`,
puis retourne `.Items` (`mov rax, [rax + 0x10]`).

`DeepClone<T>(obj)` (0x1813D3460) : crée un `BinaryFormatter`
(0x186B57788) et un `MemoryStream` (0x186B4B760) ; `Serialize(stream, obj)`
puis `Deserialize(stream)` ; la `MemoryStream` est `Dispose` (TypeInfo
`IDisposable`).

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `ToJson` | `JsonUtility.ToJson` | `T[]` | `string` JSON `{Items:[…]}` |
| `FromJson` | `JsonUtility.FromJson<Wrapper<T>>` | `string` JSON | `T[]` |
| `DeepClone` | `BinaryFormatter` + `MemoryStream` | objet `[Serializable]` | copie profonde |

## 5. Points d'entrée

`JsonArrayHelper` sert de point d'entrée pour (dé)sérialiser des tableaux
persistés ; `ToJson`/`FromJson` sont AOT-génériques (voir contraintes).

## 6. Contraintes

- **Wrapper obligatoire** : `JsonUtility` refuse un tableau racine ; d'où la
  classe `Wrapper<T>`.
- `JsonUtility` ne sérialise que les champs `public` ou `[SerializeField]`,
  ignore les propriétés et les constructeurs.
- `DeepClone` est **lent** et exige un graphe `[Serializable]` ; la
  désérialisation d'octets non fiables est un risque de sécurité.
- Les deux helpers sont **génériques AOT** : seules les instanciations
  compilées existent (voir [`../05_contraintes.md`](../05_contraintes.md) §1).

## 7. Exemples techniques

```csharp
string json = JsonArrayHelper.ToJson(myArray, prettyPrint: true);
// { "Items": [ … ] }
json = JsonArrayHelper.ToJson(myArray);
MyType[] arr = JsonArrayHelper.FromJson<MyType>(json);

var copy = DeepCloneHelper.DeepClone(original);
[Serializable] class MyType { public int A; public string B; }
```

## 8. Recettes

```powershell
Select-String -Path names_index.tsv -Pattern "^5119630`t"   # JsonUtility.ToJson(Object,bool)
python -u find_group.py "Extensions/JsonArrayHelper"
python -u _utils_summarize.py _utils_dis12.u8.txt 0x1814BB640 0x1814BB6B0 0x1814BB780
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `ToJson` = `JsonUtility.ToJson(Wrapper<T>, pretty)` | prouvé | 0x1814BB6B0/0x1814BB780 → `jmp 0x185119630` = `JsonUtility.ToJson(Object,bool)` |
| `FromJson` = `Wrapper<T>.Items` | prouvé | 0x1814BB640 (retour `[rax+0x10]`, champ `Items` @0x10) |
| `Wrapper<T>` = `{ T[] Items }` | observé | `JsonArrayHelper.cs` (`Items; //Field offset: 0x10`) |
| `DeepClone` = `BinaryFormatter` + `MemoryStream` | prouvé | 0x1813D3460 (`TypeInfo:BinaryFormatter`, `TypeInfo:MemoryStream`) |

**État** : complet.
