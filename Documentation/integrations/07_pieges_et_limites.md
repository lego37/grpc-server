# 07 — Pièges et limites

## 1. Bibliothèque vs point d'intégration

| Confusion | Réalité |
|---|---|
| `Doozy.Runtime.Bindy.*` (library) | hors périmètre ; seuls les types `Uncapped.UI.Doozy.Runtime.Bindy.*` le sont |
| `DoozyRuntime.dll/.../Transformers/*` | transformeurs **de la bibliothèque** (27 types) → ne pas les confondre avec les 42 du jeu |
| `Febucci.TextAnimator.Runtime.*` | bibliothèque ; seul `EmoteDisplayVM` (jeu) est l'intégration |
| `Vuplex.WebView.*` | bibliothèque ; seuls `KoreanComplianceDialogVM` + `KRComplianceInjectedMessage` |
| `DG.Tweening.*` | bibliothèque ; seuls `UITween*`, `TweenTransformScale`, `MaterialPropertyTween*` |

Vérification : `find_group.py "<Nom>"` et lire la colonne `group`.

## 2. Doublons de noms

| Nom | Où |
|---|---|
| `GameObjectExtensions` | `Uncapped.Extensions` (LOT-20) **vs** `Doozy.Runtime.Common.Extensions` |
| `UITween` | `Uncapped` **vs** `UnityUIExtensions.UI_TweenScale`, `TMPro.TweenRunner` |
| `Bindable` | `Doozy.Runtime.Bindy.Bindable` (library) — pas un type du jeu |
| `ColorType` | enum `Uncapped` (tables de couleurs) |
| `Transformers` | `Doozy/Runtime/Bindy/Transformers` (lib) **vs** `Uncapped/UI/.../Transformers` (jeu) |

## 3. Pièges de lecture du désassemblage

| Piège | Parade |
|---|---|
| Les getters partagés (`0x1806D38E0`, `0x180856A20`, `0x18070F380`) affichent le nom d'une autre méthode | ignorer : ce sont des corps identiques (retour de champ) |
| Les corps de transformeurs commencent par des centaines d'instructions de plomberie `Type`/`GetTypeFromHandle` | filtrer via `_integ_tf_sem.py` (liste `PLUMBING`) |
| Les groupes génériques contiennent `\u0060`/`\u002B` littéraux | normaliser (`hex(int(va,16))`) avant comparaison |
| `TypeInfo:DOTween` sans nom de méthode | `DOTween.To` est une méthode générique partagée (appel indirect) |
| `0x1806AF170` = méthode vide partagée | constructeurs vides / `Shutdown` |

## 4. Preuve de non-utilisation des packages (LOT-22)

`_integ_inventory.py` donne **0 référence** dans les assemblies de jeu pour :
`MEC`, `CommandTerminal`, `Bugsnag`, `Steamworks`, `CsvUtil`, `Hextant`,
`UltEvents`, `Graphy`, `SimpleFileBrowser`, `AutoTranslateUI`,
`UniversalRenameTool`, `ALINE`, `Flexalon`, `MagicaCloth`, `VolumetricWarFog`,
`HonkPerf`, `Silk.NET`, `Tommy`, `UnityUIExtensions`.

**Attention** : l'absence de référence C# **ne prouve pas** l'absence de
composant sur un prefab (un `MonoBehaviour` peut être ajouté dans l'éditeur).
La résolution `m_Script` des prefabs reste un point de LOT-22
(`_audit_prefab_scripts.py`), voir
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md).

## 5. Points résiduels (délimités)

1. **`IntKeyToEntityConfigPredicateTransformer.Transform`** : la résolution
   `IntKey<UnitType>` → `EntityConfig` via `StaticTables.GetElement<T>(IntKey)`
   et l'évaluation `IEntityConfigPredicate` sont prouvées (appels
   `0x18121CCB0`, `IEntityConfigPredicate`), mais le **contenu** du prédicat
   dépend de données runtime (profils IA) absentes des assets inspectés.
2. **`LocalizedStringFormatterTransformer.Transform`** : le formatage utilise
   `LocalizedString.GetLocalizedString(object[])` (prouvé `0x1847A0FE0`) ; le
   mapping exact `string`/`string[]` → `object[]` est prouvé par les
   `TypeInfo:string[]/object[]` et les bornes `0x13`/`0x1E`, mais le cas
   « chaîne unique avec plusieurs emplacements » n'a pas été ré-exécuté.
3. **Drawers Odin** : les attributs sont prouvés ; les *processors* Odin qui les
   interprètent vivent dans une DLL éditeur non exportée.

Ces 3 points portent sur des **données** ou des DLL éditeur, pas sur un contrat
d'API affirmé. Aucun autre point n'est laissé ouvert : les 96 types sont
adossés à une VA, un asset ou une signature `il2cpp.json`.