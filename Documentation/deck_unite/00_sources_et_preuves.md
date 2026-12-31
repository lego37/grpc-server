# 00 — Sources, outils et preuves

**Rôle** : dire exactement d'où vient chaque affirmation, comment la revérifier, et pourquoi les brouillons existants ne sont pas une source. C'est la fiche à lire avant de contester une valeur.

---

## 1. Les cinq sources

| # | Source | Chemin | Ce qu'on y trouve | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `E:\Battle Aces (Beta)\work\DiffableCs\` | classes, champs, offsets, signatures | corps de méthodes souvent vides (`cpp2il`) |
| S2 | Export Unity 2026 | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\` | prefabs, scènes, matériaux, assets `ScriptableObject` | aplati à la racine ; certains champs perdus |
| S3 | Bundles Addressables | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\` | assets absents de S2, dont les `RenderTexture` | noms de fichiers = hash ; lecture ciblée obligatoire |
| S4 | Désassemblage natif | `GameAssembly.dll` + `serveur\analysis\Il2CppInspector_output\il2cpp.json` + `names_index.tsv` | vrai corps des méthodes (appels, switch, constantes) | pas de noms de variables ; lecture manuelle |
| S5 | Fichier utilisateur réel | `%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\gameconfig-localuser.toml` | format de sauvegarde réel, deck actif | dépend de la session du joueur |

Le dump IL managé (`asm_tool`) est une **sixième** source, utile quand `cpp2il` laisse des `locals` et des `call` partiels.

---

## 2. Outils réutilisables

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis\`.

| Outil | Usage | Exemple |
|---|---|---|
| `asm_tool dump` | IL managé d'une méthode (Cecil) | `asm_tool.exe dump uint32_test\RGame.dll EditDeckVM Render3DUnits` |
| `il2cpp_disasm.py` | désassemblage natif annoté (Capstone) | `python -u il2cpp_disasm.py 0x183CDD350` |
| `_il2cpp_type_refs.py` | quelles méthodes référencent un `TypeInfo` | `python -u _il2cpp_type_refs.py Render3DUnitConfig` |
| `unity_rect_dump.py` | hiérarchie/géométrie d'un prefab | `--depth 4 --all --components` |
| `unity_bindy_dump.py` | liaisons Bindy | `--path Deck` |
| `_ui_showuiobject_refs.py` | qui ouvre quel `UIPrefabType` | `33 41 42` |
| `_ui_rendertextures.py` | RenderTexture des bundles (UnityPy) | `--refs` |
| `_check_ui_links.py` | liens relatifs des docs | `broken 0` |

Sondes ponctuelles créées pour cette campagne (dans `%TEMP%\opencode\`) : `sig.py` (extrait les signatures d'un `.cs`), `scanfields.py` (cherche un champ dans tous les prefabs/scènes/assets), `showcomp.py` (affiche un composant par champ), `show_by_id.py` (affiche un objet par `fileID`). Elles ne sont pas versionnées ; les recréer si besoin.

### 2.1 Adresse native

`il2cpp_disasm.py` attend une **VA** ; `names_index.tsv` donne une **RVA**. Conversion :

```text
VA = 0x180000000 + RVA
```

Exemple : `EditDeckVM.Render3DUnits` → RVA `3cdd350` → VA `0x183CDD350`.

### 2.2 Lire un prefab aplati

Les prefabs de S2 sont à la racine de `ExportedProject\Assets`. Ne **jamais** construire un chemin `Assets/RGame/...` : c'est une adresse Addressables, pas un fichier.

```powershell
Get-ChildItem -Recurse -Filter 'EditDeckScreen.prefab' |
  Select-Object -ExpandProperty FullName
