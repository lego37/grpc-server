# Points ouverts, statuts et blocages

**Règle** : un point n'est **jamais** reclassé en « limite » pour le fermer.
Il est soit `résolu` (preuve), soit `BLOCKER`/`PARTIAL` dans
[`07_plan_de_completion.md`](07_plan_de_completion.md). Ce fichier ne garde que
les points **non résolus**, avec la raison exacte.

---

## 1. Points résolus (extraits)

| Point | Résolution | Preuve |
|---|---|---|
| Chargement des DLL | retail `Battle Aces_Data/Plugins/x86_64/*.dll` | fichiers présents + `[PluginFunctionAttr]` |
| Création simulation `.rep` | `ReadyReplayState.Update` → `Simulation.CreateGame(recordFrames=1)` | `0x183DDF07D` |
| Sélecteur replay | aucun (overlay seulement) | absence de référence flow graph |
| `MinObstacleWidthInv` | champ exporté, aucun lecteur | `MapFrame.cs` seul |
| Bits `CollisionFilter` | bits utilisés prouvés, pas d'enum | `0x18016EE20` |
| `_Post` | sans effet retail (1 entrée) | assets |
| 729 shaders « dumps » | code réel en DXBC, 8 familles UI décodées + recette générique | `shaders_globaux/`, `ui_menus/shaders/` |
| **Sous-fonctions natives** | 14 systèmes + IA native + noyaux décrits | `IA_Navigation_Collisions/fonctions/00–13` |
| **Primitives `fmath::Fixed`** | `mul/add/sub/div/sqrt/rsqrt/recip/square/near` prouvées | [`../IA_Navigation_Collisions/fonctions/00_math_fixed.md`](../IA_Navigation_Collisions/fonctions/00_math_fixed.md) |
| **Corps réel des exports `Sim*`** | wrapper → lambda → corps | [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) |
| **Arguments CLI replay** | `--ReplayFiles` etc., casse exacte | littéraux metadata 13952/13954/13955/13951 + `ParseAliases` case-sensitive |
| **GUID des 64 unités** | 63 adresses Addressables + 1 chemin | [`../HDRP/13_unites_addressables.md`](../HDRP/13_unites_addressables.md) |
| **Badges de gain des cartes de mode** | `RatingRankContainer` activé, bannière opaque, valeur `1500` ; insigne importé depuis le PNG brut (`BuildApp.ImportRetailBadgeIcon`) car la copie d'atlas est en `0x0` | `unity/UI_REELLE_FR.md` § « Badge de gain » |
| **Format de sauvegarde du deck** | JSON `{SelectedDeck, Decks}` en chaîne dans `[account] decks` du TOML ; `LocalDeckStorage.Load/Save` = `VariableRegister` + `JsonUtility` | `deck_unite/04` ; TOML réel |
| **Layout du deck** | 8 unités + 4 capacités, `GlobalConfig.DeckConfiguration` (8 `DeckSlotFlags`) ; `_id:0` = absence | `deck_unite/03` |
| **Aperçu 3D du deck** | 8 `3DUnit` layer 5, `z=-100`, caméra UI `m_CullingMask=32`, `UIRender3DUnitConfig` | `deck_unite/08` |
| **Scène d'aperçu plein écran** | Hangar = `RGameMenuScene`, `UnitPreviewScene`, `Render Camera` (layer 10) → `UnitPreviewRT` 10242 | `deck_unite/09` ; UnityPy |
| **Chargement d'une unité 3D** | `AssetMemoryExtension.LoadUnitAsset` → `UnitPoolManager.UIPresentationTake` → `Unit` | `deck_unite/10` |
| **Formule FOV du Hangar** | `2·asin(\|extents\|/‖cameraPos−lookAt‖)·(180/π)` (constante `.rdata` `57,29578`) + `_3dUIFOVOffset` + `InGamePreviewFOVOffset` unité/cosmétique | `deck_unite/09` §2.2.1 |
| **Repli du deck vide** | `PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis `LocalDeckStorage.Save()` | IL `ClientDeckSelector.GetSelectedDeck` |
| **Layout des 8 slots** | `_deck` de `GlobalConfigDefinition.asset` (identique 2022/2026) : 2 Core, Foundry, Starforge, AdvancedFoundry, AdvancedStarforge, 2 wildcards | `deck_unite/03` §2.2 |
| **Format hex du deck** | `u0-u1_..._a0-a1`, hex majuscule sans padding, `-` et `_`, slots de fin coupés | `deck_unite/fonctions/03` |
| **`RenderContextId`** | `context.GetInstanceID()` (clé du demandeur), pas un index de scène | `deck_unite/fonctions/08` |
| **Assignation `UnitPreviewRT`** | sérialisée (caméra + `RawImage`), aucune assignation runtime | `deck_unite/09` §4 |
| **Comportement par méthode du deck** | 11 fiches avec algorithme prouvé + code propre | `deck_unite/fonctions/` |
| **Modèle cosmétique** | 12 labels, 17 slots (1–12 persistés), 107 items ; `CosmeticSlot`/`CosmeticSlotLabel` = tables | `cosmetiques/03` |
| **Loadout cosmétique** | proto `CosmeticLoadout` 12 champs ; `LoadFromProto`/`ToProto` ; `TryResetInvalidCosmeticsToDefault` | `cosmetiques/04` |
| **Sauvegarde cosmétique** | `EquipCosmeticAsset` → `Changed` → `FrontServer.SaveCosmetic` → `SaveCosmeticLoadoutRequest` | `cosmetiques/04` |
| **Écran de sélection cosmétique** | id `12`, 4 conteneurs (30/28/86/116), mapping catégorie → conteneur | `cosmetiques/05` |
| **Aperçus cosmétiques** | 2D (matériau/sprite), 3D (Hangar → `UnitPreviewRT`), vidéo (`VideoPlayer` → `CosmeticPreviewRT`) | `cosmetiques/06` |
| **Couleurs d'armée** | `ArmyColorsManager` → `MapArmyColors` / lumières / VFX | `cosmetiques/07` |
| **Emotes / sprays** | `EmoteSystem`, `SpraySystem`, `EmoteCommand`, `SprayMapCommand` | `cosmetiques/08` |

---

## 2. Blocages réels

| Sujet | Statut | Pourquoi (preuve) | Ce qui est déjà documenté |
|---|---|---|---|
| Ordre des appels backend retail | **LIMITE (externe)** | l'ordre **client → front** est observé (`04_contrats_front.md` §9.4, journaux réels) ; l'ordre **front → backend** n'est pas observable (backend retail non livré) | séquence client→front complète, contrats des 11 services, serveur de référence (`services/12`) |
| GUID Addressables des **prefabs d'unités** | **RÉSOLU (64/64)** | les `UnitDefinition_*.asset` référencent 64 `PrefabAsset` ; **63** sont dans `_catalog_guid_path.tsv (carte regeneree)` (ex. Gunbot `4f5624a4…` → `Gunbot`). `UnitDefinition_Hunter` (`1983287f…`) resout vers `Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab` (bundle `b482ef54…`). | `deck_unite/10` §2, `deck_unite/fonctions/05` |
| GUID Addressables **VFX / textures spéciales / cockpit** | **RÉSOLU (sauf 2 swaps VFX)** | `_Hologram_Noise` = `scanline_distorted.png` (GUID export `31a687e3...`, catalogue `60dca22f...`, bundle `c072a1a9...`) ; la scène cockpit `b0e7222a...` est absente du catalogue → repli `UIMenuCanvas`. les 2 GUID de swaps hologramme sont **resolus (2026-11-09)** : `Unit_Hologram_Mat.mat` (`39af84c3...`, x2) et `Unit_Glass_Hologram_Mat.mat` (`84234e9d...`, x1), bundle `22afcd27...` | `ui_menus/shaders/03_sg_ui_hologram.md` §3.1, `deck_unite/09` §5.9 |
| Usage réel debug / A-B | **RÉSOLU (mécanisme)** | champs (`feature_flags`, `server_flags`, `a_better_choice_experiments`), requêtes (`ABetterChoiceGetUserExperiments`, `GetAccountFeatureFlags`) et consommation client documentés ; seules les **valeurs** viennent du backend | `reseau_et_steam/services/06` §4.4, `rgame_generated/02_front.md` §6 |

> Il reste une seule **contrainte externe** : le backend retail (l'ordre
> front → backend n'est pas observable). Le ticket Valve réel est **résolu**
> (chemin Steam réel) et le pont d'inventaire natif est **résolu** (voir §5b). `_Hologram_Noise`,
> la scène cockpit et le mécanisme A/B sont **résolus** ; les prefabs d'unités
> sont résolus à 63/64. Les approches alternatives (extraction des bundles,
> émulation du front, lecture des `.proto`) sont documentées dans les fiches de
> domaine.

---

## 3. Mesures non réalisées (pas des fonctions non décrites)

Ces éléments sont des **observations d'exécution** ou des **assets absents**,
pas des descriptions manquantes. Aucun ne bloque l'écriture de code.

1. validation d'un ticket Steam 480 auprès de la Steam Web API (clé éditeur) ;
2. capture HTTP/2 (`nghttp2`) des en-têtes exacts ;
3. partie à deux comptes Steam réels ;
4. rejeu des 5 dialogues UI catalogueés mais non ouverts (`38`, `43`, `44`,
   `45`, `75`) : assets présents, aucun déclencheur câblé dans ce build ;
5. branches dégénérées de l'évaluateur flou (`IA/02`) : n'apparaissent pas
   dans l'authoring retail ;
6. ~~format binaire `.height.bytes`~~ **résolu le 2026-11-05** : le client ne le
   lit pas. `MapMeta` n'a aucun champ hauteur ; `MapMeta.LoadMapData`
   (`0x3DBF660`) génère `_cellData` depuis `PathfindTexture`, et `SystemHeight`
   reçoit sa hauteur d'un composant runtime (`0xBBFF0DB`) ;
7. ~~texture `_Hologram_Noise` (`UIHologram`) : absente de tous les bundles~~ **résolu le 2026-11-06** : c'est `scanline_distorted.png` (GUID export `31a687e3...`, catalogue `60dca22f...`, bundle `c072a1a9...`) ; voir `ui_menus/shaders/03_sg_ui_hologram.md` §3.1 ;
8. ~~scène cockpit (`b0e7222a...`) : GUID absent du catalogue~~ **résolu le 2026-11-06** : le GUID n'est pas dans le catalogue Addressables (seul `RGameMenuScene.unity` y est) ; le repli `UIMenuCanvas` est le chemin livré, reconstruction documentée dans `deck_unite/09` §5.9 ;
9. `PlayMainScreen` : asset hérité, aucun chargement runtime observé.
10. dialogues retail **spécialisés** : les interactions ouvrent
   `Common_SimpleDialog` (ou le dialogue de caisse quand le prefab suffit). Les
   dialogues dont le contenu vient d'un ViewModel absent
   (`Shop_PurchaseItemDialog`, `Shop_HCPurchaseDialog`, `Shop_RewardUnlockDialog`,
   `Battlepass_SeasonWelcomeDialog`, `LoadSaveDeckPopup`,
   `Quests_DailyWeeklyDialog`, `Play_LeagueInfoDialog`, `PostGame_*`...) ne sont
   pas encore remplis. Inventaire et déclencheurs :
   `../ui_menus/15_dialogues_secondaires.md` ; état du câblage :
   [`../../unity/INTERACTIONS_FR.md`](../../unity/INTERACTIONS_FR.md).
11. rendu du menu : dépend encore de l'**exposition** de la caméra HDRP. Les
   couleurs des matériaux SSU sont HDR (jusqu'à 27) et le retail compose l'UI
   avec bloom coupé et une exposition fixe. À calibrer sur la capture retail
   (voir [`../../unity/SHADERS_FR.md`](../../unity/SHADERS_FR.md)).
12. **Libellés `inféré` résiduels dans `IA_Navigation_Collisions/`** : ils portent
    sur la **sémantique** de champs/constantes d'une bibliothèque native
    **sans symboles** (`Simulation.dll`) et non sur un contrat d'API affirmé.
    Preuve d'épuisement : désassemblage natif, comparaison des tailles de
    structures, runtime Frida, `MapFrame` flatbuffer ; les fiches
    `04_pathfinding.md`, `05_collisions.md`, `02_moteur_fuzzy.md` et
    `fonctions/*` marquent chaque point. Les labels concernés sont listés dans
    [`../IA_Navigation_Collisions/09_etat_et_limites.md`](../IA_Navigation_Collisions/09_etat_et_limites.md).
13. **Libellés `inféré` résiduels dans `ui_menus/shaders/`** : association
    nom ↔ offset de paramètres HDRP et sens de `FadeOut` (`12_pieges_et_limites.md`).
    Ce sont des **lectures de bytecode DXBC** ; les shaders concernés sont
    listés dans la même fiche avec l'alternative de résolution.
14. **Limites de méthode converties (2026-11-09, audit « inféré » → 0)** : les
    affirmations d'exécution qui ne sont pas énumérées instruction par
    instruction sont désormais marquées **limite** (jamais « inféré ») :
    - ordre d'écriture champ par champ de `ProtocolUtil.BuildStaticGameConfig`
      (`RGame/06` §7) — le corps est prouvé (`0x3DC9840`), l'énumération non
      reproduite ;
    - ordre d'itération de `VariableRegister.ReaderWriters` (`RGame/07`) —
      `LoadInternal` `0x3B0DB80` prouvé, l'ordre d'ajout de la liste non énuméré ;
    - constante de bucket passée à `AssetMemoryManager.LoadAsset` (`ui_menus`,
      inlinée par appel) ;
    - filtres `GameFilters` appliqués dans `Simulation.dll` (natif) ;
    - cadence/regroupement de la télémétrie (`RGame/10`) non mesurés.

    Le tracker [`../stack/05_audit_inference.md`](../stack/05_audit_inference.md)
    rend **0** `claim` ; les mentions restantes sont des légendes de méthode.

> **Résolus depuis** : sémantique du booléen `[+0x30][+0x10]`
> (`MenuSceneManager.IsCockpitLoaded`, `0x3B6F910`) ; valeur Doozy
> `_eventType = 19` (`SoundEventType.MenuTransition`) ; script HDRP
> `1629627135` (MonoBehaviour `RGame.dll` sans champ sérialisé, custom pass).

Voir [`../reseau_et_steam/10_etat_limites_et_questions.md`](../reseau_et_steam/10_etat_limites_et_questions.md)
§5 et [`../ui_menus/11_etat_et_verifications.md`](../ui_menus/11_etat_et_verifications.md)
§9.

---

## 4. Deck d'unité — points PARTIAL / inférés

Aucun `BLOCKER`. Le deck est entièrement documenté (`../deck_unite/`), y compris
le **comportement par méthode** (`../deck_unite/fonctions/`, 11 fiches).

**Résolus le 2026-11-06 (seconde passe)** :

- **formule FOV** de `UnitPreviewScene.CalculateViewParams`
  (`fov = 2·asin(|extents|/|cameraPos−lookAt|)·180/π`, constante `57,29578`
  dans `.rdata`, offsets `_3dUIFOVOffset` + `InGamePreviewFOVOffset`
  unité + cosmétique) ;
- **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck` décodé par IL) ;
- **layout réel des 8 slots** (`GlobalConfigDefinition.asset`, identique
  2022/2026) ;
- **format hexadécimal** (`Deck.ToHexString` / `LoadFromHexString`) :
  `u0-u1_..._a0-a1`, hex majuscule sans padding, `-` et `_`, slots de fin
  coupés ;
- **`UnitPreviewInstance.RenderContextId`** : `context.GetInstanceID()`, clé
  d'identité du demandeur ;
- **assignation de `UnitPreviewRT`** : sérialisée (caméra + `RawImage`), aucune
  assignation runtime ;
- **nombre de colonnes de la grille de sélection** : 1 (slot normal) ou 2
  (wildcard), pas 3.

**Points encore PARTIAL** : **aucun** pour le deck. Les seules limites sont des
assets absents du build ou des mesures externes (§2–3 ci-dessus).

---

## 5. Cosmétiques

Aucun `BLOCKER`, aucun `PARTIAL`. Le domaine est entièrement documenté
(`../cosmetiques/`), y compris le **comportement par méthode**
(`../cosmetiques/fonctions/`, 8 fiches).

**Résolu le 2026-11-06** :

- **modèle** : 12 labels, 17 slots (1–12 persistés), 107 items ;
  `CosmeticSlot`/`CosmeticSlotLabel` sont des tables ;
- **loadout** : proto `CosmeticLoadout` 12 champs, mappés aux 12 clés de
  `ClientGlobalConfigDefinition` ;
- **persistance** : `LoadProfileData` → `LoadFromProto` →
  `TryResetInvalidCosmeticsToDefault` → resauvegarde → `Changed += SaveCosmetic` ;
- **écran** : id `12`, 4 conteneurs, mapping `Category->ItemContainersIndex` ;
- **aperçus** : 2D, 3D (Hangar → `UnitPreviewRT`), vidéo (`VideoPlayer` →
  `CosmeticPreviewRenderTexture`) ;
- **couleurs d'armée** et **emotes/sprays**.

**Limites externes** (pas des fonctions non décrites) :

| Sujet | Statut | Raison |
|---|---|---|
| pas de scène cosmétique dédiée | **limite de conception** | l'aperçu 3D réutilise le Hangar |
| slots 13–17 hors loadout | **limite de conception** | 12 champs proto fixes |
| `CosmeticPreviewRenderTexture` absente de l'export | **BLOCKER asset** | présente dans le bundle `2fa2…` |
| propriété Steam | **RÉSOLU (2026-11-09)** | pont d'inventaire natif : 122 itemdefs (74 cosmétiques + 46 unités + 2 monnaies) ; `steam/16` §8 |

---

## 5b. Steam et Warpath

**Statut** : **résolu** pour la documentation et l'implémentation de référence.

| Sujet | Statut | Preuve |
|---|---|---|
| stack Steam complète | **résolu** | [`../steam/01_cartographie_stack.md`](../steam/01_cartographie_stack.md) |
| init/callbacks/pompe | **résolu** | [`../steam/02_initialisation_et_callbacks.md`](../steam/02_initialisation_et_callbacks.md) |
| auth/ticket | **résolu** | [`../steam/03_authentification_et_login.md`](../steam/03_authentification_et_login.md) |
| inventaire/entitlements | **résolu** | [`../steam/04_inventaire_et_entitlements.md`](../steam/04_inventaire_et_entitlements.md) |
| générateurs/craft/achat | **résolu** | [`../steam/05`](../steam/05_generators_et_lootbox.md), [`06`](../steam/06_craft_et_doublons.md), [`07`](../steam/07_achat_et_microtransactions.md) |
| remote storage | **résolu** | [`../steam/08_remote_storage.md`](../steam/08_remote_storage.md) |
| amis/rich presence/join | **résolu** | [`../steam/09_amis_richpresence_et_join.md`](../steam/09_amis_richpresence_et_join.md) |
| locale/identité/watermark | **résolu** | [`../steam/10_locale_identite_watermark.md`](../steam/10_locale_identite_watermark.md) |
| scènes/chargement | **résolu** | [`../steam/11_scenes_et_chargement.md`](../steam/11_scenes_et_chargement.md) |
| modèle Warpath | **résolu** | [`../warpath/03_modele_de_donnees.md`](../warpath/03_modele_de_donnees.md) |
| progression/niveaux | **résolu** | [`../warpath/04_progression_et_niveaux.md`](../warpath/04_progression_et_niveaux.md) |
| récompenses/claim | **résolu** | [`../warpath/05_recompenses_et_claim.md`](../warpath/05_recompenses_et_claim.md) |
| premium/achat de niveaux | **résolu** | [`../warpath/06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md) |
| acquisition cosmétiques | **résolu** | [`../warpath/08_acquisition_cosmetiques.md`](../warpath/08_acquisition_cosmetiques.md) |
| implémentation de référence | **résolu** | `serveur/steam_emu/` (31 tests) |

**Limites explicites** (pas des fonctions non décrites) :

| Sujet | Statut | Raison |
|---|---|---|
| `BattlePassRuntime.Init` | **résolu** | VA `0x180845F80`, IL `this[0x78] = accountService` ; adresse partagée par *identical code folding* |
| `UpgradeBattlePassLevel` | **résolu (négatif)** | IL + natif : validation d'index seulement, aucune transaction ; fonctionnalité inachevée du build 37822 |
| DLL `steam_api64.dll` maison | **hors périmètre** | l'ABI Valve (vtables) n'est pas reproduite ; le transport est documenté dans `serveur/steam_emu/native/README_FR.md` |
| ticket Valve réel | **RÉSOLU (chemin Steam réel)** | vérifié le 2026-11-08 : `bypass_steam_auth = false` + Steam réel (AppID 480 forcé par le proxy) → `login STEAM ... ticket=234 octets` (`front_emu.log`) ; l'émulateur `steam_emu` émet toujours un ticket factice (limite de l'émulateur, pas du chemin réel) |
| **pont d'inventaire Steam natif** (`ISteamInventory`) | **RÉSOLU (2026-11-09)** | 17 exports plats + 2 overrides `SteamAPI_ManualDispatch_*` + `GetResultItems(NULL) -> true` ; le client charge **122 items** (74 cosmétiques + **46 unités** + 2 monnaies), `GetUnitUnlockedFlags` renvoie `Owned` **90/90** (mesure Frida) et le login aboutit. `k_iCallback` de `SteamInventoryFullUpdate_t` **prouvé = 4701**. Recette : [`../steam/16_pont_inventaire_steam.md`](../steam/16_pont_inventaire_steam.md) §8.3. Limites : valeurs `type`/`tags` approximatives. Le **build** ne contient pas d'`EntitlementTable` (`steam/16` §8.7), mais les **bundles réels** viennent du cache Steam et sont servis ; depuis LOT-30 la boutique mock `12/13/14/25` est servie en `type=Bundle` et l'achat est accordé par le proxy (`ExchangeItems`) : [`../steam_stack/services/12_boutique.md`](../steam_stack/services/12_boutique.md) |
| **catalogue de définitions** (`EntitlementCache`) | **RÉSOLU (2026-11-09)** | `GetItemDefinitionIDs(NULL) -> true` + callback `SteamInventoryDefinitionUpdate_t` (4702) ; **138 clés** (`ba_entcfg_fields.js`, 2026-11-10), dont les 4 ids de `MockShopData` (10/10 résolvables) |

---

## 5c. VFX

**Statut** : **résolu** pour la documentation et les recettes.

| Sujet | Statut | Preuve |
|---|---|---|
| pipeline d'événements | **résolu** | [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md) |
| `VisualEffectManager` / pool | **résolu** | [`../vfx/04_visual_effect_manager_et_pool.md`](../vfx/04_visual_effect_manager_et_pool.md) |
| instanced GPU / binders | **résolu** | [`../vfx/05_instanced_vfx_et_binders.md`](../vfx/05_instanced_vfx_et_binders.md) |
| tracers / projectiles / impacts | **résolu** | [`../vfx/06_tracers_projectiles_et_impacts.md`](../vfx/06_tracers_projectiles_et_impacts.md) |
| décalques / sprays / emotes | **résolu** | [`../vfx/07_decals_sprays_et_emotes.md`](../vfx/07_decals_sprays_et_emotes.md) |
| matériaux / shader properties | **résolu** | [`../vfx/08_materiaux_et_shader_properties.md`](../vfx/08_materiaux_et_shader_properties.md) |
| VFX UI / shaders | **résolu** | [`../vfx/09_ui_vfx_et_shaders.md`](../vfx/09_ui_vfx_et_shaders.md) |
| assets / Addressables | **résolu** | [`../vfx/10_assets_et_addressables.md`](../vfx/10_assets_et_addressables.md) |
| scènes / chargement | **résolu** | [`../vfx/11_scenes_et_chargement.md`](../vfx/11_scenes_et_chargement.md) |
| recettes / pièges / vérifications | **résolu** | [`../vfx/13`](../vfx/13_recettes.md), [`14`](../vfx/14_pieges_et_limites.md), [`15`](../vfx/15_verifications.md) |

**Limites explicites** :

| Sujet | Statut | Raison |
|---|---|---|
| site de `new VisualEffectManager` / `new VisualEffectPool` | **résolu** | `RGameSingleton..ctor` `0x183DEA900` ; `Init` prouvé |
| corps exact de `<ProcessUpdate>d__11.MoveNext` | **contrat** | la coroutine appelle `ReclaimVisualEffects` |
| contenu intégral des 34 `EventConfigAsset` | **données** | volumineux ; structure prouvée par échantillon |
| graphes `.vfx` (nodes) | **asset** | binaires ; reconstructibles dans Unity |
| 2 GUID de swaps hologramme | **asset absent** | voir `deck_unite/09` §5.9 |
| trajectoire des projectiles | **simulation** | `Simulation.dll` |

---

## 5d. Usage réel des packages sans référence — **résolu en LOT-22**

**Statut** : **résolu**. La méthode est le scan de **tous** les assets
(`Battle Aces_Data` + 133 bundles Addressables) : chaque `MonoBehaviour` est
résolu vers son `MonoScript` (référence externe inter-bundle comprise), ce
qui donne l'usage réel — là où la lecture du C# ne suffit pas.

| Sujet | Statut | Preuve |
|---|---|---|
| `MagicaCloth2` | **UTILISÉ** (assets) | 5 classes / **21** composants sur `Kraken_Prefab.prefab` et `RecallShocker_Prefab.prefab` |
| `Flexalon` | **UTILISÉ** (assets) | 3 classes / **1 253** composants (`FlexalonObject`, `FlexalonResult`, `Flexalon`) |
| `Sirenix` (Odin) | **éditeur seulement** | 0 composant ; 1 asset `GlobalSerializationConfig` |
| `VolumetricWarFogRuntime` | **UTILISÉ** (assets+code) | 2 classes / 12 composants sur les scènes de carte ; `VolumetricFogOfWar` cité par `Map.cs` / `FogOfWarManager.cs` |
| `ALINE` | **UTILISÉ** (code) | `Drawing.CommandBuilder` dans `AIManager` et `DebugDrawingJob` ; 0 composant |
| `Febucci` (TextAnimator) | **UTILISÉ** | 17 classes / 79 composants (LOT-21) |
| `Tayx.Graphy`, `SimpleFileBrowser`, `CommandTerminal`, `UI.Compass`, `UnityUIExtensions` | **UTILISÉS** | voir [`../packages/04_packages_utilises.md`](../packages/04_packages_utilises.md) |
| `UltEvents`, `HonkPerf.*`, `GoogleApiFree`, `CsvUtil`, `Hextant`, `UniversalRenameTool`, `AutoTranslateUI`, `SimpleInterfaceTranslateApi` | **NON UTILISÉS** | 0 composant **et** 0 type cité |

**Mesure** : 114 880 `MonoBehaviour`, **114 857 résolus (99,98 %)**, 886 classes,
35 assemblies posés sur 82. Les 23 non résolus sont expliqués (21 scripts
manquants `{0,0}` + 2 ressources *builtin*).

**Livrables** : [`../packages/README.md`](../packages/README.md) (10 fiches
transverses + 11 fiches de package + 4 fonctions), script
`serveur/analysis/_audit_prefab_scripts.py`.

**Limites explicites** (données, pas contrats) :

1. contenu interne des bibliothèques tierces (algorithmes) — hors périmètre ;
2. versions des DLL : pas de ressource Win32, valeurs **indicatives** ;
3. instanciation runtime d'un prefab : non observable sur disque (dépend du flux
   de jeu, documenté par les autres lots).

---

## 5e. Systèmes de gameplay

**Statut** : **résolu** pour le contrat, l'ordre et les 31 systèmes.

| Sujet | Statut | Preuve |
|---|---|---|
| contrat et ordre d'`InitSystems` | **résolu** | [`../systems/02_contrat_et_ordre.md`](../systems/02_contrat_et_ordre.md) |
| boucles `ProcessUpdate`/`ProcessLateUpdate`/`Reset` | **résolu** | [`../systems/fonctions/02_boucles.md`](../systems/fonctions/02_boucles.md) |
| 31 systèmes | **résolu** | [`../systems/services/`](../systems/services/README.md) |
| settings | **résolu** | [`../systems/settings/README.md`](../systems/settings/README.md) |

**Limites explicites** :

| Sujet | Statut | Raison |
|---|---|---|
| deux appels `ProcessUpdate` de `ServiceManager` | **résolu** | slot vtable `+0x228` lu à l'exécution (`frida_vtable3.log`) |
| `MaxSteps` de `DirectionalSectorSystem` / `UnitInterpolationSystem` | **résolu** | `mov eax, 3` (`0x1806F8B00`), `mov eax, 2` (`0x1806F7C10`) |
| taille de `_rayHitCache` | **résolu** | `new RaycastHit[1]` |
| ordre des lumières à priorité égale | **résolu (non garanti)** | la file ne stocke aucun ordre d'insertion |
| formule de vie | **résolu** | `percent = current / max` (`divss`) |
| ratio des gisements | **résolu** | `left / total` (offsets flatbuffer `0xC`/`0xA`) |
| condition `ExpansionBuiltSignal` | **résolu** | `ResourceBuildingData.ActiveWorkerCount != 0` |
| instanciation de `ProfilingSystem` | **résolu (négatif)** | aucun site de construction |
| instanciation de `ProfilingSystem` | **résolu (négatif)** | aucun site de construction |

**Anomalie prouvée (pas un blocker)** : `BalanceOfPowerSystem.Reset` et
`DynamicResolutionSystem.Reset` ont un **corps vide** (`0x186AF170`). Les
alertes de balance of power ne se réarment donc pas entre deux parties dans le
même processus ; le réglage de résolution dynamique persiste. Contournement :
réinstancier le système ou patcher `Reset`.

---

## 5f. Collections et component buffers

**Statut** : **résolu** pour la structure, les algorithmes et les 77 types.

| Sujet | Statut | Preuve |
|---|---|---|
| indexation sparse (`Lookup` 0/1/2/3) | **résolu** | [`../collections/fonctions/01_sparse_core.md`](../collections/fonctions/01_sparse_core.md) ; `0x183781CE0`, `0x1837884C0`, `0x183787770` |
| offsets `SparseSet` / `NativeSparseSet` | **résolu** | ctors `0x183787BB0` / `0x183787550` |
| identité versionnée (20/12 bits) | **résolu** | [`../collections/fonctions/02_entityid.md`](../collections/fonctions/02_entityid.md) ; `0x1837863E0` |
| buffers de composants (`ComponentBuffer`, `ComponentArrayBuffer`) | **résolu** | [`../collections/services/07`](../collections/services/07_componentbuffer.md), [`08`](../collections/services/08_componentarraybuffer.md) |
| frame de simulation + historique | **résolu** | [`../collections/services/10`](../collections/services/10_simframe_buffers.md), [`11`](../collections/services/11_simframecollection.md) |
| sélection et leader | **résolu** | [`../collections/fonctions/03_selection.md`](../collections/fonctions/03_selection.md) |
| structures génériques | **résolu** | [`../collections/services/14`](../collections/services/14_generiques.md) |
| couverture des 77 types | **résolu** | `_audit_roadmap_types.py` → 77, 0 absent |

**Limites explicites** (toutes levées) :

| Sujet | Statut | Preuve |
|---|---|---|
| corps des méthodes génériques | **résolu** | `il2cpp.json` (`addressMap`) → instanciations concrètes désassemblées (`_dis_coll_generics.u8.txt`) |
| `EntityComponentBuffers.SimFrameUpdate` (`0x183110D50`) | **résolu** | corps = `_lastFrameBuffers = last ; _currentFrameBuffers = current` |
| nom du champ `EntityConfig+0x20` (score de `PickBestLeader`) | **résolu** | **`LeaderPriority`** (dump managé) |
| axes exacts de `FlipPerspective` | **résolu** | vecteurs → **`(-x, y, -z)`** (masque `-0.0f` `0x1864E5E00`) |

Seule mesure restante : les **valeurs runtime** (positions/PV réels), qui
nécessitent une partie et ne bloquent pas l'écriture de code.

---

## 5bis. Signaux (LOT-03) — résolu

**Statut** : **résolu** pour le mécanisme, l'ordre de distribution, les 86 types
et la carte producteurs/abonnés.

| Sujet | Statut | Preuve |
|---|---|---|
| ordre de distribution (autrefois « inféré ») | **résolu** | `HandlerCollection<T>.Handle` `0x1817E67A0` → itère `_handlers` dans l'ordre d'abonnement |
| Add/Remove pendant distribution | **résolu** | `_pendingCollectionChanges` ; `Add` `0x1817E63F0`, `Remove` `0x1817E65F0`, application `0x1817E6BC0` |
| unbox de `PostSignal(object)` | **résolu** | `IHandlerCollection.Handle(object)` `0x1817E6980` (compare `[box+0x40]`, lève `0x1805E4D90`) |
| instantiations génériques partagées | **résolu** | `AddSignalReceiver<T>` 1 VA `0x1811F2090` (120 inst.) ; `RemoveSignalReceiver<T>` 1 VA `0x1811F4D00` (75 inst.) |
| couverture des 86 types | **résolu** | `_audit_roadmap_types.py Uncapped.Signals` → 86, 0 absent |
| carte producteurs/abonnés | **résolu** | `_signals_map.tsv` (628 entrées) + [`../signals/fonctions/04`](../signals/fonctions/04_carte_producteurs_consommateurs.md) |
| signaux morts / orphelins | **résolu** | 2 absents, 4 postés sans abonné, 3 écoutés sans producteur : [`../signals/services/12`](../signals/services/12_signaux_morts_et_generiques.md) |

**Limites explicites** : les signaux **génériques** (`UIObjectRequestSignal<T>`)
n'ont pas de `MethodInfo` par `T` (contexte `rgctx`) ; usage prouvé par
`UIObjectAccessorComponent<T>` + 678 occurrences dans `il2cpp.json`. Ce n'est
pas une fonction non décrite.

---

## 5ter. Capacités et combat (LOT-04) — résolu

**Statut** : **résolu** pour le cast, le ciblage, les coûts, les charges et les
statuts.

| Sujet | Statut | Preuve |
|---|---|---|
| choix du caster par `AbilityCastType` | **résolu** | `AbilityCasterFactory.InstantiateCasterForAbility` `0x18379DF10` (9 cas, `Passive` → `null`) |
| `TargetUnitOrGround` (composite) | **résolu** | `CompositeAbilityCaster` LIFO `0x18379F050` (unité avant sol) |
| coût des ressources | **résolu** | `AbilityConfig.MetCost(..., out)` `0x183E6BB90` (retour `primary && secondary`) |
| charges / cooldown | **résolu** | `SimAbilityChargeExtensions.CanCast` `0x183E5AE80` |
| contrainte de ciblage | **résolu** | `TargetAbilityConstraintConfig.FromProto` `0x1837B5C70` |
| statuts | **résolu** | `StatusEffect.ToProto` `0x183DC18D0` |
| couverture du lot | **résolu** | `_audit_roadmap_types.py --types-file _abilities_types.txt` → 118, 0 absent |
| assets | **résolu** | `_abilities_assets2.py` (`AbilityGroup*`, `AttackAbility`, `UnitAbility_*`) |

**Limites explicites** : les définitions de `Modifier`/`AttackModifier`
(LOT-08) et les conditions complètes (LOT-11) sont hors périmètre ; elles sont
référencées, pas redocumentées.

---

## 5quater. Objectifs, FTUE et Proving Grounds (LOT-05) — résolu

**Statut** : **résolu** pour le modèle, l'exécution, les graphes et les 207
assets.

| Sujet | Statut | Preuve |
|---|---|---|
| `StartMission` = déclenchement du graphe | **résolu** | `0x183D73AD0` (StateMachine `+0x88`) |
| cycle `Enter`/`Exit` | **résolu** | `0x183D7D500` / `0x183D7E8A0` |
| états et transitions FTUE | **résolu** | `FTUEtutorial` : 3 états, `Tutorial1`/`Tutorial2` |
| états et transitions menu | **résolu** | `MainMenuTutorial` : 6 états, 10 transitions |
| unités de graphe | **résolu** | 45 unités (`_objectives_units.txt`), ports + `Await` |
| 207 assets | **résolu** | `_objectives_assets.py` (fileID + GUID) |
| couverture des 119 types | **résolu** | `_audit_roadmap_types.py --types-file _objectives_types.txt` → 119, 0 absent |
| piège fileID/GUID | **résolu** | 2 StateGraph ≠ `OpponentObjectiveDefinition` |

**Limites explicites** : les conditions concrètes (`Condition`) sont hors
périmètre (LOT-11) ; l'édition des graphes nécessite l'éditeur Unity.

---

## 5quinquies. Animation, Animancer et événements (LOT-06) — résolu

**Statut** : **résolu** pour le pont Animancer, les événements, la timeline et la
synchronisation.

| Sujet | Statut | Preuve |
|---|---|---|
| pont Animancer | **résolu** | `PlayInternal` `0x183BA48B0` |
| `Trigger` ≠ lecture | **résolu** | `0x183BA20A0` (`jmp 0x183BB8410`) |
| choix single/random | **résolu** | `CommonAnimationComponent.Play` `0x183B9C0F0` |
| modes de sync | **résolu** | `AnimationSimSyncMode` + logs |
| marqueurs de timeline | **résolu** | `AnimationEventPostUpdater` `0x183BAA220` |
| couverture des 51 types | **résolu** | `_audit_roadmap_types.py --types-file _anim_types.txt` → 51, 0 absent |
| handles poolés | **résolu** | `UnsafeGenericPool<>` |

**Limites explicites** : la bibliothèque Animancer n'est documentée qu'au niveau
contrat ; le pipeline d'événements est dans LOT VFX.

---

## 5sexies. Audio, mixage, announcer et musique (LOT-07) — résolu

**Statut** : **résolu** pour la lecture, le pool, les canaux, le mixage,
l'announcer, la musique et la localisation.

| Sujet | Statut | Preuve |
|---|---|---|
| point unique de lecture | **résolu** | `AudioManager.PlayAudio` `0x183B3A090` |
| contexte poolé | **résolu** | `TryGetPlaybackContext` `0x183B3A7C0` |
| pool de sources (512) | **résolu** | `AudioSourceManager.GetAvailableAudioSource` `0x183B9F5D0` |
| dispatch des conteneurs | **résolu** | 6 états (`0x183B2DCE0` … `0x183B2FA20`) |
| sélection de clip | **résolu** | `SoundCollectionState.GetNextSoundClip` `0x183CBD0C0` |
| canaux et limites | **résolu** | `AudioChannelState.CanPlaySound` `0x183B29C10` |
| mixage | **résolu** | `AudioManager.PlayMixerEvent` `0x183B38E60` |
| announcer | **résolu** | `AnnouncerManager.TriggerAlertEvent` `0x183B28040` |
| musique | **résolu** | `MusicManager` (`0x183CB9A00`, `0x183CBA070`, `0x183CBB4A0`) |
| couverture des 79 types | **résolu** | `_audit_roadmap_types.py --types-file _audio_types.txt` → 79, 0 absent |

**Limites explicites** : `AudioContainerPlayable` (Timeline) = LOT-06 ; audio UI
= LOT-12 ; `LargeGroupAudioSystem` = LOT-01.

---

## 5septies. EntityConfig, valeurs, prédicats, tables et conversion (LOT-08) — résolu

**Statut** : **résolu** pour `EntityConfig`, les valeurs, prédicats,
modificateurs, `IntKey`/`IntTable`/`IntegerElement`, les filtres de labels et la
conversion `GlobalConfig`.

| Sujet | Statut | Preuve |
|---|---|---|
| `EntityConfig.FromProto` | **résolu** | `0x183E6CB70` |
| attributs | **résolu** | `0x183E6DD90` / `0x183E6DDF0` |
| prédicats | **résolu** | `0x1806D5BA0` … `0x183B8C740` |
| modificateurs | **résolu** | `0x183B8D1A0` … `0x183B8D9A0` |
| `IntKey`/`IntTable` | **résolu** | `0x1818FCB40` / `0x1818FDFA0` |
| filtres de labels | **résolu** | `0x1817D18A0` / `0x1817D15E0` |
| conversion globale | **résolu** | `0x183DB25E0` / `0x183E6F820` |
| couverture des 89 types | **résolu** | `_audit_roadmap_types.py --types-file _entityconfig_types.txt` → 89, 0 absent |

**Limites explicites** : `AbilityDefinition`/`AttackDefinition`/`UnitDefinition`
= LOT-04 ; `ProvingGroundsDefinition` = LOT-05 ; `AI*Definition` = LOT-10 ;
runtime quêtes/social/régions = LOT-14.

---

## 5octies. Fog of War, minimap et volumétrique (LOT-09) — résolu

**Statut** : **résolu** pour le Fog of War, la minimap et le plugin volumétrique.

| Sujet | Statut | Preuve |
|---|---|---|
| `FogOfWarManager.Init` | **résolu** | `0x183D9E680` |
| compute de visibilité | **résolu** | `0x183DA37B0` / `0x183DA3D10` |
| blur | **résolu** | `0x183D9E150` |
| overlay HDRP | **résolu** | `0x183DA2050` |
| qualité | **résolu** | `0x183D9FE60` / `0x18371D710` |
| minimap | **résolu** | `0x183B4CB80` / `0x183B52080` |
| volumétrique | **résolu** | `0x1854A0430` / `0x18549BD40` |
| couverture des 33 types | **résolu** | `_audit_roadmap_types.py --types-file _fog_types.txt` → 33, 0 absent |

**Limites explicites** : shaders GPU non désassemblés (noms de propriétés) ;
maths LBM du plugin tiers ; caméra/entrées = LOT-13 ; UI réglages = LOT-12.

---

## 5nonies. Points repérés par LOT-09 et différés (enregistrés)

LOT-09 (Fog of War / minimap / volumétrique) dépend de types qui **ne sont pas
encore documentés**. Ils sont désormais inscrits dans la feuille de route, à
leur lot ; aucun n'est perdu :

| Type / domaine | Lot responsable | Inscrit dans |
|---|---|---|
| `CameraController`, `PlayerInputHandler`, `CameraFrustumRenderer`, `MinimapInputHandler` | LOT-13 (`world_input/`) | [LOT-13](09_roadmap_documentation.md) |
| `FogOfWarSettingModel`, `ApplyBlurRT` | LOT-12 (`ui_vm/`) | [LOT-12](09_roadmap_documentation.md) |
| `AlertPrefabsConfig` | LOT-14 (`quests_social/`) | [LOT-14](09_roadmap_documentation.md) |
| package `com.tencent.lqt.volumetric-war-fog` (LBM, ray marching) | LOT-09 (`fog_of_war/`) | [LOT-09](09_roadmap_documentation.md) |

**Déjà documentés** (vérifié) : signaux LOT-03 (`MapLoadedSignal`,
`LocalArmyChangedSignal`, `PerspectiveArmyColorsChangedSignal`,
`InGameUICreatedSignal`) ; `UnitSelector` (LOT-04) ; `ArmyColorsManager`
(`cosmetiques/07`) ; `MapManager` (`RGame/fonctions/04_carte.md`) ;
`BlurCustomPass` (`ui_menus/shaders/02_sg_ui_blur.md`) ; `EntitySpriteTable`
(listé dans `RGame/06` + mécanisme `IntTable` en LOT-08).

**Interface des shaders** extraite dans
[`../fog_of_war/annexes/shaders_et_kernels.md`](../fog_of_war/annexes/shaders_et_kernels.md) ;
seul le **corps HLSL** reste non récupérable (bytecode DXBC compilé).

---

## 5decies. IA managée (LOT-10) — résolu

**Statut** : **résolu** pour les règles, les organisers, les profils, le runtime
et le **lien natif**.

| Sujet | Statut | Preuve |
|---|---|---|
| `IRuleOrganizer.GetRules` | **résolu** | `0x183DA65E0` |
| `HQRule.get_Rules` (partagé) | **résolu** | `0x183DA6D00` |
| `AIFuzzyTuning.GetAllRules` | **résolu** | `0x1837B7340` / `0x1837B7B90` |
| `UpdateAIRuleData` → flatbuffer → `AIProgram` | **résolu** | `0x183B96720` |
| `BuildFlatBuffer` | **résolu** | `0x183B94650` |
| conversions `ToProto` | **résolu** | `0x183E1C5B0` / `0x183DFFB30` / `0x183E0C640` |
| `AIManager` / `AIPlayerProcess` | **résolu** | `0x183B96D60` / `0x183B7A0D0` |
| couverture des 57 types | **résolu** | `_audit_roadmap_types.py --types-file _ai_types.txt` → 57, 0 absent |

**Limites explicites** : moteur flou natif = `IA_Navigation_Collisions/` ;
protos/flatbuffers générés = `reseau_et_steam/rgame_generated/`.

---

## 5undecies. Conditions, exigences et labels (LOT-11) — résolu

**Statut** : **résolu** pour le contrat, les 55 conditions, les exigences, les
labels/caches et les filtres de quête.

| Sujet | Statut | Preuve |
|---|---|---|
| combineur AND/OR | **résolu** | `0x183BD1650` |
| `GroupCondition`/`NotCondition` | **résolu** | `0x183BC31F0` / `0x183BC4140` |
| conditions de label | **résolu** | `0x183BD0D30` → `0x183BD12B0` |
| cache de labels | **résolu** | `0x18377FCD0` |
| `MeetRequirement` / exigences d'état | **résolu** | `0x183E1CFB0` / `0x183BD9BA0` / `0x183BE4A60` / `0x183BE3F20` |
| résolution d'exigence | **résolu** | `0x183BDA680` |
| lien IA natif | **résolu** | `0x183B972B0` → `0x183E626D0` |
| couverture des 135 types | **résolu** | `_audit_roadmap_types.py --types-file _cond_types.txt` → 135, 0 absent |

**Limites explicites** : déclenchement effectif = `vfx/03` ; moteur flou natif =
`IA_Navigation_Collisions/` ; corps génériques (`GenericLabelFilter<T>`,
`CachedLabelSet<T>`) non indexés = prouvés par sites d'appel.

---

## 5duodecies. ViewModels et écrans restants (LOT-12) — résolu

**Statut** : **résolu** pour les 202 types `Uncapped.UI` non encore documentés
(ViewModels, models, réglages, binding, composants, accessors, signaux).

| Sujet | Statut | Preuve |
|---|---|---|
| opérateurs de binding | **résolu** | `0x183C7AAA0` / `0x183C7AA50` / `0x183C7AAF0` |
| cycle des réglages | **résolu** | `0x1806AF170` / `0x183D19B10` |
| conversion plein écran | **résolu** | `0x183D0F570` |
| interpolation | **résolu** | `0x183D17830` / `0x183D177A0` |
| fin de partie UI | **résolu** | `UIGameCompletedContent` |
| couverture des 202 types | **résolu** | `_audit_roadmap_types.py --types-file _uivm_types.txt` → 202, 0 absent |

**Limites explicites** : écrans principaux = `ui_menus/` ; drag & drop =
`ui_menus/` ; signaux = LOT-03 ; audio = LOT-07.

---


## 5terdecies. Carte, caméra et entrées (LOT-13) — résolu

**Statut** : **résolu** pour les 13 types carte/caméra/entrées encore absents.

| Sujet | Statut | Preuve |
|---|---|---|
| résolution de marqueur | **résolu** | `0x183B174D0` |
| owner d'événements carte | **résolu** | `0x183DBAA80` / `0x183DBAF00` |
| shake caméra | **résolu** | `0x183BBC350` |
| entrée → signal | **résolu** | `0x183B7EF50` / `0x183B7F020` |
| bouton → input | **résolu** | `0x183E9AC00` / `0x183E9AC30` |
| filtres de collider | **résolu** | `ColliderFilter.cs` |
| couverture des 13 types | **résolu** | `_audit_roadmap_types.py --types-file _world_types.txt` → 13, 0 absent |

**Limites explicites** : systèmes carte = `systems/` ; écrans/entrées principaux =
`ui_menus/` ; pathfinding natif = `IA_Navigation_Collisions/`.

---


## 5quaterdecies. Quêtes, alertes et social (LOT-14) — résolu

**Statut** : **résolu** pour les 20 types quêtes/alertes/social encore absents.

| Sujet | Statut | Preuve |
|---|---|---|
| comptage filtré de quêtes | **résolu** | `0x183DD6750` |
| conversion de quête | **résolu** | `0x183DD9D80` |
| pooling d'alerte | **résolu** | `0x183B24450` |
| abonnements d'alertes | **résolu** | `0x183B220F0` |
| alertes/pings | **résolu** | `0x183B25330` ; `AlertType`/`PingType` |
| données joueur/social | **résolu** | `0x183DB6C80`, `0x183DB0A70`, `0x183EAE890` |
| couverture des 20 types | **résolu** | `_audit_roadmap_types.py --types-file _quest_types.txt` -> 20, 0 absent |

**Limites explicites** : manager/filtres de quête = LOT-11 ; protos = LOT-15 ;
récompenses UI = LOT-12.

---


## 5quinquies. Protos secondaires (LOT-15) — résolu

**Statut** : **résolu** pour les 9 namespaces secondaires (248 types).

| Sujet | Statut | Preuve |
|---|---|---|
| messages + champs + numéros + oneof | **résolu** | annexes `*Pb.md` régénérées |
| usage client | **résolu** | déduit des consumers |
| énumérations oneof (`*OneofCase`) | **résolu** | section « Énumérations `oneof` » |
| services (`*Service` + RPC duplex) | **résolu** | section « Services » |
| infrastructure gRPC | **résolu** | `*ServiceBase`/`*ServiceClient`/`*PbReflection`/`__Helper_MessageCache` |
| couverture des 248 types | **résolu** | `_audit_roadmap_types.py <namespaces>` -> 248, 0 absent |

**Limites explicites** : 2 descripteurs jamais récupérés (`common_service_data_pb`,
`bi_server_common_pb`) -> annexe `sans_descripteur.md` (noms proto dérivés `†`).

---


## 5sexies. Replay et spectateur (LOT-16) — résolu

**Statut** : **résolu** pour les 3 types replay/spectateur encore absents.

| Sujet | Statut | Preuve |
|---|---|---|
| scaling de lecture | **résolu** | `0x183DE1290` |
| sélection du joueur spectaté | **résolu** | `SpectatedPlayerOption` (record) |
| compteur de spectateurs | **résolu** | `0x183B76E60` |
| caméra spectateur | **résolu** | `0x183DDA830` / `0x183DDB200` |
| couverture des 3 types | **résolu** | `_audit_roadmap_types.py --types-file _replay_types.txt` -> 3, 0 absent |

**Limites explicites** : format `.rep` = `HDRP/10` ; `Replay` managé = `RGame/09`.

---


## 5septies. Assembly-CSharp global (LOT-17) — résolu

**Statut** : **résolu** pour les 92 types de `(global)` (13 noms uniques).

| Sujet | Statut | Preuve |
|---|---|---|
| post-process colorblind | **résolu** | `0x1807CE4A0` / `0x1807CE680` |
| sélecteur plein écran | **résolu** | `0x1807CFA50` |
| scripts de scène | **résolu** | `0x1807CEEC0` / `0x1807D03D0` |
| infrastructure générée | **résolu** | `MonoScriptData`, `__StaticArrayInitTypeSize`, `__JobReflectionRegistrationOutput` |
| couverture des 92 types | **résolu** | `_audit_roadmap_types.py "(global)"` -> 92, 0 absent |

**Limites explicites** : namespace `Folder` (4 types utilitaires) -> **résolu en LOT-20** ;
`GUITHREADINFO` n'existe pas dans `DiffableCs`.

---


## 5octies. IE.RichFX (LOT-18) — résolu

**Statut** : **résolu** pour les 60 types d'effets d'image.

| Sujet | Statut | Preuve |
|---|---|---|
| chargement de shader | **résolu** | `0x1807EA150` / `0x1807F3450` |
| motif de shader | **résolu** | `Hidden/InanEvin/RichFX/<Effet>` |
| paramètres VolumeParameter | **résolu** | `_richfx_api.u8.txt` |
| enums (palette, dither, edge, blend, ratio) | **résolu** | sources |
| couverture des 60 types | **résolu** | `_audit_roadmap_types.py IE.RichFX` -> 63, 0 absent |

**Limites explicites** : shaders RichFX (HLSL/ShaderGraph) non fournis dans
`DiffableCs` ; pipeline HDRP = `HDRP/`.

---


## 5nonies. Fixed-point et maths (LOT-19) — résolu

**Statut** : **résolu** pour les 17 types (FixMath, FixPointCS, FTS).

| Sujet | Statut | Preuve |
|---|---|---|
| représentation Q16.16 / Q32.32 | **résolu** | `Fixed32.cs` / `Fixed64.cs` |
| vecteurs/quaternion | **résolu** | `_fixed_api.u8.txt` |
| conversions | **résolu** | `_fixed_api.u8.txt` |
| temps de simulation fixed64 | **résolu** | `0x183AFE3F0` |
| chargeur de plugins natifs | **résolu** | `0x3B79CA70` / `SystemLibrary.cs` |
| couverture des 17 types | **résolu** | `_audit_roadmap_types.py FixMath FixPointCS FTS` -> 17, 0 absent |

**Limites explicites** : corps des maths (stubs) et tables LUT (données)
prouvés par la source ; usage sim actuel = `long` fixed64.

---


## 5decies. Utilitaires et extensions (LOT-20) — résolu (3 points délimités)

**Statut** : **résolu** pour les 48 types (`Uncapped.Extensions` 19,
`Uncapped.Utils` 4, `Uncapped.Instrumentation` 6,
`Uncapped.FuzzyLogicAI.Debug` 14, `Folder` 4, `FolderInternal` 1).

| Sujet | Statut | Preuve |
|---|---|---|
| Formules maths (`HashCombine`, `Normalize`) | **résolu** | `0x183B08170` / `0x183B08150` |
| CRC-32 (cctor + `Crc32`) | **résolu** | `0x183B081A0` / `0x183B08270` |
| Géométrie (classification plan/sphère, `TestPlanesSphere`) | **résolu** | `0x183B07E60` / `0x183B07F10` |
| JSON (`Wrapper<T>` + `JsonUtility`) | **résolu** | `0x1814BB6B0` → `0x185119630` |
| Pile de listeners (inversion, 4 abonnements) | **résolu** | `0x182C0CBC0` / `0x183C11790` |
| Profilage (`Init`, `ProcessUpdate` vtable +0x228) | **résolu** | `0x183AE7B10` / `0x183AE8F80` |
| Filtres flous (`Contains` cache/rules/output/setId) | **résolu** | `0x1817B61F0` `0x1817B62FE`…`0x1817B649A` |
| Assets fuzzy (listes sérialisées) | **résolu** | décodage binaire : 25/21/30/7 noms, `_rules` 81/89/6 |
| Éditeur `Folder` (`folder_changes.txt`) | **résolu** | `0x180733130` / `0x180733550` |
| couverture des 48 types | **résolu** | `_audit_roadmap_types.py … Folder FolderInternal` -> 48, 0 absent |

**Points délimités (non-blocking, adossés à des VA)** :

1. `CosmeticAssetExtensions.FindFatalityAssets` / `FindSkinCosmeticEvents` :
   enchaînement exact des filtres prouvé au niveau du **graphe d'appels**
   (`0x183DA4C80` + lambdas `0x183DA5F80/5FA0/5FC0/5CB0`) ; la sémantique métier
   (« fatality par défaut » vs « joueur ») dépend de données d'exécution
   absentes des assets inspectés.
2. `Folder.StringExtensions.LoadFolder<T>` : validation `Resources/` et tri
   naturel prouvés (`0x181222060`) ; la comparaison finale
   (`0x18338CAE0`→`0x1835AA420`) n'a pas été ré-exécutée.
3. `ProfilerTimings.PerformanceData.UpdateMetric` (agrégation min/max exacte) et
   les getters `FuzzyDebug.Inputs/Output/RulesSets` (ordre de matérialisation) :
   comportement d'ensemble prouvé, détail arithmétique non isolé.

**Limites explicites** : ces 3 points portent sur du **détail interne** de
méthodes dont le contrat d'API est prouvé ; aucun ne remet en cause un fait
affirmé dans `Documentation/utils/`.

---


## 5undecies. Intégrations tierces (LOT-21) — résolu (3 points délimités)

**Statut** : **résolu** pour les 96 types (DOTween/UI tween 24, Bindy base 8,
Bindy transformeurs 42, convertisseurs Bindy 9, runtime Doozy 2, WebView 2,
TextAnimator 1, Odin 8).

| Sujet | Statut | Preuve |
|---|---|---|
| cycle de vie des tweens (priorité, `Kill`, `PlayBackwards`) | **résolu** | `0x183B898B0`, `0x183B8A190`, `0x183B87B00` |
| séquences (`DoInsert`, groupes concurrents) | **résolu** | `0x183B8AFD0` |
| binding Bindy (`Create/Initialize/Release/IsValid`) | **résolu** | `0x183AF6780`…`0x183AF71D0` |
| `CanSendTo` (types → transformeur → convertisseur) | **résolu** | `0x183AF54C0` |
| 42 transformeurs (bases + overrides) | **résolu** | `_integ_tf_sem.u8.txt` |
| 9 convertisseurs | **résolu** | `_integ_conv_report.u8.txt` |
| WebView (messages JS) | **résolu** | `0x183D06080`, `0x183D05FE0` |
| TextAnimator (`TAnimCore` + `SoloAnimation`) | **résolu** | `0x183CA2B00`, `0x183CA22A0` |
| Odin (8 attributs éditeur) | **résolu** | stubs + `AttributeUsage` |
| couverture des 96 types | **résolu** | `_audit_roadmap_types.py` → 58 ; `_integ_coverage_check.py` → 38 ; **0 absent** |

**Points délimités (non-blocking, adossés à des VA)** :

1. `IntKeyToEntityConfigPredicateTransformer.Transform` : résolution
   `IntKey<UnitType>` → `EntityConfig` + `IEntityConfigPredicate` prouvés ;
   le **contenu** du prédicat dépend de données runtime absentes des assets.
2. `LocalizedStringFormatterTransformer.Transform` : `GetLocalizedString(object[])`
   prouvé ; le cas « chaîne unique à plusieurs emplacements » n'a pas été
   ré-exécuté.
3. Drawers Odin : attributs prouvés ; les *processors* vivent dans une DLL
   éditeur non exportée.

**Limites explicites** : ces 3 points portent sur des **données** ou des DLL
éditeur, jamais sur un contrat d'API affirmé dans `Documentation/integrations/`.

---


## 5quaterdecies. Manques d'implémentation identifiés (2026-11-09)

| Sujet | Statut | Preuve / fiche |
|---|---|---|
| services backend `data`/`external`/`game manager`/`matchmaking`/`party`/`reward` non émulés | **PARTIAL (implémentation)** | contrats seuls : `stack/services/05..10` ; le client n'ouvre que front/game/discovery |
| achat/craft non accordés par le proxy | **PARTIAL (implémentation)** | `StartPurchase` renvoie un handle sans mutation (`steam_stack/services/07`) |
| rareté retail inconnue | **PARTIAL (donnée externe)** | `_rarity`=0 mesuré ; correctif Frida documenté (`steam_stack/services/11`) |
| multijoueur à 2 comptes Steam non testé | **PARTIAL (mesure)** | `stack/services/08`/`09`/`10` |
| fiches de domaine à auditer | **PARTIAL (qualité)** | LOT-28 (`09_roadmap_documentation.md` §18) |

## 6. Règle d'ajout
## 6. Règle d'ajout

1. Vérifier que le point n'est pas déjà résolu.
2. Statut obligatoire : `résolu` / `BLOCKER` / `PARTIAL` (pas « limite »).
3. Preuve ou raison exacte du blocage.
4. Mettre à jour [`01_journal_des_sessions.md`](01_journal_des_sessions.md) et
   [`07_plan_de_completion.md`](07_plan_de_completion.md).
