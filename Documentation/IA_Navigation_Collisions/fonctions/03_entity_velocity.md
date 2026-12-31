# `SystemEntityVelocity::Step` — calculer la vitesse désirée (seek / arrive)

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x18017AEA0` (`vtable[1]` ; constructeur `0x18017A6A0`)
**Signature native** : `void Step(SystemEntityVelocity* self, JobContext* ctx)`
**Niveau** : **prouvé** (orchestration, noyau, formules) + **limite** (labels
`0x3548B443`, `0x25467274`)
**Appelée par** : planificateur de systèmes, une fois par pas.
**Appelle** : `0x18017A1A0`, `0x1801793F0`, `0x180179700`, `0x180179A00`,
`0x180179D10` (catégories) ; `0x18017A020`, `0x180179270` (finalisation) ;
noyau commun `0x18017A6C0`.

---

## 1. Rôle

Transformer une **intention de déplacement** (cible / direction) en **vecteur
vitesse** borné, avant que `SystemPositionUpdate` ne l'intègre.

C'est un **seek/arrive** : direction vers la cible, éventuellement corrigée par
l'évitement local (`0x3548B443`), puis normalisée et limitée à la vitesse
autorisée. Ce système **n'écrit jamais la position**.

---

## 2. Cartographie

| Hash | Composant | Rôle |
|---|---|---|
| `0x4FD5B184` | `PositionComponent` | **lu** (origine du déplacement) |
| `0xFC9BDF18` | `VelocityComponent` | **écrit** (`v0` = vitesse) |
| `0xFB2A2048` | intention de mouvement | **lu** (cible / direction, stride `0x90`) |
| `0x2E6DBF31` | marqueur de mouvement | **lu** (branche de finalisation) |
| `0x25467274` | état de déplacement | lu si le drapeau `+0x10 == 1` |
| `0x52AA3BF7` | `ClusterComponent` | lu pour l'évitement (cluster logique) |
| `0x3548B443` | service/évitement | **limite** : fournit l'impulsion de correction |
| `0xC4B5443F`, `0x8258C94E` | vues auxiliaires | sélection d'archétype |
| `0x4E6DD725` | vue de position/clé | sélection d'archétype |

---

## 3. Orchestration (prouvée)

```text
Step(self, ctx):
  table = self[1]->dispatch()      # FUN_18017A4B0 : table de 7 vues
  view  = plus petite vue de la table

  # 5 catégories : chacune joint 5 pools puis appelle le noyau 0x18017A6C0
  FUN_18017A1A0(view, ctx)
  FUN_1801793F0(view, ctx)
  FUN_180179700(view, ctx)
  FUN_180179A00(view, ctx)
  FUN_180179D10(view, ctx)

  # finalisation : plus petite de Position / Velocity / 0xFB2A2048 / 0x2E6DBF31
  FUN_18017A020(view, entity & 0xff)
  FUN_180179270(view, entity & 0xff)
```

Chaque catégorie (`0x18017A1A0`, `0x1801793F0`, `0x180179700`, `0x180179A00`,
`0x180179D10`) est un **join sur cinq pools** identique en structure :

```text
for entity in list:
    if sentinelle(h) continue
    if entity possède les 5 composants:
        kernel(ctx, entity, P_a, P_b, P_c, P_d, P_e)   # 0x18017A6C0
```

Les cinq catégories correspondent à cinq **archétypes** (présence de
`ClusterComponent`, de `0x25467274`, etc.).

---

## 4. Noyau `FUN_18017A6C0` — seek / arrive

Signature :

```text
void kernel(ctx, entity,
            P_target,    # cible/direction (3 × Fixed), +0x00
            P_intent,    # composant d'intention (seuil / vitesse)
            P_out,       # sortie : 3 × Fixed (Velocity.v0)
            P_state,     # état, drapeau lu en +0x10
            P_aux)
