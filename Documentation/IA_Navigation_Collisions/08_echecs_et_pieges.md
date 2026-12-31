# 08 — Échecs, faux pas et pièges

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Rôle** : journal séparé de tout ce qui a **échoué** ou **induit en erreur**
pendant l'analyse. Chaque entrée indique le symptôme, la cause, la correction,
et la leçon à retenir pour la suite.

Ce document est volontairement négatif : il ne décrit pas le fonctionnement du
jeu, mais les pièges de **mesure** et d'**interprétation**.

---

## 1. Échecs d'exécution

### 1.1 `aiprogram.dll` crashe dans `GetAIInputAction`

| | |
|---|---|
| **Symptôme** | crash du processus au didacticiel 2, à l'intérieur de `GetAIInputAction` |
| **Contexte** | appel de l'export natif avec un buffer de 4096 octets |
| **Cause** | **élucidée (runtime)** : l'export exige un **monde IA initialisé**. En partie, le jeu appelle lui-même `GetAIInputAction(world, armyId=1, buffer, 0x1000)` et cela ne crashe pas. L'outil l'appelait **hors partie** (monde IA non initialisé) → crash |
| **Correctif** | n'appeler l'export que dans une partie avec IA active ; le buffer `4096` est correct (`0x1000`) |
| **Leçon** | un export natif peut exiger un état runtime ; « ça crashe » ne signifie pas « bug du binaire » |

**Preuve runtime** : en partie, `AIStep` (`aiprogram.dll+0xDEE0`),
`SystemFuzzyInput.Step` (`+0x7EEE0`) et `GetAIInputAction` (`+0xE200`) sont
toutes appelées (hooks Frida). `GetAIInputAction` reçoit
`(world, armyId=1, buffer, 0x1000)` — le buffer de **4096 octets** est l'appel
**normal**. Le crash de l'outil venait de son contexte d'appel, pas du binaire.

### 1.2 Tests d'exécution impossibles sur les binaires strippés

| | |
|---|---|
| **Symptôme** | impossible de poser un breakpoint symbolique |
| **Cause** | pas de PDB, pas de symboles exportés |
| **Correctif** | travailler par adresses absolues, avec `ba_dis_range.py` |
| **Leçon** | toute adresse est valide **pour une seule build** ; toujours vérifier le SHA-256 |

### 1.3 REA : expiration de session sur les grosses passes

| | |
|---|---|
| **Symptôme** | `provider_timeout` sur une décompilation complète |
| **Cause** | binaires de 3,6–4,7 Mo, passes longues |
| **Correctif** | plages de `0x300` à `0x900` octets, relancer après nettoyage |
| **Leçon** | ne pas relancer la même requête inchangée ; découper |

---

## 2. Échecs d'analyse statique

### 2.1 Les corps IL de `RGame.dll` sont des stubs

| | |
|---|---|
| **Symptôme** | toutes les méthodes managées ont un corps `{ }` |
| **Cause** | IL2CPP : le code réel est compilé dans `GameAssembly.dll` |
| **Correctif** | utiliser `GameAssembly.dll` pour la logique, `DiffableCs` uniquement pour les **signatures, offsets de champs et enums** |
| **Leçon** | ne jamais conclure « la méthode ne fait rien » à partir du C# exporté |

### 2.2 Chercher des noms d'algorithmes

| | |
|---|---|
| **Symptôme** | aucune occurrence de `A*`, `Dijkstra`, `NavMesh`, `OpenSet`, `ClosedSet`, `Mamdani`, `Sugeno`, `Centroid` |
| **Cause** | symboles strippés + algorithmes écrits à la main |
| **Correctif** | raisonner par **structures de données** (coins convexes, wedges) et par **composants**, pas par noms |
| **Leçon** | l'absence d'un nom ne prouve pas l'absence d'un algorithme |

### 2.3 Les chaînes de debug n'ont pas de xref

| | |
|---|---|
| **Symptôme** | `Pathfinding`, `ResultingPath`, `TangentVisibility`, `Cosines`, `Entries` présentes dans `.rdata`, aucune `lea` vers elles |
| **Cause** | code de debug compilé hors build, ou chaînes utilisées par un système de profilage retiré |
| **Correctif** | les traiter comme des **indices**, pas comme des preuves |
| **Leçon** | une chaîne présente n'est pas une chaîne utilisée |

