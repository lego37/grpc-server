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

## `evhash.py` — trouver les sites d'un hash d'événement

```powershell
python evhash.py
```

Le chemin de la DLL est codé en dur. Le script cherche les trois constantes
`0x7323E51E`, `0xF6F10D6B`, `0xB9E6FB45` dans `.text` et désassemble `0x38`
octets autour de chaque occurrence. Les vrais sites sont des
`mov dword ptr [rsp+…], <hash>` en tête des helpers de publication.

---

## `evcallers.py` — appels aux helpers de publication

```powershell
python evcallers.py
```

Liste les `call` immédiats vers `0x18016C640` (ancré), `0x18016C790`
(frontière) et `0x18016C880` (entité-entité). Chemin de DLL codé en dur.

---

## `pdfunc.py` — bornes `.pdata` d'une VA

```powershell
python pdfunc.py 1801716A1 180171E62 180173476
```

Lit les triplets `begin/end/unwind` de `.pdata` et affiche la fonction qui
contient chaque VA. Indispensable pour ne pas confondre un site d'appel avec le
corps de la tâche voisine.

---

## `rtti_fix.py` — RTTI corrigée (RVA, pas offset de fichier)

```powershell
python rtti_fix.py pool_handler
```

Corrige le bug d'`allrtti.py` (`base + offset_fichier`, décalage `0x1600` dans
`.rdata`). Le motif est un sous-mot du nom décoré. Chemin de DLL codé en dur.

Sortie réelle :

```
COL=1803DE5E8 VT=1803DE5F0 .?AU?$pool_handler@UEntityEntityCollisionEvent@Uncapped@@@dispatcher@entt@@
```

> Le `VT` affiché par le script est `COL+8` ; ce n'est **pas** la vtable (c'est
> l'intérieur du COL). La vraie vtable est l'emplacement qui **référence** le
> COL : `0x180393120` contient `0x1803DE5E8`, donc la vtable commence à
> `0x180393128`. Vérifier avec `vtdump.py`.

---

## `frida_graph_dump.js` — dumper le graphe de coins au runtime

Agent Frida (pas un script Python) à charger avec le pilote du dépôt
(`serveur/frontemu/ba_trace_asm.mjs`) :

```
ASM_AGENT=outils\frida_graph_dump.js  ASM_CONFIG=vide.json  ASM_PID=<pid>
```

Il se pose sur `Simulation.dll` (`0x1354D0` relaxation, `0x13CFD0` init état,
`0x13D1C0` constructeur) et, au premier calcul A\*, émet `E` (arêtes),
`N` (nœuds), des histogrammes de drapeaux et des instantanés d'états.

Résultat vérifié : 786 états (13 coins), 5106 arêtes, `cost` = longueur,
`+0x10`/`+0x18` = `dot(dir, n1(src|dst))`, `+0x20` = id du **coin** de
destination.

---

## `frida_footprint_dump.js` — dumper les `FootprintComponent` au runtime

Se pose sur l'accesseur `Simulation.dll+0x88CB0` (`FootprintComponent`,
hash `0x0BC75F94`) et émet `FOOT {ent, ptr, hex}` (0x30 octets) pour chaque
élément distinct.

```
ASM_AGENT=outils\frida_footprint_dump.js  ASM_CONFIG=vide.json  ASM_PID=<pid>
```

Résultat vérifié (partie 1v1, 48 footprints) : `+0x00` = rayon `Fixed`
(`0.80`/`1.30`/`3.25`), `+0x10` = rectangle local symétrique (`±5`/`±7`/`±15`),
`+0x20` = échelle `4` ; `+0x24/+0x28/+0x2C` constants par partie.

---

## `frida_collided_dump.js` — caractériser `CollidedComponent {a,b,c,d}`

Se pose sur les deux emplace `Simulation.dll+0x16C4F0` (contact) et `+0x16C5A0`
(défaut) et émet `COLL`/`COLLDEF` avec `a/b/c` (`u16`) et `d` (`u64`).

Résultat vérifié : `a = 0`, `b ∈ {0,1}`, `c = 1`, `d` partagé par la paire et
décroissant ~`×0.40`/tick ; défaut `b = 0xFFFF`.

---

## `frida_dt_dump.js` — lire le `dt` de la prédiction de contact

Se pose sur la tâche de contacts d'entités `Simulation.dll+0x16EE20` et lit le
premier qword de `*(param_1[3])` (contexte `+0x18`), soit le `dt` (Fixed Q32.32)
de la prédiction `pos + vel·dt`.

Résultat vérifié : `dt = 0.025 s` (Fixed `0x06666666`), constant sur la partie.

---

## `frida_tick_dump.js` — mesurer la cadence du tick de simulation

Se pose sur `SystemCollision::Step` (`Simulation.dll+0x175890`) et émet
l'intervalle médian entre appels (`TICKSTAT`).

Résultat vérifié : 2 appels par frame de ~**50 ms** → **pas de simulation de
25 ms (40 Hz)** ; `dt = 0.025 s` = pas complet (config-driven).

---

## `vtdump.py` — lire une table de pointeurs

```powershell
python vtdump.py "<dll>" 180393120 4
```

Affiche `count` qwords à partir de la VA, avec la section et la chaîne ASCII
pointée s'il y en a une. Sert à vérifier qu'un slot `vtable-8` pointe bien vers
le COL attendu.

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
