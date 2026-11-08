# 03 — Résultats et verdicts

Verdicts issus du croisement **assets** ([`02`](02_methode_de_preuve.md) §1) et
**code** (§2). Le détail par package est dans
[`04`](04_packages_utilises.md), [`05`](05_packages_non_utilises.md),
[`06`](06_librairies_code_seulement.md).

## 1. Tableau de verdicts

| Package | Assets (#cls/#inst.) | Code | Verdict | Fiche |
|---|---|---|---|---|
| `MagicaClothV2` | 5 / 21 | 0 | **UTILISÉ (assets)** | [`services/01`](services/01_magicacloth2.md) |
| `Flexalon` | 3 / 1 253 | 0 | **UTILISÉ (assets)** | [`services/02`](services/02_flexalon.md) |
| `VolumetricWarFogRuntime` | 2 / 12 | `VolumetricFogOfWar` | **UTILISÉ (assets+code)** | LOT-09 `fog_of_war/` |
| `UI.Compass` | 4 / 14 | `UICompass`, `UIDirectionalIndicator` | **UTILISÉ (assets+code)** | [`services/03`](services/03_ui_compass.md) |
| `Tayx.Graphy` | 16 / 16 | 0 | **UTILISÉ (assets, outil dev)** | [`services/04`](services/04_tayx_graphy.md) |
| `SimpleFileBrowser.Runtime` | 11 / 12 | 0 | **UTILISÉ (assets, outil dev)** | [`services/05`](services/05_simplefilebrowser.md) |
| `CommandTerminal` | 1 / 1 | `CommandArg`, `Terminal` | **UTILISÉ (assets+code)** | [`services/06`](services/06_commandterminal.md) |
| `UnityUIExtensions` | 2 / 125 | 0 | **UTILISÉ (assets)** | [`services/07`](services/07_unityuiextensions.md) |
| `ALINE` | 0 | `Drawing.CommandBuilder` | **UTILISÉ (code)** | [`services/08`](services/08_aline.md) |
| `MEC` | 0 | `CoroutineHandle` (49 fichiers) | **UTILISÉ (code)** | [`services/09`](services/09_mec.md) |
| `Tommy` | 0 | `TomlTable`/`TomlNode`/`TomlArray`/`TomlString` | **UTILISÉ (code)** | [`services/10`](services/10_tommy.md) |
| `Facepunch.Steamworks.Win64` | 0 | `SteamId`, `InventoryDef`, `AuthTicket`, … | **UTILISÉ (code)** | LOT : `steam/` |
| `DoozyRuntime` | 47 / 14 377 | `Signals`, `UIView`, `UIAnimator`, … | **UTILISÉ** | LOT-12/21 |
| `Animancer` | 2 / 935 | — | **UTILISÉ** | LOT-06/21 |
| `Febucci.TextAnimator.*` | 17 / 79 | — | **UTILISÉ** | LOT-21 `services/11` |
| `Vuplex.WebView` | 8 / 14 | — | **UTILISÉ** | LOT-21 `services/10` |
| `DOTween` | 1 / 1 (`settings`) | — | **UTILISÉ** | LOT-21 |
| `Bugsnag` | 1 / 1 (`settings`) | 0 | **présent** (config) | [`services/11`](services/11_bugsnag_et_sirenix.md) |
| `Sirenix.OdinInspector.*` | 1 / 1 (`config`) | 0 | **éditeur seulement** | [`services/11`](services/11_bugsnag_et_sirenix.md) |
| `UltEvents` | 0 | `PersistentArgument` (1 champ) | **marginal** | [`05`](05_packages_non_utilises.md) §4 |
| `HonkPerf.NET.Core/.RefLinq` | 0 | 0 | **NON UTILISÉ** | [`05`](05_packages_non_utilises.md) |
| `GoogleApiFree` | 0 | 0 | **NON UTILISÉ** | [`05`](05_packages_non_utilises.md) |
| `CsvUtil` | 0 | 0 | **NON UTILISÉ** (éditeur) | [`05`](05_packages_non_utilises.md) |
| `com.hextantstudios.utilities` | 0 | 0 | **NON UTILISÉ** (éditeur) | [`05`](05_packages_non_utilises.md) |
| `UniversalRenameTool` | 0 | 0 | **NON UTILISÉ** (éditeur) | [`05`](05_packages_non_utilises.md) |
| `AutoTranslateUI` | 0 | 0 | **NON UTILISÉ** (éditeur) | [`05`](05_packages_non_utilises.md) |
| `SimpleInterfaceTranslateApi` | 0 | 0 | **NON UTILISÉ** | [`05`](05_packages_non_utilises.md) |
| `Silk.NET.Maths` | 0 | ambigu | **indirect** (dépendance Unity) | [`05`](05_packages_non_utilises.md) §5 |
| `Vuplex.WebViewDemos` | 1 / 1 | 0 | **démo livrée** | [`05`](05_packages_non_utilises.md) §6 |

## 2. Ce que la vérification invalide

L'état antérieur (`LEDGER/04` §5d) supposait que « 0 référence C# ⇒ package
peut-être inutilisé ». Trois packages **contredisaient** cette hypothèse :

| Package | C# dans les assemblies de jeu | Composants posés | Conséquence |
|---|---:|---:|---|
| `MagicaClothV2` | 0 | **21** | le vêtement de `Kraken` et `RecallShocker` est **posté dans les prefabs**, piloté par les données du composant — aucune ligne de C# |
| `Flexalon` | 0 | **1 253** | la mise en page UI est **entièrement pilotée par les assets** (`FlexalonObject`/`FlexalonResult`) |
| `Tayx.Graphy`, `SimpleFileBrowser.Runtime` | 0 | 16 + 10 | outils **livrés et posés** (prefabs complets), jamais instanciés par du code de jeu |

Inversement, `ALINE`, `MEC` et `Tommy` ne posent **aucun** composant mais sont
bien **référencés par le code** : une conclusion « non utilisé » fondée sur les
seuls assets serait fausse.

⇒ **Règle retenue** : un package n'est « non utilisé » que si **les deux**
preuves sont négatives ([`05`](05_packages_non_utilises.md)).
