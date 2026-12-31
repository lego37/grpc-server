# 12 — Pièges, erreurs et limites

**Rôle** : garder la trace de ce qui casse, de ce qui a été essayé sans succès
et des limites réelles. À lire avant de « corriger » une valeur.

---

## 1. Les dix erreurs qui coûtent le plus de temps

1. **Croire que le loadout cosmétique est dans le TOML local.** Il est dans
   `ProfileData.CosmeticLoadout` (serveur).
2. **Croire que `CosmeticSlot` est un enum.** C'est une table (`IntKey`).
3. **Croire que `CosmeticSlotLabel` est un enum.** C'est une table.
4. **Confondre 12 labels et 12 slots.** Il y a 17 slots ; 1–12 persistés.
5. **Chercher une scène cosmétique dédiée.** L'aperçu 3D réutilise le Hangar.
6. **Chercher un fichier `cosmetics.json`.** Il n'existe pas.
7. **Lire `CosmeticDefinition.Metadata` comme un tableau simple.** C'est du
   `SerializeReference` (`references.RefIds`).
8. **Assigner `UnitPreviewRT` / `CosmeticPreviewRT` au runtime.** Les prefabs et
   le `VideoPlayer` les référencent déjà.
9. **Équiper sans `SteamInventory.IsOwned`.** L'item peut ne pas être possédé.
10. **Oublier `CosmeticChangedEvent`.** Pas de sauvegarde, pas de mise à jour UI.

---

## 2. Pièges par domaine

### 2.1 Données

| Piège | Réalité |
|---|---|
| `_id: 0` est un item | absence |
| `Label` d'un item = slot | c'est un `CosmeticSlotLabel` |
| `CosmeticItem` contient le visuel | `CosmeticDefinition` |
| `Metadata` est un champ simple | tableau `SerializeReference` |
| `CosmeticSlotUnitKey` sur l'item | sur le **slot** |
| le nom est dans l'asset | généré depuis `_devName` + localisation |
| 107 items = 107 définitions | 1:1 par GUID |

### 2.2 Persistance

| Piège | Réalité |
|---|---|
| écrire un fichier local | profil serveur |
| remplacer `_savedItems` | modifier l'instance |
| oublier `Changed` | pas de sauvegarde |
| oublier `TryResetInvalidCosmeticsToDefault` | loadout incohérent |
| oublier `ToProto` après réparation | réparation non sauvée |
| ajouter un slot 13 au proto | impossible (12 champs fixes) |
| confondre `SaveCosmetic` (un slot) et `SaveCosmeticLoadout` (tout) | deux messages |

### 2.3 UI

| Piège | Réalité |
|---|---|
| un seul conteneur de cartes | 4 prefabs (30/28/86/116) |
| filtrer par id de slot | `slot.FilterItem(def)` |
| oublier le filtre `Owned` | cartes non possédées |
| oublier le tri | `SelectCosmeticItemComparer` |
| oublier `UpdateEquippedItem` | aucune carte marquée équipée |
| emotes 9–12 | gérer le partage de label |
| `SelectCosmeticItemSignal` = équipement | c'est la sélection |

### 2.4 Aperçu

| Piège | Réalité |
|---|---|
| scène cosmétique | Hangar |
| `UnitPreviewRT` = 1440 | 1024 (unité) ; 1440 = vidéo |
| assigner la RT au runtime | sérialisée |
| oublier `CheckDone` | aperçu avant chargement |
| oublier `FindSkinCosmeticEvents` | skin sans VFX |
| oublier `PlayVideo` | vidéo figée |
| `EmoteDisplayVM` sans portrait | émotion par défaut |

### 2.5 En jeu

| Piège | Réalité |
|---|---|
| `EmoteSystem` crée le VFX | `EmoteDisplayVM` / `UIEmoteDisplay` |
| spray sans fade | reste indéfiniment |
| dépasser 3 sprays | `IsOverlappingExistingSpray` |
| oublier `EmoteCommand` | les autres joueurs ne voient pas |

---

## 3. Approches qui n'ont pas fonctionné

| Approche | Résultat | Remplacement |
|---|---|---|
| chercher `CosmeticPreviewRenderTexture` dans l'export | absente | UnityPy `2fa2…bundle` |
| chercher un loadout dans le TOML | absent | profil serveur |
| lire `CosmeticDefinition` sans `references` | métadonnées vides | lire `RefIds` |
| utiliser `CosmeticSlotLabel` comme enum | ne compile pas | `IntKey<CosmeticSlotLabel>` |
| utiliser `CosmeticSlot` comme enum | ne compile pas | `IntKey<CosmeticSlot>` |
| afficher l'aperçu 3D dans le canvas | invisible | Hangar + `UnitPreviewRT` |
| utiliser `UnitPreviewRT` pour la vidéo | format/taille faux | `CosmeticPreviewRenderTexture` |
| équiper sans entitlement | item non possédé | `SteamInventory.IsOwned` |

---

## 4. Limites connues

| # | Limite | Impact | Contournement |
|---:|---|---|---|
| 1 | pas de scène cosmétique dédiée | l'aperçu 3D dépend du Hangar | réutiliser `UnitPreviewScene` |
| 2 | slots 13–17 hors loadout | announcer menu / stickers non persistés | les traiter à part |
| 3 | `CosmeticPreviewRenderTexture` absente de l'export | vidéo | UnityPy |
| 4 | propriété Steam requise | équipement en local | `SteamInventory` mock / debug |
| 5 | le proto est fixe à 12 champs | ajout de catégorie persistée | nouvelle version de proto |
| 6 | certains clips vidéo sont des assets Addressables distincts | aperçu | charger par `AssetReferenceT<VideoClip>` |
| 7 | les émotions de portrait sont des matériaux | rendu | `CosmeticItemPortraitEmotions` |

> Ces limites sont **externes** (assets/proto/Steam), pas des fonctions non
> décrites.

---

## 5. Ne pas refaire

- ne pas chercher un `decks.json`/`cosmetics.json` ;
- ne pas lire le bundle `2fa2…` en masse (access violation) ;
- ne pas modifier les builds ni `prompt_en_cours.txt` ;
- ne pas conclure qu'un asset est absent sans vérifier les bundles ;
- ne pas éditer le TOML pour les cosmétiques (ils n'y sont pas).

---

## 6. Signaux d'alarme dans un portage

| Symptôme | Cause probable |
|---|---|
| aucune carte dans l'écran | `slot.FilterItem` faux ou mauvais slot |
| cartes non possédées affichées | filtre `Owned` absent |
| équipement sans effet | `CosmeticChangedEvent` non branché |
| aperçu 3D noir | RT/caméra/layer |
| aperçu vidéo noir | `VideoPlayer` sans `targetTexture` |
| skin sans VFX | `FindSkinCosmeticEvents` absent |
| couleur d'armée absente | `ArmyColorsManager` non initialisé |
| loadout écrasé au login | proto non renvoyé après réparation |
| emote invisible chez les autres | `EmoteCommand` non envoyé |
| spray permanent | `SprayFadeController` absent |

---

## 7. Voir aussi

- Sources : [00](00_sources_et_preuves.md)
- Vérifications : [13](13_verifications.md)
- Pièges UI : [`../ui_menus/09_echecs_et_pieges.md`](../ui_menus/09_echecs_et_pieges.md)
- Pièges deck : [`../deck_unite/13_pieges_et_limites.md`](../deck_unite/13_pieges_et_limites.md)