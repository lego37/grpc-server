# 07 — Outils d'analyse

**Rôle** : expliquer quels outils ont produit les preuves de cette
documentation, comment les relancer, et comment les archiver sans les perdre.

**Preuves** : scripts de `serveur/analysis/`, sorties `disasm_*.txt`,
`names_index.tsv`, `Il2CppInspector_output/il2cpp.json`, exports PE.

La boîte à outils générale (FrontEmu, autotest, logs, Frida) est déjà
documentée dans [`../../serveur/analysis/OUTILS_FR.md`](../../serveur/analysis/OUTILS_FR.md).
Cette fiche ne couvre que ce qui a servi à la **pile de partie, aux scènes et
au rendu**.

---

## 1. Règle d'or : trois niveaux d'adresse

| Niveau | Exemple | Où |
|---|---|---|
| Adresse absolue `GameAssembly.dll` | `0x183DEDE00` | dumps, REA, `il2cpp.json` (`virtualAddress`) |
| RVA | `0x3DEDE00` | `VA - 0x180000000` |
| Offset fichier | calculé par section | `pefile`, scripts `dis_*` |

**Piège** : `scan_callers_fast.py` et `disasm_flow.py` travaillent en VA
absolue ; `dis_sim.py` travaille en **RVA** de `Simulation.dll`. Mélanger les
deux donne des « aucun appelant » ou des désassemblages vides.

Base retail : `0x180000000`. Le code du jeu n'est **pas** dans `.text` (7 Mo)
mais dans la section `il2cpp` (82 Mo) : un scanner limité à `.text` ne trouve
rien.

---

## 2. REA (Reverse Engineer Anything)

REA est le serveur MCP utilisé pour désassembler et décompiler les binaires.
Il travaille sur un **document ouvert** et conserve les preuves.

### 2.1 Ouvrir un binaire

```text
open_binary({
  path: "E:\\Battle Aces (Beta)\\Battle Aces (Beta) - free\\GameAssembly.dll",
  snapshot_path: "E:\\Battle Aces (Beta)\\work\\serveur\\analysis\\snapshots\\gameassembly"
})
```

- `path` doit être **absolu** ;
- `snapshot_path` permet de rouvrir l'analyse sans refaire l'indexation ;
- `format`/`architecture` ne servent que pour un binaire sans en-tête.

Pour les DLL natives, ouvrir séparément
`Battle Aces_Data\\Plugins\\x86_64\\Simulation.dll`, `aiprogram.dll`,
`fuzzylogicai.dll`.

### 2.2 Voir la structure

| Outil | Usage |
|---|---|
| `binary_overview()` | image base, segments, nombre de procédures et de chaînes |
| `inspect_native_exports({path})` | table d'exports PE (nom, RVA, forwarder) |
| `inspect_pe_imports({path})` | DLL et fonctions importées |
| `inspect_binary_layout({path})` | sections, tailles, entropie |

`inspect_native_exports` est la source des tableaux d'exports des fiches
[02](02_simulation_native.md) : 26 exports pour `Simulation.dll`, 14 pour
`aiprogram.dll`, 7 pour `fuzzylogicai.dll`.

### 2.3 Analyser une fonction

```text
analyze_function({ procedure: "0x183DEDE00", detail: "summary" })
read_function_instructions({ procedure: "0x183DEDE00" })
build_call_path({ start: "0x183E67540", goal: "0x13EA0" })
```

- `analyze_function` donne pseudocode, assembleur, appelants, appelés,
  chaînes référencées et blocs de base ;
- `detail: "summary"` garde la preuve complète en session et renvoie un
  résumé ; paginer ensuite via `inspect_analysis_view` ;
- `read_function_instructions` est plus léger quand seul l'assembleur importe ;
- `build_call_path` sert à prouver une chaîne
  (`ProcessJoinedGame → CreateGame → MapManager.Load → SimCreateWorld`) sans
  lire chaque fonction.