`TangentVisibility` et `Cosines` ont effectivement induit en erreur : elles
laissaient croire à un test d'angle, alors que le solveur travaille sur des
**normales** (`(P_B − P_A)·N`) et ne contient aucun cosinus.

### 2.4 Chercher un `lea` vers `COL`

| | |
|---|---|
| **Symptôme** | `find_lea_refs` renvoie 0 pour toutes les vtables |
| **Cause** | le pointeur RTTI est en `vtable-8` ; le code référence `vtable`, pas `COL` |
| **Correctif** | chercher vers `loc + 8` |
| **Leçon** | la convention MSVC `COL / vtable` doit être vérifiée **avant** tout scan |

### 2.5 Chercher un `qword` absolu dans le fichier

| | |
|---|---|
| **Symptôme** | `d.find(struct.pack('<Q', 0x1803911B8))` renvoie `-1` |
| **Cause** | les adresses de code sont encodées en RIP-relatif (`lea`), pas en absolu |
| **Correctif** | désassembler et calculer `insn.address + insn.size + disp` |
| **Leçon** | un `qword` absolu dans un PE x64 n'existe que dans les tables de données |

### 2.6 `BroadphaseUnitCollector` introuvable

| | |
|---|---|
| **Symptôme** | recherche de `Broadphase` dans les noms RTTI : rien |
| **Cause** | le binaire retail écrit **`BroaphaseUnitCollector`** (faute de frappe) |
| **Correctif** | chercher `Broaphase` |
| **Leçon** | toujours chercher les variantes orthographiques dans les binaires |

---

## 3. Faux positifs et erreurs de comptage

### 3.1 Compter les assets par préfixe de nom

| | |
|---|---|
| **Symptôme** | `AdvancedBlink_*` (51 assets) comptés comme des règles IA |
| **Cause** | ces assets sont des **damage modifiers** (`m_Script: -266780545`), pas des règles |
| **Correctif** | compter par `m_Script`, jamais par nom |
| **Leçon** | le nom d'un asset est libre ; seul le `m_Script` identifie le type |

### 3.2 Confondre les deux enums `GameMode`

| | |
|---|---|
| **Symptôme** | profils IA « introuvables » pour un mode donné |
| **Cause** | `AIProfile.GameMode` est `CommonPb.GameMode` (`ModeNone=0`, `Mode1V1=1`, `Mode2V2=2`, `ModeFtue=3`, `Mode1Vai=4`, `Mode2Vai=5`), pas `Uncapped.UI.GameMode` |
| **Correctif** | utiliser les valeurs protobuf |
| **Leçon** | deux enums de même nom dans deux assemblies différentes n'ont pas les mêmes valeurs |

### 3.3 Confondre `ClusterComponent` et `SpatialClusterComponent`

| | |
|---|---|
| **Symptôme** | un scan de hash attribue le mauvais composant à un système |
| **Cause** | noms proches, hashs différents (`0x52AA3BF7` vs `0x9FE7D027`) |
| **Correctif** | toujours vérifier le hash calculé, pas le nom deviné |
| **Leçon** | deux composants « cluster » coexistent : logique (armée) et spatial |

### 3.4 Confondre `FootprintComponent` et `UnitRadius`

| | |
|---|---|
| **Symptôme** | une unité buffée en taille traverse les murs |
| **Cause** | `UnitRadius` est une donnée d'authoring ; `FootprintComponent` est la valeur runtime, non resynchronisée |
| **Correctif** | mettre à jour le footprint explicitement |
| **Leçon** | les données d'authoring et les composants runtime sont deux mondes |

---

## 4. Erreurs de structure

### 4.1 Taille de `SystemPathfind` : `0x28` au lieu de `0x218`

