# 07 — Outils et méthodes

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Rôle** : rendre chaque affirmation des fiches précédentes **reproductible**.
Toutes les adresses citées sont des VA absolues (base `0x180000000`), valides
pour la build retail `37822` uniquement.

**Artefacts de référence** :

| Fichier | Taille | SHA-256 / note |
|---|---:|---|
| `GameAssembly.dll` | — | `e59d08c01479b27404778048d7e13546dbf3771f6b3912744c7c2bdf80c4e758` |
| `Simulation.dll` | 4 751 872 o | 26 exports, base `0x180000000` |
| `aiprogram.dll` | 3 616 256 o | 14 exports |
| `fuzzylogicai.dll` | 1 545 216 o | 7 exports, pas de vocabulaire Mamdani/Sugeno |

Emplacement retail :

```
E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\
```

Les scripts archivés sont dans [`outils/`](outils/). Ils ne dépendent que de
`capstone` (et `pefile` pour les exports). `ba_*` prennent le chemin de la DLL
en argument et fonctionnent aussi bien sur `Simulation.dll` que sur
`aiprogram.dll`. Les scripts de la campagne « événements » (`evhash.py`,
`evcallers.py`, `pdfunc.py`, `rtti_fix.py`) ont le chemin retail **codé en dur**
en tête de fichier (`p = r'E:\...\Simulation.dll'`) : les éditer pour une autre
build.

---

## 1. Lire un PE sans symboles

Les DLL natives sont **strippées** : la table des exports ne contient que
l'API C publique (`SimCreateWorld`, `SimStep`, …). Toute la structure interne
(vtables, noms de classes, systèmes) vient des **données RTTI**, pas des
symboles.

### 1.1 Le minimum vital

```python
import struct

d = open(path, 'rb').read()
pe = struct.unpack_from('<I', d, 0x3C)[0]
base = struct.unpack_from('<Q', d, pe + 24 + 24)[0]   # ImageBase
nsec = struct.unpack_from('<H', d, pe + 6)[0]
optsz = struct.unpack_from('<H', d, pe + 20)[0]
```

Puis parcourir les sections à `pe + 24 + optsz`, 40 octets chacune :

```
Name[8] | VirtualSize u32 | VirtualAddress u32 | SizeOfRawData u32 | PointerToRawData u32
```

C'est exactement ce que fait `outils/ba_rtti2.py` (classe `PE`).

### 1.2 Trouver les vtables

Un objet MSVC commence par un pointeur vers `vtable`, et `vtable[-1]` pointe
vers la **Complete Object Locator** (COL) RTTI. Le COL contient un RVA vers le
`TypeDescriptor`, dont le nom est à `+0x10`.

```python
def rtti_name(pe, col_va):
    td = pe.u32(col_va - pe.base + 12)      # RVA du TypeDescriptor
    if td == 0:
        return None
    return pe.cstr(td + 0x10)               # nom décoré
```

Pour scanner toutes les vtables : chercher dans `.rdata`/`.data` les `qword`
qui pointent vers une structure dont le premier `u32` vaut `1` (signature COL)
et dont le nom se décode. C'est `scan_vtables()` de `ba_rtti2.py`.

### 1.3 La convention à ne pas oublier

```
        COL-8   : rien (ou padding)
        COL     : signature=1, offset, cdOffset, pTypeDescriptor
        COL+8   : vtable[0] = destructeur
        COL+16  : vtable[1] = Step          ← ce qu'on cherche
        COL+24  : vtable[2] = second virtuel
```

`scan_vtables()` renvoie l'adresse du **qword qui pointe vers COL**, c'est-à-dire
`vtable - 8`. Donc :

```python
vtable = loc + 8
step   = pe.u64(vtable + 8)
```

Cette erreur a coûté plusieurs heures : chercher des `lea` vers `loc` ne donne
**rien**, il faut chercher vers `loc + 8`.

---

## 2. Désassembler une plage

```powershell
python outils\ba_dis_range.py "<dll>" 180175890 0x300 --strings
```

