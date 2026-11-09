# `SystemAttackSurround::Step` — répartir les attaquants autour d'une cible

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x18015B290` (`vtable[1]`)
**Signature native** : `void Step(SystemAttackSurround* self, JobContext* ctx)`
**Niveau** : **prouvé** (orchestration, pools, deux dispatcheurs) + **limite**
(labels de `0x6A658B3C`, `0x350FC0AA`, `0x8258C94E`)
**Appelée par** : sous-monde de `SystemPathing`, après le steering.
**Appelle** : `0x180157E80`, `0x180159AF0`, `0x18015B680`, puis 16 fonctions de
catégorie (8 + 8).

---

## 1. Rôle

Quand plusieurs unités attaquent la même cible, ce système leur attribue des
**places autour de la cible** (slots angulaires) pour éviter qu'elles ne
s'empilent. Il produit une position de surround par attaquant, consommée par le
steering et la vitesse.

C'est un système en **deux passes** :

1. **pré-calcul** : lire les cibles, les attaquants, le rayon de la cible ;
2. **affectation** : écrire la position de slot de chaque attaquant.

---

## 2. Cartographie

| Hash | Rôle |
|---|---|
| `0x4FD5B184` | `PositionComponent` (lu/écrit) |
| `0xADB52B9D` | composant de position auxiliaire |
| `0xA6415C77` | `CollisionFilterComponent` (filtre) |
| `0x4B5B21` | état d'ancrage / attaque |
| `0xC4B5443F`, `0x8258C94E` | vues de sélection |
| `0x4E6DD725` | vue position/clé |
| `0x6A658B3C` | cible d'attaque (lien) |
| `0x350FC0AA` | rayon / ancre de la cible |
| `0x2E6DBF31` | marqueur de mouvement |
| `0x29F5F986` | filtre d'attaquants |
| `0x55BD2E33` | pool d'obstacles (hérité) |

---

## 3. Orchestration (prouvée)

```text
Step(self, ctx):
  # --- passe 1 : pré-calcul ---
  FUN_180157E80(self)                 # dispatcheur (7 pools -> 8 catégories)

  table = self[1].dispatch()          # FUN_180151260 : 12 entrées
  view  = min(table)
  FUN_18014F920(view, ctx)            # catégorie 1
  FUN_180146110(view, ctx)            # catégorie 2
  FUN_180147910(view, ctx)            # catégorie 3
  FUN_1801490F0(view, ctx)            # catégorie 4
  FUN_18014A8E0(view, ctx)            # catégorie 5
  FUN_18014C0C0(view, ctx)            # catégorie 6
  FUN_18014D4D0(view, ctx)            # catégorie 7
  FUN_18014E510(view, ctx)            # catégorie 8

  # --- calcul des slots ---
  FUN_180159AF0(self)                 # dispatcheur "surround"
  FUN_18015B680(self)                 # post-traitement

  # --- passe 2 : affectation ---
  table2 = self[1].dispatch2()        # FUN_1801514F0
  view2  = min(table2)
  FUN_180150270(view2, ctx)           # catégorie 1
  FUN_180146A70(view2, ctx)           # catégorie 2
  FUN_180148260(view2, ctx)           # catégorie 3
  FUN_180149A40(view2, ctx)           # catégorie 4
  FUN_18014B230(view2, ctx)           # catégorie 5
  FUN_18014CA10(view2, ctx)           # catégorie 6
  FUN_18014DA50(view2, ctx)           # catégorie 7
  FUN_18014EA80(view2, ctx)           # catégorie 8
```

Chaque catégorie est un join sur les pools de l'archétype ; elle calcule la
position de slot et l'écrit dans le composant de position ou dans le composant
de surround.

---

## 4. Algorithme de répartition (limite, cohérent avec les noyaux)

```text
for each target T with attackers A0..An:
    n = |A|
    base_angle = atan2(avg(A) - T)       # orientation du groupe
    for i, a in enumerate(sort(A, by_distance)):
        angle = base_angle + i * 2π / n
        slot  = T.pos + radius(T) * (cos(angle), sin(angle))
        # éviter les slots occupés / hors carte
        slot  = resolve_collision(slot)
        a.surround_slot = slot
        a.desired_pos   = slot
```

Les fonctions de catégorie appliquent ce calcul par archétype (unité au sol,
aérienne, ancrée, etc.).

---

## 5. Réimplémentation propre

```cpp
void SystemAttackSurround::Step(Registry& reg) {
    for (auto& [target, attackers] : groupByTarget(reg)) {
        const int n = (int)attackers.size();
        if (n == 0) continue;

        float r = target.radius + kStandoff;
        float base = angleOf(averagePosition(attackers) - target.pos);

        for (int i = 0; i < n; ++i) {
            Entity a = attackers[i];
            float ang = base + (2.0f * kPi * i) / n;
            Vec2f slot = target.pos + Vec2f{cosf(ang), sinf(ang)} * r;
            slot = clampToMap(slot);
            reg.get<MoveIntent>(a).target = slot;
        }
    }
}
```

**Points d'entrée** : `groupByTarget`, `kStandoff` (distance de l'anneau),
`sort` (ordre des attaquants).

---

## 6. Pièges

1. **Deux passes obligatoires** : la passe 1 lit les cibles, la passe 2 écrit
   les slots. Inverser l'ordre donne des slots basés sur des données périmées.
2. **`0x6A658B3C` = lien vers la cible**, pas la cible elle-même.
3. **Le rayon vient de `0x350FC0AA`**, pas de `FootprintComponent` : un
   attaquant peut avoir un footprint différent de la cible.
4. **Les attaquants sont triés** : sans tri stable, les slots changent à chaque
   tick et les unités oscillent.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Deux passes + 16 catégories | décompilation `0x18015B290` |
| Pools lus par `0x180159AF0` | `0x4FD5B184`, `0xADB52B9D`, `0x4B5B21`, `0x2E6DBF31`, `0xC4B5443F`, `0x8258C94E`, `0x4E6DD725`, `0x6A658B3C`, `0x350FC0AA` |
| Filtre `0x29F5F986` | `0x180157E80` |
| Table 12 entrées | `FUN_180151260` / `FUN_1801514F0` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  18015B290 0x300
```