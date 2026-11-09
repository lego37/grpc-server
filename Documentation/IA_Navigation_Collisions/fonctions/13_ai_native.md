# IA native (`aiprogram.dll`) — comportement des fonctions

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**But** : décrire ce que fait réellement chaque fonction exportée et chaque
système IA, pour pouvoir réécrire l'IA ou l'interfacer sans deviner.

**Identité** : `aiprogram.dll`, build `37822`, SHA-256
`14B504D4946FE60D0D62E1E8B8A641B4C1BBD07277D1BBCA09E0151512FF19CA`.
Base `0x180000000`.
**Niveau** : **prouvé** (signatures, boucle, ordre, appels) + **limite**
(sémantique interne des systèmes flous, détaillée dans
[`../02_moteur_fuzzy.md`](../02_moteur_fuzzy.md)).

---

## 1. Les exports

| Export | VA | Signature | Rôle |
|---|---|---:|---|
| `AIInit` | `0x18000DBE0` | `int AIInit()` | initialise les tables globales |
| `AICreateWorld` | `0x18000D140` | `int AICreateWorld(ref IntPtr buffer, uint size, ref ulong handle, in IntPtr mapFrame, uint mapFrameSize)` | alloue le monde IA (`0x23B48`), copie le `MapFrame`, rend un buffer sérialisé |
| `AIDestroyWorld` | `0x18000D810` | `int AIDestroyWorld(ulong handle)` | détruit le monde |
| `AIUpdateSimFrame` | `0x180053530` | `int AIUpdateSimFrame(ulong world, uint armyId, in IntPtr buf, uint size)` | pousse une observation `SimFrame` |
| `AIStep` | `0x1800504D0` | `int AIStep(ulong world, int gameTimeMS)` | exécute les 7 systèmes |
| `GetAIInputAction` | `0x18000D5A0` | `int GetAIInputAction(ulong world, uint armyId, in IntPtr buf, uint size)` | sérialise les commandes produites |
| `AIUpdateRule` | `0x180051640` | `int AIUpdateRule(ulong world, uint armyId, in IntPtr buf, uint size)` | remplace les règles à chaud |

---

## 2. `AIStep` — la boucle (prouvée)

```text
AIStep(world, gameTimeMS):
  # 1) convertir les millisecondes en ticks internes
  ticks = gameTimeMS * world[0x22968]
  world[0x22960] = ticks

  # 2) parcourir le vecteur de systèmes
  for i in 0 .. (world[0x22978] - world[0x22970]) / 8:
      sys = world[0x22970][i]
      sys->vtable[1]()        # = Step
```

- Le facteur d'échelle est à `world + 0x22968`.
- Le temps courant est stocké à `world + 0x22960`.
- Le vecteur de systèmes est à `world + 0x22970` (begin) / `+0x22978` (end).
- Chaque système est un objet avec une vtable ; **slot 1 = `Step`**.

**Réimplémentation** :

```cpp
void AIStep(AIWorld& w, int gameTimeMS) {
    w.ticks = gameTimeMS * w.tickScale;
    for (ISystem* s : w.systems) s->Step();
}
```

---

## 3. Ordre et rôle des 7 systèmes

| # | Système | Taille | `Step` | Rôle (comportement) |
|---:|---|---:|---|---|
| 1 | `SystemCalculateIntel` | `0x28` | `0x1800D21A0` | digère le `SimFrame` : met à jour les composants miroirs (position, santé, type, armée, menaces, groupes). C'est la **couche perception**. |
| 2 | `SystemFuzzyInput` | `0x40` | `0x18007EED0` | calcule les **valeurs floues** de tous les inputs (`HQFuzzyInput`, `UnitGroupInput`, `TacticalGroupInput`) à partir de l'intel. |
| 3 | `SystemDefuzzify` | `0x18` | `0x18007C0E0` | agrège les règles et produit les **sorties crisp** (poids, décisions, seuils). |
| 4 | `SystemIssueCommand` | `0x40` | `0x18009DC80` | transforme les décisions en **`SimCommand`** (construire, attaquer, défendre, recall, aptitude). |
| 5 | `SystemTacticalGroup` | `0x70` | `0x1800C6120` | gère les groupes tactiques : formation, engage/retreat, harass, défense, composition. |
| 6 | `SystemEmote` | `0x28` | `0x1800CF610` | emotes contextuelles (rage quit, recall, défense). |
| 7 | `SystemCreateDebugView` | `0x28` | `0x1800AA390` | vue debug (labels, cercles, lignes) ; **sans effet sur la simulation**. |

