# `SystemHeight::Step` — résoudre la hauteur du terrain avant le pathfinding

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x1800E8580` (`vtable[1]`)
**Signature native** : `void Step(SystemHeight* self)`
**Niveau** : **prouvé** (orchestration, pools, deux passes) + **limite**
(labels `0xBBFF0DB`, `0x25467274`, `0x936F8F03`)
**Appelée par** : planificateur, **avant** `SystemPathValidation`.
**Appelle** : `0x1800E7920`, `0x1800E7C80`, `0x1800E7A50`, `0x1800E7EC0`,
`0x1800E76B0`, `0x1800378F0`.

---

## 1. Rôle

Projeter les entités sur le **terrain** : échantillonner la hauteur à leur
position, puis écrire la coordonnée verticale dans `PositionComponent`. Le
pathfinding travaille ensuite sur une carte 2D cohérente.

Deux passes :

1. **échantillonnage** : lire le fournisseur de hauteur (`0xBBFF0DB`) et créer
   une tâche de hauteur (`0x25467274`) ;
2. **application** : consommer la tâche et écrire la position verticale.

---

## 2. Cartographie

| Hash | Rôle |
|---|---|
| `0x4FD5B184` | `PositionComponent` (écrit) |
| `0xBBFF0DB` | fournisseur / échantillon de hauteur |
| `0x25467274` | tâche / résultat de hauteur (transitoire) |
| `0x936F8F03` | storage du composant de hauteur (0xB8, lazy) |
| `0x18004F350` | constructeur du storage `0x936F8F03` |

---

## 3. Orchestration (prouvée)

```text
Step(self):
  reg = self[0x10]

  # 0) purge des tâches de hauteur du tick précédent
  handle = FUN_1800E7920(reg, 0x25467274)
  FUN_1800378F0(handle)

  # 1) garantir le storage du composant de hauteur
  holder = reg.try_get_storage(0x936F8F03)
  if holder.processor == null:
      mem = alloc(0xB8)                       # FUN_180288A90
      zero(mem, 0xB8)                         # FUN_180342DE0
      processor = construct_height_storage(mem)  # FUN_18004F350
      holder.processor = processor
      processor.vtable[0x50] -> onConstruct / onUpdate / onDestroy

  # 2) passe 1 : Position + fournisseur de hauteur
  position = reg.pool(0x4FD5B184)             # FUN_18001F280
  provider = reg.pool(0xBBFF0DB)              # FUN_1800E76B0
  v1 = min(position, provider)
  if provider == v1: FUN_1800E7C80(v1, self, 0)   # échantillonne
  if position == v1: FUN_1800E7A50(v1, self, 0)   # échantillonne

  # 3) paramètres de monde / grille
  FUN_1802A0D30(reg, params)

  # 4) passe 2 : Position + tâche de hauteur
  handle = FUN_1800E7920(reg, 0x25467274)
  position = reg.pool(0x4FD5B184)
  v2 = min(handle, position)
  FUN_1800E7EC0(v2, params, 0)                # applique la hauteur
```

---

## 4. Détail des sous-fonctions

| Fonction | Rôle | Preuve |
|---|---|---|
| `0x1800E7920` | récupère (ou crée) le handle du pool de tâches | appelle `FUN_1800236E0` + `FUN_180288A90(0xB8)` |
| `0x1800E7C80` | échantillonne et `emplace` `0x25467274` | `FUN_18002E1F0` + `FUN_18003EB90` |
| `0x1800E7A50` | variante d'échantillonnage (même sortie) | idem |
| `0x1800E7EC0` | applique la hauteur à la position | appelle `FUN_1800E7640` |
| `0x1800E76B0` | accès au fournisseur `0xBBFF0DB` | hash |

---

## 5. Réimplémentation propre

```cpp
void SystemHeight::Step(Registry& reg, const Terrain& terrain) {
    // 1) échantillonnage
    for (Entity e : reg.view<PositionComponent, HeightProvider>()) {
        auto& p = reg.get<PositionComponent>(e);
        auto& h = reg.get<HeightProvider>(e);
        float y = terrain.sample(p.current.x, p.current.z);
        reg.get_or_emplace<HeightResult>(e).value = y;
    }

    // 2) application
    for (Entity e : reg.view<PositionComponent, HeightResult>()) {
        auto& p = reg.get<PositionComponent>(e);
        p.current.y = reg.get<HeightResult>(e).value;
        reg.remove<HeightResult>(e);          // transitoire
    }
}
```

**Points d'entrée** : `terrain.sample`, `HeightResult` (transitoire). Si votre
monde est plat, ce système peut être un no-op (`y = 0`).

---

## 6. Pièges

1. **`0x25467274` est transitoire** : il est purgé au début du tick suivant.
   Ne pas le persister.
2. **Ne pas écrire la hauteur dans `SystemPositionUpdate`** : l'ordre
   `Height → … → PositionUpdate` garantit que la position vient du terrain.
3. **Le storage `0x936F8F03` fait `0xB8` octets** : c'est un storage EnTT, pas
   un composant par entité.
4. **Deux variantes d'échantillonnage** (`0x1800E7C80`, `0x1800E7A50`) : elles
   produisent le même type de sortie ; les deux sont nécessaires selon
   l'archétype.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Purge `0x25467274` en tête | `FUN_1800E7920` + `FUN_1800378F0` |
| Storage `0x936F8F03` 0xB8 | `FUN_1800236E0` + `FUN_180288A90(0xb8)` + `FUN_18004F350` |
| Pools `0x4FD5B184` / `0xBBFF0DB` | `FUN_18001F280` / `FUN_1800E76B0` |
| Deux passes | séquence de `0x1800E8580` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  1800E8580 0x300
```