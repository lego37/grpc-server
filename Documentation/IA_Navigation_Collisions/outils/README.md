# Outils d'analyse — mode d'emploi

Scripts Python utilisés pour produire les preuves des fiches
`IA_Navigation_Collisions`. Ils ne modifient **jamais** les binaires : lecture
seule.

**Dépendances** : Python 3.9+, `capstone` (`pip install capstone`). `pefile`
est optionnel (uniquement pour lister les exports, voir §5).

**Base d'adresses** : toutes les DLL retail sont chargées à `0x180000000`.
Les scripts prennent des **VA absolues** (`0x1800F6EB0`), pas des RVA.

---

## `ba_rtti2.py` — scanner les vtables RTTI

```powershell
python ba_rtti2.py "<dll>" [motif-regex]
```

Sortie : chaque classe dont le nom décoré contient le motif, avec l'adresse du
pointeur RTTI (COL) et la vtable réelle.

```
.?AVSystemCollision@Uncapped@@
    COL-ref 0x3932D0  => vtable 0x3932D8
```

> **Convention** : `COL-ref` est l'emplacement du `qword` qui pointe vers la
> COL, c'est-à-dire `vtable - 8`. La vtable commence à `COL-ref + 8`.
> `vtable[0]` = destructeur, `vtable[1]` = `Step`.

Sans argument de motif, le script cherche les systèmes et les services connus.

**Piège** : les noms sont décorés MSVC (`.?AV...@@`). Un motif ancré (`$`) ne
matche presque jamais ; préférer un sous-mot (`SystemCollision`).

---

## `ba_dis_range.py` — désassembler une plage

```powershell
python ba_dis_range.py "<dll>" <start-va> <longueur> [--strings]
```

- `start-va` et `longueur` en hexadécimal (`0x` optionnel) ;
- `--strings` annote les opérandes RIP-relatives qui pointent vers une chaîne
  ASCII ;
- les `call` immédiats sont annotés `; -> <cible>`.

Exemple :

```powershell
python ba_dis_range.py "...\Simulation.dll" 180175890 0x300 --strings
```

C'est l'outil principal pour lire un `Step` ou un constructeur.

---

## `ba_dis_va2.py` — désassembler autour d'une VA

Variante courte de `ba_dis_range.py` : prend une VA et un nombre
d'instructions, et suit les `call` sur quelques instructions. Utile pour
explorer rapidement sans connaître la longueur exacte.

```powershell
python ba_dis_va2.py "<dll>" 0x1800F6EB0 60
```

**Limite** : le désassemblage s'arrête arbitrairement ; pour une fonction
longue, préférer `ba_dis_range.py` avec une longueur explicite.

---

## `ba_functor.py` — retrouver le corps d'une tâche `std::function`

```powershell
python ba_functor.py "<dll>" "MakeDensityTask"
```

Le script :

1. scanne les vtables RTTI ;
2. filtre les `_Func_impl_no_alloc<lambda_…@MakeXTask…>` ;
3. lit les trois slots (`clone`, `destroy`, `operator()`) ;
4. suit le thunk `add rcx, 8; jmp <corps>` et affiche le corps réel.

C'est la technique qui a permis de trouver :

| Tâche | Corps |
|---|---|
| `MakeDensityTask` | `0x18016DF80` |
| `MakeDetectEntityContactsTask` | `0x18016EE20` |
| `MakeDetectSpecialEntityContactsTask` | `0x1801702D0` |

**Piège** : ne pas confondre le slot `[1]` (`destroy`, souvent un simple
`ret`) avec `operator()`. Le corps est toujours le slot `[2]`, et c'est
presque toujours un thunk de 8 octets.

---

## `ba_hash_scan.py` — trouver les composants d'une fonction

```powershell
python ba_hash_scan.py "<dll>" <start-va> <end-va>
```

Le script :

1. collecte tous les `struct Uncapped::<Nom>` du binaire ;
2. calcule leur hash EnTT (`FNV-1a 32` sur le nom complet) ;
3. désassemble la plage et relève les `mov reg, imm32` correspondants.

Exemple :

```powershell
python ba_hash_scan.py "...\Simulation.dll" 180169000 180176200
```

```
CollisionComponent                     0x1801697CA 0x18016CB3A …  (15)
CollisionFilterComponent               0x18016CB4A 0x18016E5C4 …  (11)
FootprintComponent                     0x18016E9D0               (1)
```

**Limite** : un hash peut apparaître comme constante de test sans rapport avec
le composant. Confirmer avec le contexte (appel à `0x18016AA30` ou
`0x18016A7D0`).

---

## 5. Lister les exports (hors script)

```python
import pefile
pe = pefile.PE(dll)
for s in pe.DIRECTORY_ENTRY_EXPORT.symbols:
    print(hex(0x180000000 + s.address), s.name.decode() if s.name else '(ord)')
```

Attention aux **alias** : plusieurs noms d'export pointent vers le même stub
(`0x1800136F0` pour `SimGetDebugDrawCommandBuffer*`). Un export qui existe ne
prouve pas que la fonction est implémentée.

---

## 6. Bonnes pratiques

1. Vérifier le SHA-256 de `GameAssembly.dll` avant toute analyse.
2. Travailler par **plages courtes** (`0x300`–`0x900` octets) : les sessions
   REA expirent sur les passes longues.
3. Toujours distinguer **COL-ref** et **vtable** (`+8`).
4. Ne pas exécuter `aiprogram.dll` dans le processus d'analyse (crash connu).
5. Archiver les scripts modifiés ici, pas dans `%TEMP%`.
