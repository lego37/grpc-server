# Shaders (global) — documentation opérationnelle

**But** : couvrir **tous** les shaders du build, pas seulement ceux de l'UI.
Répondre à « comment reproduire ce shader ? » pour n'importe lequel des **729**
fichiers `.shader` exportés, y compris ceux qui n'ont pas de code HLSL
récupérable (sortie d'outil, fallback moteur, shader de paquet).

**Périmètre** : build `37822`, Unity `2022.3.40f1`, Direct3D 11, export
`ripped_2026_2_0_0`, bundles Addressables des deux builds (`default` et
`Battle Aces (Beta) - free`, binaires identiques).

**Ce que ce domaine n'est pas** : une copie des shaders. Les `.shader` exportés
sont **tous** des dumps (`//DummyShaderTextExporter`) dont le corps est
**synthétisé** ; le code réel est du **DXBC** dans les bundles. Voir
[01](01_cartographie_stack.md).

---

## 1. Chiffres mesurés (reproductibles)

| Mesure | Valeur | Méthode |
|---|---:|---|
| Fichiers `.shader` exportés | **729** | `os.walk` sur `ExportedProject/Assets` |
| Contenant `DummyShaderTextExporter` | **729 / 729** | lecture intégrale de chaque fichier |
| Fichiers > 800 octets (métadonnées conservées) | **304** | `stat().st_size` |
| Noms de shader distincts | **540** | champ `Shader "..."` |
| Familles identifiées | **10** | [07](07_inventaire_export.md) |

> **Correction** : le hub annonçait « 710/728 shaders factices ». La mesure
> exacte est **729 fichiers, tous des dumps**. Un dump peut être gros (jusqu'à
> 35 Ko) parce qu'il conserve `Properties` et `SubShader` : la taille ne dit
> **rien** sur la présence de code.

---

## 2. Par où commencer

| Besoin | Fiche |
|---|---|
| Comprendre les couches (export, bundle, DXBC, paquet) | [01_cartographie_stack.md](01_cartographie_stack.md) |
| Suivre le trajet matériau → GPU | [02_flux_execution.md](02_flux_execution.md) |
| Savoir de quoi dépend l'extraction | [03_dependances.md](03_dependances.md) |
| Modifier ou étendre un shader | [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) |
| Connaître les limites dures | [05_contraintes.md](05_contraintes.md) |
| **Reproduire n'importe quel shader** | [06_recettes.md](06_recettes.md) |
| Trouver un shader précis et son statut | [07_inventaire_export.md](07_inventaire_export.md) |
| Éviter les pièges déjà payés | [08_pieges_et_limites.md](08_pieges_et_limites.md) |
| Vérifier les chiffres | [09_verifications.md](09_verifications.md) |

---

## 3. Les 10 familles

| Famille | Fichiers | Noms | Où est la recette |
|---|---:|---:|---|
| VFX Graph (généré) | 287 | 284 | reconstruire le **VFX Graph** ([06](06_recettes.md) §4.5) |
| Fallback moteur (magenta) | 176 | 63 | rien à reproduire : shader d'erreur ([06](06_recettes.md) §4.2) |
| Shader Graph projet | 63 | 63 | [06](06_recettes.md) §4.4 (Shader Graph) |
| HDRP (paquet) | 61 | 4 | utiliser le paquet HDRP ([06](06_recettes.md) §4.1) |
| Shader projet (HLSL) | 59 | 59 | [06](06_recettes.md) §4.3 |
| RichFX (post-process) | 40 | 40 | [`../richfx/README.md`](../richfx/README.md) |
| UI / texte | 29 | 21 | [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md) |
| Fog of War | 10 | 3 | [`../fog_of_war/annexes/shaders_et_kernels.md`](../fog_of_war/annexes/shaders_et_kernels.md) |
| Autodesk 3ds Max | 2 | 1 | [`../packages/04_packages_utilises.md`](../packages/04_packages_utilises.md) |
| Graphy (debug UI) | 2 | 2 | [`../packages/04_packages_utilises.md`](../packages/04_packages_utilises.md) |
| **Total** | **729** | **540** | |

Le détail nom par nom est dans [07_inventaire_export.md](07_inventaire_export.md).

---

## 4. Règle de lecture

1. **Un `.shader` exporté ne prouve aucun algorithme.** Le seul code
   exécutable est le DXBC du bundle.
2. **Un nom de shader n'est pas unique** : le même nom apparaît dans plusieurs
   bundles (53 copies de `HDRP/Lit`, une par variante de bundle). Voir
   [`08`](08_pieges_et_limites.md) §1.
3. **Une famille couverte ailleurs n'est pas recopiée ici** : UI, RichFX, Fog
   et VFX ont leur propre fiche, ce domaine y renvoie.
4. **Un shader généré ne se réécrit pas à la main** : il se régénère depuis
   l'asset source (VFX Graph, Shader Graph, paquet).

---

## 5. État

| Fiche | État | Preuve principale |
|---|---|---|
| 01 cartographie | Complet | dumps + bundles + `_ui_shader_inventory.py` |
| 02 flux | Complet | `m_ParsedForm`, `m_BlobIndex`, `_ui_shader_disasm.py` |
| 03 dépendances | Complet | outils et paquets identifiés |
| 04 points d'entrée | Complet | procédures par type de shader |
| 05 contraintes | Complet | D3D11, cbuffers, versions |
| 06 recettes | Complet | recette générique + 5 cas de famille |
| 07 inventaire | Complet | **729** fichiers, **540** noms, 9 familles |
| 08 pièges | Complet | 14 pièges consolidés |
| 09 vérifications | Complet | commandes et résultats |

Dernière mise à jour : 2026-11-19.