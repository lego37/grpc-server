# fonctions/ — comportement par méthode (LOT-23)

**Rôle** : index des fiches de comportement de LOT-23.

**Particularité** : les **276 types** de LOT-23 sont des briques **passives**
(structs/classes/enums/attributs) : ils n'ont pas de méthode « métier » propre.
Leur comportement est celui du **domaine propriétaire** qui les appelle.

## Pourquoi il n'y a pas de fiche méthode par type

1. La **nature** de chaque type est `observé` (stub `DiffableCs` : déclaration,
   champs + offset, signatures) — voir [`../services/README.md`](../services/README.md).
2. Le **comportement** n'est affirmé (`prouvé`) que pour les types effectivement
   **désassemblés**, listés dans [`../01_cartographie.md`](../01_cartographie.md) §3.
3. Pour les autres, le comportement se trouve dans la fiche du domaine qui
   utilise le type (systèmes, UI, réseau, replay…), pas ici.

## Où trouver le comportement

| Besoin | Fiche |
|---|---|
| Contrat exact d'un type (champs, offsets, signatures) | [`../services/01`](../services/01_rgame_util.md) … [`../services/08`](../services/08_rgame_t_z.md) |
| Types effectivement désassemblés | [`../01_cartographie.md`](../01_cartographie.md) §3 |
| Flux d'appel et dépendances | [`../05_flux_entrees_contraintes.md`](../05_flux_entrees_contraintes.md) |
| Comportement d'un système/écran qui utilise le type | dossier du domaine (`systems/`, `ui_menus/`, `RGame/`, …) |

## Recette pour prouver un comportement

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
# 1. retrouver l'adresse de la méthode
Select-String -Path names_index.tsv -Pattern '<Type>\.<Methode>'
# 2. désassembler le corps
python il2cpp_disasm.py 0x18<RVA>
# 3. consigner la preuve dans la fiche du domaine appelant
```

> Ne jamais conclure un comportement depuis le seul nom du type : c'est une
> déduction non prouvée. La convertir en `observé` ou la désassembler.

**État** : **complet** (pas de méthode métier propre, par construction).