| | |
|---|---|
| **Symptôme** | une note précédente affirmait `0x28` octets |
| **Cause** | confusion avec la taille d'un **autre** système (ou avec la taille du `shared_ptr` interne) |
| **Correctif** | lire le site d'allocation : `mov ecx, 0x218` avant `call 0x1800F6170` dans `0x180094C25` |
| **Leçon** | la taille d'un objet se lit **au site d'allocation**, pas dans un commentaire |

### 4.2 « 9 systèmes » dans le sous-monde physique

| | |
|---|---|
| **Symptôme** | le README annonçait 9 sous-systèmes |
| **Cause** | `SystemEntityVelocity` avait été oublié |
| **Correctif** | 10 systèmes, dans l'ordre du constructeur `0x1800F8E80` |
| **Leçon** | l'ordre d'enregistrement est la seule source fiable ; compter les `call` de constructeurs |

### 4.3 Vtables listées comme des adresses de `Step`

| | |
|---|---|
| **Symptôme** | certaines notes donnaient `vtable[0]` comme `Step` |
| **Cause** | `vtable[0]` est le **destructeur** ; `Step` est `vtable[1]` (`+8`) |
| **Correctif** | convention `COL+8` / `Step = vtable[1]` |
| **Leçon** | toujours vérifier les deux premiers slots avant de conclure |

### 4.4 `SimCellDataHeader.CellSize` lu comme un `float`

| | |
|---|---|
| **Symptôme** | grille décalée, chemins incohérents |
| **Cause** | `CellSize` est un **`long`** (8 octets) dans l'en-tête binaire |
| **Correctif** | lire `(int32 NumVertsX, int32 NumVertsZ, int64 CellSize)` |
| **Leçon** | un même nom peut avoir un type différent selon la couche (authoring `float`, binaire `long`, flatbuffer `float`) |

### 4.5 Compter les cellules avec `NumVertsX * NumVertsZ`

| | |
|---|---|
| **Symptôme** | tableaux trop grands d'une ligne/colonne |
| **Cause** | `NumVerts` = **sommets**, pas cellules |
| **Correctif** | `(NumVertsX - 1) * (NumVertsZ - 1)` |
| **Leçon** | lire le nom du champ, pas son usage supposé |

### 4.6 `CollidedComponent` cherché au mauvais namespace

| | |
|---|---|
| **Symptôme** | hash introuvable |
| **Cause** | le composant est `Uncapped::SystemCollision::CollidedComponent` (imbriqué) |
| **Correctif** | inclure `SystemCollision::` dans le nom hashé |
| **Leçon** | un type imbriqué se hashe avec son nom complet |

### 4.7 `SystemCollision::Step` pris pour le corps du tick

