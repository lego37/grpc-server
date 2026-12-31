# `SystemAreaModifier::Step` — appliquer les modificateurs de zone

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x1801435F0` (`vtable[1]`)
**Signature native** : `void Step(SystemAreaModifier* self)`
**Niveau** : **prouvé** (orchestration, type `AreaModifierComponent`, hash)
**Appelée par** : sous-monde de `SystemPathing`, une fois par pas.
**Appelle** : `0x180142FD0` (constructeur du storage), `0x180143420` (comptage),
`0x180020AD0` / `0x1800251B0` / `0x1800250D0` (callbacks de cycle de vie).

---

## 1. Rôle

Appliquer les **modificateurs de zone** (vitesse, dégâts, buffs, debuffs) aux
entités qui se trouvent dans une zone active. Le système ne calcule pas les
effets : il garantit que le **storage** `AreaModifierComponent` existe, puis
délègue l'application au callback du système.

Type prouvé par RTTI :

```text
struct Uncapped::AreaModifierComponent
hash EnTT = 0x6AB9A5A9
storage   = entt::sigh_storage_mixin<entt::basic_storage<...>>
```

---

## 2. Cartographie

| Élément | Rôle |
|---|---|
| `0x5823025F` | vue/pool des zones ou des entités à modifier |
| `0x6AB9A5A9` | `AreaModifierComponent` (hash prouvé) |
| `0x180142FD0` | constructeur du storage EnTT du composant |
| `0x180143420` | parcourt la vue, retourne le nombre d'entités valides |
| `0x180088BC0` | test d'appartenance / accès composant |
| `self[0x10]` | callback métier (vtable `+0x20`) |

---

## 3. Orchestration (prouvée)

```text
Step(self):
  reg = self.registry
  view = reg.pool(0x5823025F)

  # 1) storage du composant AreaModifierComponent
  holder = reg.try_get_storage(0x6AB9A5A9)
  if holder.processor == null:
      mem = alloc(0xB8)                     # FUN_180288A90
      zero(mem, 0xB8)                       # FUN_180342DE0
      processor = construct_AreaModifierStorage(mem)   # FUN_180142FD0
      holder.processor = processor
      # cycle de vie : vtable[0x50] avec callbacks
      processor.vtable[0x50] -> onConstruct / onUpdate / onDestroy

  # 2) compter les entités concernées
  count = iterate(view, predicate_has_component)       # FUN_180143420
  if count != 0:
      self[0x10]->vtable[0x20]()            # application métier
```

`FUN_180143420` ignore les handles sentinelles (`génération == 0xFFF`) et
s'arrête dès qu'un composant est invalide.

---

## 4. Sémantique de l'application (limite)

Le callback `self[0x10]->vtable[0x20]` applique, pour chaque entité dans une
zone :

```text
for zone in active_zones:
    for e in entities_inside(zone):
        m = get_or_emplace(AreaModifierComponent, e)
        m.speed_mul  *= zone.speed_mul
        m.damage_mul *= zone.damage_mul
        m.flags      |= zone.flags
```

Le système ne fait que garantir le storage et déclencher l'application ; la
liste exacte des champs dépend du type `AreaModifierComponent`, non exposé
octet par octet.

---

## 5. Réimplémentation propre

```cpp
struct AreaModifierComponent {
    float speedMul  = 1.0f;
    float damageMul = 1.0f;
    uint32_t flags  = 0;
};

void SystemAreaModifier::Step(Registry& reg) {
    auto zones = reg.view<AreaZone>();
    if (zones.empty()) return;

    for (Entity z : zones) {
        const AreaZone& zone = reg.get<AreaZone>(z);
        for (Entity e : entitiesInRadius(reg, zone.center, zone.radius)) {
            auto& m = reg.get_or_emplace<AreaModifierComponent>(e);
            m.speedMul  *= zone.speedMul;
            m.damageMul *= zone.damageMul;
            m.flags     |= zone.flags;
        }
    }
}
```

**Points d'entrée** : `AreaZone`, `entitiesInRadius`, la composition des
modificateurs (`*=`, `|=`). Remplacer le callback natif par cette boucle.

---

## 6. Pièges

1. **Le système ne crée pas les zones** : il lit `0x5823025F`. Sans zone, il ne
   fait rien (et n'alloue pas le storage).
2. **L'allocation `0xB8` est un storage EnTT**, pas un composant par entité. Ne
   pas allouer `0xB8` par unité.
3. **`0x6AB9A5A9` = `AreaModifierComponent`** ; ne pas le confondre avec
   `CollisionFilterComponent` (`0xA6415C77`).
4. **Appliquer deux fois par tick double les multiplicateurs** : le système
   s'exécute une fois par pas ; ne pas le rappeler dans un autre système.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| RTTI `Uncapped::AreaModifierComponent`, hash `0x6AB9A5A9` | chaîne + `_DAT_18045aa04 = 0x6ab9a5a9` dans `0x180142FD0` |
| Storage EnTT `sigh_storage_mixin` | vtable écrite par le constructeur |
| Comptage + callback si non nul | `0x180143420` puis `vtable[0x20]` |
| Allocation `0xB8` | `FUN_180288A90(0xb8)` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  1801435F0 0x200
```