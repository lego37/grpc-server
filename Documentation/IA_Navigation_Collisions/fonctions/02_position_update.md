# `SystemPositionUpdate::Step` — écrire les positions finales du tick

**Adresse** : `0x18018E270` (`vtable[1]` ; ctor `0x18018C8C0`)
**Signature** : `void Step(SystemPositionUpdate* self, JobContext* ctx)`
**Niveau** : prouvé (orchestration, tâches, pools) + inféré (rôle exact de
chaque sous-fonction)
**Appelée par** : planificateur de systèmes, une fois par pas.
**Appelle** : `0x18018BC00`, `0x18018BDD0`, `0x18018A2F0`, `0x18018AA90`,
`0x18018B040`, `0x18018B390`, `0x18018B6D0`, `0x18018E010`.

---

## 1. Rôle

**Dernière étape du mouvement** : appliquer au `PositionComponent` le résultat
des systèmes précédents (vitesse, steering, collisions), puis publier l'état
final. Le `Step` est un **orchestrateur de tâches** : il découpe le travail par
catégorie de composants, soumet des graphes (`FUN_180291B10`) et attend
(`FUN_180291C00`).

## 2. Entrées / sorties

| Élément | Sens |
|---|---|
| `self+0x10` (via `FUN_180056A40`, `0xCE07BCE`) | vue/registre de travail |
| `0x43AA0C09` (`FUN_18017B850`) | vue « entités à mettre à jour » |
| `0xC4B5443F` (`FUN_180145260`) | vue secondaire |
| `0x41D88184` (`FUN_18004CF10`) | vue secondaire |
| `0x4FD5B184` | `PositionComponent` (écrit) |
| `0xFC9BDF18` | `VelocityComponent` (lu) |
| `0xFB2A2048`, `0x2E6DBF31` | composants de mouvement (non nommés) |
| `0x50BA40A0` (`FUN_1800D0C20`) | état/événement post-mise à jour |

## 3. Algorithme

```text
Step(self, ctx):
  # 1) préparer les vues
  A = FUN_180056A40(self[1], 0xCE07BCE)
  B = FUN_18017B850(self[1], 0x43AA0C09)
  C = FUN_180145260(self[1], 0xC4B5443F)
  D = FUN_18004CF10(self[1], 0x41D88184)

  # 2) passe principale
  FUN_18018BC00(...)        # parcourt la liste ; pour les entités sans les
                            # composants attendus -> FUN_18018CD00 (nettoyage)

  # 3) passe par catégories (6 sous-fonctions, selon la présence des
  #    composants ; chacune traite un sous-ensemble d'entités)
  FUN_18018BDD0(...)        # catégorie 1
  FUN_18018A2F0(...)        # catégorie 2
  FUN_18018AA90(...)        # catégorie 3
  FUN_18018B040(...)        # catégorie 4
  FUN_18018B390(...)        # catégorie 5
  FUN_18018B6D0(...)        # catégorie 6

  # 4) soumettre deux graphes de tâches et attendre
  self[4] = 0 ; self[0xD] = 0
  FUN_180291B10(self[3], self + 5)
  FUN_180291B10(self[3], self + 0xE)
  while (!self[4] || !self[0xD]) FUN_180291C00(self[3])

  # 5) fin : libérer la vue 0x50BA40A0 et publier
  FUN_1800D0C20(self[1], 0x50BA40A0)
  FUN_18018E010(self)
```

## 4. Effets de bord

- Écrit `PositionComponent` (et éventuellement l'orientation).
- Libère/consomme la vue `0x50BA40A0`.
- Publie l'état final pour les systèmes suivants (HUD/collision suivante).

## 5. Réimplémentation (contrat)

```cpp
void SystemPositionUpdate::Step(Registry& reg, float dt) {
    // 1) pour chaque entité mobile :
    for (Entity e : view(reg, 0x43AA0C09)) {
        if (!reg.has<PositionComponent>(e)) continue;
        auto& p = reg.get<PositionComponent>(e);

        // 2) intégration : position += vitesse * dt (+ corrections steering)
        if (reg.has<VelocityComponent>(e))
            p += reg.get<VelocityComponent>(e).linear * dt;

        // 3) appliquer les corrections de collision/steering déjà calculées
        //    (CollidedComponent / intentions de mouvement)

        // 4) écrire la position finale et marquer l'entité mise à jour
    }
    publish(0x50BA40A0);
}
```

> La **formule exacte** de chaque catégorie est dans les 6 sous-fonctions
> (`0x18018BDD0`, `0x18018A2F0`, `0x18018AA90`, `0x18018B040`, `0x18018B390`,
> `0x18018B6D0`) : elles vérifient la présence de composants et appliquent des
> deltas. Les décoder une par une est la prochaine étape de cette fiche.

## 6. Pièges

- Le `Step` ne fait **pas** le calcul : c'est un ordonnanceur ; chercher les
  maths dans les sous-fonctions.
- L'ordre des 6 catégories est significatif (une entité ne doit être traitée que
  par une seule).
- Les entités sans les composants attendus passent par `FUN_18018CD00`
  (nettoyage), pas par l'intégration.

## 7. Preuves

- `FUN_18018E270` : appels, constantes de vues, soumission/attente.
- `FUN_18018BC00` : boucle sur le vecteur d'entités, sentinelle, filtrage des
  composants, appel `FUN_18018CD00`.
- Voir [`../../LEDGER/03_preuves_et_versions.md`](../../LEDGER/03_preuves_et_versions.md).