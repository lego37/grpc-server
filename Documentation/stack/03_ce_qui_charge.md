# 03 — Ce qui se charge (inventaire)

**Rôle** : liste exhaustive des artefacts chargés par le client, avec leur rôle
et la preuve. Sert de check-list : si un artefact n'est pas ici, il n'est pas
chargé.

## 1. Exécutables et DLL natives

Chemin : `Battle Aces (Beta) - free\BattleAces_Data\Plugins\x86_64\`
(relevé le 2026-11-09).

| Fichier | Taille | Rôle |
|---|---:|---|
| `GameAssembly.dll` (racine) | 116 Mo | code C# AOT (IL2CPP) |
| `Simulation.dll` | 4 751 872 | simulation déterministe (fixed-point) |
| `aiprogram.dll` | 3 616 256 | IA floue native (`AIProgram` P/Invoke) |
| `fuzzylogicai.dll` | 1 545 216 | moteur flou natif |
| `grpc_csharp_ext.dll` | 10 248 192 | transport gRPC natif |
| `VuplexWebViewWindows.dll` | 380 416 | WebView (conformité KR) |
| `AudioPluginDemo_NoTests.dll` | 3 287 040 | plugin audio natif Unity |
| `steam_api64.dll` | 282 112 | **proxy** relay (inventaire + callbacks) |
| `steam_api64_o.dll` | 298 384 | Valve d'origine (réexport) |
| `steam_api64_relay.ini` | 478 | config du proxy |
| `steam_inventory.txt` | 11 375 | catalogue servi (126 itemdefs) |
| `steam_interfaces.txt` | 6 947 | interfaces Steam (diagnostic) |

> `steam_api64.dll.bak_*`, `.new`, `cream_api.*` sont des **résidus** de
> manipulations : non chargés.

## 2. Assemblies managées

- Le code de jeu est compilé dans `GameAssembly.dll` (AOT).
- Les **82 assemblies** de packages sont dans la table `MonoScript` (voir
  [`../packages/01_inventaire_packages.md`](../packages/01_inventaire_packages.md)).
- Les assemblies de jeu (`RGame*`, `Assembly-CSharp*`) sont listées dans
  [`../RGame/01_identite_et_structure.md`](../RGame/01_identite_et_structure.md).

## 3. Scènes

| Scène | Bundle | Rôle |
|---|---|---|
| `RGameMenuScene.unity` | `b4db037eef029a3807aada7f12f1ecdc` | menus, Hangar, UI |
| `RGameManagers` | scènes de jeu | managers (`UIPopupCanvas`, `UIPostGameCanvas`) |
| `RGame1v1` / `RGame2v2` / `RGamePlane` / `RGameTemplate` | dossiers S3 | cartes/parties |

## 4. Tables de données (`StaticTables`)

**49 tables** mesurées à l'exécution (`ba_enttable.js`), dont :

`UnitTable`, `UnitDetailsFieldConfigTable`, `UnitPreviewTable`, `AbilityTable`,
`AbilityPresentationTable`, `AbilityRepeatTimeTable`, `ActiveAbilityGroupTable`,
`AIProfileTable`, `AlertEventTable`, `AlertEventRequirementTable`,
`AnimatorParameterTable`, `AttackModifierTable`, `ButtonTable`, `ColorTable`,
`CosmeticItemTable`, `CosmeticSlotTable`, `CosmeticSlotLabelTable`,
`CursorTable`, `DirectionalSectorPriorityFilterTable`,
`EntityConfigPredicateTable`, `EntityLabelTable`, `EntitySpriteTable`,
`EventCollectionTable`, `EventRequirementTable`, `EventRequirementDataTable`,
`IngameMusicTrackTable`, `InputActionPanelMappingTable`,
`KeyboardTranslationTable`, `MaterialPropertyNameTable`,
`MaterialPropertyTweenTable`, `MenuUIStateTable`, `ModifierTable`,
`OptionSettingTable`, `PingTable`, `PlayerInputActionTable`,
`PlaySoundNodeAudioTable`, `PresentationLabelTable`, `QuestTable`,
`SeasonTable`, `SoundEventLimiterTable`, `StatusEffectTable`, `SurveyTable`,
`TargetPriorityFilterTable`, `TransformLabelTable`, `UIAnimatorAudioTable`,
`UIButtonAudioTable`, `UIContainerAudioTable`, `UIDragAndDropAudioTable`,
`UIPrefabTable`.

> **Aucune `EntitlementTable`** : elle n'est jamais chargée (cf.
> [`../steam_stack/services/11_rarete.md`](../steam_stack/services/11_rarete.md)).

## 5. Systèmes de gameplay

**31 systèmes** enregistrés par `RGameInstance.InitSystems` (`0x183DE1510`) —
liste et ordre : [`../systems/02_contrat_et_ordre.md`](../systems/02_contrat_et_ordre.md).

## 6. Steam

- `SteamAPI_Init` → `SteamInventory.Init` (`0x183E7E6F0`).
- 2 caches (`InventoryCache`, `EntitlementCache`) — voir
  [`../steam_stack/`](../steam_stack/README.md).

## 7. Ordre de chargement

Voir [`01_boot_et_chargement.md`](01_boot_et_chargement.md) §2.

## 8. Vérifier qu'un artefact est chargé

```powershell
# DLL présentes
Get-ChildItem 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\BattleAces_Data\Plugins\x86_64' -File

# tables réellement chargées
node serveur\analysis\frida_run.mjs serveur\analysis\ba_enttable.js frontemu\frida_tables.log

# systèmes enregistrés
python -u serveur\analysis\il2cpp_disasm.py 0x183DE1510
```