### 2.4 Vérifier la frontière managé/natif

`verify_managed_native_boundaries` croise les `DllImport`/`[PluginFunctionAttr]`
managés avec les exports natifs. C'est l'outil à utiliser pour prouver qu'un
délégué C# correspond bien à un export, plutôt que de se fier au nom.

### 2.5 Exporter et fermer

```text
export_evidence_bundle({ ... })   // archive les preuves de la session
close_binary({ snapshot_path: ... })
```

`close_binary` peut conserver un snapshot. **Toujours exporter les preuves
avant de fermer** : sans bundle, les adresses citées ne sont plus vérifiables.

### 2.6 Limites de REA

- Les adresses sont celles du binaire **ouvert** : ne pas mélanger retail et
  build reconstruit.
- Les fonctions IL2CPP n'ont pas toujours de frontière (`ret` précoce,
  méthodes fusionnées) : utiliser `read_function_instructions` sur une plage
  plutôt que `analyze_function` seul.
- Le pseudocode est une reconstruction, pas du code source : les noms de
  variables sont inventés.
- REA peut time-out sur `GameAssembly.dll` (298 Mo) : préférer les résumés et
  les plages ciblées.

---

## 3. Scripts de désassemblage locaux

Tous utilisent `capstone` + `pefile` et `paths.py`. Lancer depuis
`serveur/analysis/`.

| Script | Usage | Sortie |
|---|---|---|
| `disasm_flow.py` | chaîne FSM → serveur → simulation → carte | `disasm_flow.txt` |
| `disasm_flow.py 0x183DEDE00` | ajoute une adresse | idem |
| `disasm_range.py 0x183DEDC90 0x183DEDDD0` | plage exacte, sans s'arrêter au premier `ret` | stdout |
| `disasm_range.py ... --calls` | annote les appels | stdout |
| `il2cpp_disasm.py 0x183795520 ...` | désassemble avec annotations `il2cpp.json` | stdout |
| `find_group.py SimPlayerHandle` | liste les méthodes d'un type | stdout |
| `find_group.py "RGame.dll/Uncapped/SimPlayersBuffer"` | filtre par groupe | stdout |
| `scan_callers_fast.py 0x183DDDAB0` | appelants directs `E8 rel32` | stdout |
| `dis_sim.py 0x9a203` | plage de `Simulation.dll` en RVA | stdout |
| `dis_sim.py --func 0x9a203` | remonte à l'en-tête de fonction | stdout |
| `sim_near.py` / `sim_refs.py` | chaînes et vtables autour d'une RVA | stdout |
| `rva_owner.py`, `pe_info.py` | propriétaire d'une RVA, en-têtes PE | stdout |
| `init_calls.py`, `state_calls.py` | appels dans `Init`/`Awake` et les états FSM | stdout |
| `get_cctor.py`, `read_class.py`, `read_const.py`, `read_switch.py` | lecture ciblée de constantes/classes | stdout |

### 3.1 `disasm_flow.py`

Contient la liste des méthodes de la chaîne d'entrée en partie avec leur
adresse et une taille estimée. C'est le script à relancer après une mise à
jour du build retail : si une adresse ne résout plus, `find_group.py` donne la
nouvelle.

### 3.2 `find_group.py`

Grep linéaire sur `il2cpp.json` **prettifié** : il ne charge pas les 298 Mo en
mémoire. Chaque méthode tient sur 7 lignes, le script garde un tampon de 9
lignes et filtre sur `"group"`.

**Piège** : si `il2cpp.json` est re-minifié, le script ne trouve plus rien. Le
garder prettifié ou adapter le parseur.

### 3.3 `scan_callers_fast.py`

Scanne `.text` **et** `il2cpp` pour les `E8 rel32`. Il utilise
`names_index.tsv` pour nommer le propriétaire de chaque adresse.

**Piège** : le chemin de `GameAssembly.dll` est codé en dur
(`E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll`) et ne passe pas
par `paths.py`. Le corriger si l'installation change.