```

---

## 3. Preuves des faits majeurs

| Fait | Preuve | Où |
|---|---|---|
| deck = 8 unités + 4 capacités | `DeckConfiguration.DeckSize = 8`, `ActiveAbilitiesSize = 4` ; `Deck` expose `DeckSlot0..7` et `AbilitySlot1..4` | S1 `DeckConfiguration.cs`, `Deck.cs` |
| format de sauvegarde | `[account] decks = "<json>"` dans le TOML réel ; JSON `{"SelectedDeck":{...},"Decks":[...]}` | S5 |
| sauvegarde locale | `LocalDeckStorage.Load/Save` → `VariableRegister` → `JsonUtility` | S1 + S4 (`3dac3b0`, `3dac4b0`) |
| deck actif | `ClientDeckSelector.SelectedDeck`, `SetDeck` copie dans l'instance et lève `DeckChanged` | S1 + S4 (`3cd03a0`) |
| `EditDeckScreen` = id 3, canvas 5 | `UIPrefabTable` + prefab | S2 |
| 8 `3DUnit` layer 5 | 8 GameObjects `3DUnit`, `m_Layer: 5`, `z = -100` | S2 `EditDeckScreen.prefab` |
| `UIUnit3DRenderer` = fileID 791151114 | `m_Script` sur les `3DUnit` | S2 |
| config 3D UI | `UIRender3DUnitConfig.asset` : layer 5, mask 16, label 15 | S2 |
| caméra UI voit layer 5 | `UI Camera` de `RGameManagers` : `m_CullingMask.m_Bits = 32` | S2 |
| Hangar = `RGameMenuScene` | `HangarScene.asset.SceneAddress` → GUID `d5b7d7b2…` → adresse `RGameMenuScene` | S2 + catalogue |
| `UnitPreviewScene` dans le Hangar | objet `Hangar Scene`, script `-190766049` | S2 `RGameMenuScene.unity` |
| caméra de preview | `Render Camera` : mask `1024`, FOV `57,285126`, near 30, far 80, cible `UnitPreviewRT` | S2 |
| `UnitPreviewRT` 1024² format 52 | UnityPy `8779b5…bundle` | S3 |
| chargeur d'unité | `AssetMemoryExtension.LoadUnitAsset` | S1 + S4 |
| pool 3D | `UnitPoolManager.UIPresentationTake` | S1 + S4 |
| config couches 3D | `Unit3DRenderer.RenderUnit` applique `Render3DUnitConfig` | S1 + S4 |
| `GlobalConfig.DeckConfiguration` | `GlobalConfigDefinition._deckConfiguration` | S1 |
| flags de slot | `UnitDefinition._deckSlotFlags` (Gunbot = `1`) | S2 `UnitDefinition_Gunbot.asset` |
| repli du deck vide | `GetSelectedDeck` : `PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis `Save` | S1 + IL (`_tmp_deck_ClientDeckSelector_GetSelectedDeck.txt`) |
| formule FOV du Hangar | `CalculateViewParams` `0x183B73E30` : `asin`, constante `57,29578` (`.rdata` `0x1864E4B9C`), `set_fieldOfView` | S4 (`_dis_ups_calcview.txt`) |
| prefabs d'unités résolvables | 64/64 `PrefabAsset` présents dans `_catalog_guid_path.tsv` (carte regeneree) ; `Hunter` inclus | S1/S2 + catalogue |
| bucket des unités | `Game = 1` (`xor ecx,ecx` + `lea r8d,[rcx+1]` avant `LoadUnitAsset`) | S4 (`0x183D3BF79`, `0x183B70FE9`) |

---

## 4. Ne pas faire confiance aux brouillons

Le dépôt contient des travaux antérieurs. Ils sont **incomplets** et parfois faux. Exemples concrets :

| Brouillon / idée reçue | Réalité | Preuve |
|---|---|---|
| « loadout » est un écran | l'écran s'appelle `EditDeckScreen` ; `CosmeticLoadout` est un message protobuf sans rapport | S2 + S1 |
| `PlayMainScreen` est l'écran play | id `15`, aucun lien entrant (**limite** : hérité) | `_ui_showuiobject_refs.py` |
| le cockpit se charge | `CockpitScene.asset` pointe une scène absente (`b0e7222a…`) ; seul `RGameMenuScene.unity` est dans le catalogue Addressables | S2 + catalogue S3 |
| `_Hologram_Noise` est introuvable | c'est `scanline_distorted.png` (GUID export `31a687e3…`, catalogue `60dca22f…`, bundle `c072…`) | S2 + catalogue S3 |
| les unités 3D sont rendues par la caméra principale | elles sont sur le layer 5, rendues par la `UI Camera` (mask 32) | S2 `RGameManagers.unity` |
| `UnitPreviewRT` est introuvable | présent dans `8779b5…bundle`, 1024², format 52, AA 4 | S3 |
| le deck est un `ScriptableObject` | c'est une classe sérialisée en JSON dans le TOML | S1 + S5 |
| `LocalDeckStorage` écrit un fichier dédié | il écrit dans `VariableRegister` (`[account]` du TOML) | S1 + S4 |
| on peut prendre un prefab UI par chemin `Assets/RGame/...` | chemin aplati à la racine en S2 | S2 |
| `TakeByKey` crée le pool à la demande | les pools sont créés dans `UIPoolManager.Init` | [`../ui_menus/services/06`](../ui_menus/services/06_uipoolmanager_et_pools.md) |
| le code hex est un format opaque | `u0-u1_..._a0-a1`, hex majuscule, `-` et `_` | S4 `Deck.ToHexString` / `LoadFromHexString` |
| `RenderContextId` est un index de scène | c'est `context.GetInstanceID()` | S4 `TryGetPreviewInstanceIndex` |
| la RT est assignée au runtime | caméra + `RawImage` la référencent dans les assets | S2 (prefabs + scène) |
| la grille de sélection a 3 colonnes | 1 colonne (slot normal) ou 2 (wildcard) | S4 `PopulateUnitGrid` (`0x183CE8E80`) |
| `AutoAssignAbilities` choisit 4 capacités arbitraires | sous-ensemble de `GetSelectableAbilities`, ≤ 4 | S4 `0x183CD28B0` |

