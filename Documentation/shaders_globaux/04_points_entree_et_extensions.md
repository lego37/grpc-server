# 04 — Points d'entrée et extensions

**But** : dire **où intervenir** selon ce qu'on veut changer, avec l'effet et le
risque. Ce fichier ne remplace pas les recettes ([06](06_recettes.md)) : il
indique la cible.

**Niveau** : **prouvé** pour les emplacements et les mécanismes.

---

## 1. Tableau des interventions

| Objectif | Où intervenir | Effet | Risque |
|---|---|---|---|
| Changer une couleur/intensité | `m_SavedProperties` du `.mat` | rendu du matériau | aucune (réversible) |
| Changer une texture | `m_TexEnvs` du `.mat` | aspect | une texture absente = rose/magenta |
| Activer une variante | `m_ValidKeywords` du `.mat` | branche différente du shader | mot-clé inconnu = passe ignorée |
| Changer le blend / ZTest | `m_State` de la **passe** | transparence, tri | mauvais état = artefacts de profondeur |
| Remplacer un shader projet | le `.shader` reconstruit (HLSL) | algorithme complet | doit respecter les cbuffers HDRP |
| Remplacer un Shader Graph | le `.shadergraph` source | graphe complet | dépendances de sous-graphes |
| Remplacer un shader VFX Graph | l'asset **VFX Graph** | particules | le shader généré ne se réécrit pas |
| Ajouter un effet plein écran | `CustomPass` + volume HDRP | post-process | ordre d'injection et profondeur |
| Remapper vers le paquet HDRP | `shader_remap.py` puis matériaux | utilise `HDRP/Lit` | perte si propriétés différentes |
| Instrumenter un shader | `.asm` annoté + `m_CommonParameters` | lecture seule | aucune |

---

## 2. Décider la bonne cible

```text
Le shader est-il un dump d'un asset tiers ?
 ├─ nom commence par Hidden/VFX/         -> modifier le VFX Graph
 ├─ nom commence par Shader Graphs/      -> modifier le .shadergraph
 ├─ nom commence par Sprite Shaders...   -> modules SSU du matériau
 ├─ nom commence par TextMeshPro/        -> ne pas le réécrire
 ├─ nom commence par HDRP/ ou Hidden/HDRP/ -> paquet HDRP
 ├─ nom commence par Hidden/InanEvin/    -> RichFX (post-process)
 └─ sinon (projet)                       -> HLSL reconstruit (06 §4.3)
```

---

## 3. Ce qu'on peut étendre sans casser

| Extension | Sans risque | Parce que |
|---|---|---|
| Nouveau matériau sur un shader existant | oui | aucune modification de code |
| Nouvelle variante par mot-clé | oui, si le mot-clé existe déjà | sinon il faut éditer le shader |
| Nouveau custom pass | oui | injecté après l'opaque, n'altère pas les shaders |
| Nouveau Shader Graph | oui | autonome |
| Modification d'un shader HDRP | **non** | il appartient au paquet |

---

## 4. Points d'entrée côté données

| Donnée | Fichier | Ce qu'elle porte |
|---|---|---|
| Matériau | `Assets/**/*.mat` | shader, propriétés, mots-clés |
| Shader (nom + états) | `Assets/**/*.shader` (dump) | nom exact, `Properties`, passes |
| Shader (code) | bundle Addressables | DXBC |
| Variantes | `m_ValidKeywords` | branches compilées |
| Custom pass | volume HDRP / `BlurCustomPass` | flou d'écran |
| Atlas SDF | asset TMP | glyphes |

---

## 5. Voir aussi

- [02_flux_execution.md](02_flux_execution.md) — comment ces points s'enchaînent
- [06_recettes.md](06_recettes.md) — procédures détaillées
- [05_contraintes.md](05_contraintes.md) — ce qui bloque une extension