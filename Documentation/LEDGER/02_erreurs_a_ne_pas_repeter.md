# Erreurs à ne pas répéter (consolidé, tous domaines)

Chaque entrée : **symptôme → cause → correctif**. À relire avant de conclure quoi
que ce soit. Les détails longs restent dans les `08/09/12_echecs...` de chaque
domaine ; ici on garde ce qui coûte cher.

---

## A. Méthode d'analyse (tous domaines)

| Symptôme | Cause | Correctif |
|---|---|---|
| Une méthode « ne fait rien » | `RGame.dll` exporté a des **corps IL vides** (stubs) | chercher la preuve dans `GameAssembly.dll` désassemblé ou au runtime |
| Adresse fausse de `0x1600` | `allrtti.py` imprimait `base + offset_fichier` au lieu de `base + RVA` | utiliser `rtti_fix.py` / `vtdump.py` |
| `COL` pris pour la vtable | la vtable réelle commence à `COL+8` ; `vtable[0]` = dtor, `vtable[1]` = `Step` | vérifier le slot avant de conclure |
| Un `mov reg, [rip+…]` ne matche pas | chaîne en UTF-16, ou xref par données | chercher ASCII **et** UTF-16 ; vérifier le descripteur |
| Comptage d'assets faux | compter par préfixe de nom | compter par `m_Script`/GUID |
| Un GUID « non résolu » | une seule table consultée | croiser `_catalog_guid_addr.tsv` **et** `_catalog_guid_path.tsv` (64/64 unités résolues) |
| Rôle d'un champ faux | deux types homonymes | vérifier le **namespace** complet (ex. `SystemCollision::CollidedComponent`) |
| Un `call` mène à une fonction « tronquée » | fonction découpée en `.pdata` | utiliser `pdfunc.py`, traiter comme un seul corps |
| Un petit `Step` se décompile en un corps sans rapport | Ghidra **fusionne** la petite fonction avec sa voisine | confirmer le VA par la vtable (`vtdump.py`), puis désassembler au VA exact (`ba_dis_range.py`) |
| `procedure_pseudo_code` sur un VA renvoie une autre fonction | le VA est une **entrée réelle** mais Ghidra l'a fusionnée dans la fonction précédente | ne pas conclure que l'adresse est fausse : lire `call`/vtable + Capstone |
| Scan `CalculatePertinence` = 0 candidat | la méthode est **managée** (`GameAssembly.dll`) | chercher dans `il2cpp.json` → `addressMap` |
| REA expire sur une grosse passe | timeout de session | travailler par plages courtes (`0x300`–`0x900`) |
| Un dump JSON est illisible | UTF-16LE / redirection PowerShell | convertir en UTF-8 avant lecture |
| « corps générique non indexé » = impasse | `names_index.tsv` ne liste pas les génériques | l'adresse est dans `il2cpp.json` (`addressMap.methodDefinitions`/`constructedGenericMethods`) : `find_group.py <Type>` puis `il2cpp_disasm.py <VA>` |
| « méthode fusionnée/invisible » | un dump a concaténé la fonction avec sa voisine | relire la tête `.pdata` et recouper avec `il2cpp.json` ; ex. `EntityComponentBuffers.SimFrameUpdate` `0x183110D50` a bien un corps (2 stores) |
| « champ d'offset non nommé » = inféré | on n'a pas croisé le dump managé | `DiffableCs/<fichier>.cs` donne `nom //Field offset` ; ex. `EntityConfig+0x20` = `LeaderPriority` |

## B. IA / navigation / collisions