### 3.4 `names_index.tsv`

Table `adresse \t type \t méthode`, produite par `build_names_index.py`.
C'est la clé des annotations : sans elle, les scripts affichent des adresses
nues.

Format attendu par les scripts :

```
003DEDE00<TAB>RGameSingleton<TAB>RGameLoadingGameState.TransitionIn
```

L'adresse est en hexadécimal **sans** base ; le script ajoute `0x180000000`.

---

## 4. Inspection PE directe

Pour les exports et les imports, `pefile` suffit et évite d'ouvrir REA :

```python
import pefile
pe = pefile.PE(path, fast_load=True)
pe.parse_data_directories(directories=[
    pefile.DIRECTORY_ENTRY['IMAGE_DIRECTORY_ENTRY_EXPORT']])
for e in pe.DIRECTORY_ENTRY_EXPORT.symbols:
    print(e.name, hex(e.address))
```

C'est la méthode utilisée pour prouver que les sept exports de debug de
`Simulation.dll` partagent `0x136F0`. Un tableau d'exports ne prouve pas qu'une
fonction fait quelque chose : ici, l'égalité d'adresse prouve que **sept noms
pointent vers le même stub**.

---

## 5. Outils Unity / assets

| Script | Usage |
|---|---|
| `unity_prefab_tree.py` | arbre d'un prefab (GameObjects, composants, RectTransform) |
| `unity_rect_dump.py` | rects, ancres, tailles |
| `unity_ui_images.py` | images, sprites, couleurs |
| `_ui_visual_inventory.py` | inventaire visuel d'un écran |
| `inspect_bundle.py` | contenu d'un bundle AssetBundle |
| `unitypackage_extract.py` | extraction d'un `.unitypackage` |
| `_guid_lookup.py`, `_guid_meta_probe.py` | résolution GUID → `.meta` |
| `_parse_uiprefabtable.py` | table de prefabs UI |
| `material_inventory.py`, `material_props_by_shader.py` | matériaux et propriétés |
| `render_remap.py` | remappage des références HDRP retail → paquets 17.6 |
| `shader_remap.py`, `hdrp_material_fix.py`, `ugui_remap.py`, `tmp_shader_fix.py` | correctifs de rendu |

**Piège** : les scripts `unity_*` lisent le YAML **tel qu'exporté**. Les
`fileID` de prefab (`1709254077376921`) ne sont pas des identifiants de
GameObject : c'est la racine du prefab. Ne pas les utiliser comme clé de
recherche d'un objet.

**Piège** : un GUID d'`AssetReference` ne résout pas toujours vers un `.meta`.
Les scripts `_guid_lookup.py` renvoient alors vide ; cela ne prouve pas que
l'asset est absent, seulement qu'il est dans un groupe Addressables non extrait.

---

## 6. Replays

| Script | Usage |
|---|---|
| `export_replay.py <replay.rep> [-o sortie.json]` | convertit un `.rep` en JSON visuel pour Unity |
| `export_all_replays.py` | traite tous les replays |
| `dec_replay.py` | décode un replay brut |
| `replay_dump.py` | dump lisible |
| `dump_replay_inputs.py` | commandes d'entrée |
| `insp_replay.py`, `insp_replay_gc.py` | inspection ciblée |

`export_replay.py` importe `frontemu/replay_dec.py`. Il produit :

- masque de carte RLE (`0` vide, `2` sol) ;
- unités initiales (HQ, expansions) ;
- apparitions (`createEntity`) ;
- commandes (move, attack, hold, rally) ;
- stats par type d'unité ;
- noms via `Assets/UnitTable.asset`.

Sortie par défaut :
`Assets/App/Resources/Replays/sample_replay.json`.

**Limite** : le JSON décrit des **événements**, pas l'état simulé. Il permet un
replay visuel, pas de rejouer la simulation déterministe.

