# 15 — Contraintes

**Rôle** : section 1.7 du [contrat](../LEDGER/00_contrat_de_documentation.md)
pour la pile du deck. Faits repris des fiches `01`–`14`.

**Niveau** : `prouvé` (assets, dump managé, désassemblage).

---

## 1. Unity / rendu

1. **Build** : Unity `2022.3.40f1`, HDRP `17.6`, IL2CPP, D3D11.
2. **Deux couches 3D** :
   - **layer 5** : unités 3D rendues **dans l'UI** du deck (`UIUnit3DRenderer`,
     caméra UI `m_CullingMask = 32`) ;
   - **layer 10** : unités rendues par la **caméra du Hangar**
     (`Render Camera`, `m_CullingMask = 1024`, near 30, far 80).
   Les confondre donne un aperçu vide.
3. **Layout** : `EditDeckScreen` contient **8 `3DUnit`** à `z = -100` (layer 5),
   chacun avec `UIUnit3DRenderer` (fileID `791151114`).
4. **`UnitPreviewRT`** : 1024×1024, format 52, AA 4, linéaire, sans mips ;
   l'assignation est **sérialisée** (caméra + `RawImage`), pas runtime.
5. **FOV** : `CalculateViewParams` (`0x183B73E30`) =
   `2·asin(|extents| / |cameraPos − lookAt|)·(180/π)` + `_3dUIFOVOffset` +
   `InGamePreviewFOVOffset` (unité) + `InGamePreviewFOVOffset` (cosmétique).

## 2. Données et persistance

1. **Format** : `Deck` = **8 unités + 4 capacités** ; `GlobalConfig.DeckConfiguration`
   (8 `DeckSlotFlags`) et `UnitDefinition._deckSlotFlags` déterminent les slots
   valides.
2. **TOML** : `[account] decks = "<json>"` (`LocalDeckStorage` + `JsonUtility`) ;
   la structure JSON est `{ _name, _units, _activeAbilities }`.
3. **Repli** : deck vide → `PremadeDecks[0]` → `Decks[0]` → deck vide nommé
   `"SelectedDeck"`, puis `Save()` (`ClientDeckSelector.GetSelectedDeck`
   `0x183CD0190`).
4. **Hex** : `ToHexString`/`LoadFromHexString` = `u0-u1_..._a0-a1`, hex majuscule
   sans padding, `-` et `_`, slots de fin coupés.
5. **Un seul chargeur d'asset d'unité** : `AssetMemoryExtension.LoadUnitAsset`
   (prefab + sous-meshes + matériaux + audio) ; ne pas en ajouter un second.
6. **Pools** : `UnitPoolManager.UIPresentationTake(unitType, cosmeticEvents)`
   fournit l'instance `Unit`.

## 3. Assets et limites

1. **Hangar** : `RGameMenuScene` / `HangarScene.asset` (`SceneAddress`
   GUID `d5b7d7b2...`), `UnitPreviewScene` sur l'objet `Hangar Scene` (layer 8).
2. **Cockpit** : la scène cockpit n'est **pas** dans le catalogue Addressables ;
   le repli `UIMenuCanvas` est le chemin livré.
3. **GUID** : préciser **export** vs **catalogue** ; `_normalize` des GUID.
4. **`RenderContextId`** : `context.GetInstanceID()`, pas un index de scène.
5. **Backend** : la persistance serveur (`ProfileData`/`AccountService`) dépend
   du backend non livré (`LEDGER/04` §2) ; le TOML local est la source de vérité
   observable.
6. **IL2CPP / stubs** : `RGame.dll` exporté = stubs ; corps réels dans
   `GameAssembly.dll`.

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 8 unités + 4 capacités | `03_modele_de_donnees.md` |
| Layout des 8 slots | `GlobalConfigDefinition.asset` |
| FOV | `0x183B73E30` (`09` §2.2.1) |
| État | **complet** |