```

Algorithme prouvé :

```text
kernel(ctx, entity, target, intent, out, state, aux):
  # 1) facteur d'échelle
  k = recip(ctx.scale)                       # FUN_1800150F0

  # 2) seuil / vitesse max extraits de l'intention
  speed = extract(intent)                    # FUN_180048BC0 -> local_a0

  if state[0x10] == 1:                       # mode "poursuite avec évitement"
      if entity has 0x25467274:
          cluster = get(0x52AA3BF7, entity)
          avoidance = process(0x3548B443, cluster)   # FUN_1800236E0/vtable
          # si la vitesse désirée dépasse le seuil, ajouter l'impulsion
          if dot(delta, delta) > square(threshold):
              delta += avoidance->impulse
      # sinon delta = target - position
  else:
      delta = normalize(intent) * speed      # branche "direction directe"

  # 3) delta = target - position
  d = sub(target, position)

  # 4) norme et clamp
  m2 = square(d.x) + square(d.y) + square(d.z)
  if m2 > square(speed * ctx.scale):
      d = normalize(d) * speed
  else:
      d = d * speed

  # 5) écrire la vitesse
  out.x = d.x
  out.y = d.y
  out.z = d.z
```

> Les appels `FUN_1800145C0` (mul), `FUN_180014610` (add), `FUN_180014600`
> (sub), `FUN_1800155E0` (square), `FUN_180014FF0` (rsqrt), `FUN_1800150F0`
> (recip) sont les primitives Q32.32 de [`00_math_fixed.md`](00_math_fixed.md).

---

## 5. Réimplémentation propre

```cpp
struct Vec3f { float x, y, z; };

void SystemEntityVelocity::Step(Registry& reg, float dt, float maxSpeed) {
    for (Entity e : reg.view<PositionComponent, VelocityComponent, MoveIntent>()) {
        auto& p = reg.get<PositionComponent>(e);
        auto& v = reg.get<VelocityComponent>(e);
        auto& it = reg.get<MoveIntent>(e);

        Vec3f delta = it.target - p.current;

        // évitement local éventuel
        if (it.useAvoidance && reg.has<ClusterComponent>(e))
            delta += avoidanceImpulse(reg, e);

        float len = length(delta);
        Vec3f desired = (len > kEps) ? delta / len * it.speed : Vec3f{};
        if (length(desired) > maxSpeed)
            desired = normalize(desired) * maxSpeed;

        v.v[0] = desired;    // seule la vitesse est écrite ici
    }
}
```

**Point d'entrée pour étendre** : remplacer `it.speed` / l'évitement par votre
propre modèle ; ne pas écrire `PositionComponent` ici.

**Pour un portage fidèle** : `Fixed`, `dt = 0.025 s`, et la séquence exacte
`recip → sub → square → rsqrt` (voir §4).

---

## 6. Pièges

1. **Ne pas écrire la position** : c'est `SystemPositionUpdate` (`02`).
2. **Le noyau écrit 3 `Fixed` seulement** (`param_5[0..2]`) : le reste de
   `VelocityComponent` (historique) est géré par `02`.
3. **Deux modes** selon `state[0x10]` : direction directe (0) ou poursuite avec
   évitement (1). Les confondre change le comportement des unités.
4. **`0x52AA3BF7` = `ClusterComponent` logique** (armée), pas
   `SpatialClusterComponent` (`0x9FE7D027`).
5. **La vitesse est bornée deux fois** (norme puis `maxSpeed`) : ne pas
   supprimer l'une des deux bornes.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| 5 catégories + 2 finalisations | décompilation `0x18017AEA0` |
| Noi commun `0x18017A6C0` | chaque catégorie appelle `FUN_18017a6c0` |
| `out = 3 × Fixed` | `*param_5`, `param_5[1]`, `param_5[2]` |
| Seuil `+0x10 == 1` | `if (*(char *)(param_6 + 0x10) == '\x01')` |
| Composants `0x25467274`, `0x52AA3BF7`, `0x3548B443` | `FUN_18005E390`, `FUN_18001E010`, `FUN_1800236E0` |
| Primitives Q32.32 | [`00_math_fixed.md`](00_math_fixed.md) |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  18017A6C0 0x300
```