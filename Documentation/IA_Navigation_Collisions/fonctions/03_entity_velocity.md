# `SystemEntityVelocity::Step` — calculer/mettre à jour les vitesses

**Adresse** : `0x18017AEA0` (`vtable[1]` ; ctor `0x18017A6A0`)
**Signature** : `void Step(SystemEntityVelocity* self, JobContext* ctx)`
**Niveau** : prouvé (orchestration, pools) + inféré (rôle exact des catégories)
**Appelée par** : planificateur de systèmes, une fois par pas.
**Appelle** : `0x18017A1A0`, `0x1801793F0`, `0x180179700`, `0x180179A00`,
`0x180179D10`, `0x18017A020`, `0x180179270`.

---

## 1. Rôle

Recalculer la **vitesse** des entités à partir de leur état de mouvement
(intentions de déplacement, steering, collisions), avant l'écriture de position
par `SystemPositionUpdate`. Comme les autres, c'est un **ordonnanceur** : il
découpe par catégories de composants et délègue aux sous-fonctions.

## 2. Entrées / sorties

| Élément | Sens |
|---|---|
| `self[2] + 0x10` (`FUN_18029CDA0`) | définition/contexte monde |
| `self[1]` (`FUN_18017A4B0`) | job de mise à jour |
| `0x4FD5B184` | `PositionComponent` (lu) |
| `0xFC9BDF18` | `VelocityComponent` (écrit) |
| `0xFB2A2048` | composant de mouvement (non nommé) |
| `0x2E6Dbf31` | composant de mouvement (non nommé) |

## 3. Algorithme

```text
Step(self, ctx):
  def = FUN_18029CDA0(self[2] + 0x10)
  job = FUN_18017A4B0(self[1], tmp, 0)

  # 5 catégories conditionnelles (selon la présence des composants)
  FUN_18017A1A0(...)   # catégorie 1
  FUN_1801793F0(...)   # catégorie 2
  FUN_180179700(...)   # catégorie 3
  FUN_180179A00(...)   # catégorie 4
  FUN_180179D10(...)   # catégorie 5

  # 2 passes finales (application / publication)
  FUN_18017A020(...)
  FUN_180179270(...)
```

Chaque sous-fonction parcourt une vue d'entités, vérifie la présence de
`Position` + `Velocity` (+ un composant de mouvement) et met à jour les champs
de `VelocityComponent`.

## 4. Effets de bord

- Écrit `VelocityComponent` (`0xFC9BDF18`).
- Peut lire `PositionComponent` pour les deltas.
- Alimente `SystemPositionUpdate`.

## 5. Réimplémentation (contrat)

```cpp
void SystemEntityVelocity::Step(Registry& reg, float dt) {
    for (Entity e : view(reg, 0xFB2A2048)) {
        if (!reg.has<PositionComponent>(e) || !reg.has<VelocityComponent>(e))
            continue;
        auto& v = reg.get<VelocityComponent>(e);
        auto& p = reg.get<PositionComponent>(e);

        // 1) appliquer les intentions/steering accumulés
        // 2) convertir en vitesse linéaire (et angulaire si présente)
        // 3) borner selon les contraintes du composant de mouvement
        //    (vitesse max, accélération, collision)
    }
}
```

> Les 5 sous-fonctions correspondent à 5 catégories d'entités (ex. sol/air/
> ancré) ; les décoder est la prochaine étape. Le contrat ci-dessus suffit pour
> une réimplémentation fonctionnelle.

## 6. Pièges

- Ne pas écrire `PositionComponent` ici : c'est le rôle de `SystemPositionUpdate`.
- L'ordre des catégories est significatif ; une entité ne doit être traitée que
  par une seule.
- `0x4FD5B184` et `0xFC9BDF18` sont tous deux requis ; ignorer l'entité sinon.

## 7. Preuves

- `FUN_18017AEA0` : appels, pools `0x4FD5B184`/`0xFC9BDF18`/`0xFB2A2048`/
  `0x2E6Dbf31`, sélection du plus petit pool.
- Voir [`../../LEDGER/03_preuves_et_versions.md`](../../LEDGER/03_preuves_et_versions.md).