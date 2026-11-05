# 12 — Exports de `Simulation.dll` : comportement réel

**But** : décrire ce que fait chaque export natif (pas seulement sa signature),
pour pouvoir l'appeler, le remplacer ou l'interfacer.

**Identité** : `Simulation.dll`, build `37822`, SHA-256
`107BB83DC416A16492277392C50104660E34C48911345AE2E0D5AFE3929A07FB`.
Base `0x180000000`.
**Niveau** : **prouvé** (décompilation du corps réel derrière le wrapper).

---

## 1. Structure commune des exports

Chaque export est un **wrapper mince** :

```text
Export(args):
  lambda = { captures: adresses des args }
  return Trampoline(&lambda)          # FUN_18028D750
```

`FUN_18028D750` appelle `lambda->vtable[2]()` (slot `+0x10`). Le corps réel est
donc la fonction `operator()` de la lambda, pas le wrapper. Les VAs ci-dessous
donnent le **corps réel** (slot 2 de la vtable de la lambda).

| Export | Wrapper | Corps réel |
|---|---:|---:|
| `SimInit` | `0x180013EA0` | `0x180010330` |
| `SimCreateWorld` | `0x180013770` | `0x18000FF30` → `0x18000EF80` |
| `SimDestroyWorld` | `0x180013890` | `0x18000FF50` → `0x18000F420` |
| `SimStep` | `0x180014180` | `0x1800105F0` |
| `SimProcessMsg` | `0x180013FD0` | `0x1800104B0` |
| `SimGetMapFrame` | `0x180013BB0` | `0x180010150` |
| `SimGetMapFrameSize` | `0x180013C40` | `0x1800101B0` |
| `SimGetSimFrameBuffer` | `0x180013CD0` | `0x180010210` |

---

## 2. `SimInit(bool profilingEnabled)` → `int`

```text
SimInit(profiling):
  logging_init()                         # FUN_18028D9C0
  install_crash_handler(0xB, ...)        # FUN_180352CA4
  log("Init started... ProfilingEnabled: ", profiling)
  destroy_global(DAT_18045E0C8)          # ancien objet 0x78
  DAT_18045E0C8 = construct_global()     # FUN_18028DCD0, objet 0x78
  log("Initialized successfully")
  return 0
```

**Rôle** : initialiser le runtime natif une seule fois par processus
(logging, handler de crash, objet global de simulation).
**Point d'entrée** : à appeler avant tout `SimCreateWorld`.

---

## 3. `SimCreateWorld(const char* gameData, uint size, ulong* handle)` → `int`

```text
SimCreateWorld(buf, size, outHandle):
  log("Creating a new world")
  if *outHandle == 0: log(" Invalid handle"); return 2

  world = alloc(0x22C68)                 # FUN_180288A90
  world = construct_world(world)         # FUN_1800270A0

  gameData = GameData{}                  # game_pb::GameData::vftable
  ok = gameData.ParseFromArray(buf, size)     # FUN_1802A5180
  if ok:
      map = build_map_data(gameData)          # local_f8
      log("Creating world")
      rc = initialize_world(world, gameData, map)   # FUN_180033120
      if rc == 0:
          log("New world N created")
      else:
          log("World initialization failed")
          destroy(world); world = null
  *outHandle = world
  return 0
```

**Points prouvés** :

- désérialisation **protobuf `GamePb.GameData`** depuis `buf` (taille `size`) ;
- allocation du monde `0x22C68` et constructeur `0x1800270A0` ;
- `FUN_180033120` construit le `MapData` dérivé de `GameData` et initialise le
  monde ;
- **aucun `SimInit` implicite** : il doit avoir été appelé avant ;
- logs exacts : `Creating a new world`, `Creating world`, `New world N created`,
  `World initialization failed`.

**Réimplémentation** :

```cpp
int SimCreateWorld(const char* gameData, uint32_t size, uint64_t* handle) {
    if (!handle) return 2;
    auto* w = construct_world(alloc_world());
    GamePb::GameData gd;
    if (gd.ParseFromArray(gameData, size)) {
        MapData map = build_map_data(gd);
        if (initialize_world(w, gd, map) != 0) { destroy(w); w = nullptr; }
    }
    *handle = reinterpret_cast<uint64_t>(w);
    return 0;
}
```

---

## 4. `SimDestroyWorld(ulong handle)` → `int`

