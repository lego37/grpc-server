# Énumérables

**Identité** : `Uncapped.Extensions.EnumerableExtensions` +
`Uncapped.Extensions.RefLinqOfTypeParam<T>` (struct marqueur) — `RGame.Util.dll`
— **prouvé**.
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/EnumerableExtensions.cs`,
`…/RefLinqOfTypeParam`1.cs` ; désassemblage `_utils_dis2.u8.txt`.

## 1. Rôle et frontière

Contrats « exactement un » / « tout ou rien » sur des séquences. **Ne possède
pas** l'énumération elle-même : s'appuie sur `IEnumerable<T>`/`IEnumerator<T>`.

## 2. Cartographie

| Membre | Signature |
|---|---|
| `ExactlyOne<T>` | `static T ExactlyOne<T>(IEnumerable<T>)` / `(IEnumerator<T>)` |
| `ExactlyOneOrDefault<T>` | idem |
| `HasExactlyOne<T>` | `static bool HasExactlyOne<T>(IEnumerable<T>)` / `(IEnumerator<T>)` |
| `AllOrNothing<T>` | `static IEnumerable<T> AllOrNothing<T>(IEnumerable<T>, Func<T,bool>)` |
| `AnyOrNothing<T>` | idem |
| `RefLinqOfTypeParam<T>` | struct vide (marqueur de type pour `RefLinqExtensions.OfType`) |

## 3. Flux d'exécution

- `ExactlyOne` : `enumerator.MoveNext()` une fois ; si `false` → lève ; garde
  l'élément ; si un second `MoveNext()` renvoie `true` → lève.
- `ExactlyOneOrDefault` : identique mais retourne `default(T)` si la séquence
  est vide.
- `HasExactlyOne` : `MoveNext()` puis `!MoveNext()` (ne lève jamais).
- `AllOrNothing` : si **tous** les éléments satisfont `predicate`, renvoie la
  séquence ; sinon une séquence **vide**.
- `AnyOrNothing` : si **au moins un** élément satisfait, renvoie la séquence ;
  sinon vide.

Message d'exception (unique) : `"Sequence doesn't contain exactly one element"`.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `ExactlyOne` | `IEnumerator<T>` | séquence | T ou exception |
| `ExactlyOneOrDefault` | `IEnumerator<T>` | séquence | T ou `default` |
| `HasExactlyOne` | `IEnumerator<T>` | séquence | booléen |
| `AllOrNothing`/`AnyOrNothing` | `Func<T,bool>` | séquence + prédicat | séquence (éventuellement vide) |

## 5. Points d'entrée

Extensions publiques appelées par le code du jeu ; `AnyOrNothing` a une
instanciation concrète pour
`ValueTuple<IntKey<object>,uint>` (0x1814233F0), donc réellement utilisée.

## 6. Contraintes

- Les surcharges `IEnumerator<T>` **consomment** l'énumérateur (pas de retour en
  arrière).
- `AllOrNothing`/`AnyOrNothing` retournent une séquence **paresseuse** : le
  prédicat est ré-évalué si la séquence est réénumérée.
- Instanciations génériques limitées à ce qui est compilé (`uint`, `Object`,
  shared).

## 7. Exemples techniques

```csharp
uint id = ids.ExactlyOne();          // lève si 0 ou ≥2
uint? maybe = ids.ExactlyOneOrDefault();
if (ids.HasExactlyOne()) { /* … */ }
foreach (var x in items.AllOrNothing(v => v.Valid)) { /* tous valides */ }
foreach (var x in items.AnyOrNothing(v => v.Valid)) { /* au moins un */ }
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _utils_dis2.u8.txt 0x1814234C0 0x1814241B0
python -u find_group.py "Extensions/EnumerableExtensions"
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| Message d'exception exact | prouvé | chaîne `"Sequence doesn't contain exactly one element"` (indexée) |
| Implémentation sur `IEnumerator<T>` | prouvé | `_utils_dis2` (`TypeInfo:IEnumerator`) |
| Instanciation `AnyOrNothing<ValueTuple<IntKey<object>,uint>>` | observé | `_utils_index.txt` ligne 283 (0x1814233F0) |

**État** : complet.
