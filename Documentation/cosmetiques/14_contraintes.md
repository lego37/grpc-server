# 14 — Contraintes

**Rôle** : section 1.7 du [contrat](../LEDGER/00_contrat_de_documentation.md)
pour la pile cosmétique. Faits repris des fiches `01`–`13`.

**Niveau** : `prouvé` / `contrat` (voir niveaux du [README](README.md) §1).

---

## 1. Unity / rendu

1. **Build** : Unity `2022.3.40f1`, HDRP `17.6`, IL2CPP, D3D11.
2. **Layer 10** : la caméra du Hangar rend les unités de preview ; ne pas
   confondre avec le layer 5 (unités 3D **dans l'UI** du deck).
3. **RenderTextures** : `UnitPreviewRT` = `10242` (format 52, AA 4, linéaire) ;
   `CosmeticPreviewRenderTexture` = `14402` (format 8, AA 1). Tailles et formats
   sont sérialisés ; les changer casse l'aperçu.
4. **Aperçu 3D** : passe par le **Hangar** (`RGameMenuScene`, scène additive) et
   `MenuSceneManager.ShowPreview` ; il dépend d'`Addressables.LoadSceneAsync`.
5. **Aperçu vidéo** : `VideoPlayer` en mode `RenderTexture` → `CosmeticPreviewRenderTexture`.

## 2. Données et persistance

1. **12 slots persistés** (ids 1–12) sur 17 déclarés ; les slots 13–17 ne sont
   **pas** dans le loadout persisté.
2. **Proto** : `ProfileData.CosmeticLoadout` (champ 18) = 12 champs `Cosmetic.id` ;
   `CosmeticsUtils.LoadFromProto` / `ToProto` font la conversion.
3. **Sauvegarde serveur** : `FrontServerIntegration.SaveCosmetic` →
   `SaveCosmeticLoadoutRequest` (AccountService, champ 27) ; sans backend, la
   sauvegarde n'est pas observable.
4. **Réparation** : `TryResetInvalidCosmeticsToDefault` remplace un cosmétique
   invalide puis resauvegarde ; ne pas supprimer ce chemin.
5. **Steam** : les items cosmétiques sont des entitlements/craft Steam ; la
   possession passe par `SteamInventory`/`Entitlement` (voir `steam/`).

## 3. Assets et UI

1. **GUID** : toujours préciser **export** (AssetRipper) vs **catalogue**
   (Addressables) ; un GUID absent du catalogue ne se charge pas.
2. **Bindy / Doozy** : l'écran `SelectCosmeticScreen` (id 12) et ses 4 conteneurs
   (prefabs 30/28/86/116) sont liés par Bindy ; ne pas renommer les propriétés.
3. **Filtres** : le transformeur `Category → ItemContainersIndex` (7→1, 6→2,
   9–12→3, défaut 0) est prouvé ; le changer déplace les cartes.
4. **Textes** : pas de texte codé en dur ; la localisation passe par les clés
   (`ui_menus/services/04`).

## 4. Limites prouvées

- Le **backend retail** n'étant pas livré, l'ordre et les valeurs de sauvegarde
  ne sont pas observables (`LEDGER/04` §2).
- Le **mécanisme de rareté** n'est pas fourni par le build (LOT-26) ; `_rarity`
  reste 0 (voir `steam_stack/services/11`).
- L'aperçu dépend de l'**exposition** de la caméra HDRP (calibrage retail).

---

## 5. Preuves et état

| Affirmation | Preuve |
|---|---|
| 12 labels / 17 slots / 107 items | `03_modele_de_donnees.md` |
| RT `10242` / `14402` | `06_apercu_et_rendu.md` |
| Loadout proto 12 champs | `04_persistance_et_compte.md` |
| État | **complet** |