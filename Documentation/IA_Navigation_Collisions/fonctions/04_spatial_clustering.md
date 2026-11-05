# `SystemSpatialClustering::Step` — reconstruire les clusters spatiaux

**Adresse** : `0x180194450` (`vtable[1]` ; ctor `0x180191F50`)
**Signature** : `void Step(SystemSpatialClustering* self)`
**Niveau** : prouvé (séquence, pools, clusters)
**Appelée par** : planificateur de systèmes, une fois par pas.
**Appelle** : `0x180194110`, `0x180194480`, `0x180193200`, `0x18008DA50`.

---

## 1. Rôle

Recalcule le **regroupement spatial** (grille/clusters) des entités pour le
broadphase et le hash spatial :
1. libère les clusters du tick précédent ;
2. réaffecte chaque entité à un cluster selon sa position et son footprint ;
3. publie les clusters (callbacks/refcounts) pour les systèmes suivants.

## 2. Entrées / sorties

| Élément | Sens |
|---|---|
| `0xBC75F94` | `FootprintComponent` (rayon/empreinte) |
| `0x4E6DD725` | composant de position/clé (non nommé) |
| `0x9FE7D027` | `SpatialClusterComponent` (écrit) |
| `0xE4D83805` | `BypassSpatialHashComponent` (exclut l'entité) |
| `0x4FD5B184` | `PositionComponent` |
| `0xADB52B9D`, `0xA6415C77`, `0x29F5F986` | vues de filtrage |
| Sortie | clusters `self+0x30..0x38` (tableau de `0x10` o) |

## 3. Algorithme

```text
Step(self):
  # 1) reset des clusters du tick précédent
  FUN_180194110(self)
      for cluster in self[0x30 .. 0x38] (stride 0x10):
          if cluster->flag(+0x40):
              cluster = null ; libère les ressources

  # 2) regroupement
  FUN_180194480(self)
      - récupère Footprint (0xBC75F94), 0x4E6DD725, SpatialCluster (0x9FE7D027),
        BypassSpatialHash (0xE4D83805)
      - FUN_180191390(...) : boucle d'affectation (position + footprint + bypass)
      - récupère Position (0x4FD5B184), 0xADB52B9D, CollisionFilter (0xA6415C77),
        0x29F5F986

  # 3) publication
  FUN_180193200(self)
      - parcourt self[0x30..0x38]
      - refcount + callbacks par cluster
  # 4) libère la ressource self+0x58
  FUN_18008DA50(self[0x58])
```

## 4. Effets de bord

- Écrit `SpatialClusterComponent` (`0x9FE7D027`).
- Exclut les entités `BypassSpatialHashComponent` (`0xE4D83805`).
- Publie les clusters aux consommateurs (broadphase, sélection, IA).

## 5. Réimplémentation (contrat)

```cpp
void SystemSpatialClustering::Step(Registry& reg) {
    // 1) vider les clusters du tick précédent
    for (auto& c : clusters) c.clear();

    // 2) affecter chaque entité
    for (Entity e : view(reg, 0x4FD5B184)) {
        if (reg.has<BypassSpatialHashComponent>(e)) continue;
        auto& p = reg.get<PositionComponent>(e);
        float r = reg.has<FootprintComponent>(e)
                    ? reg.get<FootprintComponent>(e).radius : 1.0f;
        ClusterId id = grid.cluster_of(p, r);
        reg.get_or_emplace<SpatialClusterComponent>(e).id = id;
        clusters[id].push_back(e);
    }

    // 3) publier
    for (auto& c : clusters) notify(c);
}
```

## 6. Pièges

- `BypassSpatialHashComponent` doit **exclure** l'entité ; sinon les objets
  visuels polluent le broadphase.
- Le tableau de clusters est de stride `0x10` ; un cluster inactif a un flag
  `+0x40` à 0.
- Ne pas confondre `SpatialClusterComponent` (`0x9FE7D027`) et
  `ClusterComponent` (`0x52AA3BF7`, cluster logique d'armée).

## 7. Preuves

- `FUN_180194450` : séquence des 4 appels.
- `FUN_180194110` : reset des clusters (`self+0x30`, flag `+0x40`).
- `FUN_180194480` : pools `0xBC75F94`/`0x9FE7D027`/`0xE4D83805`, appel
  `0x180191390`.
- `FUN_180193200` : parcours `self+0x30..0x38`, refcount/callbacks.