| Symptôme | Cause | Correctif |
|---|---|---|
| `aiprogram.dll` crashe dans `GetAIInputAction` | appel **hors partie** (monde IA non initialisé) | n'appeler qu'en partie |
| `SystemPathfind` taille `0x28` | taille lue au mauvais endroit | taille réelle `0x218` (`mov ecx, 0x218`) |
| « 9 systèmes » dans le sous-monde | comptage incomplet | il y en a **10** (avec `SystemEntityVelocity`) |
| `CellSize` décale tout | lu comme `float` | c'est un `long` dans `SimCellDataHeader` |
| Cellules = `NumVertsX*NumVertsZ` | ce sont des **sommets** | cellules = `(N-1)*(M-1)` |
| `CollidedComponent` introuvable | mauvais namespace | `Uncapped::SystemCollision::CollidedComponent`, hash `0xB8122282` |
| `SystemCollision::Step` = corps du tick | c'est un wrapper | corps réel `0x180174180` |
| `0x87D08F8F` = vue multi-composants | c'est une clé `dense_map` | type = `ClassPool<std::vector<Entity>>` |
| `+0x20` d'arête = drapeaux | c'est l'id du coin de destination | 5106/5106 |
| `0x18013D3D0` = fonction | c'est un bloc interne | appartient à `0x18013D1C0` |
| `FootprintComponent` = `UnitRadius` | valeurs distinctes | `+0x00` est une copie runtime de `UnitRadius`, non resynchronisée |
| `Contact+5` = `AreaModifierComponent` | offset mal attribué | `b1 = (filter.flags >> 7) & 1` |
| bits 3-4 de `+0x25` = fermeture | jamais posés en retail | garde `& 0x18` toujours vraie |

## C. HDRP / scènes / unités

| Symptôme | Cause | Correctif |
|---|---|---|
| `RGame.dll` importé mais rendu noir | retail + HDRP 17.6 | ne pas mélanger ; le retail est HDRP Medium 2022 |
| `MapManager.Load` sans appelant | appel inliné | ne pas conclure à l'absence |
| `_sceneType` faux | sérialisation | vérifier l'asset, pas le champ managé |
| `StartingEntities` vide | mauvais prefab/scène | vérifier `MapMarkerList` |
| Positions 2v2 ≠ rotation 1v1 | hypothèse fausse | lire les positions réelles |
| GUID `AssetReference` non résolu | entrée Addressables non extraite | ne pas conclure que l'asset manque |
| Assets de config en stubs 404 o | export incomplet | utiliser le build retail |
| 729/729 shaders exportés = dumps | export AssetRipper | ne pas s'appuyer dessus pour le rendu : le code est en DXBC dans les bundles |

## D. UI / menus / shaders

| Symptôme | Cause | Correctif |
|---|---|---|
| `MainMenu` absent du flow graph | ce n'est pas le menu principal | `PlayMainScreen` non plus ; vérifier le flow réel |
| Pool modal à 1 objet | pool mal dimensionné | prévoir la taille |
| `TMP_Dropdown` invisible | `Viewport` de taille nulle | forcer la taille |
| Clics avalés | `Blocker` TMP | désactiver le blocker |
| Texte invisible | glyphe/police absent | vérifier le catalogue de polices |
| Recherche de nœuds par nom instable | noms dupliqués | utiliser un chemin stable |
| Clics synthétiques ignorés | Input System | piloter à la souris |
| Raycast EventSystem en batchmode | pas de caméra/écran | tester en play mode |
| HUD absent de la scène de carte | il est dans une scène additive | charger le HUD |

## E. Réseau / Steam / backend

