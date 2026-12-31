# 11 — Points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-18 (sections 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris des fiches
`01`–`09` ; aucune affirmation nouvelle.

**Niveau** : `prouvé` (désassemblage `GameAssembly.dll`, `Field offset`) —
aucune mention inférée.

---

## 1. Points d'entrée

Chaque effet est un `CustomPostProcessVolumeComponent` **pilotable en données**
(profil de `Volume`). Pour en modifier un :

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Changer les paramètres d'un effet | champs `VolumeParameter` à partir de `+0x48` (`ClampedFloatParameter`, `ColorParameter`, `IntParameter`, `BoolParameter`, `TextureParameter`, `Vector2Parameter`, `GradientParameter`) | [`01_cartographie.md`](01_cartographie.md) |
| Régler l'ordre dans le pipeline | `injectionPoint` (`BeforePostProcess` / `AfterPostProcess`) | [`01_cartographie.md`](01_cartographie.md) |
| Charger le matériau | `Setup()` : `Shader.Find` (`0x185041F50`) + `new Material`, ou `CoreUtils.CreateEngineMaterial` (`0x1849C8130`) pour `BloomStreak` | [`02_bloom_et_streaks.md`](02_bloom_et_streaks.md) |
| Rendre l'effet | `Render(cmd, camera, src, dst)` : `SetFloat`/`SetColor`/`SetTexture` + blit | [`07_dependances_et_flux.md`](07_dependances_et_flux.md) |
| Activer/désactiver | `IsActive()` (paramètre > 0, souvent `enabled`) | [`07_dependances_et_flux.md`](07_dependances_et_flux.md) |
| Libérer | `Cleanup()` → `CoreUtils.Destroy(m_Material)` | [`07_dependances_et_flux.md`](07_dependances_et_flux.md) |
| Ajouter un effet | dupliquer un effet de la même famille (`CustomPostProcessVolumeComponent`, `ShaderIDs`, shader `Hidden/InanEvin/RichFX/<Effet>`) | [`08_recettes.md`](08_recettes.md) |
| Choisir une famille | bloom/streaks, couleur, blur/déformation, glitch/cadrage, gradient | [`01_cartographie.md`](01_cartographie.md) |

---

## 2. Contraintes

1. **HDRP obligatoire** : les 55 effets étendent `CustomPostProcessVolumeComponent` ;
   ils ne s'exécutent que via un `Volume` HDRP (profil de post-process).
2. **Shader présent** : le shader `Hidden/InanEvin/RichFX/<Effet>` doit exister
   dans le build ; sinon `Setup` échoue (matériau nul, effet inactif).
3. **Render thread** : `Render` écrit dans un `CommandBuffer` ; ne pas y toucher
   d'objets managés Unity.
4. **Offsets** : les paramètres commencent à `+0x48` dans le dump managé ; un
   décalage casse la sérialisation du `Volume`.
5. **`BloomStreak`** : maintient un `Dictionary<int, StreakPyramid>` de mips
   (`_mips` = paires de `RTHandle`) ; ne pas libérer les `RTHandle` à la main.
6. **Énumérations** : palette CGA, dither, source d'edges, blend, source d'overlay,
   ratio pilotent le shader via keywords/uniforms ; une valeur hors enum produit
   un rendu indéfini.
7. **IL2CPP / stubs** : corps réels dans `GameAssembly.dll`.
8. **Version** : Unity `2022.3.40f1`, HDRP `17.6` (retail), pas Unity 6.

---

## 3. Preuves et état

| Affirmation | Preuve |
|---|---|
| 60 types, 0 absent | `_audit_roadmap_types.py IE.RichFX` → 63, 0 absent |
| Shaders par effet | `01_cartographie.md` (noms `Hidden/InanEvin/RichFX/*`) |
| État | **complet** |