- `start` et `length` en hexadécimal, VA absolue ;
- `--strings` résout les opérandes RIP-relatives qui pointent vers une chaîne
  ASCII (utile pour repérer les `assert`, les noms de debug, les formats) ;
- les `call` immédiats sont annotés `; -> 0x…`.

C'est l'outil qui a produit toutes les séquences citées dans les fiches. Pour
suivre un appel, relancer l'outil sur la cible.

### 2.1 Reconnaître les idiomes

| Motif | Sens |
|---|---|
| `mov ecx, 0xNN` juste avant `call 0x180288A90` | allocation (`operator new`) de `NN` octets |
| `mov edx, <hash>` avant `call 0x18016AA30` | accès à un storage entt par hash |
| `mov edx, <hash>` avant `call 0x18016A7D0` | accès à une vue/pool entt par hash |
| `mov ecx, 0xNN` avant `call 0x1800F6170` | construction du système `SystemPathfind` (taille `0x218`) |
| `lea rax,[rip+…]` + `mov [rcx],rax` en tête de fonction | affectation de vtable dans un constructeur |
| `test al,al` / `jne` en fin de `Step` | attente d'un exécuteur de tâches |

### 2.2 Quand le désassemblage ne suffit pas

Pour une fonction de plusieurs centaines d'instructions (relaxation A\*
`0x1801354D0`, contact `0x18016EE20`, Step de collision `0x180174180`), passer
par le décompilateur REA/Ghidra :

- `procedure_pseudo_code` — pseudo-C d'une procédure ;
- `analyze_function` — dossier (instructions, blocs, callers, callees) ;
- `procedure_callers` / `procedure_callees` — graphe d'appels direct ;
- `read_function_instructions` — instructions brutes.

Toujours confronter les bornes au `.pdata` (`pdfunc.py`) : Ghidra peut fusionner
des plages contiguës, et inversement `.pdata` peut découper **une seule**
fonction logique (cas de `0x1801710A0` / `0x180171260` / `0x180172594`).

### 2.3 Vérification runtime (Frida)