| Symptôme | Cause | Correctif |
|---|---|---|
| Login bloqué | attendre `check_client_version` | le client ne l'envoie pas ; pousser `version_response` |
| `GameData` illisible | non gzippé | `joined_game.game_data_encoded` = **gzip** |
| Inputs illisibles | gzippés à tort | `input_actions_encoded` = protobuf **brut** |
| Partie qui ne démarre pas | `ready_to_play`/`debug_game_speed` oublié | respecter la séquence |
| `joined_game` avant `connect_request` | ordre inversé | `connect_request` d'abord |
| Deux environnements `default` | édition locale | un seul `default = true` |
| `profile_id` court | champ tronqué | longueur attendue |
| Slot cosmétique `id=0` | id réservé | utiliser un id valide |
| Attente infinie de l'hôte IA | l'hôte doit être fourni | `ai_assignment_notification` |
| TLS direct | pas de TLS sur ce transport | HTTP/2 clair |
| Émulateur Steam comme source | ce n'est pas le retail | ticket Steam réel |
| Pont d'inventaire : login bloqué (`FinalizeLoginResponse delayed`) | aucun callback `SteamInventoryFullUpdate_t` émis sur le dispatch **manuel** du client | émettre `k_iCallback = 4701` (`0x125D`) avec le handle ; **pas** `4702` (= `DefinitionUpdate`) |
| Pont d'inventaire : `ItemCount = 0` | `GetResultItems(NULL)` (requête de taille) renvoie `false` | renvoyer `true` avec `*count = n` |
| Boutique/collection muettes, `EntitlementCache` vide | `GetItemDefinitionIDs(NULL)` renvoie `false` → `GetDefinitions()` échoue | renvoyer `true` avec `*count = n` |
| Boutique/collection muettes (bis) | callback `SteamInventoryDefinitionUpdate_t` (4702) non émis → `LoadDefinitions` jamais appelé | émettre **4701 et 4702** |
| Pont d'inventaire : **0 item** chargé côté proxy | fichier généré par redirection PowerShell `>` = **UTF-16** | écrire en **UTF-8 sans BOM** (`_steam_inventory_gen.py --out`) |
| Frida : clé lue fausse (`0`) | `SteamInventory.IsOwned` est **statique** → `args[0]` | ne pas utiliser `args[1]` (honteux à l'instance) |
| Unités verrouillées | itemdef d'unité absent de `steam_inventory.txt` | fournir `UnitDefinition.EntitlementKey` (offsets `0x140`) comme def+item |
| Entitlement 0 « possédé » | `IsOwned(0)` renvoie `true` par conception | ne pas confondre avec une vraie possession (bit `invalid`) |
| Correctif de rareté perdu toutes les 7,5 s | les configs sont recréées à chaque 4702 | réappliquer sur `OnSteamDefinitionsUpdated` (`0x183E812B0`) |
| Chercher des bundles/generators retail | il n'y en a **aucun** dans ce build | `EntitlementTable` absent de l'export, des Addressables et du runtime ; `MockShopData` = ids factices (`steam/16` §8.7) |

## F. RGame / Unity 6

| Symptôme | Cause | Correctif |
|---|---|---|
| Chemin FSM inféré | transitions non observées | croiser désassemblage + runtime |
| Doublon `Replay`/`ObjectiveFramework`/`SteamInventory` | deux assemblies | vérifier le namespace |
| Reconstruction prise pour preuve | c'est du code Unity 6 | marquer `reconstruction` |
| Options CLI « inertes » | affirmation périmée | elles sont lues par le code retail |

## G. Deck d'unité (menus deck, 3D UI, Hangar)

| Symptôme | Cause | Correctif |
|---|---|---|
| Chercher un `ScriptableObject` de deck | le deck est une classe sérialisée en JSON | lire `[account] decks` du TOML (`LocalDeckStorage`) |
| Chercher un fichier `decks.json` | il n'existe pas | tout est dans `gameconfig-localuser.toml` |
| Deck écrasé/figé après modification | `SelectedDeck` remplacé par une nouvelle instance | `ClientDeckSelector.SetDeck` fait `CopyFromDeck` + `DeckChanged` |
| 8 flags de slot codés en dur | ils viennent de l'asset | `GlobalConfigDefinition._deckConfiguration` (8 `DeckSlotFlags`) |
| `UnitDefinition` pris pour `EntityConfig` | rôles distincts | `UnitDefinition` = prefab/flags/visuel ; `EntityConfig` = stats/abilities |
| Unité 3D invisible dans le slot | layer/z faux | `3DUnit` layer 5, `z=-100` (canvas à 100), caméra UI `m_CullingMask=32` |
| Unités invisibles car config Hangar | mauvaise config | deck = `UIRender3DUnitConfig` (layer 5) ; Hangar = `PreviewRender3DUnitConfig` (layer 10) |
| `_renderConfig` introuvable sur le composant | non sérialisé | vient de `ClientGlobalConfigDefinition.UIRender3DUnitConfig` |
| Prefab d'unité chargé mais sans VFX/matériaux | prefab instancié directement | passer par `AssetMemoryExtension.LoadUnitAsset` puis `UnitPoolManager.UIPresentationTake` |
| Pool cassé/vide | `UIPresentationTake` avant chargement | `LoadUnitAsset` **puis** `CheckDone` **puis** `UIPresentationTake` |
| `UnitPreviewRT` « absent » | pas dans l'export AssetRipper | il est dans `8779b549...bundle` (UnityPy), GUID export `86f2a700...` ≠ catalogue `39e9649b...` |
| Cockpit attendu | scène absente du build | `World*` retombe sur `UIMenuCanvas` |
| `IDeckStorage`/`RemoteDeckStorage` utilisés | stubs vides | `LocalDeckStorage` (local) / `AccountService` (distant) |
| Drag & drop d'unité qui ne fait rien | non implémenté | passer par `SelectDeckUnitScreen` (`Equip`/`Swap`) |

## H. Cosmétiques

| Symptôme | Cause | Correctif |
|---|---|---|
| Loadout cosmétique introuvable dans le TOML | il est dans `ProfileData.CosmeticLoadout` (serveur) | lire le profil / le proto |
| `CosmeticSlot` utilisé comme enum | c'est une **table** (`IntKey<CosmeticSlot>`) | `StaticTables.GetElement<CosmeticSlot>(key)` |
| `CosmeticSlotLabel` utilisé comme enum | c'est une table | idem |
| 12 slots attendus, 17 trouvés | 1–12 persistés, 13–17 hors loadout | filtrer par champ proto |
| Aucun cosmétique affiché | `slot.FilterItem` faux ou mauvais slot | vérifier `Label` de la définition |
| Cartes non possédées | filtre `Owned`/`Unowned` absent | `SteamInventory.IsOwned` |
| Équipement sans sauvegarde | `CosmeticChangedEvent` non branché | `FrontServer.SaveCosmetic` |
| Aperçu 3D noir | mauvaise RT/caméra/layer | Hangar + `UnitPreviewRT` |
| Aperçu vidéo noir | `VideoPlayer` sans `targetTexture` | `CosmeticPreviewRenderTexture` |
| Skin sans VFX | `FindSkinCosmeticEvents` absent | métadonnées `CosmeticItemEventCollectionKey` |
| Couleur d'armée absente | `ArmyColorsManager` non initialisé | `Init` / `GameCreatedEvent` |
| Loadout écrasé au login | réparation non resauvegardée | `ToProto` après `TryResetInvalidCosmeticsToDefault` |
| Emote invisible chez les autres | `EmoteCommand` non envoyé | `GameServerIntegration` |
| Spray permanent | `SprayFadeController` absent | `ScheduleFadeAndRelease` |
| Métadonnées vides dans l'export | `SerializeReference` non lu | lire `references.RefIds` |
| `CollectionScreen` vide de cosmétiques | c'est la collection d'unités | utiliser `SelectCosmeticScreen` |

## J. Steam / Warpath

| Symptôme | Cause | Correctif |
|---|---|---|
| « warpath » introuvable | c'est le nom in-game du battle pass | chercher `BattlePass*` / `Progression*` |
| `BattlePassRuntime.Init` pointe `DecalSystem` | *identical code folding* : même VA pour plusieurs setters | le corps est `this[0x78] = accountService` (IL) ; `il2cpp.json` mappe `Init` |
| « l'achat de niveaux consomme la monnaie » | `UpgradeBattlePassLevel` ne fait que valider des index | aucune transaction dans le build 37822 ; voir `warpath/06` §3.5 |
| `LevelPurchaseCurrencyType` utilisé pour le solde | le contrôle utilise `EntitlementExchangeCost.EntitlementKey` | `0x183C99AF0` |
| `RewardType.Entitlement == 5` | confusion enum / numéro de champ | `CommonPb.RewardType` = 0/1/2 ; 5 = oneof |
| `CurrentLevel` traité en 1-based | c'est un index 0-based | `RequiredLevel` est 1-based |
| `GetRewardItemForLevel(CurrentLevel)` = palier courant | c'est le précédent | utiliser `CurrentLevel + 1` pour le suivant |
| récompense premium accordée sans achat | `IsSubscribed()` faux | entitlement Steam `BattlePassEntitlementKey` |
| achat de pass via `StartPurchase` | le pass utilise `CraftItems` | `ShopPurchaseItemVM.FinalizePurchaseWithSteam` |
| `Previous*` copiés à chaque update | seulement `EndofGame` | `StateUpdateSource.EndofGame == 1` |
| quota Cloud ignoré | 10 fichiers / 1 000 000 o / 500 o | `ValidateQuotaUsages` |
| watermark lu comme du texte | c'est une palette de couleurs | `WatermarkColorTable`, 4 bits/couleur |
| `SteamUtils.Language` utilisé pour la locale | le jeu utilise `GameLanguage` | `SteamLocaleSelector` |
| shim / SmartSteamEmu = Steam | artefacts de test | ne pas s'en servir comme preuve |
| écran « Proving Grounds » après n'importe quelle partie + `18446744073709551615/0 victoire(s)` | piste PG **vide** → `MaxLevelProgress=0` (`ProgressionRuntime+0x20`) ; `ShowProvingGroundsPostGameUI` compare `0 == 0` → vrai | servir la piste **réelle** (`ProvingGroundsDefinition`, 6 paliers, max 5) : `_pg_fill_real` (`steam_stack/services/13`) |
| `daily_login_reward_track.key` à 0 alors que la config vaut 1 | `DailyLoginRewardTrackKey` n'a que `track_id` ; le code tentait `season_id`/`progression_id` (exception avalée) | `_dailylogin_fill_state` : `track_id=1` + 7 jours réels |
| boutique vide / carte sans contenu | `MockShopData` référence des ids absents des assets ; servis en `type=item` → branche `Other` de `HandleItemType` (`0x183D41C40`), aucun prefab | servir ces ids en `type=Bundle` (+ `bundle=`/`exchange=`/`price_category`) : `HandleBundleType` (`0x183D41EF0`) affiche un aperçu (`steam_stack/services/12`) |
| achat en monnaie du jeu sans effet | `CraftItems` → `CraftItemAsync` → P/Invoke **`ExchangeItems`** (`0x180A5FEA0`) non implémenté : le stub forwarde vers le vrai `steam_api64.dll` (App 480 sans itemdefs) | implémenter `SteamAPI_ISteamInventory_ExchangeItems` (proxy) |
| cosmétiques d'un bundle acheté non possédés | `UpdateInventoryCache` (`0x183E7FFD0`) **ne déplie pas** les bundles ; seul `ExchangeResult.Complete` (`0x183E76B70`) le fait (lot en attente) | accorder le bundle **et** ses contenus au grant (`inventory_grant_def_locked`) |
| sélection cosmétique perdue au redémarrage | `save_cosmetic_loadout_request` seulement loggé ; le client en envoie **un slot à la fois** et n'attend pas de réponse | fusionner + persister par identité (`cosmetic_loadout.json`) et re-servir au login (`cosmetiques/04` §7.4) |
| « UNEXPECTED ERROR » en fin de partie | `new_rewards.game_played_reward.reward` **nul** ; `HandleNewRewards` → `ExtractCurrencyRewardQuantity` (`0x183DD2B50`) **lève** un NRE sur `Reward` nul (`test rbx,rbx ; je ThrowNullReferenceException`) | renseigner un `Reward` non nul dans **chaque** `new_reward` (XP stat 2 pour `game_played_reward`) ; voir `reseau_et_steam/services/12` §4 |
| NRE `SeasonRuntime.UpdateState` au login (`service_event_notification`) | `WeeklyQuestsProgression.quests[].stat_source` absent (déréférencé) | `deep_fill(quest, 2)` + `stat_source` renseigné |

---

## L. VFX

| Symptôme | Cause | Correctif |
|---|---|---|
| « VFX = `ParticleSystem` » | le gameplay utilise **VFX Graph** | `UnityEngine.VFX.VisualEffect` |
| instancier un `VisualEffect` à la main | fuite de pool | `IVisualEffectPool.Take` / `Release` |
| VFX d'événement introuvable dans la scène | il est dans un `EventConfigAsset` | charger par `EventCollection` |
| tracer avec `CreateEventHandle` | lève `NotImplementedException` | utiliser `Trigger` |
| `InstancedVFXSystem` cherché comme MonoBehaviour | c'est un `IGameplaySystem` | `RGameInstance.InitSystems` |
| `_bufferSize` du binder trop petit | index hors borne | dimensionner + `SetInvalid` |
| `SetInvalid` oublié | slots fantômes | appeler pour chaque slot libre |
| modifier `renderer.sharedMaterial` | casse le batching | `MaterialPropertyEffectComponent` |
| couleurs d'équipe fausses | `AssignArmyColors` non appelé | passer `CosmeticArmyColors` |
| spray permanent | `SprayFadeController` absent | le prefab doit en avoir un |
| `UI Particle *` pris pour du VFX Graph | shaders legacy de `ParticleSystem` | voir `vfx/09` |

---

## K. Assets, GUID et scènes

| Symptôme | Cause | Correctif |
|---|---|---|
| « `_Hologram_Noise` absent de tous les bundles » | on cherchait le **nom de propriété** du matériau, pas le **nom d'asset** | l'asset est `scanline_distorted.png` (GUID `31a687e3…`, catalogue `60dca22f…`, bundle `c072…`) |
| « scène cockpit absente » = blocage | elle n'est pas dans le catalogue Addressables (seul `RGameMenuScene.unity` y est) | le repli `UIMenuCanvas` est le chemin livré ; reconstruction `deck_unite/09` §5.9 |
| conclure à l'absence depuis l'export seul | l'export AssetRipper aplatit et peut omettre | vérifier `_catalog_guid_addr.tsv`, `assets_map.json` et les bundles |
| confondre GUID export et GUID catalogue | deux espaces | toujours préciser lequel |
| **carte GUID↔adresse decalee** | `_catalog_guid_addr.tsv` etait produit par une **regex** sur `m_KeyDataString` : elle decalait les paires (adresse, guid) d'une entree et attribuait `Hunter` a `a2ac7356…` (= `HeavyHunter_Prefab`) | parser le catalogue (`_catalog_parse.py` / `_catalog_dump.py`) : buckets + `m_EntryDataString` ; sortie `_catalog_guid_path.tsv` |
| conclure qu'un prefab est absent du catalogue | artefact de la carte decalee | verifier avec le parseur : `1983287f…` → `Hunter_Prefab.prefab` (64/64 prefabs) |
| croire qu'un GUID non-addressable est introuvable | les materiaux projet (ex. `39af84c3…`) ne sont pas des cles Addressables | lire le `.meta` de l'export et verifier le bundle avec UnityPy (`_bundle_prefabs.py`) |
| **chercher un GUID ou un nom d'asset dans les bundles** | les bundles ne stockent **ni GUID ni nom d'asset** : seulement des `path_id` et des références externes | un scan de ce type ne prouve **rien**. Résoudre par le **matériau** (`m_Texture.guid`) -> `.meta` de l'export -> `assets_map.json` / catalogue. Erreur payée deux fois : `_Hologram_Noise` (« absente » alors qu'elle est présente) et la scène cockpit |

---

## I. Règle finale

Si une erreur **non listée** est rencontrée : l'ajouter ici **avant** de
continuer, avec le symptôme exact et la commande qui l'a révélée.