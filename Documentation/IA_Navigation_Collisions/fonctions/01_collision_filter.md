# `SystemCollisionFilter::Step` — préparer/filtrer les entités de collision

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x180179190` (`vtable[1]` ; ctor `0x180178020`)
**Signature** : `void Step(SystemCollisionFilter* self)` (`self` = `rcx`)
**Niveau** : prouvé (calls, pools, écriture de flag) + limite (sémantique exacte
des conditions)
**Appelée par** : le planificateur de systèmes, une fois par pas de simulation.
**Appelle** : `0x180178B00`, `0x180177D50`, `0x180177AE0`, `0x180177910`,
`0x180178070` (par paire).

---

## 1. Rôle

Construit la **liste des entités collisionnables** du tick, puis parcourt les
paires candidates pour :
1. garantir que chaque entité a un `CollisionFilterComponent` (`0xA6415C77`) ;
2. recalculer ses **drapeaux de filtre** selon ses autres composants ;
3. marquer les entités « collision actives » (bit `0x40` observé).

Ce n'est **pas** le test de contact cercle/cercle (il est dans
`0x18016EE20`, cf. [`../05_collisions.md`](../05_collisions.md) §5.2) :
ce système prépare les **filtres** que ce test consommera.

## 2. Entrées / sorties

| Élément | Sens |
|---|---|
| Pool `0x93E140FA` | vue « collisionnable » (liste source) |
| Pool `0x4FD5B184` | `PositionComponent` (présence requise) |
| Pool `0xA6415C77` | `CollisionFilterComponent` (lu/écrit) |
| Pools `0x5823025F`, `0x1D659654`, `0xA13523CA` | composants de condition (non nommés) |
| Écriture | `*flags \|= 0x40` sur le filtre |
| Sortie | liste de paires candidates (conteneur `0x180177D50`) |

## 3. Algorithme

```text
Step(self):
  # 1) construire la liste
  FUN_180178B00(self)
      - prend la vue 0x93E140FA et le pool 0x4FD5B184
      - parcourt le vecteur d'entités (4 octets/élément)
      - ignore les entités sentinelles (génération 0xFFF)
      - ne garde que celles présentes dans 0x93E140FA et 0x4FD5B184
      - construit la liste (begin/end) utilisée ensuite

  # 2) récupérer le conteneur de paires
  container = FUN_180177D50(self->registry, tmp)

  # 3) deux passes symétriques
  FUN_180177AE0(container, self)   # sens A
  FUN_180177910(container, self)   # sens B

  # chaque passe, pour chaque entité e :
  #   vérifie la présence de e dans 0x93E140FA et 0x4FD5B184
  #   FUN_180178070(container, e, compA, compB)
```

`FUN_180178070` (357 instructions) :

```text
FUN_180178070(container, entity, A, B):
  # garantit/obtient CollisionFilterComponent(entity)
  filter = FUN_1800BA7D0(registry, entity)
  if filter == null:
      storage = FUN_180145870(registry, 0xA6415C77)   # CollisionFilter
      FUN_18005F160(storage, entity)                    # emplace
      filter = ... ; *filter = 0                        # flags = 0

  # conditions (détail limite) : présence de 0x5823025F / 0x1D659654 /
  # 0xA13523CA, plus FUN_1800BA0C0 / FUN_180177330 / FUN_1801450D0
  if <conditions>:
      *filter |= 0x40                                  # marqueur observé
```

## 4. Effets de bord

- Crée un `CollisionFilterComponent` (flags `0`) pour les entités qui n'en ont
  pas.
- Positionne le bit `0x40` sur les filtres concernés.
- Alimente le conteneur de paires utilisé par la suite du pipeline.

## 5. Réimplémentation

```cpp
// à appeler une fois par pas, avant la détection de contacts
void SystemCollisionFilter::Step(Registry& reg) {
    std::vector<Entity> colliders;
    for (Entity e : view_of(reg, 0x93E140FA)) {       // vue collisionnable
        if (!reg.valid(e) || generation(e) == 0xFFF) continue;
        if (!reg.has<PositionComponent>(e)) continue;
        colliders.push_back(e);
    }

    for (Entity e : colliders) {
        CollisionFilterComponent& f = reg.get_or_emplace<CollisionFilterComponent>(e);
        // recalculer les drapeaux selon les composants de condition
        if (conditions(reg, e)) f.flags |= 0x40;
    }

    // paires candidates : produit cartésien filtré (ou broadphase)
    // (le test de masque réel est fait par le consommateur, cf. 05 §5.2)
}
```

**Point d'entrée pour étendre** : remplacer `conditions(...)` et la génération
des paires ; ne pas changer la convention de bits (`0x55C`, `0x80`, `0x40`) sans
mettre à jour `05_collisions.md`.

## 6. Pièges

- Ne pas confondre `CollisionFilterComponent` (`0xA6415C77`) et
  `CollisionComponent` (`0x6F37CC7D`).
- Le sentinelle de génération vaut `0xFFF` : une entité ainsi marquée doit être
  ignorée, pas traitée.
- Le bit `0x40` est un **marqueur interne** ; ne pas le réutiliser pour un autre
  sens.

## 7. Preuves

- `FUN_180179190` : appels `0x180178B00`, `0x180177D50`, `0x180177AE0`,
  `0x180177910` (décompilation).
- `FUN_180178B00` : pools `0x93E140FA` + `0x4FD5B184`, sentinelle `0xFFF`.
- `FUN_180178070` : hash `0xA6415C77`, écriture `|= 0x40`.
- Voir [`../../LEDGER/03_preuves_et_versions.md`](../../LEDGER/03_preuves_et_versions.md).