Les grandeurs du graphe (longueur d'arête, cosinus des normales, drapeaux) se
vérifient en attachant Frida au client **en partie**. L'agent archivé
`outils/frida_graph_dump.js` se pose sur trois points de `Simulation.dll` :

| RVA | Fonction |
|---|---|
| `0x1354D0` | relaxation A\* — dump du tableau d'arêtes et des états |
| `0x13CFD0` | initialisation d'état |
| `0x13D1C0` | constructeur du graphe |

Au premier calcul A\*, il émet via `send()` : `E` (arêtes
`src,dst,cost,thr,val,flags`), `N` (nœuds `x,y,n1x,n1y,n2x,n2y`), des
histogrammes et des instantanés d'états. Résultat sur une carte retail :
**786 états (13 coins), 5106 arêtes** ; `+0x08` = longueur, `+0x10`/`+0x18` =
cosinus, `+0x20` = id du **coin** de destination.

Chargement : le pilote du dépôt (`serveur/frontemu/ba_trace_asm.mjs`) accepte
`ASM_AGENT=<agent>`, `ASM_CONFIG` (JSON vide) et `ASM_PID` (pid du client).
Lancer le client avec le front emulator, puis **donner un ordre de déplacement**
pour déclencher le dump. L'agent lit par indirection : `param_1[0]` = pointeur
de pointeur vers le tableau d'états, `param_2` = `{begin, end}` des arêtes.

---

## 3. Retrouver le corps d'une tâche (`std::function`)

C'est la technique la plus utile et la moins évidente.

1. Scanner les vtables RTTI et filtrer sur
   `_Func_impl_no_alloc<lambda_1@MakeXTask@…>`.
2. La vtable réelle est à `loc + 8`. Ses trois slots sont :

   ```
   [0] clone
   [1] destroy  (souvent 0x180035680 = stub `ret`)
   [2] operator()
   ```

3. `operator()` est presque toujours un **thunk** :

   ```asm
   add rcx, 8
   jmp 0x18016DF80
   ```

   La cible du `jmp` est le **vrai corps** de la tâche.

C'est ainsi que :

| Tâche | Corps |
|---|---|
| `MakeDensityTask` | `0x18016DF80` |
| `MakeDetectEntityContactsTask` | `0x18016EE20` |
| `MakeDetectSpecialEntityContactsTask` | `0x1801702D0` |

`outils/ba_functor.py` automatise les étapes 1–3.

---

## 4. Retrouver les composants d'une fonction

Les hashs entt sont des **imm32** passés en `edx`/`ecx` aux accesseurs. Il suffit
de :

1. construire la table `nom → hash` pour tous les
   `entt::internal::stripped_type_name<struct Uncapped::X>` présents dans le
   binaire ;
2. désassembler la plage voulue ;
3. relever les `mov reg, imm32` dont la valeur est dans la table.

```powershell
python outils\ba_hash_scan.py "<dll>" 180169000 180176200
```

Sortie (extrait réel) :

```
CollisionComponent        0x1801697CA 0x18016CB3A 0x18016EFAF  (15)
FootprintComponent        0x18016E9D0                          (1)
CollisionFilterComponent  0x18016CB4A 0x18016E5C4 0x18016E980  (11)
BoundaryEdgeComponent     0x180171708 0x180172B5D 0x180172BD7  (6)
```

> **Limite** : un hash peut aussi apparaître comme **constante de test** dans un
> chemin non lié au composant. Toujours confirmer par le contexte (appel à
> l'accesseur `0x18016AA30` ou `0x18016A7D0`).

### 4.1 Calculer un hash

```python
def entt_hash(name):
    h = 0x811C9DC5
    for c in f"struct Uncapped::{name}".encode():
        h = ((h ^ c) * 0x01000193) & 0xFFFFFFFF
    return h
```

Vérifications :

```
PathStateComponent                 0x7BDB80E5
PositionComponent                  0x4FD5B184
VelocityComponent                  0xFC9BDF18
MovementIntentionComponent         0xFB2A2048
DestinationComponent               0x2E6DBF31
ClusterComponent                   0x52AA3BF7
SystemCollision::CollidedComponent 0xB8122282
```

### 4.2 Retrouver un événement, son payload et ses abonnés

La chaîne complète, reproductible avec les scripts archivés :

1. **Hash → sites d'écriture.** `evhash.py` cherche les trois constantes
   (`0x7323E51E`, `0xF6F10D6B`, `0xB9E6FB45`) dans `.text` et désassemble
   `0x38` octets autour de chaque occurrence. On trouve deux familles de sites :
   `mov dword ptr [rsp+…], <hash>` en tête de `0x18016C640/C790/C880`. La fonction d'enregistrement
   `0x180151EC0` écrit la même constante en `mov dword ptr [rbp+0x40], <hash>`.

   ```powershell
   python outils\evhash.py
   ```

2. **Helper → appelants.** `evcallers.py` parcourt tout `.text` et liste les
   `call` immédiats vers `0x18016C640` / `0x18016C790` / `0x18016C880`.

   ```powershell
   python outils\evcallers.py
   ```

   Résultat attendu : `anchored [0x1801716A1, 0x1801716B4]`,
   `boundary [0x180173476, 0x180173486]`,
   `entity [0x180171E62, 0x180171E75, 0x180172172, 0x180172185, 0x18017239D, 0x1801723B0]`.

3. **Appelant → fonction conteneuse.** `pdfunc.py` lit `.pdata` (triplets
   begin/end/unwind) et renvoie les bornes de la fonction qui contient une VA.

   ```powershell
   python outils\pdfunc.py 1801716A1 180171E62 180173476
   ```

   Cela évite de conclure qu'un site d'appel est « dans la tâche » alors qu'il
   est dans une région voisine (`0x1801710A0`, `0x180171260`, `0x180172594`).
   Ces trois plages sont d'ailleurs **une seule fonction** découpée par
   `.pdata` (le `jae` de `0x180171256` saute à `0x180172594`, le `jb` de
   `0x180172586` reboucle sur `0x180171270`).

   Pour le graphe d'appels complet, préférer REA/Ghidra
   (`procedure_callers` / `procedure_callees`) : il donne
   `Step 0x180175890 → 0x180175040 → variantes → 0x1801710A0`, chaîne
   invisible dans une simple recherche de pointeurs de données.

4. **RTTI → vtable/COL.** `rtti_fix.py` corrige le bug d'offset de fichier
   (voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) §4.10) et
   `vtdump.py` lit une table de pointeurs :

   ```powershell
   python outils\rtti_fix.py pool_handler
   python outils\vtdump.py "<dll>" 180393120 4
   ```

5. **Payload.** Copier les tailles depuis le helper : `0x04` (frontière),
   `0x08` (entité-entité), `0x30` (le `Contact`) + `8` (ancre) = `0x38`.

> **Piège** : `pdfunc.py` et `evhash.py` travaillent sur des **VA absolues**
> (base `0x180000000`). Ne pas leur passer des offsets de fichier.

---

## 5. Exports natifs

```python
import pefile
pe = pefile.PE(dll)
for s in pe.DIRECTORY_ENTRY_EXPORT.symbols:
    print(hex(0x180000000 + s.address), s.name.decode())
```

`Simulation.dll` expose 26 entrées, dont plusieurs **alias** du même stub
(`SimGetDebugDrawCommandBuffer`, `SimGetDebugDrawCommandBufferCount`,
`SimGetDebugDrawCommandBufferSize` pointent tous vers `0x1800136F0`, un
`return 0`). Ne pas en déduire une fonctionnalité : c'est un stub de build.

---

## 6. Assets Unity : compter par `m_Script`, jamais par nom

UnityPy / AssetRipper produisent des YAML. Les noms d'assets sont **libres** et
trompeurs :

- `AdvancedBlink_*` (51 assets) ressemble à une règle IA mais est un
  **damage modifier** (`m_Script: -266780545`) ;
- certains assets `HQRule` n'ont pas `HQRule` dans leur nom.

La seule clé fiable est le `m_Script` (fileID du MonoBehaviour) :

```python
import glob, re, collections

counts = collections.Counter()
for f in glob.glob(root + r'\**\*.asset', recursive=True):
    s = open(f, encoding='utf-8-sig', errors='replace').read()
    m = re.search(r'm_Script: \{fileID: (-?\d+)', s)
    if m:
        counts[m.group(1)] += 1
print(counts.most_common(10))
```

Résultat retail (vérifié) :

| Type | `m_Script` | Nombre |
|---|---:|---:|
| `HQRule` | `-546050632` | 105 |
| `TacticalGroupRule` | `-50506776` | 89 |
| `UnitRule` | `1413131045` | 45 |
| `UnitAbilityRule` | `317164147` | 3 |
| **Total règles** | | **242** |
| `HQRules` | `-683940836` | 23 |
| `TacticalGroupRules` | `-490268163` | 10 |
| `UnitRules` | `1135279451` | 3 |
| `UnitAbilityRules` | `1920489758` | 1 |
| `HQRuleEntries` | `-138379283` | 3 |
| `AIConfig` | `1446478383` | 60 |
| `AIFuzzyTuning` | `1707540559` | 13 |
| `AIProfileObject` | `654717136` | 12 |
| `FuzzySetTuning` | `778778972` | 4 |
| `CrispValues` | `1751270798` | 9 |
| `AIDeckPresetTable` | `-514559517` | 1 |
| `AIProfileTable` | `1329966737` | 1 |

> **Piège** : `m_Script` est un `fileID` **local au fichier `.meta` du script**.
> Il change si le script est réimporté. Toujours revérifier après un changement
> de build.

---

## 7. Lire les règles : YAML → structure

Les assets de règles sont des `MonoBehaviour` sérialisés en YAML. La structure
utile est dans les listes :

```yaml
RuleInputs:
- Input: 4              # enum HQFuzzyInput
  SetId: 9              # enum FuzzySetId
  A: 0
  B: 250
  C: 400
  D: 500
  Operator: 1           # enum OperatorMode
CrispOutputs:
- Weight: 2             # enum CrispWeight
  CustomWeight: 0
  ApplyTo: 8
  Arithmetic: 0         # enum Arithmetic
```

Deux règles de lecture :

1. `Weight` est un **enum** `CrispWeight` ; la valeur numérique n'est pas un
   poids. Le poids réel est `CrispValues[Weight]`, sauf si `Weight == Custom`
   (`0`), auquel cas c'est `CustomWeight`.
2. `A/B/C/D` sont les quatre points du trapèze **uniquement** pour les ensembles
   non singletons. Un singleton (`Zero`, `One`, `Ratio100Percent`) a
   `A == B == C == D`.

L'inventaire complet des valeurs est dans
[02_moteur_fuzzy.md](02_moteur_fuzzy.md) §3 et
[10_annexe_enums.md](10_annexe_enums.md).

---

## 8. Ce qui n'a **pas** fonctionné

| Tentative | Résultat | Pourquoi |
|---|---|---|
| Lire les corps IL de `RGame.dll` exporté | **stubs** (`{ }`) | IL2CPP : le code réel est dans `GameAssembly.dll` |
| Chercher des symboles `A*`, `Dijkstra`, `NavMesh` | aucun | binaire strippé ; l'A\* a été identifié par sa **structure** (`g+h`, tas min) en `0x180136F60` |
| Lire les chaînes `Pathfinding`, `ResultingPath`, `TangentVisibility` | présentes, **sans xref** | debug compilé hors build |
| Chercher un `lea` vers `COL` | 0 résultat | il faut viser `COL + 8` (vtable) |
| Chercher un `qword` absolu `0x1803911B8` dans le fichier | 0 résultat | les adresses sont RIP-relatives, pas absolues |
| Chercher `BroadphaseUnitCollector` | 0 résultat | le binaire écrit `BroaphaseUnitCollector` |
| Appeler `GetAIInputAction` **hors partie** | **crash** | monde IA non initialisé ; en partie l'appel est normal (voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) §1.1) |
| Compter les assets par préfixe de nom | faux | voir §6 |
| Confondre `AIProfile.GameMode` avec `Uncapped.UI.GameMode` | profils introuvables | deux enums différents |
| Chercher `Min`/`Division` dans les règles retail | 0 occurrence | jamais utilisés |

### 8.1 Limites de REA sur ces binaires

- `Simulation.dll` et `aiprogram.dll` sont **gros** (4,7 Mo / 3,6 Mo) et
  strippés : l'analyse Rizin/Ghidra fonctionne mais les fonctions n'ont pas de
  noms, seulement des adresses.
- Les sessions REA peuvent expirer sur les passes de décompilation complètes ;
  préférer des plages courtes (`0x300`–`0x900` octets) et relancer.
- `aiprogram.dll` a **crashé** le processus hôte lors d'un test d'exécution :
  ne jamais l'exécuter dans le processus de l'outil d'analyse.

---

## 9. Checklist de reproduction

1. Vérifier le SHA-256 de `GameAssembly.dll` (build `37822`).
2. Scanner les vtables (`ba_rtti2.py`) et noter `loc` (⇒ vtable = `loc + 8`).
3. Pour chaque système : lire le constructeur pour la **taille** et l'**ordre**
   d'enregistrement.
4. Lire `Step` (`vtable[1]`) et relever les appels.
5. Pour les lambdas : passer par `ba_functor.py` (thunk `add rcx,8; jmp`).
6. Pour les composants : `ba_hash_scan.py` sur la plage de la fonction.
7. Confronter aux assets (`m_Script`, YAML) et aux flatbuffers managés.
8. Marquer chaque affirmation **prouvé / limite / reconstruction** dans la
   fiche.

Voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour le journal détaillé
des échecs.
