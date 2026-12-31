# 00 — Sources et preuves

## 1. Périmètre mesuré

`_integ_inventory.py` scanne **uniquement** les assemblies de jeu
(`DiffableCs/RGame*`, `DiffableCs/Assembly-CSharp*`) et cherche les preuves
d'utilisation des bibliothèques tierces.

| Bibliothèque | Fichiers de jeu détectés |
|---|---:|
| DOTween | 8 fichiers (≈ 24 types) |
| Animancer | 5 fichiers (+ 14 déjà LOT-06) |
| Doozy/Bindy | 58 fichiers (8 + 42 + 9 types Bindy) |
| gRPC/Protobuf | 596 fichiers **générés** (hors périmètre, voir §5) |
| Vuplex.WebView | 2 fichiers (détection par type `CanvasWebViewPrefab`) |
| Febucci.TextAnimator | 1 fichier (détection par type `TAnimCore`) |
| Sirenix.Odin | 8 attributs (`[Conditional("UNITY_EDITOR")]`) |

> `MEC`, `CommandTerminal`, `Bugsnag`, `Steamworks`, `CsvUtil`, `Hextant`,
> `UltEvents`, `Graphy`, `SimpleFileBrowser`, `AutoTranslateUI`,
> `UniversalRenameTool`, `ALINE`, `Flexalon`, `MagicaCloth`, `VolumetricWarFog`,
> `HonkPerf`, `Silk.NET`, `Tommy`, `UnityUIExtensions` : **0 référence** dans
> les assemblies de jeu (voir [`07_pieges_et_limites.md`](07_pieges_et_limites.md) §4).

## 2. Binaires et artefacts

| Artefact | Chemin |
|---|---|
| Code natif | `GameAssembly.dll` (build retail `37822`) |
| Métadonnées | `serveur/Il2CppInspector_output/il2cpp.json` (298 Mo) |
| Index RVA | `serveur/analysis/names_index.tsv` |
| Stubs managés | `DiffableCs/<Assembly>/<Namespace>/…` |

**VA = 0x180000000 + RVA.**

## 3. Outils utilisés (LOT-21)

| Outil | Rôle | Commande |
|---|---|---|
| `_integ_inventory.py` | scan textuel des usages tiers dans les assemblies de jeu | `python -u _integ_inventory.py` |
| `_integ_methods.py` | index propre des méthodes par groupe exact (`il2cpp.json`) | `python -u _integ_methods.py [motif]` |
| `_integ_vadump.py` | prépare les listes de VA par catégorie | `python -u _integ_vadump.py` |
| `il2cpp_disasm.py` | désassemblage annoté | `python -u il2cpp_disasm.py <VA…>` |
| `_utils_summarize.py` | résumé compact (annotations + appels + contrôle) | `python -u _utils_summarize.py <fichier> <VA…>` |
| `_integ_tf_sem.py` | rapport sémantique des transformeurs (strings + appels hors plomberie) | `python -u _integ_tf_sem.py` |
| `_integ_conv_report.py` | résumé des `CanConvert`/`Convert` | `python -u _integ_conv_report.py` |

Fichiers de preuve produits (non versionnés) :

```
serveur/analysis/_integ_inventory.txt
serveur/analysis/_integ_index.txt / .u8.txt
serveur/analysis/_integ_tf.txt / .u8.txt
serveur/analysis/_integ_va_{tween,bindy,tf,misc,conv}.txt
serveur/analysis/_integ_dis_{tween,bindy,tf,misc,conv}.u8.txt
serveur/analysis/_integ_tf_sem.u8.txt
serveur/analysis/_integ_conv_report.u8.txt
```

## 4. Preuves par domaine

| Domaine | Preuves principales |
|---|---|
| DOTween | `TypeInfo:DOTween` + `TweenSettingsExtensions.SetTarget` (`0x181243A70`), `TweenExtensions.Kill` (`0x1809A9A10`), `TweenExtensions.PlayBackwards` (`0x1809A9DA0`), `Sequence.DoInsert` (`0x1809AC750`), `TweenManager.Restart` (`0x1809EB1F0`) |
| Bindy binding | `Binding.IsValid` messages exacts (`0x183AF71D0`), `BindableExtensions.CanSendTo` messages (`0x183AF54C0`), `BindyValueExtensions.GetBindingError` (`0x183AF94D0`) |
| Transformeurs | `_integ_tf_sem.u8.txt` : `get_description` + appels sémantiques + champs |
| Convertisseurs | `_integ_conv_report.u8.txt` : `CanConvert` (égalité de types), `Convert` (`LocalizedString.GetLocalizedString`, `Convert.ToDouble`, `Convert.ChangeType`) |
| WebView | `IWebView get_WebView` (`0x1854A60B0`), messages `"Message received from JavaScript: "` et `"closeWebView"`, `"Destroying the WebViewPrefab because window.close() was called."` |
| TextAnimator | `EmoteDisplayVM._textAnimator` (`TAnimCore` @0x68) lu par `RefreshViewModel` (`0x183CA2B00`, `[rdi+0x68]` + appels virtuels) |
| Odin | 8 attributs `[Conditional("UNITY_EDITOR")]` + `ToggleButtonsAttribute` (12 méthodes) |

## 5. Hors périmètre explicite

- **gRPC / Google.Protobuf** : 596 fichiers sont du code **généré**
  (`RGame.Generated`), documenté par LOT-15 (protos) et
  [`../reseau_et_steam/`](../reseau_et_steam/README.md). LOT-21 ne documente
  que les *points de branchement* éventuels (aucun nouveau).
- **Animancer** : déjà documenté par LOT-06
  ([`../animation/annexes/animancer.md`](../animation/annexes/animancer.md)) ;
  LOT-21 ajoute le contrat exact de `SoloAnimation` utilisé par
  `EmoteDisplayVM` ([`09`](09_animancer_et_soloanimation.md)).
- **Doozy library** (`DoozyRuntime.dll`) : bibliothèque, hors périmètre. LOT-21
  documente les types **du jeu** qui l'étendent.

## 6. Niveaux de preuve

- **prouvé** : désassemblage direct du corps.
- **observé** : `il2cpp.json`/`names_index.tsv` (propriété des méthodes,
  signatures, offsets) sans lecture du corps.
- Aucune affirmation de comportement n'est laissée au niveau « hypothèse » ;
  les points non tranchables sont listés dans [`07_pieges_et_limites.md`](07_pieges_et_limites.md) §5.