Pour le format `.rep`, l'auto-save, le chargement retail et le playback, voir
[10_replays.md](10_replays.md). Les lanceurs `lancer_replay.bat` et
`replay_patch.mjs` sont décrits dans
[`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md).

---

## 7. Données et protobuf

| Script | Usage |
|---|---|
| `extract_protos.py` … `extract_protos5.py` | extraction des `.proto` depuis les assemblies/managed |
| `proto_inventory.py`, `proto_catalog.py`, `show_proto.py` | inventaire et affichage |
| `dump_armies.py` | armées et alliances |
| `parse_unittable.py`, `list_unitdefs.py` | unités |
| `parse_inputactions.py` | actions d'entrée |
| `diff_gamedata.py`, `cmp_initial.py` | comparaison de `GameData` |
| `parse_aipt.py`, `hexdump_aipt.py`, `dump_aipt.py` | format AIPT |
| `extract_loc.py`, `loc_export.py` | localisation |

**Piège** : `GameData` est un protobuf **binaire**, pas du JSON. Comparer deux
parties avec `diff_gamedata.py`, pas à l'œil dans un éditeur.

---

## 8. Environnement et chemins

`serveur/analysis/paths.py` centralise les chemins :

| Variable | Défaut | Usage |
|---|---|---|
| `BA_GAME_ROOT` | `E:\Battle Aces (Beta)` | racine des installations |
| `BA_GAME` | `<root>\Battle Aces (Beta) - free` | build retail |
| `BA_LOCALLOW` | `%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces` | logs, replays |
| `BA_FRIDA_HOME` | `%TEMP%\opencode\frida-install` | Frida |

Vérifier l'état :

```powershell
cd serveur\analysis
python paths.py
```

**Piège PowerShell** : les chemins contiennent des espaces et des parenthèses.
Toujours quoter. Les heredocs PowerShell (`@' ... '@`) sont plus sûrs que
`python -c "..."` pour les scripts multi-lignes.

**Piège encodage** : `AllScripts.txt` et plusieurs dumps
`serveur/analysis/*.txt` sont en **UTF-16LE**. Les lire avec :

```powershell
[IO.File]::ReadAllText($path, [Text.Encoding]::Unicode)
```

ou `Get-Content` (qui détecte le BOM). Un `Get-Content -Encoding UTF8` donne des
caractères nuls et des faux négatifs.

---

## 9. Archiver sans détruire

Règle du dépôt : **ne jamais supprimer un outil**. S'il n'est plus utilisé :

1. le déplacer dans `serveur/analysis/_archive/AAAA-MM-JJ/` ;
2. laisser un `README.md` d'une ligne expliquant pourquoi ;
3. mettre à jour `OUTILS_FR.md` si le script y est référencé.

Les scripts `_*.py`, `find_*.py`, `tmp_*.py` sont des **sondes d'enquête** :
ils ont produit une preuve à un instant donné. Ils restent utiles comme
référence même s'ils ne sont plus maintenus.

Les sorties volumineuses (`disasm_flow.txt`, `il2cpp.json`, `names_index.tsv`)
ne doivent pas être régénérées à chaque test : elles sont la trace des preuves
citées dans les fiches.

---

## 10. Reproductibilité minimale

Pour vérifier une affirmation de cette documentation :

1. `python paths.py` → chemins valides ;
2. `python find_group.py <Type>` → adresse de la méthode ;
3. `python disasm_range.py <start> <end> --calls` → assembleur annoté ;
4. si besoin, ouvrir `GameAssembly.dll` dans REA et appeler
   `analyze_function` sur la même adresse ;
5. comparer avec l'asset ou le dump cité dans la fiche.

Si l'étape 2 échoue, `il2cpp.json` ou `names_index.tsv` est périmé : régénérer
avec Il2CppInspector et `build_names_index.py` avant de conclure.

Suite : [08_echecs_et_pieges.md](08_echecs_et_pieges.md).