| | |
|---|---|
| **Symptôme** | `Step` décrit comme « très court » (une trentaine d'instructions) alors qu'il doit lancer trois tâches |
| **Cause** | `0x180175890` est un **wrapper de `0x73` octets** ; le corps réel est `0x180174180` (426 instructions) |
| **Correctif** | suivre le premier `call` du wrapper et analyser les deux fonctions |
| **Leçon** | une fonction virtuelle peut n'être qu'un thunk ; vérifier la cible du premier `call` avant de conclure à un corps vide |

### 4.8 `0x87D08F8F` supposé « vue multi-composants »

| | |
|---|---|
| **Symptôme** | hash absent de tous les noms de composants testés (FNV-1a et FNV-1) |
| **Cause** | ce n'est pas un `entt::type_hash` : c'est une **clé de `entt::dense_map`** (pool/context indexé par hash), utilisée dans 4 sites |
| **Correctif** | clé de conteneur ; le type indexé est **résolu** : `ClassPool<std::vector<Uncapped::BasicEntityRegistry<Uncapped::MainType>::Entity>>` (vftable observée aux 4 sites), pas un composant |
| **Leçon** | tous les hashs 32 bits d'un binaire entt ne sont pas des hashes de type |

### 4.9 Scan de `CalculatePertinence` : zéro candidat

| | |
|---|---|
| **Symptôme** | aucun corps candidat après scan de `.pdata` + Capstone |
| **Contexte** | `fuzzylogicai.dll` (4 932 fonctions), `aiprogram.dll` (12 422), `Simulation.dll` ; filtre ≥2 `divss`, ≥2 `subss`, ≥2 `comiss`, 0 `cvtsi2ss` |
| **Cause** | **la méthode est managée** (`RGame.dll` → IL2CPP `GameAssembly.dll`), hors du périmètre des 3 DLL scannées |
| **Correctif** | chercher dans la table `addressMap` de `il2cpp.json` : `CalculatePertinence` → `GameAssembly.dll+0x3B16900` |
| **Leçon** | un scan négatif est une **absence de preuve**, pas une preuve d'absence ; vérifier d'abord **quelle DLL** contient le code managé |

Un scan plus large (≥2 `divss`, ≥2 comparaisons, sans contrainte sur `subss`)
donnait 12 candidats dans `fuzzylogicai.dll` et 25 dans `aiprogram.dll`, mais
tous se sont révélés être des constructeurs de tables de hachage ou du code de
sérialisation, pas un calcul d'appartenance.

Une passe par décompilation de `SystemFuzzyInput::Step` ne montrait aucun appel
à `CalculatePertinence` — normal : **la méthode n'est pas dans `aiprogram.dll`**.
**Résolution** : `Uncapped.FuzzySet::CalculatePertinence(float)` est **managé**
(`RGame.dll`) et compilé en IL2CPP dans **`GameAssembly.dll` à `0x183B16900`**
(entrée `CalculatePertinence` de `il2cpp.json`, groupe
`RGame.dll/Uncapped/FuzzySet`). La formule est le **trapèze standard** (cf.
[02_moteur_fuzzy.md](02_moteur_fuzzy.md) §2.2). Le scan initial ne couvrait pas
`GameAssembly.dll`.

Une passe **runtime** (hook des opérations `Fixed` de `aiprogram.dll` en partie)
a cherché l'appelant qui calcule une pente `(x−A)/(B−A)` :

- les appelants de la **division** (`0x18000E3A0`) sont peu nombreux (≈100
  fonctions) et correspondent à des formules de **stat** (`0x18004C390`) ou de
  **min/max** (`0x18006F5E0`), pas à un trapèze ; les opérandes ne sont pas des
  différences `x−A` / `B−A` de même magnitude ;
- les appelants les plus chauds des **comparaisons** sont géométriques
  (distances au carré `0x1800AE8B0`, agrégation min/max `0x18006F5E0`).

**Conclusion** : la fuzzification **n'utilise pas de division** ; elle emploie
des comparaisons et des **pentes pré-calculées** (multiplications) — limite
native.
La formule exacte reste **non isolée** ; il faudrait retrouver la structure
d'entrée de règle (offset de `A/B/C/D`) et suivre le flot, ou instrumenter le
`SystemFuzzyInput` avec un dump des entrées brutes.

### 4.10 `allrtti.py` : offset de fichier au lieu de RVA

| | |
|---|---|
| **Symptôme** | les vtables `pool_handler` des trois événements étaient annoncées `0x1803DCFF0`, `0x1803DD070`, `0x1803DD0F0` |
| **Cause** | le script imprimait `base + offset_fichier` ; dans `.rdata`, l'offset dépasse la RVA de `0x1600` pour cette build |
| **Correctif** | convertir l'offset en RVA (`RVA = offset - PointerToRawData + VirtualAddress`) avant d'ajouter la base ; voir `outils/rtti_fix.py` |
| **Vérification** | rechercher le `qword` égal à l'adresse du COL : `0x1803DE5E8` est référencé en `0x180393120` ⇒ vtable `0x180393128` |
| **Leçon** | un script RTTI doit manipuler des **RVA** ; un décalage constant qui « marche pour les noms » peut corrompre toutes les adresses |

Les vraies tables sont :

| Événement | COL | vtable |
|---|---:|---:|
| `EntityEntityCollisionEvent` | `0x1803DE5E8` | `0x180393128` |
| `EntityBoundaryCollisionEvent` | `0x1803DE668` | `0x180393150` |
| `EntityAnchoredCollisionEvent` | `0x1803DE6E8` | `0x180393178` |

### 4.11 `Contact+5` attribué à `AreaModifierComponent`

| | |
|---|---|
| **Symptôme** | une note antérieure faisait de `Contact+5` un drapeau d'`AreaModifierComponent` |
| **Cause** | confusion entre le filtre de collision de l'entité **other** et les modificateurs de zone |
| **Correctif** | `Contact+5 = (CollisionFilterComponent(other).flags >> 7) & 1` ; `Contact+4` est vrai si `VelocityComponent(other)==null` **ou** si `(flags & 0x55C)!=0` |
| **Leçon** | les deux octets décrivent l'entité **other**, pas self ; toujours vérifier quel storage est chargé avant d'attribuer un champ |

### 4.12 Routage de publication supposé « par tables de données »

| | |
|---|---|
| **Symptôme** | une note concluait que `0x1801710A0` / `0x180171260` / `0x180172594` n'étaient référencées que par des tables de données, donc que le routage depuis les tâches était limite |
| **Cause** | la recherche ne portait que sur des `lea` RIP-relatives et des `qword` de pointeurs ; les appelants sont des `call` **directs** depuis cinq variantes (`0x18016AE00`, `B350`, `B8B0`, `BBB0`, `BEA0`) |
| **Correctif** | graphe d'appels Ghidra : `Step 0x180175890 → 0x180175040 → variantes → 0x1801710A0` ; `0x180175040` choisit la plus petite des 5 storages |
| **Leçon** | ne jamais conclure « pas d'appelant » depuis une recherche de données ; croiser avec les `call` directs et les bornes `.pdata`. Un découpage `.pdata` peut représenter **une seule** fonction (le `jae`/`jb` de boucle le prouve) |

### 4.13 « Index de chunks » confondu avec la table nœud → états

| | |
|---|---|
| **Symptôme** | la fiche annonçait un index spatial de chunks de `0xC` octets `{clé, début, nombre}` et une clé spatiale non décodée |
| **Cause** | `0x18013C780` opère sur des éléments de **`0x28`** octets (le tableau d'arêtes) et compare leur premier `u32` (l'état source) ; la structure `0xC` vient de `0x18013CFD0` et décrit `{nœud, état_de_base, nombre}` |
| **Correctif** | l'indexation est un `equal_range` sur les arêtes **triées par état source** ; la table `0xC` est la table **nœud → états** (plusieurs états par coin) |
| **Leçon** | lire le stride et le champ comparé dans le corps de la recherche, pas seulement le nom supposé de la structure |

### 4.14 `0x18013D3D0` pris pour une fonction

| | |
|---|---|
| **Symptôme** | la fiche présentait `0x18013D3D0` comme la fonction de copie des nœuds |
| **Cause** | l'adresse est **à l'intérieur** de `0x18013D1C0` (constructeur du graphe) : c'est une boucle de copie de 0x30 octets, pas une entrée de fonction (`pdfunc.py` la rattache à `0x18013D1C0`) |
| **Correctif** | parler du « bloc `0x18013D3D0` » et non d'une fonction ; le tableau source exact (lien avec `MapData+0x80`) reste limite |
| **Leçon** | vérifier les bornes `.pdata` avant de nommer une adresse « fonction » |

### 4.15 Arête `+0x20` prise pour des « drapeaux 4 bits »

| | |
|---|---|
| **Symptôme** | on a décrit `edge+0x20` comme un champ de drapeaux à deux sous-champs de 2 bits (`lo`/`hi`), non lu par l'A\* |
| **Cause** | sur la carte testée, la valeur prenait 2..14, ce qui *ressemblait* à un champ 4 bits ; c'était en fait l'**id du coin de destination**, et la carte n'avait que 13 coins |
| **Correctif** | `edge+0x20` = `st2node[dst]`, vérifié **5106/5106** après dump de la table `0xC` `{coin, base, count}` |
| **Leçon** | ne pas interpréter un petit entier comme une bitmask sans connaître la cardinalité du domaine (ici : 13 coins, pas 16 valeurs) |

---

## 5. Zones d'ombre assumées

Ces points ne sont **pas** des erreurs, mais des limites explicites. Ils sont
repris dans [09_etat_et_limites.md](09_etat_et_limites.md).

| Sujet | État | Pourquoi |
|---|---|---|
| Sémantique exacte de `OperatorMode.Or_Post` / `And_Post` | **limite** (pliage gauche→droite, `Default` = assignation) | aucun symbole, aucune doc |
| Formule de `FuzzySet.CalculatePertinence` | **prouvée** : trapèze, `GameAssembly.dll+0x3B16900` (IL2CPP managé) | le scan des 3 DLL natives ne couvrait pas le code managé |
| Pointeur de `PathfindService` dans `SystemPathfind` | **prouvé** : `+0x18` (`dep[0xC0]`) | — |
| Algorithme de plus court chemin | **prouvé** : A\* (`0x180136F60`) | — |
| Hash `0x87D08F8F` | **résolu** : `ClassPool<std::vector<Entity>>` (clé de `dense_map`, 4 sites) | pas un nom de composant |
| Contenu des événements de collision | **prouvé** (hashes, tailles, payloads, handlers) | — |
| Sémantique des cinq `Fixed` du `Contact` | **prouvée** (décompilation `0x18016EE20`) : position prédite (X/Y/Z), rayon, profondeur de pénétration | `dt` mesuré = `0.025 s` = pas de simulation (config-driven) |
| Champs sémantiques de `CollisionComponent` / `FootprintComponent` | `Footprint` **résolu** (rayon → carré dérivé, scale=4 ; `+0x08/+0x24..` résidus) ; `CollisionComponent+0x00..0x17` = réserve | pas de pendant managé |
| `CrispValueTuning` / `FuzzySetTuningOverride` | **résolu** : présents dans `global-metadata.dat` (champs de `Uncapped.AI.AIFuzzyTuning`, offsets `0x28`/`0x30`/`0x38`) ; l'« absence » venait du dump `DiffableCs`, pas du jeu | — |

> **Règle** : toute fiche doit marquer ces points comme « limite » ou
> « inconnu ». Une relecture qui transforme une limite(s) en certitude est un
> bug de documentation.

---

## 6. Pièges de méthode (à relire avant chaque session)

1. **Vérifier le SHA-256 avant toute adresse.** Une build différente invalide
   tout le document.
2. **La vtable est à `COL+8`.** `Step` est `vtable[1]`.
3. **La taille d'un système se lit au site d'allocation.**
4. **L'ordre des systèmes se lit dans le constructeur du monde**, pas dans un
   README.
5. **Un hash se calcule, il ne se devine pas.** `FNV-1a 32` sur
   `"struct Uncapped::<Nom>"`.
6. **Un type imbriqué inclut son parent** dans le hash.
7. **Compter les assets par `m_Script`.**
8. **`m_Script` est un fileID local** : il change si le script est réimporté.
9. **Ne pas confondre protobuf (`InputAction`) et flatbuffer (`SimFrame`).**
10. **Ne pas exécuter `aiprogram.dll` sans isolation.**
11. **Ne pas modifier `prompt_en_cours.txt`.**
12. **Ne pas committer les fichiers non liés** (`serveur/`, `BattleAces_*.ps1`,
    etc.).
13. **Convertir les offsets de fichier en RVA** avant de conclure une adresse
    RTTI ; vérifier par la référence au COL.
14. **Un octet de `Contact` décrit `other`** : ne pas l'attribuer à l'entité
    courante sans relire le storage chargé.

---

## 7. Ce qui a été préservé

Aucun outil n'a été détruit. Les scripts d'analyse sont archivés dans
[`outils/`](outils/) avec leur mode d'emploi dans
[07_outils_et_methodes.md](07_outils_et_methodes.md). Les dumps temporaires
restent dans `C:\Users\lego37\AppData\Local\Temp\opencode\` :

```
ba_rtti2.py  ba_dis_va2.py  ba_functor.py  ba_dis_range.py
all_flat_enums.txt  pf_step2.txt  pathing_step.txt  coll_step.txt
sim_phys_reg.txt  ai_core_dump.txt
```

Ils ne sont **pas** versionnés (ce sont des artefacts de travail), mais les
quatre scripts utiles sont copiés dans `outils/`.