L'ordre est **prouvé** par la boucle de construction `0x18007A410` →
`0x18007A668` (voir [`../01_architecture_ia.md`](../01_architecture_ia.md) §4.2).

---

## 4. Flux de données

```text
SimFrame (flatbuffer, poussé par AIUpdateSimFrame)
   │
   ▼
SystemCalculateIntel            # positions, santés, menaces, groupes
   │  (composants miroirs)
   ▼
SystemFuzzyInput                # valeurs floues (trapèzes)
   │
   ▼
SystemDefuzzify                 # sorties crisp (poids / décisions)
   │
   ▼
SystemIssueCommand              # SimCommand (flatbuffer)
   │
   ├──► SystemTacticalGroup      # cohésion de groupe
   ├──► SystemEmote              # emotes
   └──► SystemCreateDebugView    # debug (ignoré en prod)

GetAIInputAction(world, armyId)  # sérialise les SimCommand de l'armée
   │
   ▼
Simulation.dll : SimProcessMsg / InputActionQueue
```

---

## 5. `GetAIInputAction` (prouvé)

```text
GetAIInputAction(world, armyId, buf, size):
  slot = world + 0x238C8 + (armyId & 0xffffffff) * 0x30
  count = slot->vtable[0x40]()          # nombre de commandes en attente
  if size < count:
      # buffer trop petit : écrit un message d'erreur / retourne
      ...
  serialize(slot, buf, size)            # flatbuffer InputAction
  return count
```

- Chaque armée a un **slot de `0x30` octets** à `world + 0x238C8 + id*0x30`.
- `vtable[0x40]` retourne le nombre d'actions.
- Les actions sont sérialisées en **flatbuffer** (pas protobuf) puis lues par
  `AIUpdateSimData` côté `Simulation.dll`.

**Piège** : `GetAIInputAction` **crashe hors partie** (monde IA non initialisé).
Ne l'appeler qu'après `AICreateWorld` + au moins un `AIStep`.

---

## 6. Réimplémentation propre (squelette)

```cpp
struct ISystem { virtual void Step() = 0; };

struct AIWorld {
    std::vector<ISystem*> systems;
    int64_t ticks = 0;
    int tickScale = 1;
    std::array<ArmySlot, 8> armies;   // +0x238C8, stride 0x30
};

int AIStep(AIWorld& w, int gameTimeMS) {
    w.ticks = gameTimeMS * w.tickScale;
    for (auto* s : w.systems) s->Step();
    return 0;
}

int GetAIInputAction(AIWorld& w, uint32_t armyId, void* buf, uint32_t size) {
    ArmySlot& slot = w.armies[armyId];
    uint32_t n = slot.pendingCount();
    if (size < n) return -1;
    return slot.serialize(buf, size);
}
```

**Points d'entrée** : `ISystem::Step` (ajouter un système = l'insérer dans
`systems`), `ArmySlot::serialize` (format des commandes).

---

## 7. Ce qu'il faut retenir pour écrire du code

1. **Ne pas chercher la logique floue dans `fuzzylogicai.dll`** : elle n'est pas
   chargée en partie. Tout est dans `aiprogram.dll`.
2. **Le monde IA est un ECS séparé** (`0x23B48` octets) : il ne partage pas les
   composants de `Simulation.dll`.
3. **La communication est unidirectionnelle** : `AIUpdateSimFrame` (entrée
   observation) → `GetAIInputAction` (sortie commandes).
4. **`SystemCreateDebugView` est isolable** : on peut le retirer sans changer
   la simulation.
5. **Le déterminisme** dépend de l'ordre des 7 systèmes et de
   `world[0x22968]` ; ne pas les réordonner.

---

## 8. Preuves

| Affirmation | Preuve |
|---|---|
| Boucle AIStep, vecteur `+0x22970`, ticks `+0x22968` | décompilation `0x1800504D0` |
| 7 systèmes et ordre | `0x18007A410`–`0x18007A668` (doc `01`) |
| Slot armée `0x30` à `+0x238C8` | `0x18004A3C0` |
| Exports et signatures | table d'exports + `01_architecture_ia.md` §3 |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\aiprogram.dll" `
  1800504D0 0x120
```