```text
SimDestroyWorld(handle):
  destroy_world(&handle)     # FUN_18000F420
  return 0
```

Détruit le monde et libère ses buffers. À appeler une fois par monde.

---

## 5. `SimStep(ulong world, uint ticks, int* outFrame)` → `int`

```text
SimStep(world, ticks, outFrame):
  if world == null: log("Invalid world handle"); return 2
  for i in 0 .. ticks:
      simulation_tick(world)             # FUN_180034610 (41 systèmes)
  frame = to_int(current_time(world))    # FUN_180032920 + to_int
  *outFrame = frame
  return 0
```

**Rôle** : avancer la simulation de `ticks` pas (`dt = 0.025 s`) et rendre le
numéro de frame courant. C'est le **seul point d'avancement** ; le client
l'appelle depuis `Simulation.StartSimThread`.

---

## 6. `SimProcessMsg(ulong world, const char* buf, uint size)` → `int`

```text
SimProcessMsg(world, buf, size):
  if world == null: log("Invalid world handle"); return 2
  return enqueue_input_actions(world, buf, size)     # FUN_1800342B0
```

Désérialise les `InputAction` (protobuf) et les ajoute à la file d'entrée du
monde. C'est le **canal client → simulation**.

---

## 7. `SimGetMapFrame(ulong world, uchar* out)` → `int`

```text
SimGetMapFrame(world, out):
  if world == null: log(" World is null"); return 2
  map = current_map()                     # FUN_180032880
  serialize_map_frame(map, out)           # FUN_180016200 (flatbuffer)
  return 0
```

Écrit le **`MapFrame` flatbuffer** (carte pour l'IA / le client) dans `out`.
La taille doit être connue via `SimGetMapFrameSize`.

---

## 8. `SimGetMapFrameSize(ulong world, int* outSize)` → `int`

```text
SimGetMapFrameSize(world, outSize):
  if world == null: log(" World is null"); return 2
  map = current_map()
  *outSize = map_frame_size(map)          # FUN_180016B60
  return 0
```

---

## 9. `SimGetSimFrameBuffer(ulong world, uchar* out)` → `int`

```text
SimGetSimFrameBuffer(world, out):
  if world == null: log(" World is null"); return 2
  serialize_sim_frame(world, out)         # FUN_18002F3C0
  return 0
```

Écrit l'**observation `SimFrame`** (positions, santé, etc.) destinée à
`aiprogram.dll` (`AIUpdateSimFrame`).

---

## 10. Séquence d'appel recommandée

```text
SimInit(profiling)
  ↓
SimCreateWorld(gameData, size, &world)
  ↓
boucle :
  SimProcessMsg(world, inputBuf, inputSize)
  SimStep(world, 1, &frame)
  SimGetSimFrameBuffer(world, frameBuf)   # → IA
  SimGetMapFrameSize(world, &mapSize)
  SimGetMapFrame(world, mapBuf)           # → IA / client
  ↓
SimDestroyWorld(world)
```

---

## 11. Pièges

1. **Le wrapper n'est pas le corps** : décompiler le wrapper seul donne une
   lambda vide. Utiliser la vtable (`slot 2`) ou les VAs « corps réel » ci-dessus.
2. **`SimInit` est obligatoire** avant `SimCreateWorld` ; il n'est pas appelé
   implicitement.
3. **`SimCreateWorld` ne valide pas le `GameData`** au-delà du parse : un
   `GameData` partiel peut produire un monde invalide (`World initialization
   failed`).
4. **`SimGetMapFrame` exige un buffer de la taille rendue par
   `SimGetMapFrameSize`** : pas de realloc côté natif.
5. **`SimStep` prend un nombre de ticks**, pas un `dt` ; `dt = 0.025 s` est
   interne.

---

## 12. Preuves

| Affirmation | Preuve |
|---|---|
| Trampoline `lambda->vtable[2]` | `FUN_18028D750` |
| Vtables des lambdas | disassemblage des wrappers (`lea rax,[rip+...]`) |
| Corps `SimCreateWorld` | `0x18000EF80` (parse `GameData`, alloc `0x22C68`, `0x180033120`) |
| Corps `SimStep` | `0x1800105F0` (`FUN_180034610`, frame) |
| Logs | chaînes dans `0x18000EF80` / `0x1800105F0` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  18000EF80 0x220
```