**Règle** : avant de réutiliser une affirmation d'un ancien document ou d'un brouillon de code, la retrouver dans S1–S5. Si elle n'y est pas, la marquer **Inféré**.

---

## 5. Comment revérifier une valeur

### 5.1 Un champ sérialisé dans un prefab

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Select-String -Path 'EditDeckScreen.prefab' -Pattern '_unitRoot|_renderConfig' -Context 2,4
```

### 5.2 Une méthode

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path names_index.tsv -Pattern 'EditDeckVM\.Render3DUnits'
# -> 3cdd350  EditDeckVM.Render3DUnits  Void Render3DUnits()
python -u il2cpp_disasm.py 0x183CDD350
```

### 5.3 Un asset de bundle

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_rendertextures.py --filter Preview --refs
```

### 5.4 Le deck réel

```powershell
$f = Join-Path $env:USERPROFILE 'AppData\LocalLow\Uncapped Games\Battle Aces\gameconfig-localuser.toml'
Select-String -Path $f -Pattern '^decks' 
```

### 5.5 Une constante flottante (ex. `180/π`)

Les constantes utilisées par le natif sont dans `.rdata`. Pour les lire :

```python
# fichier temporaire ; VA -> RVA -> section -> offset fichier
imgbase = 0x180000000
va = 0x1864E4B9C          # exemple : constante de CalculateViewParams
# parser le PE, trouver la section contenant (va - imgbase), lire 4 octets
```

Résultat attendu pour `0x1864E4B9C` : `0x42652EE1` = **`57.29578`** (`180/π`).

### 5.6 Le comportement complet d'une méthode

Les fiches [`fonctions/`](fonctions/README.md) donnent, pour chaque méthode,
l'algorithme prouvé et le code propre. Utiliser :

```powershell
python -u il2cpp_disasm.py <VA>
python -u '...\splitdis.py' '_dis_xxx.txt' <NomMethode>
```

---

## 6. Pièges de méthode

| Piège | Conséquence | Correctif |
|---|---|---|
| lire le `.shader`/`.cs` exporté comme source | faux corps de méthode | utiliser S1 + S4 |
| confondre GUID d'export et GUID catalogue | asset introuvable | préciser l'espace |
| chercher `Assets/RGame/...` sur disque | introuvable | basename + `rglob` |
| lire un prefab par `fileID` de GameObject | ids locaux, variables | utiliser le nom + le type de composant |
| croire `m_IsActive` | état de repos, pas runtime | ViewModels + signaux |
| utiliser `_renderConfig` d'un prefab | non sérialisé sur `UIUnit3DRenderer` | il vient de `ClientGlobalConfig.UIRender3DUnitConfig` |
| supposer que `layer 5` = UI | c'est un layer 3D rendu par la caméra UI | vérifier `m_CullingMask` |
| attaquer `2fa2…bundle` en masse | `access violation` | cibler type/`PathID`/UnityPy |

---

## 7. Documents liés

- [README.md](README.md) — index et résumé.
- [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md) — chargement et buckets.
- [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) — Bindy de `EditDeckScreen`.
- [`../ui_menus/shaders/12_pieges_et_limites.md`](../ui_menus/shaders/12_pieges_et_limites.md) — pièges d'extraction.